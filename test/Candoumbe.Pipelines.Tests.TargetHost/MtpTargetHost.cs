using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Candoumbe.Pipelines.Components;
using Fallout.Common;
using Fallout.Common.ProjectModel;
using Fallout.Common.Tooling;
using Fallout.Common.Tools.DotNet;
using Project = Fallout.Solutions.Project;
using Solution = Fallout.Common.ProjectModel.Solution;

namespace Candoumbe.Pipelines.Tests.TargetHost;

/// <summary>
/// Provides an assembly location for the target host process.
/// </summary>
public sealed class TargetHostMarker
{
}

/// <summary>
/// Executes test component targets against MTP and VSTest fixture projects.
/// </summary>
public class MtpTargetHost : FalloutBuild, IUnitTest, IIntegrationTest
{
    /// <summary>
    /// The fixture solution containing the projects to test.
    /// </summary>
    [Solution]
    public Solution Solution = null!;

    Solution IHaveSolution.Solution => Solution;

    IEnumerable<Project> IUnitTest.UnitTestsProjects
        => Solution.AllProjects.Where(project => project.Name.EndsWith("UnitTests", StringComparison.Ordinal));

    IEnumerable<Project> IIntegrationTest.IntegrationTestsProjects
        => Solution.AllProjects.Where(project => project.Name.EndsWith("IntegrationTests", StringComparison.Ordinal));

    /// <summary>
    /// Skips compilation so the target can be safely exercised with a CLI shim.
    /// </summary>
    public Target Compile => _ => _.Executes(() => { });

    /// <summary>
    /// Runs the unit-test target by default.
    /// </summary>
    public static int Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "test")
        {
            return MtpDotNetShim.Run(args);
        }

        return Environment.GetEnvironmentVariable("CANDOUMBE_PIPELINES_TEST_WITH_COVERAGE_HOST") switch
        {
            "unit" => Execute<UnitCoverageTargetHost>(build => ((IUnitTest)build).UnitTests),
            "integration" => Execute<IntegrationCoverageTargetHost>(build => ((IIntegrationTest)build).IntegrationTests),
            _ => Execute<MtpTargetHost>(build => ((IUnitTest)build).UnitTests)
        };
    }

    /// <summary>
    /// Disables build operations for the fixture target.
    /// </summary>
    public Configure<DotNetTestSettings> UnitTestSettings => _ => _.SetNoBuild(true);
}

internal static class MtpDotNetShim
{
    public static int Run(string[] args)
    {
        string projectPath = string.Empty;
        string trxReportFilename = string.Empty;
        string logger = string.Empty;
        bool usesMtp = false;
        bool trxReportEnabled = false;
        int exitCode = 0;

        for (int index = 1; index < args.Length; index++)
        {
            if (args[index] == "--project" && index + 1 < args.Length)
            {
                projectPath = args[++index];
                usesMtp = true;
            }
            else if (args[index] == "--report-trx")
            {
                trxReportEnabled = true;
                usesMtp = true;
            }
            else if (args[index] == "--report-trx-filename" && index + 1 < args.Length)
            {
                trxReportFilename = args[++index];
                usesMtp = true;
            }
            else if (args[index] == "--logger" && index + 1 < args.Length)
            {
                logger = args[++index];
            }
            else if (projectPath.Length == 0 && Path.GetExtension(args[index]) == ".csproj")
            {
                projectPath = args[index];
            }
        }

        if (projectPath.Length == 0 || !Path.IsPathRooted(projectPath) || !File.Exists(projectPath))
        {
            exitCode = 12;
        }
        else if (usesMtp)
        {
            if (!trxReportEnabled ||
                trxReportFilename.Length == 0 ||
                Path.GetExtension(trxReportFilename) != ".trx" ||
                logger.Length != 0)
            {
                exitCode = 15;
            }
            else
            {
                Console.WriteLine($"MTP_PROJECT_ACCEPTED:{projectPath}");
                Console.WriteLine($"MTP_TRX_REPORT_ENABLED:{trxReportFilename}");
            }
        }
        else if (trxReportEnabled || trxReportFilename.Length != 0)
        {
            exitCode = 16;
        }
        else if (logger.Length == 0)
        {
            exitCode = 0;
        }
        else if (!logger.StartsWith("trx;LogFileName=", StringComparison.Ordinal) ||
                 Path.GetExtension(logger[(logger.IndexOf('=') + 1)..]) != ".trx")
        {
            exitCode = 16;
        }
        else
        {
            Console.WriteLine($"VSTEST_LOGGER_ACCEPTED:{Path.GetFileName(projectPath)}:{logger}");
        }

        if (exitCode == 0)
        {
            foreach (string argument in args)
            {
                Console.WriteLine($"TEST_ARGUMENT:{Path.GetFileName(projectPath)}:{argument}");
            }
        }

        return exitCode;
    }
}
