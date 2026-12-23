# AFK Assist

A .NET 10 WPF app with a Blazor and MudBlazor window that keeps a game from marking you idle: while you are away it presses keys, clicks and moves the mouse on a jittered schedule.

## Never

- **Never press Start without the owner's word**, in the window or the tray. A run brings games to the front and sends real keys and clicks, and the window is `Topmost`. A session may open the app without asking (the owner).
- **Never press Clear Logs in a Release copy.** It deletes the owner's real run files.
- **No comments, in any file** (the owner). A reason that must survive goes into the area's file below, in one line.

## Layout

| Project | Holds |
|---|---|
| `AFKAssist.Data` | `Helpers`, `Enums`, `ViewModels` |
| `AFKAssist.Services` | `Simulation/MainViewModel` (all run logic), `Input`, `Games`, `Storage`, `Integration/Updater` |
| `AFKAssist.Desktop` | `App`, `MainWindow` (WebView2 and tray), `Components`, `Theming`, `Interop`, `wwwroot` |

## Where The Rules Are

This file holds for every change. A file in `.claude/rules/` loads when a file of its area is read. Read it whole before you change the area (`cat` it when it did not load), and correct it in the same change when it stops being true. It holds only what the code cannot say.

| File | Area |
|---|---|
| `run.md` | Threads, run lifecycle, pause, scheduling, run logs, settings |
| `input.md` | `SendInput`, holds, what anti-cheat can see, auto pause, focusing a game |
| `games.md` | Finding installed games |
| `ui.md` | Window, tray, icon, components |
| `updates.md` | The updater and its checks |
| `Docs/Release.md` | Publish and release. Loads by hand: read it before a release |
| `Docs/Verify.md` | Looking at and testing the app. Loads by hand |

The long guide of before and the comments that gave reasons are at `git show b321604:CLAUDE.md` and `:<file>`. Look there before you undo something that looks odd and stands in no file here.

## Every Change

- `Check.ps1` clean. There is no test project and none is wanted.
- `app.manifest` makes the window `PerMonitorV2`, or Windows stretches it as a bitmap. WinForms warns about that (`WFO0003`, silenced): only its `NotifyIcon` is used.
- `Microsoft.Extensions.Validation` is pinned in the desktop csproj above the vulnerable version that the web view package brings.
