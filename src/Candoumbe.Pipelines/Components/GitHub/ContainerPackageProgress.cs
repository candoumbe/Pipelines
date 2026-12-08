using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Spectre.Console;

namespace Candoumbe.Pipelines.Components.GitHub;

internal static class ContainerPackageProgress
{
    public static async Task DeleteVersionsWithProgressAsync(
        IReadOnlyList<int> versionsToDelete,
        Func<int, Task> deleteVersion,
        string imageName,
        string registryName,
        string registryUri)
    {
        if (versionsToDelete.Count == 0)
        {
            return;
        }

        await AnsiConsole.Progress()
            .StartAsync(async ctx =>
            {
                ProgressTask task = ctx.AddTask("Deleting versions...", maxValue: versionsToDelete.Count);
                foreach (int versionToDelete in versionsToDelete)
                {
                    task.Description = $"Deleting version {versionToDelete} for image {imageName} from {registryName} ({registryUri})";
                    await deleteVersion(versionToDelete);
                    task.Increment(1);
                    await Task.Delay(100);
                }
            });
    }
}
