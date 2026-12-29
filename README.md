# Vice City Real Badges 2.6 Stable

**Multi-Port Edition by Viztay** · Windows · English · Offline use

[Latest release](https://github.com/Viztay/vice-city-real-badges/releases/latest) · [Download the player ZIP](https://github.com/Viztay/vice-city-real-badges/releases/download/v2.6.0/Vice-City-Real-Badges-2.6-Multi-Port.zip) · [Vehicle audit](docs/Mesh-Checks.csv) · [Badge review](docs/Model-Review.md) · [Report a problem](https://github.com/Viztay/vice-city-real-badges/issues/new)

Vice City Real Badges updates vehicle lettering and emblems for GTA VI, Xbox build 1.0.2.1. Install / Update applies the shared textures and any selected VISE scripts. The new distant 3D lettering is part of the separate Studio project.

## Suspect 3.0.1 setup

**Logos** work from the game's texture files. Close the game and launcher, extract the player ZIP, open **Vice City Real Badges.exe** and select **Badge textures**. Check the game folder, then choose **Install / Update** and **Verify files**. Install once if Classic and Native share the same game folder.

**English names** require VISE with Luau and Game UI. [VISE 1.2.1](https://github.com/letilav0/VISE/releases/tag/v1.2.1) adds detection of **Suspect Native v3** in its installer and Manager. Classic support is still unconfirmed. Neither engine has been verified in game here.

> **Using Native?** Download **VISE Manager 1.2.1** from the official release above. The **Install VISE...** button in the current Badges installer (2.6.0.3) still downloads **1.2.0**. The Badges ZIP and EXE are unchanged.

[Check the English names](#english-name-validation) · [Install or update](#install-or-update) · [Set up VISE](#install-vise-for-english-names)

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
| Suspect 3.0.1 / Classic | Shared textures | VISE compatibility unconfirmed |
| Suspect 3.0.1 / Native | Shared textures | VISE 1.2.1 detects Native v3. In-game names unverified. |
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

1. Close the game and launcher. For Native, download `VISE-Manager-1.2.1-windows-x64.zip` from the [official VISE 1.2.1 release](https://github.com/letilav0/VISE/releases/tag/v1.2.1), extract it and open Manager. Windows x64, WebView2 and internet access are required. The Badges installer's built-in download is pinned to [Manager 1.2.0](https://github.com/letilav0/VISE/releases/tag/v1.2.0).
2. In Manager, select a recognized engine and install VISE with Luau. If the engine is missing or unsupported, use textures only. Do not force a custom install.
3. In Badges, select **Rescan**. On Suspect, the latest session in `vise.log` must show a match for build `1.0.2.1` and a successful Luau plugin load. A fresh setup may lack this evidence. If you see **Textures only** or **VISE load unverified**, leave **English names** off.
4. For a ready engine, select its checkbox and **English names**. If the textures are already installed, clear **Badge textures**. Select **Install / Update**, then **Verify files**. Repeat for each compatible engine. Checking one engine does not confirm the other.

Some Native layouts use a [nested runtime folder](https://github.com/letilav0/VISE/blob/v1.2.1/tools/vise-manager/src-tauri/src/runners.rs). If Manager recognizes Native but Badges does not show it as ready, keep the texture installation and report the two version numbers and the status shown. Do not move DLLs or scripts between folders.

Use Manager to manage or remove VISE. **Restore selected** in Badges only affects the mod. Neither tool deploys the separate 3D project.

## English name validation

**168 of 168 vehicle IDs passed offline** with the 2.6 script and VISE 1.2.1. The checks covered the [vehicle catalog](docs/Vehicles.csv), makes, model labels and variants. Counts below include multiple text labels per vehicle.

| Hide shared prefixes | Labels accepted offline | Vehicle IDs matched |
| --- | ---: | ---: |
| On (default) | 477 / 477 | 168 / 168 |
| Off | 463 / 463 | 168 / 168 |

The default profile hides 14 shared make labels. This may leave make-only text blank on 27 other vehicles. Clear **Hide shared prefixes** and reinstall the script to keep those prefixes. The two 1995 Dodge Ram models share a primary label. The 2500 has separate full-name and variant labels.

**Check your installation.** After a normal offline game session, look in the active engine's latest `vise.log` for `[VCRB 2.6] English labels submitted: 477/477.` or `463/463.` for the other profile. A lower count means some labels were rejected. **Verify files** checks the installed files. Only an in-game check can confirm the text shown on screen. **Shift+F7** opens the optional vehicle ID overlay on supported hosts.

<details>
<summary>How the offline checks were run</summary>

The [stock VISE test host](https://github.com/letilav0/VISE/blob/v1.2.1/hosts/mod-test/main.cpp#L1860-L1875) omits the `text_override` callback [required by Luau](https://github.com/letilav0/VISE/blob/v1.2.1/plugins/luau/src/plugin.cpp#L15051-L15065). It returned `not_supported` for both profiles.

A local test host connected the official Luau plugin to [VISE Core's text override function](https://github.com/letilav0/VISE/blob/v1.2.1/core/src/game_ui.cpp#L27145-L27148), with the text service and test thread marked ready. The host simulated the game and supplied exact 64-bit model IDs. Each profile ran in a fresh process. All submitted keys and text matched the [label table](docs/Manufacturers.csv), and all simulated model lookups returned the expected ID. These results cover the script and API under test conditions. Live engine loading and rendering remain untested.

</details>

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
