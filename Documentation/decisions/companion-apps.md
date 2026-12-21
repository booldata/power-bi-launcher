# Companion apps

Consultants often need SQL Server Management Studio, Tabular Editor, Visual Studio, and similar tools to reach on-premises data with the same Windows network identity as Power BI. The launcher stays a Power BI launcher. Companion apps are off unless the user turns them on.

The clickable mock used to settle the layout is `.scratch/companion-apps/mock.html`. It is local scratch, not part of the product.

## What a companion app is

- A display name and one executable path. It has a stable id, so renaming it does not drop the Profiles on it.
- Names are unique. Paths are unique. Two installs, such as SQL Server Management Studio 19 and 20, are two companion apps and two tabs.
- There is no version registry and no default version. Changing the path updates that app in place.
- The user adds one from Settings by searching installed programs, browsing, or typing a path. The name fills in from the program and stays editable.
- On save and on launch, the path has to be an existing executable. The launcher does not check for a specific product the way it checks `PBIDesktop.exe`.

Rejected: a version list per companion app, and passing arguments. A companion launch starts the executable with no arguments.

## Show companion apps

- The Settings control is **Show companion apps**, off by default. It is not a generic Advanced switch.
- First enable offers **Search and add** or **Not now**. Saving with the switch on remembers that choice across later toggles. Existing users with saved companion apps skip the prompt.
- **Search common apps** adds detected installations of SSMS, Visual Studio, VS Code and Tabular Editor 2 to the draft. Existing paths, names and order are preserved.
- The section sits with Settings, including during onboarding. It does not change setup: setup still finishes by saving Settings once a default version exists.
- Off hides the companion tabs and the list where apps are edited. Saved apps and which Profiles are on them stay. Turning it on brings them back.
- With the switch off, or on with an empty list, the pivot stays **Power BI | Settings**.

## Saving

- The switch, the names, the paths, and the order stay uncommitted until **Save changes**, same as versions. Tabs appear, disappear, and rename only after that save.
- A Profile cannot be added to an app that is not saved yet.
- **Move up** and **Move down** change the order in the draft. A new app is added at the end. That order is the tab order, the order of the **Apps** checkboxes after Power BI, and the order of the tray submenu.

## Removing a companion app

- Removing a companion app drops that app from every Profile. It does not delete a Profile.
- When a Profile would be left on no app, the removal waits. Those Profiles are named. Delete them, or add them to another app, first.

## Launch

- A companion launch does not set the Isolated Environment. `USERPROFILE`, `LOCALAPPDATA`, `APPDATA`, `TEMP`, and `TMP` stay the launcher's own values. Power BI launch is unchanged.
- When the Profile has a Windows network identity, the companion process uses it for network access only, the same `RUNAS /netonly` option as Power BI. There is one identity on the Profile, shared by every app it is on.
- A missing or unreadable password still blocks that launch. It does not fall back to the current Windows user.

A Windows network identity is required whenever a Profile includes a companion app. Selecting one turns on the identity fields. Removing the last companion makes the identity optional again. A Profile without usable credentials opens in Edit Profile when added to a companion board.

Rejected: a separate Windows network identity per app, and copying Power BI's isolated sign-in into the companion process.
