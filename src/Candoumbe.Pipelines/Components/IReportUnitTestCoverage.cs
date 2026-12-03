using System;
using System.Collections.Generic;
using System.Linq;
using Fallout.Common;
using Fallout.Common.IO;
using Fallout.Common.Tooling;
using Fallout.Common.Tools.Codecov;
using Fallout.Common.Tools.ReportGenerator;
using static Fallout.Common.Tools.Codecov.CodecovTasks;
using static Fallout.Common.Tools.ReportGenerator.ReportGeneratorTasks;

namespace Candoumbe.Pipelines.Components;

/// <summary>
/// Component that can report unit tests code coverage
/// </summary>
/// <remarks>
/// This component requires <see href="https://nuget.org/packages/reportgenerator">ReportGenerator tool</see>
/// </remarks>
public interface IReportUnitTestCoverage : IReportCoverage, IUnitTest
{
    /// <summary>
    /// Name of the generated artifacts when publishing code coverage report
    /// </summary>
    public string CodeCoverageReportArtifactName => "unit-tests-coverage";

    /// <summary>
    /// Name of artifact when publishing code coverage history report
    /// </summary>
    public string CodeCoverageHistoryReportArtifactName => "unit-tests-coverage-history";

    /// <summary>
    /// Directory where coverage report history files will be pushed
    /// </summary>
    public AbsolutePath UnitTestCoverageReportDirectory => CoverageReportDirectory / CodeCoverageReportArtifactName;

    /// <summary>
    /// Directory where coverage report history files will be pushed
    /// </summary>
    public AbsolutePath UnitTestCoverageReportHistoryDirectory => CoverageReportHistoryDirectory / CodeCoverageHistoryReportArtifactName;

    internal sealed Configure<ReportGeneratorSettings> ReportGeneratorSettingsBase => _ => _
        .SetFramework("net5.0")
        .SetReports(UnitTestResultsDirectory / "*.xml")
        .SetReportTypes(ReportTypes.Badges, ReportTypes.HtmlChart, ReportTypes.HtmlInline)
        .WhenNotNull(this.As<IHaveGitRepository>()?.GitRepository,
            (_, repository) => !string.IsNullOrWhiteSpace(repository.Branch)
                ? _.SetTargetDirectory(UnitTestCoverageReportDirectory / repository.Branch)
                    .SetHistoryDirectory(UnitTestCoverageReportHistoryDirectory / repository.Branch)
                    .SetTag(repository.Commit)
                : _.SetTargetDirectory(UnitTestCoverageReportDirectory)
                    .SetHistoryDirectory(UnitTestCoverageReportHistoryDirectory)
                    .SetTag(repository.Commit)
        )
        .When(_ => this.As<IHaveGitRepository>() is null,
            _ => _.SetTargetDirectory(UnitTestCoverageReportDirectory)
                .SetHistoryDirectory(UnitTestCoverageReportHistoryDirectory));

    internal sealed Configure<CodecovSettings> CodeCovSettingsBase => _ => _
        .SetFiles(UnitTestResultsDirectory.GlobFiles("*.xml").Select(x => x.ToString()))
        .SetToken(CodecovToken)
        .SetFramework("netcoreapp3.0")
        .WhenNotNull(this.As<IHaveGitVersion>(),
            (_, version) => _.SetBuild(version.GitVersion.FullSemVer))
        .WhenNotNull(this.As<IHaveGitRepository>(),
            (_, repository) => _.SetBranch(repository.GitRepository.Branch)
                .SetSha(repository.GitRepository.Commit));

    /// <summary>
    /// Allows to override default settings when generating code coverage report.
    /// </summary>
    /// <remarks>
    /// These settings are only used when <see cref="IReportCoverage.ReportToCodeCov"/> is <see langword="true"/>.
    /// </remarks>
    Configure<CodecovSettings> CodecovSettings => _ => _;

    /// <summary>
    /// Allows to override default settings used to report code coverage.
    /// </summary>
    Configure<ReportGeneratorSettings> ReportGeneratorSettings => _ => _;

    /// <summary>
    /// Publish code coverage to CodeCov
    /// </summary>
    public Target ReportUnitTestCoverage => _ => _
       .DependsOn(UnitTests)
       .Requires(() => !ReportToCodeCov || CodecovToken != null)
       .OnlyWhenDynamic(() => UnitTestResultsDirectory.GlobFiles("*.xml").AtLeastOnce())
       .Consumes(UnitTests, UnitTestResultsDirectory / "*.xml")
       .Produces(UnitTestCoverageReportDirectory / "*.xml")
       .Produces(UnitTestCoverageReportHistoryDirectory / "*.xml")
       .Executes(() =>
       {
           ReportGenerator(s => s.Apply(ReportGeneratorSettingsBase)
                                 .Apply(ReportGeneratorSettings));

           if (ReportToCodeCov)
           {
               Codecov(s => CodecovFileArguments.RepeatFileOptions(
                   s.Apply(CodeCovSettingsBase).Apply(CodecovSettings)));
           }
       });
}