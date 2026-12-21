# System tray

## Win32 tray icon

WinUI 3 and the Windows App SDK have no tray icon API (the WinRT `SystemTray` class is phone-only and non-functional on desktop), so the tray uses Win32 `Shell_NotifyIcon` and a native popup menu. The app keeps running while its window is hidden in the tray.

Rejected: third-party tray wrappers (same Win32 calls plus a dependency) and WinUI flyouts near the tray (they do not behave like tray menus).

## Menu

- One item per Profile with **Show on tray** on, in Launch Order, then **Exit**. No Profiles appear until first-run setup is complete. **Show profile in system tray** stays one switch on the Profile.
- Items show the Profile name only. Version and Windows network identity are not shown, since the screen may be shared.
- While **Show companion apps** is on, a Profile on one app launches that app. A Profile on several opens a submenu: Power BI first when it is included, then that Profile's companion apps in Settings order.
- While **Show companion apps** is off, a Profile on Power BI launches Power BI, and companion apps are left out of the menu. A Profile that is not on Power BI keeps its tray row and can still launch its companion apps. It does not appear on the Power BI board.
- The menu is rebuilt each time it opens, so changes appear without restarting.
- Launching from the tray uses the same path and error dialogs as the board.
- Left-click shows, focuses, or hides the window. Right-click opens the menu.

## Dark menu

Win32 popup menus have no documented dark mode. The app uses the same undocumented `uxtheme.dll` calls as PowerToys to follow the Windows app theme. If they are unavailable, the menu falls back to light; it never crashes.

## Sources

- https://learn.microsoft.com/en-us/windows/win32/shell/notification-area
- https://github.com/microsoft/microsoft-ui-xaml/issues/2020 (no WinUI tray icon API)
- https://github.com/microsoft/PowerToys/blob/main/src/modules/ZoomIt/ZoomIt/Utility.cpp (dark menu pattern)
