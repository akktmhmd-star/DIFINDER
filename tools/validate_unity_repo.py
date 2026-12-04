from pathlib import Path
import re
import sys
from collections import defaultdict

ROOT = Path(__file__).resolve().parents[1]
scripts = ROOT / "Assets"
declarations = defaultdict(list)
pattern = re.compile(r"\b(?:class|interface|enum)\s+([A-Za-z_]\w*)")

source_files = list(scripts.rglob("*.cs")) if scripts.exists() else []
for path in source_files:
    try:
        source = path.read_text(encoding="utf-8-sig")
    except UnicodeDecodeError:
        source = path.read_text(encoding="utf-8", errors="replace")
    for match in pattern.finditer(source):
        declarations[match.group(1)].append(path.relative_to(ROOT).as_posix())

duplicates = {name: paths for name, paths in declarations.items() if len(paths) > 1}
if duplicates:
    print("ERROR: duplicate C# type declarations detected:")
    for name, paths in sorted(duplicates.items()):
        print(f"  {name}:")
        for path in paths:
            print(f"    - {path}")
    sys.exit(1)

print(f"PASS: scanned {len(source_files)} C# source files; no duplicate type declarations.")

def read(relative_path):
    path = ROOT / relative_path
    if not path.exists():
        print(f"ERROR: required source file missing: {relative_path}")
        sys.exit(1)
    return path.read_text(encoding="utf-8-sig", errors="replace")


asset_pipeline_contracts = {
    "tools/import-difinder-art.ps1": [
        "sourceCommit", "manifest.json", "Assert-GlbFile", 'magic -ne "glTF"',
        "license -ne \"CC0\"", "Get-FileHash", "SHA256", "raw.githubusercontent.com",
    ],
    "Packages/manifest.json": [
        "com.unity.cloud.gltfast", "6.20.0",
    ],
    "Assets/Editor/DIFINDERArtAssetAudit.cs": [
        "Inspect Imported Art", "AnimationClip", "ModelImporterAnimationType.Human",
        "Mesh", "Texture2D",
    ],
    "THIRD_PARTY_ASSETS.md": [
        "CC0", "SHA-256", "Integration boundary", "Pinned source revision",
        "glTFast", "Play Mode",
    ],
}
for relative_path, required_symbols in asset_pipeline_contracts.items():
    source = read(relative_path)
    missing = [symbol for symbol in required_symbols if symbol not in source]
    if missing:
        print(f"ERROR: art asset pipeline contract failed in {relative_path}: {', '.join(missing)}")
        sys.exit(1)

print("PASS: pinned CC0 GLB acquisition, structural validation, and Unity glTFast dependency contracts are present.")

third_party_root = ROOT / "Assets/Art/ThirdParty"
if third_party_root.exists():
    imported_glbs = list(third_party_root.rglob("*.glb"))
    report_path = ROOT / "THIRD_PARTY_ASSET_IMPORT_REPORT.md"
    if len(imported_glbs) < 10:
        print(f"ERROR: imported GLB inventory is below the required threshold: {len(imported_glbs)}.")
        sys.exit(1)
    if not report_path.exists() or f"Verified GLB files: {len(imported_glbs)}" not in report_path.read_text(encoding="utf-8-sig"):
        print("ERROR: GLB inventory and third-party import report are missing or inconsistent.")
        sys.exit(1)
    print(f"PASS: {len(imported_glbs)} committed GLB source models match the import report.")

