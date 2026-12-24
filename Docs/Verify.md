# Looking At And Testing The App

Opening the app needs no question (the owner). Whatever presses Start, injects input or takes the foreground needs the owner's word.

- A Debug build has its own settings, WebView2 profile, logs and single instance (`AFK Assist Debug`), so it runs beside the installed app.
- `Documents` is not redirected for a session: remove `Documents\AFK Assist Debug` after a test.
- `Emulation.setDeviceMetricsOverride` checks small windows and lasts only while its WebSocket stays open. The tight sizes are 1186 x 643 and 1000 x 560.
- Over CDP, switches and checkboxes take `.click()` on the `input` inside their `label`. The speed slider needs the `HTMLInputElement` value setter, then `input` and `change`.
- Buttons are found by their text, the Help menu by `aria-label`.
- `dotnet build AFKAssist.slnx -p:Version=0.9` shows the update dialog. A Debug build never installs.
- The scanner without the UI: a file-based app in the scratchpad that compiles `GameScanner.cs` in, since the class is `internal`.

## Input And Focus

- Keystrokes landing: count characters in a focused Notepad. An injected hold does not auto-repeat, so it types one character, while a game still sees the key held.
- A stand-in game: copy `powershell.exe` to the key of an installed game, such as `overwatch.exe`, and run a WinForms form with a `TextBox`.
- Focus without the UI: `TryFocusGameWindow` with the stand-in's key on a maximised form keeps `IsZoomed` true, and after a minimise it comes back maximised.
- Hooks: a throwaway console app with the same hooks sends one injected mouse move and pumps messages. The callback sees the injected flag.
- Auto pause cannot be scripted, because scripted input is ignored by design. It needs a real hand on the mouse.

## Screenshot

- `Screenshots/Running.png` is a CDP capture of a Debug build at 1186 x 723 and scale 1.25, during a run, so it needs the owner's word.
- It has Switch to Game off and no game open, so input lands on AFK Assist itself, Speed 10 and `15m`.
- Every switch under Options writes a log line: set the state, close with `CloseMainWindow` so it saves, and capture on a second start.
- Confirm the app is in the foreground, Start, wait about a minute, capture, Stop, and confirm the foreground never changed.
