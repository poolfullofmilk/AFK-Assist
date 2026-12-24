---
paths:
  - "AFKAssist.Services/Input/**"
  - "AFKAssist.Services/Games/GameWindowFocus.cs"
  - "AFKAssist.Desktop/wwwroot/JS/AppShell.js"
---

# Input, Detection And Focus

## Input Injection

- A keystroke fills both `wVk` and `wScan` without `KEYEVENTF_SCANCODE`: games reading virtual keys get the letter of the layout, games reading raw input or DirectInput the physical key. Setting one alone breaks half the games. Never go back to `keybd_event`.
- Movement keys are scan codes on the physical WASD positions, so Azerty sends Z and Q without a setting.
- `FromVirtualKey` marks extended keys from an explicit range, because `MapVirtualKeyW` does not flag arrows, Insert, Delete, Home, End or Page keys. Without the flag they land on the number pad.
- Key names are cached and forgotten at every window activation, the one moment a layout switch made elsewhere shows up.
- `s_shortKeyNames` is keyed by virtual key because layout names are localized.
- `captureKey` resolves with `keyCode`, which is the Windows virtual key. Do not replace it with `code` or `key`.
- Mouse moves are relative, so Windows applies pointer speed and Enhance Pointer Precision: a fast slide can end past the `KeepInside` margin. Games reading raw input see the deltas as sent.
- UIPI blocks input into an elevated window and Windows never names it as the cause: an elevated game needs AFK Assist elevated too.
- `InputSimulator` uses `ConfigureAwait(false)` on every await: a glide is hundreds of steps, and posting each to the dispatcher starved rendering. `ExecuteSimulationAsync` awaits it without, so the log and counters are back on the UI thread.
- Key and click holds await `Task.Delay` without a token, because cancelling mid-hold left the key down inside the game. Pause and the end of a run let go of what is held at once (`ReleaseHeld`), or closing the app leaves the key down for good.
- `ReleaseHeld` stops a glide too, through a flag every step reads: the steps run on pool threads, which may not ask the view model.
- A stopped glide returns and never throws, because `RunAsync` swallows an `OperationCanceledException` and the schedule would end without a word.

## Detection

- `SendInput` sets `LLKHF_INJECTED` and `LLMHF_INJECTED`, its raw input has no device handle, and kernel anti-cheat sees the injection and the process.
- Nothing in user mode clears that. `keybd_event`, scan-code-only input and `PostMessage` are equal or worse, and `PostMessage` does not update the key state most games poll.
- Hiding it takes a kernel driver or USB hardware. This project does neither: it is anti-cheat evasion and a ban risk of its own.
- Only behaviour is worth shaping: an uneven count per minute, log-normal timing, no sure return of the mouse, no hard cut in the angles.
- Holds, gaps and pauses use `RandomInRange`, which is log-normal as human gaps are. A flat or triangular spread is a signature of its own.

## User Activity

- Auto pause reads low-level hooks and ignores events with the injected flag, so the app's own input never pauses a run. `GetLastInputInfo` counts injected input and cannot replace them.
- The hooks belong to the UI thread that installed them. Windows skips a hook that stalls, so a blocked dispatcher blinds auto pause.

## Switch to Game

- `ShowWindow(SW_RESTORE)` runs only for a minimised window (`IsIconic`): on a maximised one it shrinks it.
- Only the thread owning the foreground may hand it over, hence the retry inside `AttachThreadInput`. Change the focus code only with a test against a real window.
