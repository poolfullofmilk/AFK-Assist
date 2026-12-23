---
paths:
  - "AFKAssist.Desktop/Components/**"
  - "AFKAssist.Desktop/Theming/**"
  - "AFKAssist.Desktop/Interop/**"
  - "AFKAssist.Desktop/wwwroot/**"
  - "AFKAssist.Desktop/MainWindow.xaml*"
---

# Window And Components

## UI Conventions

- There is no `LetsShared` here: theme and stylesheet are a trimmed copy of `SoTF.Editor`'s. One page, `Home`, is the root component, without router or navigation.
- The window is `Topmost` on purpose, to sit over a game while you set it up.
- Close exits, even mid-run, with no Keep Running dialog. Minimising is how it goes to the tray.
- On a small work area the window shrinks and `.page-fill` scrolls instead of squeezing the columns.
- `TrayMenu` calls `uxtheme.dll` by undocumented ordinals for the dark menu, as Explorer does. Its `SetForegroundWindow` and empty `PostMessageW` stay, or the menu never closes.
- `WindowIcon` hands the taskbar and the tray an icon in exactly the size they show, or Windows shrinks a bigger one.
- `.log-scroll` is `column-reverse`, so the browser keeps the newest row in view without a script.
