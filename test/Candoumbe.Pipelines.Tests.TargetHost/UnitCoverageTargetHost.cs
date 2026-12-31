using System;
using Candoumbe.Pipelines.Components;
using Fallout.Common.IO;
using Fallout.Common.Tooling;
using Fallout.Common.Tools.DotNet;
using Fallout.Solutions;

namespace Candoumbe.Pipelines.Tests.TargetHost;

/// <summary>
/// Exercises the unit-test target with coverage and runner-specific customization.
/// </summary>
public class UnitCoverageTargetHost : MtpTargetHost, IUnitTest, IReportCoverage
{
    /// <summary>
    /// Disables external coverage publishing in the target host.
    /// </summary>
    public bool ReportToCodeCov => false;

    /// <summary>
    /// Uses a results path containing spaces.
    /// </summary>
    public AbsolutePath UnitTestResultsDirectory => ((IHaveTests)this).TestResultDirectory / "unit test results";

    /// <summary>
    /// Customizes MTP project selection.
    /// </summary>
    public DotNetTestSettings ConfigureMtpUnitTestProject(DotNetTestSettings settings, Project project)
    {
        Console.WriteLine($"CUSTOM_MTP_PROJECT:{project.Name}");
        return settings.SetProcessAdditionalArguments($"--project {project.Path}");
    }

    /// <summary>
    /// Customizes VSTest project selection.
    /// </summary>
    public DotNetTestSettings ConfigureVSTestUnitTestProject(DotNetTestSettings settings, Project project)
    {
        Console.WriteLine($"CUSTOM_VSTEST_PROJECT:{project.Name}");
        return settings.SetProjectFile(project);
    }

    /// <summary>
    /// Exercises the existing per-project customization hook.
    /// </summary>
    public Configure<DotNetTestSettings, (Project project, string framework)> ProjectUnitTestSettings
        => (settings, tuple) =>
        {
            Console.WriteLine($"CUSTOM_PROJECT_SETTINGS:{tuple.project.Name}:{tuple.framework}");
            return settings;
        };
}
