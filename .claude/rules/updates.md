---
paths:
  - "AFKAssist.Services/Integration/Updater.cs"
  - "AFKAssist.Desktop/Components/Shared/Dialogs/UpdateDialog.razor*"
  - "AFKAssist.Desktop/App.xaml.cs"
  - "AFKAssist.Desktop/MainWindow.xaml.cs"
---

# Updates

- The check reads the `releases/latest` redirect without following it, so it needs no token.
- A download without a matching SHA-256 never runs: the release page opens instead, as for a protected folder or an exe not named `AFKAssist_v*`.
- The new exe waits for the old process before the single instance check, or it would only wake the old one, then deletes the other `AFKAssist_v*.exe` beside it and any `AFKAssist_v*.download` a crash left.
- `UpdateDialog` stops the run before it launches the new exe, so no new key goes down while the app closes.
- The Updating box opens once `Closing` is over: WPF allows no `Close` while one runs, and the download ends with one.
- `SessionEnding` clears `IsUpdating`: a Windows shutdown closes the window even when `ConfirmClose` refuses, and a refusal skips saving the settings.
- GitHub compares 250 commits at most. Page the compare call if a release ever spans more.
