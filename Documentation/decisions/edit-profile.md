# Edit Profile

## Draft until Save

**Add profile** opens Edit Profile as an unsaved draft. Nothing is written to `profiles.json`, no Profile folder is created, and nothing appears on the board or tray until **Save changes**. Leaving an untouched draft discards it silently; a changed draft asks Discard or Stay.

## Page layout

- While editing, the Power BI / Settings pivot is replaced by **Back**. **Save changes**, **Discard**, and the unsaved indicator sit in the pinned footer (see [`shell-and-navigation.md`](shell-and-navigation.md)).
- Top to bottom: an identity card (name, **Upload icon** or **Change icon** and **Remove icon**, circular Avatar on a tile tinted with **Card color**, **Avatar color** and **Card color** pickers), then **Apps** when companion apps are shown, then **Launch**, then a **Profile folder** row with **Open folder**, then a full-width **Danger zone**.
- **Apps** sits under the identity card and before **Launch**. It is hidden while **Show companion apps** is off, and hidden while no companion app has been saved. The page then matches today: **Launch** starts with Version, and a Profile you can open is on Power BI. Companion memberships cannot be changed while the switch is off.
- When **Apps** is shown, it lists Power BI and then the companion apps, with "Choose the apps this profile appears on. At least one. Power BI is optional." **Save changes** stays disabled unless at least one app is checked. Version sits under the Power BI checkbox and shows only while Power BI is checked. Unchecking Power BI keeps the stored version. Companion rows have no version. **Launch** then keeps Windows network identity and **Show profile in system tray**.
- The profile folder is still created on save when the Profile is not on Power BI. A companion launch does not use that folder.
- A draft hides the Profile folder row and Danger zone, and opens with the name field focused. **Reset card color** appears only after a custom card color is chosen; a custom image hides the Avatar color picker.
- Save returns to the board you opened.

Rejected: **Copy path** on the folder row (**Open folder** covers it), and a numeric Launch Order field (Launch Order belongs to Reorder mode).

## Saving is all-or-nothing

- Save always writes the whole Profile, never part of it. Discard restores the state from when the page opened.
- **Avatar image changes are staged until Save.** Picking or removing an image only changes the preview. Save copies the new image under a fresh name, writes `profiles.json`, and only then deletes the old launcher-owned image. If the write fails, the new copy is deleted and the old Avatar is kept. Discard touches no files.
- Only image copies the launcher made (inside the Profile folder) are ever deleted, never the user's original file.

Rejected: copying or deleting image files on pick/remove, because Discard could not undo it.

## Unsaved changes on close

With the Close button set to **Send to tray**, closing the window only hides it, and unsaved edits stay open. Any action that actually exits the app (the Close button set to **Close**, or **Exit** from the tray) asks Discard or Stay first when there are unsaved changes; Stay cancels the exit.
