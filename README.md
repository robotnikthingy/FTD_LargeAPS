# LargeAPS

A From The Depths mod that raises the largest advanced cannon (APS) gauge from 500 mm to **1000 mm**.

It needs [FtdModApi](https://github.com/robotnikthingy/FtD_Mod_API/tree/ftd-4.4.4) 0.30.0 or later (for now, that is the `ftd-4.4.4` branch), and is also a small example of a mod built on it.

**Status:** 0.1.0, for game 4.4.4 and later. It builds, but this version hasn't been played yet.

## Using it

1. Add gauge increasers. A single barrel needs 19 to reach 1000 mm. (8 reach the normal 500 mm.)
2. Raise **Desired shell gauge** on the firing piece. It stays at 500 mm until you do.

More barrels lower the limit, as in the normal game:

| Barrels | 1 | 2 | 3 | 4 | 5 | 6 |
|---|---|---|---|---|---|---|
| Largest gauge (mm) | 1000 | 500 | 450 | 400 | 350 | 300 |

To pick another limit, press Ctrl+Shift+M in the game and change `FtdModApi.ApsMaxGaugeMm`. Your value replaces this mod's.

In multiplayer, everyone needs the same mods and settings.

## Your designs

The mod adds no blocks and no new data to designs. The only thing that differs is the gauge number.

**If you load a design without this mod** (or without FtdModApi):

- It still loads, with every block in place.
- A desired gauge above 500 mm becomes 500 mm.
- The file only changes if you save. **If you save, the larger gauge is lost**, and you have to set it again.
- A multi-barrel gun is held to the game's normal limit, such as 250 mm for two barrels. With "Force desired gauge" on, it won't
  fire if its desired gauge is above that.

Keep a backup of designs you care about.

**Existing designs with this mod:** single-barrel guns stay as they are until you raise the slider. Multi-barrel guns with 8 or more
gauge increasers and a high desired gauge can grow, because the normal limit was holding them back. For example, two barrels
with 8 increasers go from 250 to 254 mm. Lower the desired gauge to keep the old size.

## Building

You need the [.NET SDK](https://dotnet.microsoft.com/download), the game, and FtdModApi installed in the game's `Mods` folder.

```powershell
dotnet build -c Release                  # build only
dotnet build -c Release -p:Deploy=true   # also copy to Mods\LargeAPS (close the game first)
```

If your folders are different, add `-p:FtdManaged="<game>\From_The_Depths_Data\Managed"` or `-p:FtdModsDir="<player folder>\Mods"`.

## For modders

| File | What it does |
|---|---|
| `LargeApsPlugin.cs` | The whole mod: check the API version, check the feature, ask for the larger gauge. |
| `LargeAPS.csproj` | References the API and the game without copying their DLLs. |
| `ModFiles/plugin.json` | Tells the game to load FtdModApi first (`depends`). |
| `ModFiles/header.header` | Identifies the mod. Use your own Guid in your mod. |

This mod could also be done without code: a folder with a `header.header` and a `FtdModApi.content.json` containing
`{ "apsMaxGaugeMm": 1000 }`. It uses code to show the version and feature checks.

See the API's [getting started guide](https://github.com/robotnikthingy/FtD_Mod_API/blob/ftd-4.4.4/docs/getting-started.md).

## Licence

[MIT](LICENSE), so you can copy from it.
