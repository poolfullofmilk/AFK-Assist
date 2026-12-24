---
paths:
  - "AFKAssist.Services/Simulation/**"
  - "AFKAssist.Services/Storage/**"
  - "AFKAssist.Data/Helpers/AppInfo.cs"
  - "AFKAssist.Desktop/App.xaml.cs"
  - "AFKAssist.Desktop/Components/Home.razor*"
  - "AFKAssist.Desktop/Components/Shared/Common/TimePanel.razor*"
---

# Runs, Logs And Settings

## Threading Model

- All of `MainViewModel` runs on the WPF dispatcher: `App` builds it there, and Blazor and the tray call in on it. It never calls `ConfigureAwait(false)`, so there is no `Invoke` and no lock. Keep it that way.
- `Changed` redraws the whole page. `Ticked` redraws `TimePanel` alone, once a second, in a pause too, because Run Until counts on there. A clock tick that changes nothing raises nothing.

## Run Lifecycle

- Run Until reuses the Hours and Minutes boxes as a clock time. `_stopAt` is captured at `Start` and when the boxes change, never per tick: a clock time rolls to tomorrow as it passes, so the run would never finish.
- The run ends with whichever of clock and schedule ends first: waiting for both leaves the clock counting beside a schedule that a refused input ended.
- Run Until counts clock time, so it can finish during a pause or the start delay. Run For and the start delay do not count paused time.
- Reaching for Pause moves the mouse, so the run has paused itself by then. An auto pause therefore still reads Pause, and pressing it keeps the run paused.
- Flipping Run Until converts the boxes, a clock time rounded up and a duration down, so flipping back and forth is stable. It counts the time already run and the start delay, or the end would move, and leaves at least a minute, or a clock time just past would roll to tomorrow.
- Nothing is captured at `Start` that an edit made during a pause would miss. `Resume` validates again.
- With Switch to Game the first action comes late by the focus settle delay. The focus time belongs to the run: do not start the stopwatch later.
- A picked game that closed ends the run. A game that only lost focus skips the simulation, the rest of one under way too, and logs it once per streak.
- With Automatic the first running known game wins, so two running games pick one arbitrarily.
- Automatic pins the found game for the run only. Settings store the process key, never the display name, and never a pinned one.
- With the toggle on and no game found nothing is sent. With it off, input goes to whatever has focus.

## Scheduling

- One Randomize toggle covers the count per minute, bursts, the random slice of actions, holds and gaps. Mouse glides are always random.
- With Randomize, one simulation runs a shuffled random part of the enabled inputs, not all of them.
- The count per minute varies around the speed: the same exact count for hours is the loudest pattern, and a server sees it.
- A burst packs its slots close while a glide takes seconds, so missed slots fire back to back. Never collapse them: that cut speed 10 to about three actions a minute.
- `MaximumQuietSeconds` adds an action that uses no slot: bursts alone can leave about two minutes quiet, long enough for a game to kick.
- A speed change rebuilds the minute's schedule and skips the slots already past.

## Run Logs And Settings

- Run files lie in `Documents\AFK Assist\Logs`. They are deleted after 30 days: throwaway logs, so the rule against retention jobs does not apply.
- Settings are saved only when the window closes, so a killed process loses every edit since start.
- An update keeps the settings only while the `UserSettings` property names and the Release `FolderName` stay. A missing `bool` reads `false`: one that must start on needs a parameter default, as `Randomize` has.
- `RestoreSettings` sets Run Until before the duration boxes, because the switch converts them.
- Restoring writes log lines, so the constructor clears the log after it.
