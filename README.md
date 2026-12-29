# Vice City Real Badges 2.6 Stable

**Multi-Port Edition by Viztay** · Windows · English · Offline use

[Latest release](https://github.com/Viztay/vice-city-real-badges/releases/latest) · [Download the player ZIP](https://github.com/Viztay/vice-city-real-badges/releases/latest/download/Vice-City-Real-Badges-2.6-Multi-Port.zip) · [Vehicle audit](docs/Mesh-Checks.csv) · [Badge review](docs/Model-Review.md) · [Report a problem](https://github.com/Viztay/vice-city-real-badges/issues/new)

Real badges and lettering for GTA VI on Windows. The optional English name catalog covers **168 vehicles from 44 makes**, including the Ford Mustang GT and Porsche 911. Badge textures work without VISE on supported Xbox 1.0.2.1 game files. The distant 3D lettering requires a separate Studio export.

## Installer 2.6.0.5 · Suspect and VISE updates

[Suspect 3.1.1](https://github.com/DKSus17/Suspect/releases/tag/v3.1.1) ships **Native 3.1.1** and **Classic 3.1.0**. Both engine numbers are correct. Badges checks each engine independently.

**Already using Badges 2.6?** Extract the current player ZIP into a new folder. Open **Vice City Real Badges.exe** and select **Verify files**. If the checks pass, keep your installed textures and scripts. This update changes the installer and documentation only.

**First installation?** Close the game and its launcher. Extract the full ZIP, open **Vice City Real Badges.exe**, select **Badge textures** and confirm the game folder. Choose **Install / Update** and then **Verify files**. Install textures once per shared game folder.

**English vehicle names** require VISE with Luau and Game UI. [VISE 1.2.1](https://github.com/letilav0/VISE/releases/tag/v1.2.1) adds Native v3 detection. Classic support is unconfirmed. Neither engine has been verified in game here.

[Port updates](#check-for-updates) · [Install or update](#install-or-update) · [Set up VISE](#install-vise-for-english-names) · [Check the English names](#english-name-validation)

![Simulated Suspect 3.1.1 installation with a VISE update available for Native and textures only for Classic](docs/setup.png)

## Check for updates

Open **Updates** to compare local versions with stable GitHub releases. The number counts available updates. **Check now** rereads the installed files and requests fresh release data. **Rescan** refreshes local detection. Use it after moving a port or adding a new installation.

While the installer is open, it checks known installation files for changes every 45 seconds and when you return to the window. An update made elsewhere can therefore clear an old alert without restarting Badges. The top bar shows available port and VISE updates. Click the notice to see details.

| Component | What the launcher checks | How to update |
| --- | --- | --- |
| Suspect | Launcher, Classic and Native separately | Use the Suspect launcher or **Release page** |
| VISE | Installed runtime on each detected port | Select **Get VISE Manager...**, confirm, then install in Manager |
| [Larp More Better](https://github.com/larp-more-better/larp-more-better/releases/latest), [SandBar](https://github.com/SandBar-developer/VIctory-SandBar/releases/latest) and [LA-Port](https://github.com/linkoovosh/LA-Port/releases/latest) | Recognized executables or package markers | Select **Release page** and follow the port's instructions |
| Other detected ports | Select the port and use **Track port...** to add its public GitHub repository | Enter `owner/repository`. Supply a local version only if detection fails. Update a manual version marked * after each change. |

GitHub checks run at startup and every 30 minutes while the window is open. Turn off automatic checks in **Updates** to check GitHub manually. Local monitoring still runs. No background service runs after you exit. Online checks request public release information from GitHub. Paths and installed versions stay on your PC. Settings are stored in `%LOCALAPPDATA%\Viztay\VCRB\updates.json`.

Only stable numeric versions are compared. **Unavailable** can indicate a connection problem, a changed release format or a request limit. **Unknown version** means setup cannot compare your local copy. Version checks do not prove compatibility. Offline installation and verification still work.

## Changes in 2.6

- Installer 2.6.0.5 refreshes installed versions while open, shows VISE alerts and detects LA-Port. It reads Suspect launcher and engine versions independently, including nested Native layouts. When a release omits an engine asset, setup can use the verified stable catalog.
- The VISE check runs again when you return from Manager. Suspect requires matching build and Luau evidence from the most recent session before English names can be selected.
- Rebuilt 22 distant emblem meshes for eight vehicles. The revised doors, fenders and tailgates keep the closer lettering as the camera moves away.
- Corrected the Blast to Polaris Ranger. Updated the two artwork maps, VISE names and American English project entries.
- Corrected the J4 relief map so that flat areas keep a neutral surface normal. The J4 monogram remains custom artwork.
- Added project verification and a Copy result button. You can double-click a detected port to use its game path.

## Compatibility

| Environment | Install / Update | English names |
| --- | --- | --- |
| Suspect 3.1.1 / Classic 3.1.0 | Shared textures | VISE compatibility unconfirmed |
| Suspect 3.1.1 / Native 3.1.1 | Shared textures | VISE 1.2.1 detects Native v3. In-game names unverified. |
| Other Windows ports with matching game files | Shared textures after file checks | Requires compatible VISE |
| Windows VISE 0.9.5+ with Luau and Game UI | Optional script for each selected port | 168 catalog entries |
| Vice City Studio 0.7.0 | Separate local export | Two American English resources in the export |

Suspect 3.1.1 includes Classic 3.1.0 and Native 3.1.1. Badges shows the selected Classic version when available, otherwise the newest detected Classic engine. The earlier Suspect 3.0.1 layout is still recognized. Existing installations remain on disk.

Other Windows ports can use the texture installer if their game folder has the exact supported files. An English name script requires a matching VISE 0.9.5+ installation with Luau and Game UI overrides. A recognized port name alone does not establish compatibility.

See the [official Suspect installation guide](https://github.com/DKSus17/Suspect/blob/v3.1.1/docs/INSTALLATION.md) and [VISE integration guide](https://github.com/letilav0/VISE/blob/main/docs/runner-integration.md). Setup checks the Suspect home folders, the configured game path and common port directories. If automatic detection misses a port, use **Add folder** or select the game directory directly.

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

1. Close the game and its launcher. Select **Install VISE...**, **Update VISE...** or **Updates → Get VISE Manager...**. Check the version and confirm to download and open the [official Manager](https://github.com/letilav0/VISE/releases/latest). This step requires Windows x64, WebView2 and internet access.
2. In Manager, select a recognized engine and install VISE with Luau. If the engine is missing or unsupported, use textures only. Do not force a custom install.
3. Return to Badges for a fresh scan. Use **Rescan** if needed. On Suspect, the latest session in `vise.log` must show a match for build `1.0.2.1` and a successful Luau plugin load. A fresh setup may lack this evidence. If you see **Textures only** or **VISE load unverified**, leave **English names** off.
4. For a ready engine, select its checkbox and **English names**. If the textures are already installed, clear **Badge textures**. Select **Install / Update**, then **Verify files**. Repeat for each compatible engine. Checking one engine does not confirm the other.

Badges follows the [nested Native layout](https://github.com/letilav0/VISE/blob/v1.2.1/tools/vise-manager/src-tauri/src/runners.rs) when present. If setup cannot verify the host, keep textures only. Do not copy DLLs or scripts between folders.

The launcher checks the Manager ZIP against GitHub's SHA-256 digest and the official `SHA256SUMS.txt`. It checks the extracted executable again before opening it. Missing hashes, unexpected packaging or a modified cached file stop the download or launch. VISE 1.2.1 is the minimum Manager download. Future releases must retain the supported packaging.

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

Use the source linked in the release notes for this installer. Run `src\Build.bat` to compile the Windows app. Keep all numbered data files. Run `Install.bat --check` from a terminal to verify package contents and startup without installing the mod.

Include the vehicle ID, engine version, installation type and near and distant screenshots when reporting a problem. Review copied diagnostic text for personal paths before posting.

[Credits](CREDITS.txt) · [License](LICENSE) · [Vehicle names](docs/Vehicles.csv)

An independent fan project. All trademarks belong to their respective owners.
