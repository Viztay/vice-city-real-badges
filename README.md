# Vice City Real Badges 2.4

**Complete Badge Edition by Viztay** · Windows · English · Offline pre-release

[**Download the player ZIP**](https://github.com/Viztay/vice-city-real-badges/releases/download/v2.4.0/Vice-City-Real-Badges-2.4-Complete-Badge-Edition.zip) · [Release notes](https://github.com/Viztay/vice-city-real-badges/releases/tag/v2.4.0) · [Vehicle checklist](docs/Model-Review.md) · [Report a problem](https://github.com/Viztay/vice-city-real-badges/issues/new)

Vice City Real Badges adds real-world vehicle lettering, emblems and English names to Grand Theft Auto VI. The setup window lets you install textures once per game folder and English names separately for each supported Windows port. A fresh install needs no previous badge mod, separate `logos.pak` or Python.

**Testing status** · The 168 vehicle entries were reviewed offline. The mod uses the existing 3D models. Molded badges, wheel variants and the way each menu displays names still need in-game testing.

## Changes in 2.4

- **Manufacturer names.** 73 vehicles now carry the real make in their short English name. These vehicles share 14 original manufacturer labels. The other 95 retain separate make overrides. The catalog covers 44 real makes.
- **Distance detail.** Rebuilt 12 small image levels across six textures for the Tesla Model S, KTM 500 EXC, Harley-Davidson Night Rod and Yamaha YZ450F. Larger levels are unchanged from 2.3 Revision 2.
- **Vehicle inspection.** Press **Shift+F7** with the optional English script active to show the model ID, expected name and first area to inspect. Press again to hide it.
- **Updates.** Setup can upgrade recognized installations from 2.1, 2.2 and both 2.3 releases in place. It checks the original backups and warns about possible label conflicts in other scripts.

![Windows setup with sample port entries and the shared prefix option](docs/setup.png)

## Install on a Windows PC

| Component | Requirements |
| --- | --- |
| Setup | Windows 10 or 11 with .NET Framework 4.8 |
| Textures | A compatible Windows port using original GTA VI Xbox build `1.0.2.1` vehicle texture files. Allow at least 2.1 GB free on the game drive. |
| English names | Enabled VISE 0.9.5 or a compatible later version, `plugins\vise-luau.asi` and [Game UI text overrides](https://github.com/letilav0/VISE/blob/v0.9.5/docs/game-ui-framework.md#renaming-the-games-own-words) |
| Inspection panel | The name script and VISE functions for keyboard input, vehicle identification and the HUD |

The Xbox build identifies the source files used on PC. This package does not install on a console. No launcher, VISE, game archives or replacement models are included.

1. Back up your save. Close the game and launchers. Disable conflicting vehicle texture or name mods.
2. Download [`Vice-City-Real-Badges-2.4-Complete-Badge-Edition.zip`](https://github.com/Viztay/vice-city-real-badges/releases/download/v2.4.0/Vice-City-Real-Badges-2.4-Complete-Badge-Edition.zip) from the release assets. Extract the entire ZIP into a new folder. Keep `Data` beside `Vice City Real Badges.exe`.
3. Open **Vice City Real Badges.exe** or **Install.bat**. Both open the same window.
4. For names, check **English vehicle names** and select the port version you launch. Verify its path. On VIctory Suspect, look for **Launcher selection**. Choose the [shared prefix setting](#manufacturer-names) you prefer.
5. For textures, check **Vehicle badge textures** and select the game folder containing `data\ttdb\vehicles`. Ports that use this folder share the textures. Repeat only for a different game copy.
6. Click **Verify**. This only inspects the selected files. Use the table below to decide what to do next.
7. Click **Install** to apply the selected changes. Review the paths and confirm. When setup finishes, click **Verify** again. Check all three texture files and all three backups, plus the name script on each selected port.
8. Keep `.vcrb-2.1-backup` in the game folder, including after a 2.4 update. It contains the original files.
9. When ready to test offline, start the chosen port and reopen the vehicle menu. Compare the badge from close up and farther away.

You can install just the textures without VISE. For names only, leave **Vehicle badge textures** unchecked.

### Updating an existing installation

| Verify result | Action |
| --- | --- |
| Three original files verified | Choose **Install** to apply the textures. |
| Recognized 2.1, 2.2 or 2.3 textures and verified original backups | Choose **Install**, then **Verify**. No manual restore is necessary. |
| Three installed files and three backups verified | Textures are current. Check each selected name script and use **Install** if it needs an update or a profile switch. |
| Unrecognized file, missing backup or mixed versions | Stop. Check the game folder, build and other mods. Preserve all backups and custom scripts. |

### Port detection

Setup searches local folders and launcher settings for VISE. Examples of layouts checked during development include VIctory Suspect, VIctory, VODKA, Larp, LMB and Bandaid. Detection tests covered 29 simulated installations. Loading in each port still needs testing.

If your port is missing, use **Add folder** to select the folder containing `vise_core.dll` or its parent. Check the Luau plugin and enable VISE in the launcher. Close the launcher and choose **Rescan**. **Select ready** skips unknown versions and conflicts. Review possible overlaps with other name scripts.

## Manufacturer names

The original manufacturer label is sometimes shared by vehicles assigned to different real makes. Each shared label can only have one value at a time. Version 2.4 places the correct make in each affected vehicle's name and offers two display options.

| Hide shared prefixes | Display and trade-off | Expected label count in `vise.log` |
| --- | --- | --- |
| Checked by default | Suppresses the 14 original prefixes after the main names are accepted. A menu showing only the make can be blank. This can also affect 27 other IDs outside the catalog. | `477/477` |
| Unchecked | Preserves those original prefixes. A menu combining make and model may display a fictional make before the real name. | `463/463` |

To switch, close the game and launcher, change the checkbox and click **Install**, then **Verify**. The unchecked profile is listed as `2.4 visible`. Both profiles include the revised vehicle names. The two 1995 Dodge Ram entries share a short name. The 2500 has additional labels where the menu supports them.

Check the latest session in the port's `vise.log` for `[VCRB 2.4] English labels submitted`. Counts refer to accepted text labels. If the count is low, check VISE, the Luau plugin and other name mods. Setup's last log may refer to a previous session.

[All 168 assignments](docs/Manufacturers.csv) · [73 changed entries](docs/Shared-Makes.csv) · [14 shared labels and other affected IDs](docs/Make-Groups.csv)

## Offline review and remaining checks

The offline comparison found changes at all 1,555 image levels across 205 candidate textures for these 168 IDs. A changed texture cannot establish which model, trim or wheel uses it.

| Evidence in the artwork | Vehicles | Next check |
| --- | ---: | --- |
| Recognizable lettering or a distinctive decal | 118 | Confirm the material is visible on the intended panel. |
| Shared or partial evidence | 46 | Compare variants, wheel centers and relief in side light. |
| Unresolved | 4 | Check `hustler`, `mambagt`, `wymankitcar` and `youga2` before assigning a specific badge. |

**No vehicle has been visually confirmed in a running game for this release.** The Shift+F7 display is an identification aid. It can show the last vehicle after you exit. It cannot analyze the visible emblem.

[Offline test results and checksums](docs/Offline-Tests.md) · [Inspection guide](docs/Model-Review.md) · [Per-vehicle checklist](docs/Model-Checklist.csv) · [Texture evidence](docs/Vehicle-Audit.csv) · [Texture changes](docs/Texture-Changes.csv) · [Earlier badge comparisons](docs/Badge-comparison.png)

## Restore or get help

Close the game and launcher. Select the same folder and only the components and ports to remove. Choose **Restore selected**. This restores the original texture files for every port using that game folder and/or removes recognized scripts from the selected ports. It does not reinstall the previous mod version. Restore textures before updating the game. If setup is interrupted, keep the backup intact and follow the recovery message.

[Report an issue](https://github.com/Viztay/vice-city-real-badges/issues/new) with your game build, port, VISE version, model ID, trim, wheel set and affected surface. Include close and distant screenshots from the same angle. Remove personal paths from logs. Keep game archives and saves private.

## Project files

The repository stores the texture data in three parts for browser uploads. The player ZIP uses a single equivalent file. Run `Install.bat --check` to check the package and setup window without installing. Developers can rebuild the Windows program with [src/Build.bat](src/Build.bat).

[Port detection](src/Ports.cs) · [Setup logic](src/Setup.cs) · [Texture installer](src/Textures.cs) · [English script](Data/VCRB_English.luau) · [Vehicle table](docs/Vehicles.csv) · [Credits and notices](CREDITS.txt) · [License](LICENSE)

The English script and vehicle table are distributed under GPL-3.0. This independent fan project is for offline use. Vehicle names, trademarks and logos belong to their respective owners.
