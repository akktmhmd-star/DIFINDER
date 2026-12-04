# DIFINDER — Guardian 3D

A Unity tower-defense project prepared as a reproducible Unity 6.3 LTS project and linked to the existing Unity Cloud project supplied by the owner.

## Project setup
- Unity Editor: Unity 6.3 LTS (`6000.3.29f1`)
- Unity Cloud organization: `18968559698291`
- Unity Cloud project: `e78873da-44ad-4099-8433-a054eaff40ab`
- GitHub source: `akktmhmd-star/DIFINDER`
- Stabilization branch: `work/guardian3d-stabilization`

Open this repository root in Unity 6.3 LTS. The editor bootstrap in `Assets/Editor/DIFINDERProjectBootstrap.cs` generates a starter arena, enemy, tower, Commando, and Sniper prefabs, route waypoints, build pads, a hero spawn point, gameplay managers, the initial Forest Outpost level definition, and a build-settings scene entry if the scene is missing. You can also run Tools > DIFINDER > Generate Starter Arena.

The generated scene is `Assets/Scenes/DIFINDER_Arena.unity`. It is a starter gameplay loop: choose Commando or Sniper, choose one of four tower types in the on-screen controls, click a build pad, and start a wave. The bootstrap currently defines the first level only; additional level scenes and progression content remain to be authored.

## Source layout
- `Assets/Scripts/Core`: game state, object pooling, wave orchestration.
- `Assets/Scripts/Enemies`: enemy health, rewards, waypoint movement.
- `Assets/Scripts/Towers`: machine-gun, ice, rocket, laser, and projectile logic.
- `Assets/Scripts/Building`: tower selection and build nodes.
- `Assets/Scripts/Progression`: save data and research.
- `Assets/Scripts/Levels`: level catalog and environment themes.
- `Assets/Scripts/Camera`: isometric camera controls.
- `Assets/Scripts/UI`: gameplay controls and UI systems.
- `Assets/Editor`: editor-time starter scene and prefab generation.

## Unity Cloud
See [UNITY_CLOUD_SETUP.md](UNITY_CLOUD_SETUP.md) for linking the existing Unity Cloud project and connecting GitHub to Unity Build Automation.

Unity Cloud is not a browser-hosted full Unity Editor. Use Unity Editor for scene authoring and gameplay testing; use Unity Cloud / DevOps for project services and cloud builds.

## Production art asset pipeline
The approved source-art library and import workflow are documented in [THIRD_PARTY_ASSETS.md](THIRD_PARTY_ASSETS.md). On Windows, run `powershell -ExecutionPolicy Bypass -File tools/import-difinder-art.ps1` from the repository root to download and SHA-256-verify the CC0 Kenney environment/tower/character packs and the CC0 KinemIQ humanoid FBX animation release. Unity imports the FBX assets natively.

After import, run **Tools > DIFINDER > Art Pipeline > Inspect Imported Art**. Source assets are deliberately not auto-wired into gameplay prefabs: inspect model scale, pivots, materials, colliders and rig compatibility first. Preserve fallback prefabs until each replacement passes Play Mode. Imported binaries must be committed and pushed before Unity Cloud can build them.

## Validation status
GitHub Actions runs a source audit for duplicate C# declarations and gameplay API contracts. It does not compile or run Unity.

Not yet verified: Unity Editor compilation, Play Mode, Android/WebGL builds, and cloud build execution. These require running the project in Unity Editor or Unity Build Automation. A passing source audit is not a Unity build or gameplay test.

## Workflow
1. Work on `work/guardian3d-stabilization`.
2. Open the repository in Unity 6.3 LTS and allow the bootstrap to generate the arena locally when using the Editor.
3. Link the project to the existing Unity Cloud project and configure Build Automation.
4. Set Advanced settings → Pre-export method to `DIFINDERCloudBuildHooks.PreExport`.
5. Run a manual WebGL build and confirm the log says the starter arena was generated and registered.
6. Validate the game in Play Mode and smoke-test the downloaded WebGL output.
7. Merge to `main` only after Unity compilation and gameplay checks pass.