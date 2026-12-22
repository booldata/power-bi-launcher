using System.IO;
using System.Reflection.PortableExecutable;

namespace PowerBILauncher;

public enum CompanionAppValidationKind
{
    NameEmpty,
    NameReserved,
    NameDuplicate,
    PathNotFullyQualified,
    PathNotExecutable,
    PathDuplicate
}

public sealed record CompanionApp(Guid Id, string Name, string Path)
{
    public static bool IsExecutable(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !System.IO.Path.IsPathFullyQualified(path) ||
            !string.Equals(System.IO.Path.GetExtension(path), ".exe", StringComparison.OrdinalIgnoreCase))
            return false;
        try
        {
            using var stream = File.OpenRead(path);
            using var reader = new PEReader(stream);
            return reader.PEHeaders.IsExe && !reader.PEHeaders.IsDll;
        }
        catch (Exception ex) when (ex is IOException or BadImageFormatException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return false;
        }
    }

    public CompanionAppValidationKind? Validate(IEnumerable<CompanionApp> apps)
    {
        if (string.IsNullOrWhiteSpace(Name)) return CompanionAppValidationKind.NameEmpty;
        if (new[] { "Power BI", "Settings" }.Contains(Name, StringComparer.OrdinalIgnoreCase))
            return CompanionAppValidationKind.NameReserved;
        if (apps.Any(a => a.Id != Id && string.Equals(a.Name, Name, StringComparison.OrdinalIgnoreCase)))
            return CompanionAppValidationKind.NameDuplicate;
        if (string.IsNullOrWhiteSpace(Path) || !System.IO.Path.IsPathFullyQualified(Path))
            return CompanionAppValidationKind.PathNotFullyQualified;
        if (!IsExecutable(Path)) return CompanionAppValidationKind.PathNotExecutable;
        if (apps.Any(a => a.Id != Id && string.Equals(a.Path, Path, StringComparison.OrdinalIgnoreCase)))
            return CompanionAppValidationKind.PathDuplicate;
        return null;
    }
}
