using System;
using System.Collections.Generic;
using Fallout.Common;
using Fallout.Common.IO;
using Fallout.Common.Tooling;
using Fallout.Common.Tools.Coverlet;
using Fallout.Common.Tools.DotNet;
using Fallout.Solutions;
using static Fallout.Common.Tools.DotNet.DotNetTasks;
using static Serilog.Log;

namespace Candoumbe.Pipelines.Components;

/// <summary>
/// The <see cref="IUnitTest"/> component defines a single <see cref="UnitTests"/> target runs unit tests
/// </summary>
public interface IUnitTest : ICompile, IHaveTests, IHaveCoverage
{
    /// <summary>
    /// Projects that contain unit tests
    /// </summary>
    IEnumerable<Project> UnitTestsProjects { get; }

    /// <summary>
    /// Directory where to unit test results will be published.
    /// </summary>
    AbsolutePath UnitTestResultsDirectory => TestResultDirectory / "unit-tests";

    /// <summary>
    /// Runs unit tests
    /// </summary>
    public Target UnitTests => _ => _
                                   .DependsOn(Compile)
                                   .Description("Run unit tests and collect code coverage")
                                   .Produces(UnitTestResultsDirectory / "*.trx")
                                   .Produces(UnitTestResultsDirectory / "*.xml")
                                   .TryTriggers<IReportUnitTestCoverage>()
                                   .Executes(() =>
                                             {
                                                 UnitTestsProjects.ForEach(project =>
                                                     Information(project.IsMicrosoftTestingPlatformEnabled()
                                                         ? "Project {Project} uses Microsoft Testing Platform (MTP)."
                                                         : "Project {Project} does not use Microsoft Testing Platform (MTP).",
                                                         project));

                                                 DotNetTest(s => s
                                                                .Apply(UnitTestSettingsBase)
                                                                .Apply(UnitTestSettings)
                                                                .CombineWith(UnitTestsProjects,
                                                                             (cs, project) =>
                                                                             {
                                                                                 cs = project.IsMicrosoftTestingPlatformEnabled()
                                                                                     ? cs.SetProcessAdditionalArguments($"--project {project.Path}")
                                                                                     : cs.SetProjectFile(project);

                                                                                 return cs.CombineWith(project.GetTargetFrameworks(),
                                                                                                        (setting, framework) => setting.Apply<DotNetTestSettings, (Project, string)>(ProjectUnitTestSettingsBase, (project, framework))
                                                                                                            .Apply<DotNetTestSettings, (Project, string)>(ProjectUnitTestSettings, (project, framework))
                                                                                                        );
                                                                             }));
                                             });

    internal sealed Configure<DotNetTestSettings> UnitTestSettingsBase => _ => _
                                                                              .SetConfiguration(Configuration.ToString())
                                                                              .EnableUseSourceLink()
                                                                              .SetNoBuild(SucceededTargets.Contains(Compile))
                                                                              .AddProperty("ExcludeByAttribute", "Obsolete");

    /// <summary>
    /// Configures the Unit test target
    /// </summary>
    public Configure<DotNetTestSettings> UnitTestSettings => _ => _;

    internal Configure<DotNetTestSettings, (Project project, string framework)> ProjectUnitTestSettingsBase
        => (settings, tuple) =>
        {
            bool usesMicrosoftTestingPlatform = tuple.project.IsMicrosoftTestingPlatformEnabled();
            string trxReportPath = $"{UnitTestResultsDirectory / $"{tuple.project.Name}.{tuple.framework}.trx"}";

            settings = settings.SetFramework(tuple.framework);
            settings = usesMicrosoftTestingPlatform
                ? settings.AddProcessAdditionalArguments("--", "--report-trx", "--report-trx-filename", trxReportPath)
                : settings.AddLoggers($"trx;LogFileName={tuple.project.Name}.{tuple.framework}.trx");

            return settings.WhenNotNull(this.As<IReportCoverage>(),
                                        (coverageSettings, _) => usesMicrosoftTestingPlatform switch
                                        {
                                            true => coverageSettings.AddProcessAdditionalArguments(
                                            [
                                                "--coverage", // Enable to collect coverage
                                                "--coverage-output-format 'cobertura'",
                                                $" --coverage-output '{UnitTestResultsDirectory / $"{tuple.project.Name}.{tuple.framework}.xml"}'"
                                            ]),
                                            _ => coverageSettings.EnableCollectCoverage()
                                                .SetCoverletOutputFormat(CoverletOutputFormat.cobertura)
                                                .SetCoverletOutput(UnitTestResultsDirectory / $"{tuple.project.Name}.{tuple.framework}.xml")
                                                .SetResultsDirectory(UnitTestResultsDirectory)
                                        });
        };

    /// <summary>
    /// Configure / override unit test settings at the project level
    /// </summary>
    Configure<DotNetTestSettings, (Project project, string framework)> ProjectUnitTestSettings => (settings, _) => settings;
}