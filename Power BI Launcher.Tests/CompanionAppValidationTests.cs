namespace PowerBILauncher.Tests;

public class CompanionAppValidationTests
{
    private static readonly string Notepad =
        Path.Combine(Environment.SystemDirectory, "notepad.exe");

    [Fact]
    public void Validate_accepts_a_unique_existing_executable()
    {
        var app = new CompanionApp(Guid.NewGuid(), "Editor", Notepad);
        Assert.Null(app.Validate(new[] { app }));
    }

    [Fact]
    public void Validate_rejects_empty_reserved_and_duplicate_names()
    {
        var existing = new CompanionApp(Guid.NewGuid(), "Editor", Notepad);
        Assert.Equal(
            CompanionAppValidationKind.NameEmpty,
            (existing with { Name = "  " }).Validate(new[] { existing }));
        Assert.Equal(
            CompanionAppValidationKind.NameReserved,
            new CompanionApp(Guid.NewGuid(), "Power BI", Notepad).Validate(Array.Empty<CompanionApp>()));
        Assert.Equal(
            CompanionAppValidationKind.NameReserved,
            new CompanionApp(Guid.NewGuid(), "settings", Notepad).Validate(Array.Empty<CompanionApp>()));
        Assert.Equal(
            CompanionAppValidationKind.NameDuplicate,
            new CompanionApp(Guid.NewGuid(), "editor", Path.Combine(Environment.SystemDirectory, "cmd.exe"))
                .Validate(new[] { existing }));
    }

    [Fact]
    public void Validate_rejects_relative_missing_and_duplicate_paths()
    {
        var existing = new CompanionApp(Guid.NewGuid(), "Editor", Notepad);
        Assert.Equal(
            CompanionAppValidationKind.PathNotFullyQualified,
            (existing with { Path = "relative.exe" }).Validate(new[] { existing }));
        Assert.Equal(
            CompanionAppValidationKind.PathNotExecutable,
            (existing with { Path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".exe") }).Validate(new[] { existing }));
        Assert.Equal(
            CompanionAppValidationKind.PathDuplicate,
            new CompanionApp(Guid.NewGuid(), "Notes", Notepad).Validate(new[] { existing }));
    }
}
