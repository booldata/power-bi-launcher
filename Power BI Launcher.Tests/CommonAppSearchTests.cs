namespace PowerBILauncher.Tests;

public class CommonAppSearchTests
{
    [Fact]
    public void Scan_preserves_renamed_apps_and_adds_distinct_installs_only_once()
    {
        var existing = new CompanionApp(Guid.NewGuid(), "My editor", @"C:\Code.exe");
        var first = new CompanionApp(Guid.NewGuid(), "Visual Studio", @"C:\First\devenv.exe");
        var second = new CompanionApp(Guid.NewGuid(), "Visual Studio", @"C:\Second\devenv.exe");
        var found = new[] { new CompanionApp(Guid.NewGuid(), "VS Code", @"c:\CODE.EXE"), first, second };
        var apps = new List<CompanionApp> { existing };
        Assert.Equal(2, CommonAppSearch.AppendNew(apps, found));
        Assert.Equal(0, CommonAppSearch.AppendNew(apps, found));
        Assert.Equal(existing, apps[0]);
        Assert.Equal(first, apps[1]);
        Assert.Equal(second with { Name = "Visual Studio (2)" }, apps[2]);
    }

    [Fact]
    public void Scan_keeps_ssms_and_vs_code_display_names()
    {
        var found = new[]
        {
            new CompanionApp(Guid.NewGuid(), "SSMS", @"C:\Ssms.exe"),
            new CompanionApp(Guid.NewGuid(), "VS Code", @"C:\Code.exe")
        };
        var apps = new List<CompanionApp>();
        Assert.Equal(2, CommonAppSearch.AppendNew(apps, found));
        Assert.Equal("SSMS", apps[0].Name);
        Assert.Equal("VS Code", apps[1].Name);
    }
}
