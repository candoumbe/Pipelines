using System;
using System.Collections.Generic;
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
/// Exercises the integration-test target when coverage reporting is composed.
/// </summary>
public class IntegrationCoverageTargetHost : FalloutBuild, IIntegrationTest, IReportCoverage
{
    /// <summary>
    /// The fixture solution containing the projects to test.
    /// </summary>
    [Solution]
    public Solution Solution = null!;

    Solution IHaveSolution.Solution => Solution;

    IEnumerable<Project> IIntegrationTest.IntegrationTestsProjects
        => Solution.AllProjects.Where(project => project.Name.EndsWith("IntegrationTests", StringComparison.Ordinal));

    /// <summary>
    /// Disables external coverage publishing in the target host.
    /// </summary>
    public bool ReportToCodeCov => false;

    /// <summary>
    /// Skips compilation so the target can be safely exercised with a CLI shim.
    /// </summary>
    public Target Compile => _ => _.Executes(() => { });
}
