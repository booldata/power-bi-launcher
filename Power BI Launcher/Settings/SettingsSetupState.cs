using System;
using System.Collections.Generic;
using System.Linq;

namespace PowerBILauncher;

/// <summary>
/// UI-free first-run checklist, Finish setup enablement, and Default Version
/// selection that auto-picks only when exactly one Version is registered.
/// </summary>
public static class SettingsSetupState
{
    public const int TaskCount = 3;

    public static bool HasRegisteredVersion(int versionCount) => versionCount > 0;

    public static bool HasDefaultVersion(Guid? defaultVersionId, IReadOnlyList<PbiVersion> versions)
    {
        ArgumentNullException.ThrowIfNull(versions);
        return defaultVersionId is Guid id && versions.Any(version => version.Id == id);
    }

    public static bool HasValidFolder(SettingsIssue? pathIssue) => pathIssue is null;

    public static int CompletedTaskCount(
        int versionCount,
        Guid? defaultVersionId,
        IReadOnlyList<PbiVersion> versions,
        SettingsIssue? pathIssue)
    {
        int completed = 0;
        if (HasRegisteredVersion(versionCount))
        {
            completed++;
        }

        if (HasDefaultVersion(defaultVersionId, versions))
        {
            completed++;
        }

        if (HasValidFolder(pathIssue))
        {
            completed++;
        }

        return completed;
    }

    public static bool CanFinishSetup(
        SettingsIssue? pathIssue,
        Guid? defaultVersionId,
        IReadOnlyList<PbiVersion> versions) =>
        HasValidFolder(pathIssue) && HasDefaultVersion(defaultVersionId, versions);

    /// <summary>
    /// One registered Version becomes the Default Version. Several Versions keep
    /// <paramref name="preferredDefaultId"/> only when that Version is still registered.
    /// </summary>
    public static Guid? UnambiguousDefault(
        IReadOnlyList<PbiVersion> versions,
        Guid? preferredDefaultId)
    {
        ArgumentNullException.ThrowIfNull(versions);
        if (versions.Count == 0)
        {
            return null;
        }

        if (versions.Count == 1)
        {
            return versions[0].Id;
        }

        if (preferredDefaultId is Guid id && versions.Any(version => version.Id == id))
        {
            return id;
        }

        return null;
    }
}
