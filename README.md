# DIFINDER — TEaG3 Guardian 3D

Unity tower-defense game source repository.

## Current stabilization branch

Work is being prepared on `work/guardian3d-stabilization`. The `main` branch is kept unchanged until the source audit and review are complete.

## Current source layout

- `Assets/Scripts/Core`: game state, object pooling, and wave orchestration.
- `Assets/Scripts/Enemies`: enemy health, rewards, and waypoint movement.
- `Assets/Scripts/Towers`: tower combat and projectile behaviour.
- `Assets/Scripts/Building`: build-node and tower placement coordination.
- `Assets/Scripts/Progression`: save data and research progression.
- `Assets/Scripts/Levels`: level catalog and environment themes.
- `Assets/Scripts/Camera`: isometric camera controls.
- `Assets/Scripts/UI`: HUD and gameplay panels.
- `Assets/Scripts/Heroes`: hero controllers and abilities.

## Validation status

GitHub Actions runs a source audit that detects duplicate C# type declarations and reports whether the Unity project structure is complete.

**Important:** the repository currently does not contain `Packages/manifest.json`, `ProjectSettings/ProjectVersion.txt`, or `Assets/Scenes/`. It is therefore not yet a complete Unity project and cannot honestly be reported as built or playable. A Unity Editor build and WebGL deployment remain blocked until those project files, scenes, prefabs, assets, and the required Unity license configuration are supplied.

## Next implementation milestones

1. Finish the core gameplay API and enemy/wave lifecycle.
2. Audit tower targeting, projectile pooling, and upgrade/sell flows.
3. Verify hero abilities, research, save/load, and level unlocks.
4. Restore/author the actual Unity project metadata, scenes, prefabs, and assets.
5. Run a licensed Unity 6 build for WebGL and target mobile/desktop platforms.
6. Validate the deployed build in browser and on real devices before claiming support.
