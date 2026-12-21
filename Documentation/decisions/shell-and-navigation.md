# Shell and navigation

## Shell

- Top pivot **Power BI | Settings** when **Show companion apps** is off, or on with no companion app saved. Each saved companion app adds a tab between them, in the Settings list order. The pivot scrolls. There is no cap. Edit Profile is a child page of the board you opened, not a tab. First-run setup is the Settings page with a flag, not a separate screen.
- Mica window, system light/dark theme.

## Single instance

One launcher runs per copy (per exe folder). A second launch hands activation to the running instance, which shows and focuses its window, then exits.

Why: the launcher hides in the tray. Without this, clicking the shortcut again would start a second process with its own in-memory Profiles, both overwriting `profiles.json` / `settings.json`, and two tray icons.

The key is per exe folder, not global, so separate portable copies stay independent. A named mutex was rejected: it detects the second instance but cannot hand over activation to show the window.

## Edit Profile navigation

- Board and Edit Profile are pages in a nested `Frame` with Drill transitions (suppressed when Windows animations are off). While editing, the pivot is replaced by **Back**. **Back** returns to the board you opened, including when Save removed the Profile from that board.
- **Save** / **Discard** sit in a pinned footer on Settings and Edit Profile so they stay visible while the form scrolls. Save is disabled until something changes.

## Sources

- https://learn.microsoft.com/en-us/windows/apps/windows-app-sdk/applifecycle/applifecycle-single-instance
- https://learn.microsoft.com/en-us/windows/apps/design/signature-experiences/materials
