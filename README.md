# Vice City Real Badges 2.6 Stable

**Multi-Port Edition by Viztay** · Windows · English · Offline use

[Download the player ZIP](https://github.com/Viztay/vice-city-real-badges/releases/download/v2.6.0/Vice-City-Real-Badges-2.6-Multi-Port.zip) · [Vehicle audit](docs/Mesh-Checks.csv) · [Badge review](docs/Model-Review.md) · [Report a problem](https://github.com/Viztay/vice-city-real-badges/issues/new)

Vice City Real Badges updates vehicle lettering and emblems for GTA VI, Xbox build 1.0.2.1. Install / Update applies the shared textures and any selected VISE scripts. The new distant 3D lettering is part of the separate Studio project.

## Suspect 3.0.1 setup

**Classic only, Native only, or both** · Download the player ZIP and extract it. Open **Vice City Real Badges.exe** with the game and Suspect launcher closed.

1. For **logos**, check **Badge textures** and confirm the game folder. Leave **English names** off. Select **Install / Update**, then **Verify files**. If both engines use the same folder, install once. For separate game folders, repeat for each copy.
2. For **English names**, use **Install VISE...** to open the official Manager. Check each engine separately. Only continue if Manager recognizes that engine and setup confirms VISE with Luau. If setup shows **Textures only** or **VISE load unverified**, leave names off for that engine. The checkboxes next to the engines select name scripts.
3. For an existing 2.6 installation, download the updated ZIP for installer **2.6.0.3**. The texture data is unchanged. Choose **Verify files** to check an existing installation.

VISE support remains unconfirmed on both Suspect engines. The installer cannot add runtime support to an engine. The 3D project requires a separate export.

![Setup for Suspect 3.0.1 showing both engines and the Studio project controls](docs/setup.png)

## Changes in 2.6

- Installer 2.6.0.3 detects Classic on its own using the Suspect 3.0.1 launcher record. The VISE dialog shows the status of each detected engine separately.
- Added **Install VISE...** for the official VISE Manager, with a confirmation prompt, SHA-256 checks and a verified local cache. Setup checks ports once when you return from Manager. Suspect needs matching build and Luau evidence from the most recent session before English names can be selected.
- Rebuilt 22 distant emblem meshes for eight vehicles. The revised doors, fenders and tailgates keep the closer lettering as the camera moves away.
- Corrected the Blast to Polaris Ranger. Updated the two artwork maps, VISE names and American English project entries.
- Corrected the J4 relief map so that flat areas keep a neutral surface normal. The J4 monogram remains custom artwork.
- Filtered older Suspect releases out of setup. The 3.0.1 release shows Classic and Native separately. The active engine is highlighted.
- Added project verification and a Copy result button. You can double-click a detected port to use its game path.

## Compatibility

| Environment | Install / Update | English names |
| --- | --- | --- |
| Suspect 3.0.1 / Classic | Shared textures | No bundled VISE |
| Suspect 3.0.1 / Native | Shared textures | No bundled VISE |
| Other Windows ports with matching game files | Shared textures after file checks | Requires compatible VISE |
| Windows VISE 0.9.5+ with Luau and Game UI | Optional script for each selected port | 168 catalog entries |
| Vice City Studio 0.7.0 | Separate local export | Two American English resources in the export |

The Suspect 3.0.1 release includes Classic engine 3.0.0 and Native engine 3.0.1. The setup labels refer to the release. Older Suspect rows are hidden. Existing versions remain on disk. Neither engine includes VISE by default.

Other Windows ports can use the texture installer if their game folder has the exact supported files. An English name script requires a matching VISE 0.9.5+ installation with Luau and Game UI overrides. A recognized port name alone does not establish compatibility.

See the [official Suspect installation guide](https://github.com/DKSus17/Suspect/blob/v3.0.1/docs/INSTALLATION.md) and [VISE integration guide](https://github.com/letilav0/VISE/blob/main/docs/runner-integration.md). Setup checks the Suspect home folders, the configured game path and common port directories. If automatic detection misses a port, use **Add folder** or select the game directory directly.

## Install or update

Download **`Vice-City-Real-Badges-2.6-Multi-Port.zip`** from the 2.6 release. Use Windows with .NET Framework 4.8, Xbox game data build 1.0.2.1 and 2.1 GB of free space. You can update verified 2.1 through 2.5 texture installations directly. A fresh setup needs no earlier badge mod, Python or Blender.

1. Close the game and launchers. Extract the entire player ZIP into a new local folder. Keep Data beside the EXE.
2. Open `Vice City Real Badges.exe` or `Install.bat`. Both open the same setup window.
3. Check the game path. Double-click a detected port to use its configured game directory, or use Browse to select the folder containing `data\ttdb\vehicles`. Use Add folder to search a port library.
4. Select Badge textures. Leave English names off unless you have a compatible VISE host. If Classic and Native share one folder, install textures once.
5. Choose Verify files to check the current files. Choose Install / Update to apply 2.6. A verification alone does not install an update.
6. Run Verify files again. Expect three verified textures and their three backups. Preserve `.vcrb-2.1-backup`. Stop if files have unknown contents.

To undo the changes, choose the same game path and components, then select Restore selected. This restores the original game textures for all ports using that folder. It also removes recognized scripts from checked ports. Your separate Studio project is unaffected.

## Install VISE for English names

1. Close the game and its launcher. For badge textures alone, skip VISE entirely.
2. Select **Install VISE...** and confirm to get the official [VISE Manager 1.2.0](https://github.com/letilav0/VISE/releases/tag/v1.2.0) for Windows x64. This requires WebView2 and internet access on first use. Setup verifies both the archive and the executable with SHA-256. A verified copy is cached under `%LOCALAPPDATA%\Viztay\VCRB\VISE-Manager-1.2.0`.
3. In Manager, select a recognized port and install VISE with Luau. If the port is missing or unsupported, stop and use textures only. Do not force a custom install. Setup never installs VISE silently.
4. Return to setup for an automatic check. Select **Rescan** to check again. If the port is missing, use **Add folder** to select its runtime folder. Once ready, check that port and **English names**. Select **Install / Update**, then **Verify files**.
5. On Suspect 3.0.1, the installer checks each engine's latest `vise.log` session for a matching game build and a successful Luau plugin load. If loading is unverified, leave English names off. A successful file check cannot confirm how the game renders the labels.

Use VISE Manager separately to manage or remove VISE. **Restore selected** in this app only affects the mod. VISE Manager does not deploy the Studio project.

[Suspect installation notes](https://github.com/DKSus17/Suspect/blob/v3.0.1/docs/INSTALLATION.md) · [Native 3.0.0 detection report](https://github.com/letilav0/VISE/issues/584). The report concerns the earlier Native build. Compatibility with 3.0.1 remains unconfirmed.

## Optional English names

Enable **English names** and check only the ports you want to update. A script installed for one port has no effect on a different port. **Hide shared prefixes** suppresses 14 shared make labels and may leave make-only text blank on 27 other vehicles. Clear the option and reinstall the script to keep the prefixes. **Shift+F7** opens the ID overlay in supported environments.

## Optional [Vice City Studio 0.7.0](https://github.com/DVS-code/Vice-City-Studio/releases/tag/v0.7.0) project

1. Install Vice City Studio 0.7.0 separately. Keep the game closed and allow 5 GB of free space.
2. Select your game folder in setup and choose Build project. If prompted, select `tools\vicerpf.exe` in your Studio installation.
3. Choose a short local destination outside the game. The builder creates `VCRB26` and preserves existing projects. Wait for the Studio check.
4. Choose Verify project and select the new `VCRB26` folder. Setup compares its manifest and 1,056 resources with this release.
5. Open the private project in Vice City Studio to inspect the models, metadata and two American English resources. A 2.5 export must be rebuilt into a separate 2.6 directory.

The project is an offline export. Building or verifying it does not deploy 3D meshes, install a loader or activate static names in any engine. Do not copy the exported files over the game or publish them.

## Verification and source

The offline review covered 168 base vehicles at three detail levels and 90 separate emblem resources. Studio reported zero errors and a warning about the missing loader in the isolated test directory. **In-game verification is pending.** See the [offline tests](docs/Offline-Tests.md), [90 badge files](docs/Badge-Parts.csv), [texture changes](docs/Texture-Changes.csv) and [vehicle checklist](docs/Model-Checklist.csv).

Use the current `main` branch for the Stable installer. The original `v2.6.0` tag predates the Manager button. Run `src\Build.bat` to compile the Windows app. Keep all numbered data files. Run `Install.bat --check` from a terminal to verify package contents and startup without installing the mod.

Include the vehicle ID, engine version, installation type and near and distant screenshots when reporting a problem. Review copied diagnostic text for personal paths before posting.

[Credits](CREDITS.txt) · [License](LICENSE) · [Vehicle names](docs/Vehicles.csv)

This independent fan project is unaffiliated with Rockstar Games, Take-Two and vehicle manufacturers. All trademarks belong to their owners.