contracts = {
    "Assets/Scripts/Core/GameManager.cs": [
        "AddGold(", "AddEnergy(", "SpendEnergy(", "DamageBase(", "TriggerVictory(",
        "OnEnergyChanged", "IsVictory", "IsGameOver",
    ],
    "Assets/Scripts/Enemies/EnemyHealth.cs": [
        "energyReward", "OnEnemyDied", "TakeDamage(", "Die(bool grantGold)",
    ],
    "Assets/Scripts/Enemies/EnemyMovement.cs": [
        "SetWaypoints(", "ApplySlow(", "GetProgressScore(", "Die(grantGold: false)",
    ],
    "Assets/Scripts/Core/WaveManager.cs": [
        "OnWaveProgressChanged", "StartNextWave(", "OnEnemyDied", "TriggerVictory(",
    ],
    "Assets/Editor/DIFINDERCloudBuildHooks.cs": [
        "public static void PreExport()",
        "DIFINDERProjectBootstrap.PrepareForCloudBuild()",
        "IPreprocessBuildWithReport",
        "DIFINDERBuildScenePreprocessor",
        "report.summary.platform != BuildTarget.WebGL",
    ],
    "Assets/Editor/DIFINDERProjectBootstrap.cs": [
        "GenerateStarterArena(", "DIFINDER_Arena.unity", "CreateEnemyPrefab(",
        "CreateTowerPrefabs(", "CreateHeroPrefab(", "HeroSpawner", "HeroSpawnPoint",
        "Forest Outpost", "DIFINDER_Arena", "researchPointsReward", "EditorBuildSettings.scenes",
    ],
    "Assets/Scripts/UI/DIFINDERQuickControls.cs": [
        "Start Next Wave", "BuildManager", "Resources.Load<GameObject>",
        "HeroSpawner", "selectedHeroId = \"Commando\"", "selectedHeroId = \"Sniper\"", "SpawnSelectedHero(",
        "TryUpgradeResearch(", "Research Points:",
    ],
    "Assets/Scripts/UI/WaveUI.cs": [
        "OnWaveProgressChanged", "StartNextWave(", "IsWaveActive",
    ],
    "Assets/Scripts/Building/BuildNode.cs": [
        "GetSelectedTowerPrefab(", "SpendGold(", "ClearNode(",
    ],
    "Assets/Scripts/Building/BuildManager.cs": [
        "SelectTowerPrefab(", "SelectedPlacedTower", "DeselectPlacedTower(",
    ],
    "Assets/Scripts/Progression/ResearchManager.cs": [
        "GetMultiplier(", "TryUpgradeResearch(", "OnResearchUpdated",
    ],
    "Assets/Scripts/Progression/SaveSystem.cs": [
        "CurrentData", "highestUnlockedLevel", "researchPoints", "SaveGame(",
    ],
    "Assets/Scripts/Levels/LevelManager.cs": [
        "LoadLevelByIndex(", "LoadNextLevel(", "CompleteCurrentLevel(",
        "CompleteLevel(", "ConfigureLevel(", "sceneLoaded",
    ],
    "Assets/Scripts/Heroes/HeroSpawner.cs": [
        "SpawnSelectedHero(", "commandoPrefab", "sniperPrefab", "selectedHeroId",
    ],
    "Assets/Scripts/Core/GameManager.cs": [
        "StartingGoldBoost", "BaseFortressArmor", "ConfigureLevel(",
    ],
    "Assets/Editor/DIFINDERStylizedAssets.cs": [
        "BuildEnemy(", "BuildHero(", "BuildTower(", "BuildProjectile(", "BuildFortress(",
        "DIFINDER_Stone", "DIFINDER_Gold", "Reinforcement_", "CornerTower_",
    ],
    "Assets/Editor/DIFINDERProjectBootstrap.cs": [
        "DIFINDERStylizedAssets.BuildEnemy(enemy)", "DIFINDERStylizedAssets.BuildHero(hero, !isCommando)",
        "DIFINDERStylizedAssets.BuildTower(towerObject, i)", "DIFINDERStylizedAssets.BuildProjectile(bullet, false)",
        "DIFINDERStylizedAssets.BuildFortress(baseObject)",
    ],
    "Assets/Scripts/Towers/Tower.cs": [
        "ResearchType.DamageBoost", "ResearchType.RangeBoost", "EffectiveDamage", "EffectiveRange",
    ],
    "Assets/Scripts/Heroes/HeroController.cs": [
        "ResearchType.HeroSkillBoost", "HeroPowerMultiplier",
    ],
    "Assets/Scripts/Heroes/CommandoHero.cs": [
        "GetComponentInParent<EnemyHealth>()", "DamageEnemiesInRadius(", "FindNearestEnemy(",
    ],
    "Assets/Scripts/Heroes/SniperHero.cs": [
        "GetComponentInParent<EnemyHealth>()", "FindBestTargetNearPoint(", "FindStrongestEnemyInRange(",
    ],
}

