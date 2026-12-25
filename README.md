![Version](https://img.shields.io/badge/Version-2.1-blue)
![Edition](https://img.shields.io/badge/Edition-Standalone-success)
![Platform](https://img.shields.io/badge/Platform-Windows-blue)

Vice City Real Badges 2.1

**VISE Edition by Viztay** · Windows · English · Offline pre-release

[**Download the player ZIP (51.7 MB)**](https://github.com/Viztay/vice-city-real-badges/releases/download/v2.1.0/Vice-City-Real-Badges-2.1-VISE.zip) · [Release notes](https://github.com/Viztay/vice-city-real-badges/releases/tag/v2.1.0) · [Vehicle list](docs/Vehicles.csv) · [Report a bug](https://github.com/Viztay/vice-city-real-badges/issues/new)

Vice City Real Badges adds real-world emblems and English vehicle names to Grand Theft Auto VI. The installer detects your selected VIctory Suspect version. You can install either component or both.

**New in 2.1** — A clean installation works without Real Car Logos 1.9, a separate `logos.pak` or Python. Choose **`Vice-City-Real-Badges-2.1-VISE.zip`** under **Assets**. GitHub’s *Source code* archives omit the texture data and `Install.bat`.

## What changes in the game

| Component | What it changes | Where it applies |
| --- | --- | --- |
| **English vehicle names** | VISE supplies English names for 168 vehicle IDs, including the Ford E-350, Ford Explorer and Dodge Viper SRT. The game language stays the same. | Only the selected VIctory Suspect version. |
| **Vehicle badge textures** | Includes the Ford oval, E-350 and Explorer fixes from 2.0, plus rebuilt distance detail for 242 textures. | Every port that uses the same game folder. |

This edition keeps the existing 3D models. Some menus use different labels and may still show the original names. Two 1995 Ram variants share a short name.

## Before you install

- **Game** — GTA VI, Xbox build `1.0.2.1`.
- **Windows** — Windows 10 or 11 with Windows PowerShell 5.1 and .NET Framework 4.8.
- **For names** — VIctory Suspect with the VISE mod menu enabled, the Luau plugin and VISE 0.9.5 or a compatible later version supporting [Game UI text overrides](https://github.com/letilav0/VISE/blob/v0.9.5/docs/game-ui-framework.md#renaming-the-games-own-words).
- **For textures** — At least 2.1 GB free on the game drive. Setup backs up three original vehicle texture files before replacing them.

## Install

1. Disable conflicting name or texture mods. Enable the VISE menu if you want English names, then close the game and launcher.
2. Extract the entire player ZIP. Keep the `Data` folder next to `Install.bat`.
3. Run `Install.bat`. Check the selected Suspect version and game folder. If detection misses either one, use **Browse**.
4. Leave both boxes checked for a new installation. Click **Verify**. The message `English names are not installed.` is normal before the first install.
5. Click **Install**, confirm the paths and wait for setup to finish. Launch Suspect offline.

**Already using 2.1 Standalone Textures?** Uncheck **Vehicle badge textures** to add just the names. If you switch Suspect versions, repeat the names-only installation for the new version.

<details>
<summary>View the installer and example folder paths</summary>

![Vice City Real Badges setup with both components selected and example paths for Suspect 2.2.1 and Xbox build 1.0.2.1](docs/setup.png)

For **English vehicle names**, choose the version folder containing `victory-suspect.exe`. For **Vehicle badge textures**, choose the game folder containing `data\ttdb\vehicles`.

</details>

## Verify or uninstall

Close the game and launcher, reopen `Install.bat` and select the same paths. Check the components you want to manage.

- **Verify** checks the selected files without changing them.
- **Restore selected** removes the matching VISE script or restores the original textures, depending on which boxes you check.

Keep `.vcrb-2.1-backup` in the game folder. Restore textures before updating the game. If you installed names on multiple Suspect versions, remove them separately and restore the shared textures just once.

## Testing and support

Setup detected Suspect **2.0.1, 2.1.0 and 2.2.1** with VISE **0.9.5**. Installation and rollback passed on copies of the game files. A simulated VISE session accepted all 413 text labels. **In-game verification is still pending.**

<details>
<summary>Why are some vehicle names missing?</summary>

Reopen the affected menu and look for `[VCRB 2.1] English labels submitted: 413/413.` in `vise.log`. This counts accepted labels, including full names, short names and makes. Other text mods can use some of the available slots.

</details>

[Open an issue](https://github.com/Viztay/vice-city-real-badges/issues/new) with your game build, Suspect and VISE versions, selected components, vehicle ID and steps to reproduce the problem. Attach a screenshot or VCRB log excerpt with personal paths removed.

## Project files

Browse the [Windows installer source](src/Badges.cs), [VISE script](src/VCRB_English.luau) and [vehicle list](docs/Vehicles.csv). The [credits and notices](CREDITS.txt) identify the data sources and third-party material. The English script and vehicle table are distributed under [GPL-3.0](LICENSE).

Unofficial fan project for offline use. Vehicle names, emblems and trademarks belong to their respective owners.
