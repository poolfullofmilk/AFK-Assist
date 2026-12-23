# Release

The order and the checks of a release are in the owner's `Release.md`. Only what is AFK Assist's own stands here.

## Shipping

- `dotnet publish AFKAssist.Desktop -c Release` gives one exe, `AFKAssist.Desktop\bin\Release\net10.0-windows10.0.17763.0\win-x64\publish\AFKAssist_v<Version>.exe`.
- Publish after committing: the build stamps the commit it came from, and the update dialog lists the commit titles since it. So users read those titles.

## Releasing

- `<Version>` in `AFKAssist.Desktop.csproj` has two parts, and the tag is `v<Version>`. The app shows two parts only, and a tag never compares as newer than its own build.
- `gh release create v<Version> <exe> --target master --title "AFK Assist v<Version>" --notes ""`.
- The asset keeps the name `AFKAssist_v<Version>.exe`: the updater downloads that name and checks it against the `digest` GitHub lists for it.
- The README shows one picture, `Screenshots/Running.png` (the owner). How to take it: `Verify.md`.
- A test launch of the Release exe uses the owner's real `%AppData%\AFK Assist`. End it with `Stop-Process`, which saves nothing.
