using System.IO;
using System.Runtime.InteropServices;

namespace PowerBILauncher;

internal static class WindowsProgramDiscovery
{
    public static IReadOnlyList<CompanionApp> FindCommon()
    {
        var results = new List<CompanionApp>();
        var paths = Find().Select(app => app.Path).Concat(StandardPaths()).Distinct(StringComparer.OrdinalIgnoreCase);
        foreach (var path in paths)
        {
            var match = Path.GetFileName(path).ToLowerInvariant() switch
            {
                "ssms.exe" => (Name: "SSMS", Product: "SQL Server Management Studio", TabularEditor2: false),
                "devenv.exe" => (Name: "Visual Studio", Product: "Visual Studio", TabularEditor2: false),
                "code.exe" => (Name: "VS Code", Product: "Visual Studio Code", TabularEditor2: false),
                "tabulareditor.exe" => (Name: "Tabular Editor 2", Product: "Tabular Editor", TabularEditor2: true),
                _ => default
            };
            if (match.Name == null || !CompanionApp.IsExecutable(path)) continue;
            try
            {
                var info = System.Diagnostics.FileVersionInfo.GetVersionInfo(path);
                string product = (info.ProductName ?? "").Replace("®", "");
                if (match.TabularEditor2 && info.FileMajorPart != 2) continue;
                if (!product.Contains(match.Product, StringComparison.OrdinalIgnoreCase)) continue;
                results.Add(new CompanionApp(Guid.NewGuid(), match.Name, path));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception) { }
        }
        return results.OrderBy(a => a.Name).ThenByDescending(a => a.Path).ToList();
    }

    private static IEnumerable<string> StandardPaths()
    {
        var roots = new[]
        {
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs")
        };
        foreach (var root in roots.Where(Directory.Exists))
        {
            yield return Path.Combine(root, @"Microsoft VS Code\Code.exe");
            yield return Path.Combine(root, @"Tabular Editor\TabularEditor.exe");
            yield return Path.Combine(root, @"Tabular Editor 2\TabularEditor.exe");
            foreach (var ssms in Folders(root, "Microsoft SQL Server Management Studio*"))
            {
                yield return Path.Combine(ssms, @"Common7\IDE\Ssms.exe");
                foreach (var edition in Folders(ssms, "*"))
                    yield return Path.Combine(edition, @"Common7\IDE\Ssms.exe");
            }
            foreach (var version in Folders(Path.Combine(root, "Microsoft Visual Studio"), "*"))
                foreach (var edition in Folders(version, "*"))
                    yield return Path.Combine(edition, @"Common7\IDE\devenv.exe");
        }
    }

    private static string[] Folders(string root, string pattern)
    {
        try { return Directory.GetDirectories(root, pattern); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return []; }
    }

    public static IReadOnlyList<CompanionApp> Find()
    {
        var apps = new Dictionary<string, CompanionApp>(StringComparer.OrdinalIgnoreCase);
        try
        {
            var type = Type.GetTypeFromProgID("WScript.Shell");
            if (type == null) return Array.Empty<CompanionApp>();
            dynamic shell = Activator.CreateInstance(type)!;
            foreach (var folder in new[] { Environment.SpecialFolder.Programs, Environment.SpecialFolder.CommonPrograms })
            {
                string root = Environment.GetFolderPath(folder);
                if (!Directory.Exists(root)) continue;
                var options = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true,
                    AttributesToSkip = FileAttributes.ReparsePoint };
                foreach (string link in Directory.EnumerateFiles(root, "*.lnk", options))
                {
                    try
                    {
                        dynamic shortcut = shell.CreateShortcut(link);
                        string path = shortcut.TargetPath;
                        if (string.Equals(Path.GetExtension(path), ".exe", StringComparison.OrdinalIgnoreCase)
                            && !path.StartsWith(@"\\") && File.Exists(path))
                            apps.TryAdd(path, new(Guid.Empty, Path.GetFileNameWithoutExtension(link), path));
                    }
                    catch (Exception ex) when (ex is COMException or UnauthorizedAccessException or IOException) { }
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or COMException) { }
        return apps.Values.OrderBy(a => a.Name).ToList();
    }
}
