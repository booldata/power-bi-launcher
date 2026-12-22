namespace PowerBILauncher;

public static class CommonAppSearch
{
    public static int AppendNew(List<CompanionApp> draft, IEnumerable<CompanionApp> found)
    {
        var paths = draft.Select(a => a.Path).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var names = draft.Select(a => a.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        int before = draft.Count;
        foreach (var app in found)
        {
            if (!paths.Add(app.Path)) continue;
            string name = app.Name;
            for (int i = 2; !names.Add(name); i++) name = $"{app.Name} ({i})";
            draft.Add(app with { Name = name });
        }
        return draft.Count - before;
    }
}
