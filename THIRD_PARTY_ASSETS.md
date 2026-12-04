# DIFINDER third-party art library

## Selected source library

The project now uses a curated subset of the public `Touhid-HZ/shooter-asset-library` catalog. Its pinned manifest contains 3,309 entries and labels individual assets with their source pack, category, author and license. The selected subset is restricted to entries explicitly marked CC0.

| Group | Selected models | Intended use |
|---|---:|---|
| Kenney blocky characters | 8 | Hero/enemy character visual candidates |
| Quaternius monsters / Toon Shooter | 5 | Fantasy and alien enemy candidates |
| Kenney weapons | 4 | Tower weapon and hero equipment |
| Kenney building | 8 | Modular walls, barricades, floors and columns |
| Kenney nature | 8 | Grass, rocks and trees |
| **Total** | **33** | **Verified GLB source models** |

Upstream catalog: https://github.com/Touhid-HZ/shooter-asset-library  
Pinned source revision: `1009454e3be1490de7e25a14191a3f3248b06a6d`  
Catalog license metadata: each selected entry must state `CC0`; the importer fails closed otherwise.

## Why the old ZIP pipeline was replaced

The previous importer downloaded several mutable Kenney CDN URLs and then tried multiple ZIP extractors. The observed GitHub Actions failure showed the downloaded bytes were not a valid ZIP. Adding more extractors could not repair a bad response. The new importer instead downloads individual GLB files from an immutable Git commit, validates the GLB 2.0 magic/version/declared file length, checks the upstream manifest license, and records SHA-256 for every downloaded model.

## Unity import support

Unity does not import GLB through the core editor by itself. The project therefore pins Unity's official `com.unity.cloud.gltfast` package (6.20.0). glTFast supports editor-time import into Unity-native assets and also supports runtime glTF workflows. Official documentation:
- https://github.com/Unity-Technologies/com.unity.cloud.gltfast
- https://github.com/Unity-Technologies/com.unity.cloud.gltfast/blob/main/Packages/com.unity.cloud.gltfast/Documentation~/ImportEditor.md

## Cloud import from iPad

1. Open [Import DIFINDER production art](https://github.com/akktmhmd-star/DIFINDER/actions/workflows/import-production-art.yml).
2. Choose **Run workflow**.
3. Set **Use workflow from** to `work/guardian3d-stabilization` so the new importer script is used.
4. Set **Target branch for the imported Unity assets** to `work/guardian3d-stabilization`.
5. Run the workflow and inspect the model count and generated report.

The workflow validates at least 10 real FBX/OBJ/GLTF/GLB source files and commits the files plus the report. A successful import job proves the source files were downloaded, validated and committed. It does not prove prefab wiring, animation retargeting, Play Mode, or WebGL runtime quality.

## Integration boundary

Imported models are source assets, not automatically assigned gameplay prefabs. Keep generated blockout prefabs until the new assets have been visually inspected in Unity. Next steps after a successful import:
- inspect scale, pivots, mesh bounds, materials and triangle counts;
- identify which characters are actually rigged and which include animation clips;
- build compatible Animator Avatars and state machines only after rig inspection;
- create prefabs and assign colliders;
- wire the selected models to existing hero, enemy, tower and environment gameplay components;
- test the arena in Play Mode and build/smoke-test WebGL.

Do not claim these integration steps are complete until Unity Editor/Build Automation logs and runtime tests prove them.
