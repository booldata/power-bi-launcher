# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

Release sections must use `## [X.Y.Z] - YYYY-MM-DD` for stable tags or
`## [X.Y.Z-beta.N] - YYYY-MM-DD` for beta tags. The release workflow
publishes the matching section body for the tag.

## [Unreleased]

## [1.1.0-beta.1] - 2026-12-21

### Added

- Companion apps: turn on **Show companion apps** to add programs such as SSMS, Visual Studio, VS Code, and Tabular Editor 2, then launch a Profile from that app's tab or the tray. Companion launches use the Profile's Windows network identity and the usual Windows folders.
- **Search common apps** looks for SSMS, Visual Studio, VS Code, and Tabular Editor 2. The first time **Show companion apps** is turned on, the launcher offers **Search and add** or **Not now**.

### Changed

- First-run setup opens **Welcome to Power BI Launcher** with a short checklist. **Finish setup** stays unavailable until a Default Version and a valid **Folder to store profiles** are set. While several versions are registered and none is the default, each row shows **Set as default**. Companion apps, window behavior, and About sit under **Optional settings**.
- On a wide window, the Profile board stays a centered column of cards up to five across, and the title, actions, and status line follow that column. Empty boards say what to do next. First-run setup no longer shows a long status message.
- Settings and Edit Profile use the same centered column, with the save buttons at its left edge. Edit Profile shows a problem next to the field it belongs to. The letter avatar follows the name as you type, and starting or ending a rename no longer moves the page.

### Fixed

- The window can no longer shrink below its smallest usable size on displays scaled above 100%.

## [1.0.1] - 2026-11-04

### Changed

- The portable zip now bundles Windows App SDK 2.6 instead of 1.7.

### Fixed

- Deleting a Profile removes its Isolated Environment after Power BI Desktop has run in it. Windows leaves a hidden cache junction named Content.IE5 in that folder, and the delete used to stop with "Access to the path 'Content.IE5' is denied."

## [1.0.0] - 2026-11-03

### Added

- Portable zip `Power-BI-Launcher-v1.0.0-win-x64.zip` with `Power BI Launcher.exe`. If an older private build left `PBI Launcher.exe` in the same folder, delete that leftover file after unzipping.
- Profiles: each Profile starts Power BI Desktop with its own user profile, AppData, local AppData, and temp folders, so sign-ins and caches never mix between clients or tenants.
- First-run setup in Settings: **Scan** (or **Browse**) for Power BI Desktop, choose a Default Version, review **Folder to store profiles**, and **Save settings**. Save creates the folder when it is missing.
- Version registry in Settings for the downloaded Power BI Desktop and Power BI Desktop for Report Server. Exactly one Default Version; a Profile follows it unless it picks its own Version. Rows show the Default Version, a kind badge, and **Rename**, **Set as default**, and **Remove** in one menu.
- Profile board: click a card to launch its Profile. Cards show the Version they launch and a short **Launching…** state so a second click does not start two Power BI windows. With no Profiles, the board offers **Add profile**.
- **Add profile** opens Edit Profile as an unsaved draft; nothing is written until **Save changes**. Edit Profile sets the name, Avatar (letter and color, or a custom image), card color, Version, Windows network identity, and **Show profile in system tray**. **Discard** undoes every change, including Avatar images.
- **Reorder mode** changes Launch Order by dragging a card or with **Move up** / **Move down** (Alt+Up / Alt+Down). The tray uses the same order.
- Windows network identity: optional per-Profile credentials for Windows-authenticated Report Servers and data sources. The password is kept in Windows Credential Manager, never in the launcher's files.
- System tray: launch any Profile with **Show profile in system tray** on, show or hide the window, and exit. Minimize and Close can send the window to the tray.
- Keyboard shortcuts: Ctrl+N adds a Profile, Ctrl+, opens Settings, Enter or Space launches the focused card, F2 opens Edit Profile, and Delete asks to delete it.
- Settings **About** shows the launcher version, the **Built** date, and **Check for updates**. After setup, startup shows a dismissible notice when a newer stable release is on GitHub. The launcher never downloads or installs updates itself.
- Scan lists the Microsoft Store version of Power BI Desktop greyed out as *Not supported*, because it signs every Profile in to the same account. Launching a Profile set to it explains why and offers **Open settings** or **Edit profile**.
- Opening the launcher while it is already running shows the running window instead of starting a second launcher.
- Profiles and settings are saved so that a crash or power loss cannot damage them. A file that cannot be read at startup is kept under a dated name and reported instead of being replaced.

[unreleased]: https://github.com/booldata/power-bi-launcher/compare/v1.1.0-beta.1...HEAD
[1.1.0-beta.1]: https://github.com/booldata/power-bi-launcher/compare/v1.0.1...v1.1.0-beta.1
[1.0.1]: https://github.com/booldata/power-bi-launcher/compare/v1.0.0...v1.0.1
[1.0.0]: https://github.com/booldata/power-bi-launcher/releases/tag/v1.0.0
