# Vehicle review for 2.6

[3D audit](3D-Audit.csv) · [Inspection checklist](Model-Checklist.csv) · [Texture evidence](Vehicle-Audit.csv) · [Dedicated badge parts](Badge-Parts.csv)

## Distance fixes

The separate emblem inventory covers 30 attachment locations on 12 vehicles. All 90 high, medium and low resources were opened and rendered from opposite sides. The previous project contained 56 edits. The new project adds 22 distant meshes and leaves 12 texture-bearing parts on their base geometry.

| Model ID | Distant parts | Result |
| --- | ---: | --- |
| bison | 3 | RAM lettering on both doors and the tailgate |
| bison1800 | 3 | Revised hood and RAM door badges |
| granger | 3 | SUBURBAN across the tailgate and doors |
| hermes | 3 | MERCURY on the trunk and fenders |
| picador | 3 | CHEVROLET on the tailgate and El Camino on the fenders |
| rancher | 3 | CHEVROLET and matching fender plates |
| rebel | 2 | HILUX on both fenders |
| shifter | 2 | LCF and a matching oval on the rear doors |

The replacement distance meshes reuse the corresponding vehicle and side. Blender reduced dense geometry before the Studio reimport. The 22 outputs total 13,013 triangles compared with 56,764 in their medium-detail sources and 4,137 in the old distant parts. Performance in traffic still needs testing.

## Texture and name review

The Blast has a side-by-side cabin, steering wheel, roll cage and cargo box. The [vehicle reference](https://www.gtabase.com/vehicles/gta-6/polaris-ranger) identifies it as a Polaris Ranger. The two maps now carry Polaris and Ranger lettering. The short American English entry reads Ranger. The combined entry reads Polaris Ranger. A shared manufacturer label was suppressed in the static project, which can also hide the make for Outlaw. The Police Outlander entry is preserved. The J4 relief was rebuilt with neutral normal channels.

## Scope

All 168 catalog IDs were matched to their high, medium and low base models. The 504 base GLB exports were read and their indexed triangles counted. Two opposing high-detail views were rendered in Blender for each vehicle. Another 149 pairs cover rebuilt high-detail bodies. The private images use neutral shading to expose geometry. They omit paint, some detachable parts, wheels and game-specific materials.

The Studio project includes revised high and medium bodies for 149 catalog vehicles plus a low-detail reference change on the Econoline. Nineteen catalog vehicles retain their base geometry. The part inventory also covers variants and accessories outside those counts. The audit lists candidate map identifiers found in model resources. A match can belong to a sheet shared by several vehicles. A blank cell means the scan did not identify a tracked map.

| Catalog ID | Offline result | Still to check in motion |
| --- | --- | --- |
| `hustler` | High and medium bodies reference the Ford relief on `0-608`. The earlier `0-44` assignment was unsupported. The shared relief was preserved. | Grille, hood and rear deck |
| `mambagt` | The [Daytona Coupe](https://www.gtabase.com/gta-6/vehicles/comparison/?vehicle1=mamba-gt-64) interpretation fits the body and shared Cobra / Daytona material. The VISE label uses the full name. Static entries use shorter Daytona names. | Nose, fenders and tail |
| `wymankitcar` | The detailed bodies reference `0-602`. The texture patch replaces the Reynolds R with custom [J4](https://www.gtabase.com/vehicles/gta-6/kellison-j4) artwork and rebuilds seven smaller levels. No new body is required. | Lighting and relief depth |
| `youga2` | The [Econoline](https://www.gtabase.com/gta-6/vehicles/youga-classic) project uses neutral `0-99` in place of eight references to Dodge relief `0-659`. Raised rear lettering is removed in the detailed edits. The separate XL model keeps Dodge. | Rear door seams, low detail and reflections |

The earlier texture evidence tables are retained for context. The new 3D audit takes priority for base mesh references. Use the checklist to track remaining game checks, including modified trim, interior and steering wheel emblems, wheel centers, damage states and distance transitions. **0 of 168 vehicles have a confirmed in-game result.**
