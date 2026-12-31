using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Candoumbe.Pipelines.Tests.TargetHost;

namespace Candoumbe.Pipelines.Tests;

internal static class MtpTargetExecution
{
    private static readonly SemaphoreSlim s_targetExecutionLock = new(1, 1);

    public static async Task<(int ExitCode, string Output)> RunAsync(string target, bool useCoverageHost = false, bool useFixturePathWithSpaces = false)
    {
        await s_targetExecutionLock.WaitAsync();
        DirectoryInfo temporaryFixtureDirectory = null;

        try
        {
            string fixtureDirectory = Path.Combine(FindRepositoryRoot(), "test", "Candoumbe.Pipelines.Tests", "Fixtures", "MtpTargets");
            if (useFixturePathWithSpaces)
            {
                temporaryFixtureDirectory = Directory.CreateTempSubdirectory("pipelines fixtures ");
                foreach (string sourceFile in Directory.GetFiles(fixtureDirectory))
                {
                    File.Copy(sourceFile, Path.Combine(temporaryFixtureDirectory.FullName, Path.GetFileName(sourceFile)));
                }

                fixtureDirectory = temporaryFixtureDirectory.FullName;
            }

            return await RunCoreAsync(target, useCoverageHost, Path.Combine(fixtureDirectory, "MtpTargets.slnx"));
        }
        finally
        {
            try
            {
                temporaryFixtureDirectory?.Delete(recursive: true);
            }
            finally
            {
                s_targetExecutionLock.Release();
            }
        }
    }

    private static async Task<(int ExitCode, string Output)> RunCoreAsync(string target, bool useCoverageHost, string fixtureSolutionPath)
    {
        string testAssemblyPath = typeof(IUnitTestTests).Assembly.Location;
        string targetHostAssemblyPath = typeof(TargetHostMarker).Assembly.Location;
        string targetHostOutputDirectory = Path.GetDirectoryName(targetHostAssemblyPath)
            ?? throw new InvalidOperationException("Could not locate the target host assembly directory.");
        string targetHostExecutablePath = Path.Combine(
            targetHostOutputDirectory,
            $"{Path.GetFileNameWithoutExtension(targetHostAssemblyPath)}{(OperatingSystem.IsWindows() ? ".exe" : string.Empty)}");

        if (!File.Exists(targetHostExecutablePath))
        {
            throw new FileNotFoundException("Could not locate the target host executable.", targetHostExecutablePath);
        }

        ProcessStartInfo startInfo = new("dotnet")
        {
            WorkingDirectory = targetHostOutputDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };
        startInfo.ArgumentList.Add("exec");
        startInfo.ArgumentList.Add("--runtimeconfig");
        startInfo.ArgumentList.Add(Path.ChangeExtension(testAssemblyPath, ".runtimeconfig.json"));
        startInfo.ArgumentList.Add("--depsfile");
        startInfo.ArgumentList.Add(Path.ChangeExtension(testAssemblyPath, ".deps.json"));
        startInfo.ArgumentList.Add(targetHostAssemblyPath);
        startInfo.ArgumentList.Add("--root");
        startInfo.ArgumentList.Add(targetHostOutputDirectory);
        startInfo.ArgumentList.Add("--target");
        startInfo.ArgumentList.Add(target);
        startInfo.ArgumentList.Add("--solution");
        startInfo.ArgumentList.Add(fixtureSolutionPath);
        startInfo.Environment["DOTNET_EXE"] = targetHostExecutablePath;
        startInfo.Environment["CANDOUMBE_PIPELINES_TEST_WITH_COVERAGE_HOST"] = useCoverageHost
            ? target == "UnitTests" ? "unit" : "integration"
            : "false";

        using Process process = Process.Start(startInfo)
            ?? throw new InvalidOperationException("Could not start the target host.");
        Task<string> standardOutput = process.StandardOutput.ReadToEndAsync();
        Task<string> standardError = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync();

        return (
            process.ExitCode,
            $"{await standardOutput}{await standardError}");
    }

    private static string FindRepositoryRoot()
    {
        DirectoryInfo currentDirectory = new(AppContext.BaseDirectory);

        while (currentDirectory is not null)
        {
            string fixtureSolutionPath = Path.Combine(
                currentDirectory.FullName,
                "test",
                "Candoumbe.Pipelines.Tests",
                "Fixtures",
                "MtpTargets",
                "MtpTargets.slnx");

            if (File.Exists(fixtureSolutionPath))
            {
                return currentDirectory.FullName;
            }

            currentDirectory = currentDirectory.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate the MTP target fixture solution.");
    }
}