# Regression guards for wave integrity, pooling safety, and hot-path movement.
failed = []
regression_contracts = {
    "Assets/Scripts/Core/WaveManager.cs": [
        "ValidateWaveConfiguration(",
        "TrySpawnEnemy(",
        "spawnFailed || spawnedCount == 0",
        "activeEnemies.Count > 0 || CurrentWave >= TotalWaves",
        "routeWaypoints.Length < 2",
    ],
    "Assets/Scripts/Core/ObjectPool.cs": [
        "Dictionary<GameObject, IPoolable[]> poolableComponents",
        "HashSet<GameObject> pooledInstances",
        "pooledInstances.Contains(instance)",
        "obj.GetComponents<IPoolable>()",
        "if (Instance == this)",
    ],
    "Assets/Scripts/Enemies/EnemyMovement.cs": [
        "toTarget.sqrMagnitude",
        "Mathf.Max(0f, moveSpeed)",
        "routeWaypoints",
        "enemyHealth.IsDead",
    ],
    "Assets/Scripts/Progression/ResearchManager.cs": [
        "config != null",
        "TryUpgradeResearch(",
        "Math.Min(int.MaxValue, cost)",
        "SaveSystem.Instance.CurrentData",
    ],
    "Assets/Scripts/Progression/SaveSystem.cs": [
        "Sanitize(CurrentData)",
        "entry != null",
        "data.researchPoints = Mathf.Max(0, data.researchPoints)",
        "Enum.TryParse(entry.id, true",
        "data.unlockedLevelIndex + 1L",
        "if (Instance == this)",
    ],
    "Assets/Scripts/Levels/LevelManager.cs": [
        "sceneLoaded += HandleSceneLoaded",
        "SaveSystem.Instance.CompleteLevel(",
        "level.sceneName == scene.name",
    ],
    "Assets/Editor/DIFINDERProjectBootstrap.cs": [
        "Light directionalLight = CreateEnvironment()",
        "CreateManagers(route, enemyPrefab, commandoPrefab, sniperPrefab, directionalLight)",
        'FindProperty("directionalLight").objectReferenceValue = directionalLight',
        "buildNode.buildOffset = new Vector3(0f, 0.525f, 0f)",
        "controller.ApplyIsometricRotation()",
        "private static void RegisterBuildScene()",
        "public static void PrepareForCloudBuild()",
        "private static void EnsureStarterSceneContent()",
        "private static void EnsureStarterAssets()",
        "scene.GetRootGameObjects()",
        'roots[i].name == \"DIFINDER_Systems\"',
        "a required prefab is missing its gameplay component",
        "new List<EditorBuildSettingsScene>(current)",
    ],
    "Assets/Scripts/Camera/IsometricCameraController.cs": [
        "public void ApplyIsometricRotation()",
    ],
    "Assets/Scripts/UI/DIFINDERQuickControls.cs": [
        "public static bool IsPointerOverControls(Vector2 screenPosition)",
        "QuickControlsBounds.Contains(guiPosition)",
    ],
    "Assets/Scripts/Heroes/HeroSpawner.cs": [
        "DIFINDERQuickControls.IsPointerOverControls(Input.mousePosition)",
    ],
    "Assets/Scripts/Building/BuildNode.cs": [
        "DIFINDERQuickControls.IsPointerOverControls(Input.mousePosition)",
    ],
    "Assets/Scripts/Camera/IsometricCameraController.cs": [
        "DIFINDERQuickControls.IsPointerOverControls(Input.mousePosition)",
    ],
    "Assets/Scripts/Core/GameManager.cs": [
        "ResearchType.StartingGoldBoost",
        "ResearchType.BaseFortressArmor",
        "ScaleResource(",
    ],
    "Assets/Scripts/Heroes/HeroController.cs": [
        "ResearchType.HeroSkillBoost",
    ],
    "Assets/Scripts/Towers/Tower.cs": [
        "ResearchType.DamageBoost",
        "ResearchType.RangeBoost",
    ],
}

