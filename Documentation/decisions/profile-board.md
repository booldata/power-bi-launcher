# Profile board

## One board per app

- Power BI and each companion app have their own board. The title is that app's name. A board lists only the Profiles on that app.
- Profiles you already have are on Power BI and on no companion app, so the window matches today until **Show companion apps** is on and a companion app has been saved.
- **Add profile** still opens an unsaved draft, with only the board you opened it from. Other apps can be checked before the first **Save changes**.
- **Add existing profile** appears only when some Profile is not already on this board. It lists those Profiles and adds this app immediately when the required credentials are available. Otherwise, Edit Profile opens with the app checked so the user can provide the identity and password before saving.
- **Remove from [app]** is in the card menu. It asks first, then saves immediately, and drops only this app. It is absent when this is the Profile's only app. **Delete**, including the Delete key, still deletes the Profile from every app.
- A companion card is the Power BI card without the version line and without the Power BI product icon. The second line appears only while **Launching…**. Clicking it launches that companion app. An empty board still says **No profiles yet**.

## Cards

- Clicking a card **launches** that board's app for the Profile. A short **Launching…** state ignores further clicks so a double-click does not start two windows.
- Other actions (**Edit profile**, **Remove from [app]** when the Profile has another app, **Reorder**, **Delete**) are in the card's **More** (`…`) menu, also available by right-click and keyboard. Hover is never the only way to reach an action.
- Delete from the board and from Edit Profile use the same confirmation and delete path.
- Keyboard: Ctrl+N add Profile, Ctrl+, Settings, Enter/Space launch, F2 edit, Delete delete.
- The board is a plain non-virtualized grid (up to 5 columns). Profile counts are small, and this avoids cards swapping content through item recycling.

## Reorder mode

- Launch Order is changed in an explicit **Reorder mode** (enter from the header or the More menu, exit with **Done** or Esc). Cards do not launch while reordering.
- Drag a card to a gap between cards, or use Move up / Move down (Alt+Up / Alt+Down) for keyboard users.
- Each drop or move **saves immediately**; Done only exits the mode.
- There is one Launch Order. Each board shows the Profiles on that app in that order. Reorder on a board changes the relative order of those Profiles only. Profiles that are not on the board keep their places. The tray uses the same order.
- Reorder is offered only when the current board shows at least two Profiles.

## Rejected

- Permanent Launch / Edit buttons on every card.
- App checkboxes on the board cards. Membership is edited on Edit Profile.
- Built-in `GridView` reordering and board virtualization.
