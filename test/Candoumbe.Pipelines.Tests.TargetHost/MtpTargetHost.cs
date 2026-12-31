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
/// Executes test component targets against the MTP fixture projects.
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
        => args.Length > 0 && args[0] == "test"
            ? MtpDotNetShim.Run(args)
            : Execute<MtpTargetHost>(build => ((IUnitTest)build).UnitTests);

    /// <summary>
    /// Disables build operations for the fixture target.
    /// </summary>
    public Configure<DotNetTestSettings> UnitTestSettings => _ => _.SetNoBuild(true);
}

internal static class MtpDotNetShim
{
    public static int Run(string[] args)
    {
        int exitCode = 14;

        for (int index = 1; index < args.Length - 1; index++)
        {
            if (args[index] == "--project")
            {
                string projectPath = args[index + 1];
                exitCode = !Path.IsPathRooted(projectPath) || Path.GetExtension(projectPath) != ".csproj"
                    ? 13
                    : !File.Exists(projectPath)
                        ? 12
                        : 0;

                if (exitCode == 0)
                {
                    Console.WriteLine($"MTP_PROJECT_ACCEPTED:{projectPath}");
                }
            }
        }

        return exitCode;
    }
}
