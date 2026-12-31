using Fallout.Common.IO;
using Fallout.Common.Tools.Coverlet;
using Fallout.Common.Tools.DotNet;
using Fallout.Solutions;

namespace Candoumbe.Pipelines.Components;

/// <summary>
/// Configures unit test execution and coverage collection for VSTest projects.
/// </summary>
public interface IVSTestUnitTestSettings
{
    /// <summary>
    /// Selects the VSTest project to run.
    /// </summary>
    DotNetTestSettings ConfigureVSTestUnitTestProject(DotNetTestSettings settings, Project project)
        => settings.SetProjectFile(project);

    /// <summary>
    /// Configures the VSTest TRX logger and its results directory.
    /// </summary>
    DotNetTestSettings ConfigureVSTestUnitTestReport(DotNetTestSettings settings, Project project, string framework, AbsolutePath resultsDirectory)
        => settings.AddLoggers($"trx;LogFileName={project.Name}.{framework}.trx")
            .SetResultsDirectory(resultsDirectory);

    /// <summary>
    /// Configures Coverlet coverage collection for VSTest.
    /// </summary>
    DotNetTestSettings ConfigureVSTestUnitTestCoverage(DotNetTestSettings settings, Project project, string framework, AbsolutePath resultsDirectory)
        => settings.EnableCollectCoverage()
            .SetCoverletOutputFormat(CoverletOutputFormat.cobertura)
            .SetCoverletOutput(resultsDirectory / $"{project.Name}.{framework}.xml");
}