for relative_path, required_symbols in regression_contracts.items():
    source = read(relative_path)
    missing = [symbol for symbol in required_symbols if symbol not in source]
    if missing:
        failed.append((relative_path, missing))

for relative_path, required_symbols in contracts.items():
    source = read(relative_path)
    missing = [symbol for symbol in required_symbols if symbol not in source]
    if missing:
        failed.append((relative_path, missing))

for hero_path in ("Assets/Scripts/Heroes/CommandoHero.cs", "Assets/Scripts/Heroes/SniperHero.cs"):
    if 'CompareTag("Enemy")' in read(hero_path):
        failed.append((hero_path, ['remove the undefined-tag dependency CompareTag("Enemy")']))

# Build-regression checks for the failures observed in Unity Cloud Build.
wave_source = read("Assets/Scripts/Core/WaveManager.cs")
if "yield break;" not in wave_source:
    failed.append(("Assets/Scripts/Core/WaveManager.cs", ["iterator termination must use yield break"]))

for tower_path in (
    "Assets/Scripts/Towers/MachineGunTower.cs",
    "Assets/Scripts/Towers/IceTower.cs",
    "Assets/Scripts/Towers/RocketTower.cs",
):
    tower_source = read(tower_path)
    if "ParticleSystem" in tower_source:
        failed.append((tower_path, ["remove direct ParticleSystem type dependency; use the optional Component VFX field"]))


if failed:
    print("ERROR: cross-system API contract checks failed:")
    for path, missing in failed:
        print(f"  {path}: missing {', '.join(missing)}")
    sys.exit(1)

print(f"PASS: {len(contracts)} core gameplay/UI API contract checks passed.")
print("PASS: starter arena lighting, placement, build-scene registration, and UI input guards are present.")

required_project_items = [
    "Assets",
    "Packages/manifest.json",
    "ProjectSettings/ProjectVersion.txt",
    "Assets/Scenes",
    "Assets/Scenes/DIFINDER_Arena.unity",
    "Assets/Scenes/DIFINDER_Arena.unity.meta",
    "Assets/Editor/DIFINDERProjectBootstrap.cs",
    "Assets/Editor/DIFINDERCloudBuildHooks.cs",
    "UNITY_CLOUD_SETUP.md",
    "ProjectSettings/EditorBuildSettings.asset",
]
missing_project_items = [item for item in required_project_items if not (ROOT / item).exists()]
if missing_project_items:
    print("BLOCKED: this repository is currently a source-code snapshot, not a complete Unity project.")
    print("Missing Unity project components:")
    for item in missing_project_items:
        print(f"  - {item}")
    print("Unity Editor build and WebGL deployment are intentionally not claimed or attempted.")
