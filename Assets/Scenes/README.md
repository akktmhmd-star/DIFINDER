# DIFINDER scenes

`Assets/Scenes/DIFINDER_Arena.unity` is committed as the stable starter-scene entry and is enabled in `ProjectSettings/EditorBuildSettings.asset`. This prevents Unity Build Automation from starting with an empty scene list.

The scene is intentionally an empty bootstrap scene in source control. `DIFINDERProjectBootstrap` populates it with the arena, route, build pads, managers, camera, controls, and starter prefab assets when the Unity Editor opens the project or when the Cloud Build pre-export/build-preprocess hooks run.

Cloud Build target requirements:
- Pre-export method: `DIFINDERCloudBuildHooks.PreExport`
- Leave the dashboard Scenes override unset unless intentionally supplying a complete replacement scene list.
- Confirm the log contains `DIFINDER Cloud Build preparation passed: Assets/Scenes/DIFINDER_Arena.unity` before accepting a WebGL build.

Do not hand-edit generated scene or prefab files without updating the generator.
