using System;
using Fallout.Common.IO;
using static Fallout.Common.ChangeLog.ChangelogTasks;

namespace Candoumbe.Pipelines.Components.GitHub;

/// <summary>
/// Selects release notes from a Keep a Changelog document.
/// </summary>
public static class GitHubReleaseNotes
{
    /// <summary>
    /// Reads a changelog file and selects its notes for the specified version.
    /// If that section is absent or empty, uses Unreleased; if both are absent or empty or the file is missing, returns an empty string.
    /// </summary>
    public static string ExtractReleaseNotesFor(this AbsolutePath changelogFile, string version)
    {
        string notes = version is null ? null : ExtractSection(changelogFile, version);
        notes ??= ExtractSection(changelogFile, "Unreleased");
        return notes ?? string.Empty;
    }

    private static string ExtractSection(AbsolutePath changelogFile, string tag)
    {
        string notes = null;
        try
        {
            notes = string.Join("\n", ExtractChangelogSectionNotes(changelogFile, tag));
        }
        // Fallout 10.4.0 reports a missing tag using a plain Exception.
        catch (Exception exception) when (exception.GetType() == typeof(Exception)
                                          && exception.Message == $"Could not find release section for '{tag}'.")
        {
        }

        return string.IsNullOrWhiteSpace(notes) ? null : notes;
    }
}