else:
    import json
    manifest = json.loads(read("Packages/manifest.json"))
    if "com.unity.textmeshpro" not in manifest.get("dependencies", {}):
        print("ERROR: TextMeshPro package dependency is missing.")
        sys.exit(1)
    project_version = read("ProjectSettings/ProjectVersion.txt").strip()
    if project_version != "m_EditorVersion: 6000.3.29f1":
        print("ERROR: project editor version must be pinned to Unity 6000.3.29f1.")
        sys.exit(1)
    setup_doc = read("UNITY_CLOUD_SETUP.md")
    readme_doc = read("README.md")
    for document_path, document in (("UNITY_CLOUD_SETUP.md", setup_doc), ("README.md", readme_doc)):
        if "6000.3.29f1" not in document:
            print(f"ERROR: {document_path} does not match the pinned Unity editor version.")
            sys.exit(1)
    print("PASS: Unity 6000.3.29f1 project scaffold, package manifest, and scene bootstrap are aligned.")
    if "com.unity.modules.particlesystem" not in manifest.get("dependencies", {}):
        print("ERROR: Unity Particle System built-in module dependency is missing.")
        sys.exit(1)

    hook_source = read("Assets/Editor/DIFINDERCloudBuildHooks.cs")
    if "DIFINDERCloudBuildHooks.PreExport" not in hook_source or "IPreprocessBuildWithReport" not in hook_source or "Pre-export method" not in setup_doc:
        print("ERROR: Unity Cloud Build Pre-export hook is not documented.")
        sys.exit(1)

    scene_path = ROOT / "Assets/Scenes/DIFINDER_Arena.unity"
    scene_meta = read("Assets/Scenes/DIFINDER_Arena.unity.meta")
    guid_match = re.search(r"(?m)^guid:\s*([0-9a-f]{32})\s*$", scene_meta)
    build_settings = read("ProjectSettings/EditorBuildSettings.asset")
    if not scene_path.is_file() or guid_match is None:
        print("ERROR: committed DIFINDER_Arena scene or its stable .meta GUID is missing.")
        sys.exit(1)

    scene_guid = guid_match.group(1)
    scene_entry = re.search(
        r"(?m)^\s*- enabled: 1\s+path: Assets/Scenes/DIFINDER_Arena\.unity\s+guid: " + scene_guid + r"\s*$",
        build_settings,
    )
    if scene_entry is None or "m_Scenes: []" in build_settings:
        print("ERROR: DIFINDER_Arena is not enabled and registered in Editor Build Settings.")
        sys.exit(1)

    print("PASS: DIFINDER_Arena.unity is committed with a stable GUID and enabled in Editor Build Settings.")
    print("PASS: Unity Cloud Pre-export hook and WebGL pre-build fallback are present.")
    print("NOTE: Unity Editor compilation, Play Mode, and WebGL player export still require Unity Editor or Build Automation.")
    # Art-pipeline regression checks: generated towers must have distinct weapon rigs,
    # and repeated Cloud Build preparation must not stack pad decorations.
    art_contracts = {
        "Assets/Editor/DIFINDERStylizedAssets.cs": [
            "TurretPivot", "FirePoint", "MachineGunBarrel_", "CryoSpire_",
            "RocketTube_", "LaserLens",
        ],
        "Assets/Editor/DIFINDERWorldBuilder.cs": [
            "DIFINDER_PadArt", "DestroyImmediate(previousArt.gameObject)",
        ],
        "Assets/Editor/DIFINDERProjectBootstrap.cs": [
            "PrefabUtility.LoadPrefabContents(path)",
            "gun.turretPivot = pivot", "rocket.turretPivot = pivot",
            "laser.turretPivot = pivot",
        ],
    }
    art_failures = []
    for relative_path, required_symbols in art_contracts.items():
        source = read(relative_path)
        missing = [symbol for symbol in required_symbols if symbol not in source]
        if missing:
            art_failures.append((relative_path, missing))
    if art_failures:
        print("ERROR: generated art rig contracts failed:")
        for path, missing in art_failures:
            print(f"  {path}: missing {', '.join(missing)}")
        sys.exit(1)
    print("PASS: distinct tower weapon rigs and idempotent build-pad art contracts are present.")

    model_extensions = {".fbx", ".obj", ".blend", ".gltf", ".glb"}
    animation_extensions = {".anim", ".controller"}
    texture_extensions = {".png", ".tga", ".jpg", ".jpeg", ".psd"}
    model_assets = [p for p in scripts.rglob("*") if p.is_file() and p.suffix.lower() in model_extensions]
    animation_assets = [p for p in scripts.rglob("*") if p.is_file() and p.suffix.lower() in animation_extensions]
    texture_assets = [p for p in scripts.rglob("*") if p.is_file() and p.suffix.lower() in texture_extensions]
    missing_art_categories = []
    if not model_assets:
        missing_art_categories.append("imported 3D model assets (FBX/OBJ/GLTF)")
    if not animation_assets:
        missing_art_categories.append("authored animation clips/controllers")
    if not texture_assets:
        missing_art_categories.append("authored texture maps")
    if missing_art_categories:
        print("QUALITY STATUS: NOT PRODUCTION-READY — missing " + "; ".join(missing_art_categories) + ".")
        print("NOTE: current generated primitive geometry is a playable blockout, not a final commercial art pack.")
    else:
        print(f"PASS: found {len(model_assets)} model, {len(animation_assets)} animation, and {len(texture_assets)} texture assets.")

