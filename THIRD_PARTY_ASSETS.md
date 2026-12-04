# DIFINDER third-party art library

## Approved source packs

The project uses a stylized medieval-fantasy defense direction. These packs are selected because their formats can be imported by Unity's native model importer and their licenses allow use in a commercial game.

| Pack | Intended use | License | Source |
|---|---|---|---|
| Kenney Tower Defense Kit (160+ models) | Modular towers, weapons, ammunition, path pieces and defense props | CC0 1.0 | https://kenney.nl/assets/tower-defense-kit |
| Kenney Castle Kit | Fortress walls, gates, towers and defensive architecture | CC0 1.0 | https://kenney.nl/assets/castle-kit |
| Kenney Nature Kit (329 models) | Trees, rocks, foliage and environment dressing | CC0 1.0 | https://kenney.nl/assets/nature-kit |
| Kenney Medieval RTS | Strategy-game props and medieval battlefield pieces | CC0 1.0 | https://kenney.nl/assets/medieval-rts |
| Kenney Toon Characters | Stylized character source models | CC0 1.0 | https://kenney.nl/assets/toon-characters |
| Kenney Fantasy Town Kit | Buildings, settlement props and visual landmarks | CC0 1.0 | https://kenney.nl/assets/fantasy-town-kit |
| KinemIQ 35 Free Game Animations | Humanoid idle, locomotion, combat, reactions and death clips; motion sourced from Quaternius Universal Animation Library | CC0 1.0 | https://github.com/Kinemiq/free-game-animations |

Kenney's Tower Defense Kit is published in OBJ, FBX, DAE, STL and glTF formats and explicitly states CC0 licensing. The KinemIQ FBX release is provided for Unity Humanoid import and its repository states CC0 licensing. See the original source pages before redistributing any source archive.

## Cloud import from iPad (no local Unity installation required)

A GitHub Actions workflow now runs the pinned importer on a clean Windows runner and commits the verified binary models into the selected branch:

- Open [Import DIFINDER production art](https://github.com/akktmhmd-star/DIFINDER/actions/workflows/import-production-art.yml).
- Choose **Run workflow**.
- Keep branch `work/guardian3d-stabilization`.
- Leave **Skip animations** disabled for the complete pack.
- Start the workflow and wait for the `Import, verify and commit` job to finish.

The workflow validates that at least 10 real model files were extracted and commits the binaries plus the SHA-256 import report. The resulting push can then trigger the connected Unity Cloud Build target. A successful GitHub import job proves files were downloaded and committed; it does not by itself prove Unity model import, prefab integration, Play Mode, or WebGL runtime quality.

## Local import (Windows PowerShell)

From the repository root on Windows PowerShell:

```powershell
powershell -ExecutionPolicy Bypass -File tools/import-difinder-art.ps1
```

To skip animation downloads:

```powershell
powershell -ExecutionPolicy Bypass -File tools/import-difinder-art.ps1 -SkipAnimations
```

To replace previously imported pack folders:

```powershell
powershell -ExecutionPolicy Bypass -File tools/import-difinder-art.ps1 -Force
```

The script downloads official Kenney pack URLs and the published KinemIQ FBX release, verifies every archive against its pinned SHA-256 digest, and only then extracts to `Assets/Art/ThirdParty`. A digest mismatch stops the import.

After Unity finishes importing, run **Tools > DIFINDER > Art Pipeline > Inspect Imported Art**. The audit reports model files, meshes, embedded animation clips, Humanoid/Generic rig import settings, and textures.

## Integration rules

- Imported source assets are not automatically connected to gameplay prefabs. This is intentional: model names, axes, scale, pivots, skeletons and colliders must be inspected before assigning them.
- Keep the generated blockout prefabs as fallbacks until each imported replacement has been checked in Play Mode.
- Build a shared humanoid Avatar workflow before applying animation clips across characters. The KinemIQ release uses one common skeleton; verify the mannequin Avatar and use Copy From Other Avatar for compatible clips.
- Keep original pack folder structures intact so FBX material and texture references remain valid.
- Do not commit temporary downloads or replace the source pack's license files.
- Review polygon counts, texture dimensions, material count and LOD requirements before using a model repeatedly in WebGL.
- The Unity Cloud build must be run from a commit that contains the imported assets. Local imports are not present in the remote repository until committed and pushed.

## Current status

The import pipeline and integrity checks are committed. The binary art archives are downloaded by the PowerShell script on the Windows project machine; they are not silently claimed as already present in the Git repository. Gameplay prefab replacement, rig retargeting, animation state machines, VFX authoring and runtime validation remain separate integration and test steps.
