---
paths:
  - "AFKAssist.Services/Games/GameScanner.cs"
---

# Finding Games

- Steam's `libraryfolders.vdf` lists the primary library too, so it is not added on its own.
- Sources may overlap: `TryAdd` keeps the first folder that claims a key, so no source removes doubles itself.
- Every source swallows its own failures: a missing launcher or path means not installed. `First(Directory.Exists)` throwing without Steam is meant.
- The key `launcher` is dropped because it would match any game's launcher.
- The cache is `PublicationOnly`, so a scan that throws runs again at the next access.
- `SelfTestPasses` runs in Debug only. Extend it with a change to keys, scoring, display names or the reject list.
