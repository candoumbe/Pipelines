using Fallout.Common.IO;
using Fallout.Common.Tooling;
using Fallout.Common.Tools.DotNet;
using Fallout.Solutions;

namespace Candoumbe.Pipelines.Components;

/// <summary>
/// Configures unit test execution and coverage collection for Microsoft Testing Platform projects.
/// </summary>
public interface IMicrosoftTestingPlatformUnitTestSettings
{
    /// <summary>
    /// Selects the Microsoft Testing Platform project to run.
    /// </summary>
    DotNetTestSettings ConfigureMtpUnitTestProject(DotNetTestSettings settings, Project project)
        => settings.SetProcessAdditionalArguments($"--project \"{project.Path}\"");

    /// <summary>
    /// Configures the Microsoft Testing Platform TRX report.
    /// </summary>
    DotNetTestSettings ConfigureMtpUnitTestReport(DotNetTestSettings settings, Project project, string framework, AbsolutePath resultsDirectory)
        => settings.AddProcessAdditionalArguments("--", "--report-trx", "--report-trx-filename",
            $"\"{resultsDirectory / $"{project.Name}.{framework}.trx"}\"");

    /// <summary>
    /// Configures Microsoft Testing Platform coverage collection.
    /// </summary>
    DotNetTestSettings ConfigureMtpUnitTestCoverage(DotNetTestSettings settings, Project project, string framework, AbsolutePath resultsDirectory)
        => settings.AddProcessAdditionalArguments(
        [
            "--coverage",
            "--coverage-output-format cobertura",
            $"--coverage-output \"{resultsDirectory / $"{project.Name}.{framework}.xml"}\""
        ]);
}
