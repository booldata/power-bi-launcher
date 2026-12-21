namespace PowerBILauncher.Tests;

public class SettingsSetupStateTests
{
    private static readonly Guid DesktopId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid ReportServerId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    private static PbiVersion Desktop() =>
        new()
        {
            Id = DesktopId,
            DisplayName = "Desktop · Downloaded",
            Path = @"C:\PBIDesktop.exe",
            Kind = PbiVersionKind.Desktop
        };

    private static PbiVersion ReportServer() =>
        new()
        {
            Id = ReportServerId,
            DisplayName = "Report Server",
            Path = @"C:\RS\PBIDesktop.exe",
            Kind = PbiVersionKind.ReportServer
        };

    [Fact]
    public void UnambiguousDefault_picks_the_only_registered_version()
    {
        Assert.Equal(DesktopId, SettingsSetupState.UnambiguousDefault([Desktop()], preferredDefaultId: null));
    }

    [Fact]
    public void UnambiguousDefault_keeps_a_still_registered_choice_when_several_versions_exist()
    {
        Assert.Equal(
            ReportServerId,
            SettingsSetupState.UnambiguousDefault([Desktop(), ReportServer()], ReportServerId));
    }

    [Fact]
    public void UnambiguousDefault_leaves_default_unset_when_several_versions_and_no_choice()
    {
        Assert.Null(SettingsSetupState.UnambiguousDefault([Desktop(), ReportServer()], preferredDefaultId: null));
    }

    [Fact]
    public void UnambiguousDefault_clears_a_choice_that_is_no_longer_registered()
    {
        Assert.Null(SettingsSetupState.UnambiguousDefault([Desktop(), ReportServer()], Guid.NewGuid()));
    }

    [Fact]
    public void CanFinishSetup_requires_a_valid_folder_and_a_default_version()
    {
        Assert.True(SettingsSetupState.CanFinishSetup(pathIssue: null, DesktopId, [Desktop()]));
        Assert.False(SettingsSetupState.CanFinishSetup(
            new SettingsIssue { Kind = SettingsIssueKind.FolderEmpty },
            DesktopId,
            [Desktop()]));
        Assert.False(SettingsSetupState.CanFinishSetup(pathIssue: null, defaultVersionId: null, [Desktop()]));
        Assert.False(SettingsSetupState.CanFinishSetup(pathIssue: null, DesktopId, [ReportServer()]));
    }

    [Fact]
    public void CompletedTaskCount_counts_registered_version_default_and_valid_folder()
    {
        Assert.Equal(1, SettingsSetupState.CompletedTaskCount(0, null, [], pathIssue: null));
        Assert.Equal(2, SettingsSetupState.CompletedTaskCount(1, null, [Desktop()], pathIssue: null));
        Assert.Equal(3, SettingsSetupState.CompletedTaskCount(1, DesktopId, [Desktop()], pathIssue: null));
        Assert.Equal(
            2,
            SettingsSetupState.CompletedTaskCount(
                1,
                DesktopId,
                [Desktop()],
                new SettingsIssue { Kind = SettingsIssueKind.FolderRelative }));
    }
}
