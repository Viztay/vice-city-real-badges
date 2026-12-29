# Installer and offline checks for 2.6 Stable

## Installer 2.6.0.5

| Test | Result |
| --- | --- |
| Local update while open | A simulated Native 3.0.1 and VISE 1.2.0 installation changed to 3.1.1 and 1.2.1. The local change check cleared both alerts. The manual Check now button also refreshed the disk and remote data. |
| Engine versions | Separate Classic and Native numbers passed with real and simulated release metadata. A simulated future Classic 3.1.1 asset was recognized. A catalog with the wrong digest was rejected. |
| Other ports | Verified Larp More Better and SandBar metadata, LA-Port launcher tag parsing, custom mapping and rediscovery of a saved folder. |
| VISE | The main window showed an available update and offered Update VISE. Downloaded and verified Manager 1.2.1 without running it. Invalid archives, checksums and download origins were rejected. |
| Distribution | Verified installer startup and data from the source directory, player directory and extracted ZIP. The mod data remains unchanged. |

These checks did not install VISE, update a port, run the game or establish compatibility in game. The screenshot uses simulated data.

## Installer 2.6.0.4

| Test | Result |
| --- | --- |
| Package | Windows startup and the asset check passed from source, player folder and extracted player ZIP. |
| Suspect | Read-only discovery of 3.0.1 reported three available updates. A simulated 3.1.1 installation reported the launcher and Native at 3.1.1 and Classic at 3.1.0 as current. Direct and nested Native layouts were checked. Old log sessions did not qualify an engine for names. |
| Other ports | Verified release markers from Larp More Better 0.9.1 and SandBar 0.3.2 in isolated folders. Checked a custom repository, unrecognized ports, numeric ordering, rejected pre-releases and unavailable metadata. |
| Online checks | Compared the four public projects using GitHub. Tested the public release page fallback during an API quota limit. VISE 1.2.0 in a test folder showed an available update to 1.2.1. |
| VISE Manager | Downloaded the official 1.2.1 Manager through the new code without running it. A modified archive, invalid checksum list, altered executable and unexpected download address were rejected. |

The screenshot uses simulated engine folders. These tests did not update a port, install VISE, run the game or establish in-game compatibility.

## Previous 2.6 checks

| Test | Result |
| --- | --- |
| Windows setup | Both package layouts passed `Install.bat --check`. The window found the active Classic engine and Native under release 3.0.1. Older Suspect installations were excluded. |
| Previous installer 2.6.0.3 | The live 1.2.0 download and both hashes passed. Tests checked cache reuse, damaged ZIP and executable rejection, incomplete responses, and a simulated Suspect log with and without Luau. Simulated focus changes triggered one check on return and preserved the selected path. Split-session and oversized log tests passed. The Manager was not launched. VISE installation and game startup were not tested. |
| Suspect 3.0.1 layouts | Classic alone, Native alone and both engines passed discovery in isolated folders. An old or malformed launcher record did not qualify Classic 3.0.0. The texture component installed on a clean copy through the Classic game path. Native verified and reused the same three files. Restore recovered all originals. |
| Separate name scripts | With simulated VISE sessions and a mocked process check in a private test harness, both engine folders received matching scripts. Verification and removal passed. An unready engine blocked a partial install. The public EXE kept its running-launcher guard. No real VISE session was tested. |
| Detection fixtures | 28 simulated VISE runner layouts were recognized. Other cases included a shared game path, outdated VISE, a missing Luau plugin, VISE disabled and the wrong game build. These are configuration tests only. |
| Texture setup | Isolated copies passed clean installation, upgrades from 2.4 and 2.5, repeat installation, verification and restore. All three restored files matched their original SHA-256 values. |
| Names | Both Luau profiles passed simulated registration of 477 and 463 labels, retry and error cases, and 168 model lookups per profile. |
| Geometry | 504 base exports and 90 dedicated badge files were checked. All 22 rebuilt distant badges were reopened and rendered. The [mesh table](Mesh-Checks.csv) records indexed triangles and bounding extent changes in export units. |
| Project | 1,056 resources include 921 model and part files, 133 metadata files and two English resources. Studio reported zero errors and one warning for an absent loader. The verifier checked the manifest and all expected files. It rejected an incomplete test copy. |

These checks did not launch the game, install a loader or deploy the 3D project. Final paint, emblems on trim and detachable components, wheel centers, lighting and distance transitions remain unverified in-game.

## SHA-256

| Data | Digest |
| --- | --- |
| Badges.vcrb | `d66bad22ec465f3435cd653b22fc545a9dcd15269500705a1edb3588a8f5b682` |
| Bodywork.vcm | `834ec388aca8227d3136494802fb1993535df47cf26f9fb6c0f8484675e51c70` |
| VCRB_English.luau | `0cbb7e840d10488b5f265187a4f0d5fe52de8c136389b9d3180d00cd6550bd85` |
| Supported Studio tool | `20676c240008897a917284eedc6d2d7370783f07fcb57d82a416833724936f98` |
