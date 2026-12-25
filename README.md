# Vice City Real Badges 2.0

**Developed by Viztay** · Windows · English

Vice City Real Badges updates vehicle emblems and lettering in Grand Theft Auto VI. Version 2.0 fixes three Ford badge issues and rebuilds the smaller textures used when vehicles are farther from the camera.

## What's New in 2.0

- **Ford E-350** — Removed the extra O from the old SPEEDO badge and centered the lettering and its embossed detail.
- **Ford oval** — Removed the red arc left beneath the blue emblem.
- **Ford Explorer** — Cleared the remaining edge of the old PU badge from both the lettering texture and its relief map.
- **Distance detail** — Rebuilt 482 mip levels across 242 vehicle textures.

The English-language tools check file integrity, back up files before replacing them and let you undo the update.

## Requirements

- GTA VI, Xbox build 1.0.2.1
- Windows with Python 3.9 or later
- A compatible mod environment. No loader is included.

## Choose Your Installation

| Mode | What you need | Expected result |
|---|---|---|
| Full update | A complete Real Car Logos 1.9 installation | **27 of 27** — updated badges, existing vehicle models and American English names |
| Textures only | A compatible `logos.pak` and the game's vehicle texture files | **3 of 27** — three texture patches, without new models or names |

The full update keeps only the American English vehicle name patch. It leaves the game's language setting and mission text unchanged.

## Installation

1. Close the game and launcher, then extract the entire ZIP.
2. Run `Install.bat` and select `mods\carswap` or its parent `mods` folder.
3. Check the detected mode before confirming. For a fresh texture install, provide `logos.pak` if prompted and select the game folder containing `data\ttdb\vehicles`.
4. Run `Verify.bat` on the same folder and compare the result with the table above.

## Included Tools

| Tool | Purpose |
|---|---|
| `Install.bat` | Install textures or update an existing setup |
| `Verify.bat` | Check installed files and report coverage |
| `Uninstall.bat` | Restore the previous setup |
| `Build-English-Pack.bat` | Create an English data package |

Keep the `.vcrb-2-backup` folder intact. To undo the update, run `Uninstall.bat` and choose the same folder you used during installation.

## Bug Reports

Found an incorrect badge or visual issue?

Please open a GitHub issue including:

- Vehicle name or model ID.
- Screenshot of the affected area.
- Mod version and game build.
- Installation type.
- Steps to reproduce the issue.

If the badge changes with distance, include a second screenshot from farther away.

## Testing and Disclaimer

File integrity checks and rollback tests have passed. **In-game verification is still pending.**

For offline use only.

This is an unofficial, independent, fan-made modification.

All trademarks, vehicle names and logos belong to their respective owners. This project is not affiliated with Rockstar Games, Take-Two Interactive or any automotive manufacturer.

---

**Vice City Real Badges 2.0**  
Made by Viztay
