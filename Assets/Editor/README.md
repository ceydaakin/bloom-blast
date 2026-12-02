# Editor: project generation and builds

| File | What it is |
|---|---|
| `ProjectBuilder.cs` | `Setup` creates `Assets/Settings/Theme.asset` (every sprite, sound and colour), the particle material, `Assets/Scenes/Main.unity` and the player settings. It also has `BuildMac`, `BuildIOS`, `BuildAndroid` and `BuildWeb`. `BuildWeb` uses gzip with decompression fallback so any static host can serve it, and a 9:16 canvas |
| `ArtImporter.cs` | imports every PNG under `Assets/Art` as a crisp single sprite (100 px per unit, no mipmaps). Sprites listed in `Assets/Art/UI/slices.json` get their 9-slice border and a full-rect mesh |

Run from the **Blast Puzzle** menu in the editor, or headless:

```sh
Unity -batchmode -quit -projectPath . -executeMethod BlastPuzzle.Editor.ProjectBuilder.Setup
Unity -batchmode -quit -projectPath . -executeMethod BlastPuzzle.Editor.ProjectBuilder.BuildMac
```

Player settings it applies:
- product "Bloom Blast", bundle id `com.ceydaakin.bloomblast`;
- the app icon from `tools/make_logo.py`;
- portrait;
- a 540 x 960 window for the Mac preview;
- `runInBackground`, so `-capture` keeps recording when the window loses focus.

A failed build exits with code 1 in batch mode, so scripts and CI see the failure.

To change a theme colour, edit the defaults in `Client/Theme.cs`, delete
`Assets/Settings/Theme.asset` and run `Setup` again. The asset keeps old serialized values otherwise.
