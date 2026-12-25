![Version](https://img.shields.io/badge/Version-2.1-blue)
![Edition](https://img.shields.io/badge/Vice-City-Real-Badges-2.3-success)
![Platform](https://img.shields.io/badge/Platform-Windows-blue)

Vice City Real Badges 2.3

**Multi-Port Edition by Viztay · Revision 2** · Windows · English · Offline pre-release

[**Download the player ZIP (52.2 MB)**](https://github.com/Viztay/vice-city-real-badges/releases/download/v2.3.0/Vice-City-Real-Badges-2.3-Multi-Port.zip) · [Release notes](https://github.com/Viztay/vice-city-real-badges/releases/tag/v2.3.0) · [3D inspection checklist](docs/Model-Review.md) · [Texture review](docs/Vehicle-Audit.csv) · [Report an issue](https://github.com/Viztay/vice-city-real-badges/issues/new)

Vice City Real Badges adds real-world vehicle emblems and English vehicle names to Grand Theft Auto VI. Install the textures once per game folder and choose which Windows ports should receive the names. A fresh installation needs no previous badge mod, separate `logos.pak` or Python.

**3D verification is pending.** These 54 changes are texture edits. The game still uses its existing vehicle models. If an emblem is molded into a panel, the original shape may remain visible. [See the checks for each model](docs/Model-Review.md).

## What's new in 2.3

**Revision 2 replaces 12 additional textures.** The new artwork covers Ford, Mustang, Chevrolet, Dodge / Ram and Tesla. All 84 image levels on those sheets changed. The [mapping table](docs/Badge-Mapping.csv) distinguishes vehicle names, family matches and manufacturer-only choices. No model-to-material link has been confirmed for these 12 textures.

- Replaced a Lamborghini shield on a Pfister wheel texture with a Porsche crest. Removed part of the old Comet S2 lettering beside Carrera.
- Rebuilt the clipped C in Chrysler and removed traces of the old Schyster and PMP 700 marks.
- Cleaned up raised edges on the Mustang, F-100, Explorer Sport Trac, Tundra, Aristo, Javelin and other badges.

[All 54 texture changes](docs/Texture-Changes.csv) · [Before and after](docs/Badge-comparison.png)

![Six texture comparisons from versions 2.2 and 2.3, including the Porsche wheel, Chrysler lettering and old Ford arc](docs/Badge-comparison.png)

## Install on a Windows PC

### Before you start

- Use the Xbox `1.0.2.1` game data with a compatible Windows port. This installer runs on Windows 10 or 11 with .NET Framework 4.8. It does not install on an Xbox console.
- Allow at least 2.1 GB free on the game drive. Back up your save before trying mods. Close the game and launchers. Disable other mods that replace the same texture files or labels.
- For English names, enable VISE 0.9.5 or a compatible later version with the Luau plugin and Game UI text overrides. Close the launcher after changing its settings. You can install textures alone by unchecking **English vehicle names**.

### Step by step

1. Open [Releases](https://github.com/Viztay/vice-city-real-badges/releases/tag/v2.3.0). Under **Assets**, download **`Vice-City-Real-Badges-2.3-Multi-Port.zip`**. The two automatic **Source code** downloads are intended for developers.
2. In Windows Explorer, right-click the ZIP, select **Extract All** and use a new folder. Keep `Data`, `README.txt`, `Install.bat` and `Vice City Real Badges.exe` together. Do not start the program from the ZIP.
3. Double-click **`Vice City Real Badges.exe`**. The optional `Install.bat` opens the same window.
4. Under **English vehicle names**, check the port version you actually launch. For VIctory Suspect, look for **Launcher selection**. Click the row to review its path. If your port is missing, choose **Add folder** and select its VISE folder or parent library.
5. Under **Vehicle badge textures**, choose the game folder containing `data\ttdb\vehicles`. Ports that use one game folder share the texture files. Repeat this step for each separate game copy.
6. Click **Verify**. If it reports three original files, choose **Install** and confirm the paths. **Not installed** in the English names column is expected on a fresh setup. For an older installation, use the table below first.
7. Wait for setup to finish, then click **Verify** again. Confirm the three **installed** files and three backups. Check the names column separately for every selected port. Keep `.vcrb-2.1-backup` in the game folder.
8. Launch the chosen port offline. Check a vehicle name in a newly opened menu. Inspect the badges at close and medium distances. See the [3D checklist](docs/Model-Review.md) for what to look for.

**Verify is read-only.** It checks file contents and backup integrity. It cannot install an update, render a car or tell you whether a wheel or body panel has a fictional badge.


### Upgrading from 2.1, 2.2 or the first 2.3 package

Check the title bar for **Revision 2**. Extract this build in a new folder. **Keep `.vcrb-2.1-backup` intact.** Version 2.3 recognizes the earlier backup format.

| Texture result from Verify | Next step |
| --- | --- |
| 3 of 3 original files verified | Click **Install** with your preferred components selected. |
| 2.1/2.2 textures verified **or** Earlier 2.3 textures verified | Uncheck **English vehicle names**. Leave **Vehicle badge textures** checked. Click **Restore selected**. Wait for confirmation that all three originals were restored. Select the components and ports you want, then click **Install** and **Verify**. |
| Installed. All 3 texture files and all 3 backups verified. | The 2.3 textures are already installed. No reinstall is needed. |
| Unexpected file or invalid backup | Stop and check the folder, build and other texture mods. Keep the backup for recovery. |

An existing port may still show **Installed 2.1** or **Installed 2.2** in the English names column. Setup reuses matching scripts because the names are unchanged. To add names to another port, uncheck **Vehicle badge textures** and install on that port.

![Windows setup with the port list, two component selectors and the Install, Verify and Restore selected buttons](docs/setup.png)

*Example using test folders.*

## Requirements and ports

| Component | Requirements |
| --- | --- |
| Setup | Windows 10 or 11 with .NET Framework 4.8 |
| Textures | Original GTA VI Xbox build `1.0.2.1` vehicle texture files and 2.1 GB free on the game drive |
| English names | Enabled Windows VISE 0.9.5 or a compatible later build with the Luau plugin and [Game UI text overrides](https://github.com/letilav0/VISE/blob/v0.9.5/docs/game-ui-framework.md#renaming-the-games-own-words) |

Setup searches local folders and launcher settings for VISE, the Luau plugin and version information. VIctory Suspect, VIctory, VODKA, Larp, LMB and Bandaid are examples of layouts checked during development. A detected folder does not guarantee that the port will load the script or display a particular badge. No game files, ports, VISE or replacement 3D models are included.

- If a port is missing, choose **Add folder** and select the folder containing `vise_core.dll` or its parent. Check for `plugins\vise-luau.asi` and enable VISE in the launcher. Close the launcher and choose **Rescan**.
- **Select ready** skips unknown versions and conflicts. Confirm unknown versions before choosing them manually.
- Each selected port receives `scripts\VCRB_English.luau`. Check its `vise.log` for `English labels submitted: 413/413.` after launching. This counts full names, short names and makes. Other text mods can use some of the same slots. **Last log** reflects a previous session.

## What the mod changes and what still needs testing

The [vehicle review](docs/Vehicle-Audit.csv) covers all 168 catalog IDs. Each entry gives the English name, the original label, the artwork used for comparison and the limits of the match. The [label table](docs/Vehicles.csv) contains the numeric IDs.

| Evidence | Vehicles | Interpretation |
| --- | ---: | --- |
| Model text | 118 | The texture sheet contains recognizable model lettering or a distinctive model decal. |
| Shared or partial | 46 | The evidence identifies a brand or family, or several variants share the artwork. |
| Unresolved | 4 | The artwork does not establish a reliable match for `hustler`, `mambagt`, `wymankitcar` or `youga2`. Their English names remain in the catalog. |

The review covered 697 modified textures. The [change log](docs/Texture-Changes.csv) records 54 edited textures, including shared artwork. Of 415 levels checked on those textures, 413 changed. Texture IDs identify the file group and resource index. They do not prove which mesh uses each part of a sheet. The Maybach sheet has no confirmed match in the 168-name catalog.

### Vehicle models and badges

The [model checklist](docs/Model-Checklist.csv) has one row per vehicle. It lists the English name, the original label, the first panels to inspect and a separate in-game result. All 168 visual results are still pending. The [earlier inventory](docs/Earlier-Model-References.csv) contains references to 868 vehicle files across 150 IDs. The other 18 IDs have no matching file reference in that inventory.

**Offline findings.** The 168 entries reference 205 distinct candidate textures. All 205 full-size images differed from the original files. The [checklist](docs/Model-Checklist.csv) records the changes at each vehicle's texture references. For the ten vehicles with dedicated badge filenames, all 100 levels of the 13 candidate textures changed. The [56 badge part references](docs/Badge-Parts.csv) still require original model data to verify their geometry.

The F-100 mask now follows the same lettering as its two companion sheets. Youga XL is separate from the catalog’s `youga2`. The two circular COIL designs now carry the Tesla T, but their wheel assignments are unknown. See the [revision notes](docs/Model-Review.md#revision-2-badge-mapping) before reporting a specific model. Other fictional marks may still be visible on shared textures, wheels or molded panels.

Start with the ten IDs that have dedicated badge filenames, including the front doors and tailgate of the Dodge Ram (`bison`) and the front mudguard of the Harley-Davidson Road King (`sovereign107`). The [inspection guide](docs/Model-Review.md) lists all ten and explains how to check both close and distant views.

The 168 names and the 3D checks are separate. On 73 catalog entries the script leaves the separate manufacturer label unchanged, so menus that use it may still show the original make. Two 1995 Ram variants share one short name. The game's language setting is unchanged.

Setup tests used copies of the three texture files and 29 simulated port layouts. They covered installation, conflicts, verification, rollback and the upgrade path. The 413 labels were checked with a simulated VISE interface. **Verify** checks files and backups. It cannot inspect a rendered car.

## Restore or report a problem

Close the game. Select only the components and ports to remove, then click **Restore selected**. This removes matching 2.1, 2.2 or 2.3 name scripts on the selected ports. Restoring textures affects every port using that game folder. Restore them once before a game update.

[Open an issue](https://github.com/Viztay/vice-city-real-badges/issues/new) with your game build, port, VISE version, vehicle ID, affected part and steps to reproduce. Include a close-up and a second view from farther away. Remove personal paths from logs.

## Publish this version on GitHub

These steps are for the maintainer. Players can use the ZIP linked above.

1. Open the repository on `main`. Choose **Add file → Upload files**. Drag the **contents** of the prepared project folder into the upload area. Keep `Data`, `docs` and `src` as folders next to the root `README.md`, `LICENSE`, `CREDITS.txt`, `.gitattributes`, `Install.bat` and `Vice City Real Badges.exe`.
2. Confirm that `Data` contains `Badges.vcrb.001`, `Badges.vcrb.002`, `Badges.vcrb.003` and `VCRB_English.luau`. Check the root files and click **Commit changes**. If your branch requires a pull request, merge it into `main` before tagging.
3. Check that the README, images and model checklist open on GitHub. Under **Releases**, choose **Draft a new release**. Create the tag `v2.3.0` targeting the updated `main` only if that tag is unused. Do not move an existing published tag. For a later release, update the version and download links before tagging.
4. Set the title to **Vice City Real Badges 2.3 — Multi-Port Edition (Revision 2)**. Paste the release notes, check the preview and attach only the complete `Vice-City-Real-Badges-2.3-Multi-Port.zip`. Keep the filename unchanged.
5. Mark **Set as a pre-release** while in-game verification is pending. Select **Publish release** when ready. Download the attached ZIP from the release, extract it and run `Install.bat --check`. GitHub generates the source archives automatically.

[Upload files on GitHub](https://docs.github.com/en/repositories/working-with-files/managing-files/adding-a-file-to-a-repository) · [Manage releases](https://docs.github.com/en/repositories/releasing-projects-on-github/managing-releases-in-a-repository)


## Project files

The repository stores the texture data in three parts for browser uploads. The player ZIP stores the same data in one file. Run `Install.bat --check` to check the package and setup window without installing. Developers can rebuild the Windows program with [src/Build.bat](src/Build.bat).

[Port detection](src/Ports.cs) · [Setup logic](src/Setup.cs) · [Texture installer](src/Textures.cs) · [English script](Data/VCRB_English.luau) · [Credits and notices](CREDITS.txt) · [License](LICENSE)

The English script and vehicle table are distributed under GPL-3.0. This independent fan project is for offline use. All vehicle names, logos and trademarks belong to their respective owners.
