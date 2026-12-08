using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AwesomeAssertions;
using Candoumbe.Pipelines.Components.GitHub;
using Xunit;

namespace Candoumbe.Pipelines.Tests;

public class ContainerPackageProgressTests
{
    [Fact]
    public async Task Given_DeletionIsStillRunning_When_ProgressOperationIsStarted_Then_ReturnedTaskWaitsForDeletion()
    {
        TaskCompletionSource deletionStarted = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource continueDeletion = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource deletionFinished = new(TaskCreationOptions.RunContinuationsAsynchronously);

        Task operation = ContainerPackageProgress.DeleteVersionsWithProgressAsync(
            [1],
            async _ =>
            {
                deletionStarted.SetResult();
                try
                {
                    await continueDeletion.Task;
                }
                finally
                {
                    deletionFinished.SetResult();
                }
            },
            "image",
            "registry",
            "uri");

        await deletionStarted.Task.WaitAsync(TimeSpan.FromSeconds(5));
        await Task.Delay(TimeSpan.FromMilliseconds(50));
        bool operationCompletedBeforeDeletion = operation.IsCompleted;

        continueDeletion.SetResult();
        await deletionFinished.Task.WaitAsync(TimeSpan.FromSeconds(5));
        await operation.WaitAsync(TimeSpan.FromSeconds(5));

        operationCompletedBeforeDeletion.Should().BeFalse();
    }

    [Fact]
    public async Task Given_EmptyBatch_When_ProgressOperationIsStarted_Then_NoDeletionIsAttempted()
    {
        List<int> attemptedVersions = [];

        await ContainerPackageProgress.DeleteVersionsWithProgressAsync(
            [],
            version =>
            {
                attemptedVersions.Add(version);
                return Task.CompletedTask;
            },
            "image",
            "registry",
            "uri");

        attemptedVersions.Should().BeEmpty();
    }

    [Fact]
    public async Task Given_DeletionFails_When_ProgressOperationRuns_Then_FailureIsPropagatedAndLaterVersionsAreNotAttempted()
    {
        List<int> attemptedVersions = [];

        Func<int, Task> deleteVersion = version =>
        {
            attemptedVersions.Add(version);
            return Task.FromException(new InvalidOperationException("Deletion failed."));
        };

        Func<Task> operation = () => ContainerPackageProgress.DeleteVersionsWithProgressAsync(
            [1, 2],
            deleteVersion,
            "image",
            "registry",
            "uri");

        await operation.Should().ThrowAsync<InvalidOperationException>();

        attemptedVersions.Should().Equal(1);
    }
}
