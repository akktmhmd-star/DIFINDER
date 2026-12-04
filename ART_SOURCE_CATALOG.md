# DIFINDER — additional 3D asset sources (reviewed 2026-12-04)

This catalogue records candidate sources beyond the first 33 GLB files imported from the pinned Touhid-HZ index. A link in this file is a research lead, not proof that its contents have been imported into DIFINDER. The current committed inventory is 95 GLB files; Unity runtime integration remains a separate acceptance gate.

## Best next additions

| Source | Useful content | Format / integration | License evidence | DIFINDER decision |
|---|---|---|---|---|
| [Touhid-HZ Shooter Asset Library](https://github.com/Touhid-HZ/shooter-asset-library) | Large catalog: buildings, nature, sci-fi, vehicles, props, weapons, characters and enemies | 3,309 self-contained GLB files; manifest and previews | Upstream README and per-entry manifest declare CC0 | Primary source. 87 GLB files imported from the pinned manifest across characters, enemies, weapons, buildings, vehicles, props and nature. The current report records SHA-256 per file. |
| [Quaternius Universal Animation Library](https://quaternius.com/packs/universalanimationlibrary.html) | Humanoid locomotion, combat, gun actions, reactions, death and emotes | FBX, GLB and Blend; 120+ animations, universal humanoid rig | Official pack page states CC0 | Highest priority for character animation; inspect actual downloaded Standard-tier contents and rig compatibility before wiring controllers. |
| [Quaternius Universal Base Characters](https://quaternius.com/packs/universalbasecharacters.html) | Six base humanoid characters, proportions and hairstyles | FBX, glTF and Blend; humanoid rig | Official pack page states CC0 | Candidate replacement/expansion for the current static character set; check triangle budget and animation retargeting. |
| [Gobkit Free 3D Assets](https://github.com/Ariescar/gobkit-free-assets) | Eight rigged minions, ten rigged animals, 41 nature models | GLB; baked animation tracks with documented idle/attack/dead/walk ranges | Repository states CC0 1.0 | Imported: 8 minion GLBs from pinned commit `4e73c68fa6e8ca9d948fcc0ce7215c830a022c3b`; upstream repository LICENSE is CC0 1.0. Files are source models only; animation ranges, rig and visual quality still need Unity inspection. |
| [Ludots Assets](https://github.com/MightyBubble/Ludots-Assets) | Kenney/KayKit packs and dedicated humanoid animation releases | ZIP archives through Git LFS; manifests include source URLs, licenses and SHA-256 | Repository says archived third-party packs are CC0 and provides per-pack manifests | Strong animation and environment source. Do not bulk-clone blindly; select only needed free packs and verify LFS downloads and hashes. |
| [FPS Buildings Environment Kit](https://github.com/petroulacl/fps-buildings-env-kit) | Modular buildings, roads, vegetation, skyboxes and PBR ground maps | FBX, OBJ, GLB, HDR and texture maps | Repository claims CC0 and lists original authors/sources | Candidate for environment dressing and PBR textures; inspect each upstream pack's license and avoid importing the 2D military sprites as 3D assets. |
| [NoLimitNexus Game Models](https://github.com/NoLimitNexus/game-models) | Modular character body, wearable parts and shared-skeleton animation library | GLB and custom viewer/tooling | README distinguishes original generated meshes from KayKit CC0 animations | Research reference for modular character architecture; not a blanket source for every referenced model. Verify file-level provenance before use. |

## Source review notes

- The Touhid-HZ catalog groups 3,309 GLB models into nine categories. Its README lists 65 characters and 16 enemies, so the best value for DIFINDER is to expand the buildings, sci-fi, vehicles, props and nature categories rather than importing random duplicates.
- Quaternius' official Universal Animation Library page describes 120+ animations and a universal humanoid rig, and says the pack is CC0. The official Universal Base Characters page describes six humanoid-rigged models and compatibility with that animation library.
- Gobkit documents the animation ranges in its GLB files. Those are not separate named clips in every file; integration must respect the documented frame ranges and playback rules.
- Ludots stores ZIP files using Git LFS. A Git clone without fetching LFS objects may produce pointer files rather than usable archives.
- The FPS environment repository is a curated third-party bundle. Check the original asset license and attribution evidence for each pack before treating the entire bundle as approved.
- Do not infer that a source is compatible with DIFINDER's character rig just because it is GLB/FBX. Compare skeleton hierarchy, bind pose, bone names, scale, orientation and animation retargeting in Unity.

## Import acceptance gate

An asset may be counted as imported only after all of these pass:

1. Source commit or immutable release is pinned.
2. Explicit CC0/CC-BY license evidence and required attribution are recorded.
3. Download is a real GLB/FBX/OBJ/HDR/texture file, not an HTML response or Git LFS pointer.
4. File integrity is checked (SHA-256 where available); GLB header and declared length are validated.
5. Duplicate name/content checks pass.
6. The file is committed under `Assets/Art/ThirdParty/` and appears in the generated inventory.
7. Unity import, visual inspection, prefab/rig setup and gameplay integration are tracked separately.

## Important status distinction

A successful download and repository audit do not prove Unity Editor import, animation playback, Play Mode or WebGL runtime compatibility. Those require separate Unity/Build Automation evidence.
