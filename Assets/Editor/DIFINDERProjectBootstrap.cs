using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class DIFINDERProjectBootstrap
{
    private const string ScenePath = "Assets/Scenes/DIFINDER_Arena.unity";
    private const string ResourceRoot = "Assets/Resources/DIFINDER";
    private const string EnemyPath = ResourceRoot + "/Enemies/BasicEnemy.prefab";
    private const string BulletPath = ResourceRoot + "/Projectiles/BasicBullet.prefab";
    private const string RocketPath = ResourceRoot + "/Projectiles/BasicRocket.prefab";
    private const string CommandoPath = ResourceRoot + "/Heroes/Commando.prefab";
    private const string SniperPath = ResourceRoot + "/Heroes/Sniper.prefab";

    static DIFINDERProjectBootstrap()
    {
        EditorApplication.delayCall += EnsureStarterScene;
    }

    [MenuItem("Tools/DIFINDER/Generate Starter Arena")]
    public static void GenerateStarterArena()
    {
        EnsureStarterAssets();

        GameObject enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyPath);
        GameObject bulletPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(BulletPath);
        GameObject rocketPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(RocketPath);
        GameObject commandoPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CommandoPath);
        GameObject sniperPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SniperPath);

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "DIFINDER_Arena";

        Light directionalLight = CreateEnvironment();
        Transform[] route = CreateRoute();
        CreateBuildNodes();
        DIFINDERWorldBuilder.Build(route);
        CreateManagers(route, enemyPrefab, commandoPrefab, sniperPrefab, directionalLight);
        CreateCamera();
        CreateQuickControls();

        RegisterBuildScene();

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("DIFINDER starter arena generated. Select the scene and press Play.");
    }

    public static void PrepareForCloudBuild()
    {
        Debug.Log("DIFINDER Cloud Build pre-export: ensuring starter assets and scene.");

        EnsureStarterAssets();
        EnsureStarterSceneContent();
        RefreshWorldArtForCloudBuild();
        RegisterBuildScene();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        SceneAsset sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
        bool registered = false;
        foreach (EditorBuildSettingsScene buildScene in EditorBuildSettings.scenes)
        {
            if (buildScene.enabled && buildScene.path == ScenePath)
            {
                registered = true;
                break;
            }
        }

        if (sceneAsset == null || !registered)
            throw new BuildFailedException("DIFINDER Cloud Build preparation failed: starter arena scene is missing or not enabled in Build Settings.");

        Debug.Log("DIFINDER Cloud Build preparation passed: " + ScenePath);
    }

    private static void RefreshWorldArtForCloudBuild()
    {
        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        bool openedForRefresh = false;
        if (!scene.IsValid() || !scene.isLoaded)
        {
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            openedForRefresh = true;
        }

        Scene previousActiveScene = SceneManager.GetActiveScene();
        SceneManager.SetActiveScene(scene);
        Transform[] route = new Transform[4];
        for (int i = 0; i < route.Length; i++)
        {
            GameObject waypoint = GameObject.Find("Route_Waypoint_" + (i + 1));
            if (waypoint == null)
                throw new BuildFailedException("DIFINDER world-art refresh failed: missing Route_Waypoint_" + (i + 1) + ".");
            route[i] = waypoint.transform;
        }

        DIFINDERWorldBuilder.Build(route);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        if (previousActiveScene.IsValid() && previousActiveScene.isLoaded)
            SceneManager.SetActiveScene(previousActiveScene);
        if (openedForRefresh)
            EditorSceneManager.CloseScene(scene, true);
    }

    private static void EnsureStarterSceneContent()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
        {
            GenerateStarterArena();
            return;
        }

        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        bool openedForInspection = false;
        if (!scene.IsValid() || !scene.isLoaded)
        {
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            openedForInspection = true;
        }

        GameObject[] roots = scene.GetRootGameObjects();
        bool hasSystems = false;
        for (int i = 0; i < roots.Length; i++)
        {
            if (roots[i] != null && roots[i].name == "DIFINDER_Systems")
            {
                hasSystems = true;
                break;
            }
        }

        int rootCount = roots.Length;
        if (openedForInspection)
            EditorSceneManager.CloseScene(scene, true);

        if (hasSystems)
            return;

        // The committed bootstrap scene is intentionally empty; populate it once.
        // Never overwrite a non-empty authored scene that is missing its managers.
        if (rootCount == 0)
        {
            GenerateStarterArena();
            return;
        }

        throw new BuildFailedException(
            "DIFINDER scene validation failed: " + ScenePath +
            " contains authored objects but no DIFINDER_Systems root. Add the game managers or run Tools > DIFINDER > Generate Starter Arena after backing up the scene.");
    }

    private static void EnsureStarterAssets()
    {
        EnsureFolder("Assets/Scenes");
        EnsureFolder(ResourceRoot + "/Enemies");
        EnsureFolder(ResourceRoot + "/Projectiles");
        EnsureFolder(ResourceRoot + "/Towers");
        EnsureFolder(ResourceRoot + "/Heroes");
        EnsureFolder(ResourceRoot + "/Materials");

        GameObject enemy = CreateEnemyPrefab();
        GameObject bullet = CreateBulletPrefab();
        GameObject rocket = CreateRocketPrefab();
        GameObject[] towers = CreateTowerPrefabs(bullet, rocket);
        GameObject commando = CreateHeroPrefab(CommandoPath, "Commando", true);
        GameObject sniper = CreateHeroPrefab(SniperPath, "Sniper", false);

        bool towerComponentsValid = towers != null && towers.Length == 4;
        if (towerComponentsValid)
        {
            towerComponentsValid =
                towers[0].GetComponent<MachineGunTower>() != null &&
                towers[1].GetComponent<IceTower>() != null &&
                towers[2].GetComponent<RocketTower>() != null &&
                towers[3].GetComponent<LaserTower>() != null;
        }

        if (enemy == null || enemy.GetComponent<EnemyHealth>() == null ||
            enemy.GetComponent<EnemyMovement>() == null ||
            bullet == null || bullet.GetComponent<BulletProjectile>() == null ||
            rocket == null || rocket.GetComponent<RocketProjectile>() == null ||
            commando == null || commando.GetComponent<CommandoHero>() == null ||
            sniper == null || sniper.GetComponent<SniperHero>() == null ||
            !towerComponentsValid)
        {
            throw new BuildFailedException(
                "DIFINDER Cloud Build preparation failed: a required prefab is missing its gameplay component. Check BasicEnemy, BasicBullet, BasicRocket, MachineGunTower, IceTower, RocketTower, LaserTower, Commando, and Sniper.");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static void EnsureStarterScene()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            return;

        try
        {
            EnsureStarterSceneContent();
            EnsureBuildSceneIsRegistered();
            AssetDatabase.SaveAssets();
        }
        catch (BuildFailedException exception)
        {
            Debug.LogError(exception.Message);
        }
    }

    private static void EnsureBuildSceneIsRegistered()
    {
        RegisterBuildScene();
    }

    private static void RegisterBuildScene()
    {
        EditorBuildSettingsScene[] current = EditorBuildSettings.scenes;
        for (int i = 0; i < current.Length; i++)
        {
            if (current[i].path != ScenePath)
                continue;

            if (!current[i].enabled)
            {
                current[i] = new EditorBuildSettingsScene(ScenePath, true);
                EditorBuildSettings.scenes = current;
            }
            return;
        }

        var updated = new List<EditorBuildSettingsScene>(current)
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };
        EditorBuildSettings.scenes = updated.ToArray();
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
            return;

        string parent = System.IO.Path.GetDirectoryName(path).Replace("\\", "/");
        string folder = System.IO.Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent))
            EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, folder);
    }

    private static GameObject CreateEnemyPrefab()
    {
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyPath);
        if (existing != null)
            return existing;

        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.name = "BasicEnemy";
        enemy.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
        DIFINDERStylizedAssets.BuildEnemy(enemy);
        EnemyHealth health = enemy.AddComponent<EnemyHealth>();
        health.maxHealth = 100;
        health.goldReward = 15;
        health.energyReward = 5;
        EnemyMovement movement = enemy.AddComponent<EnemyMovement>();
        movement.moveSpeed = 2.2f;
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(enemy, EnemyPath);
        Object.DestroyImmediate(enemy);
        return prefab;
    }

    private static GameObject CreateBulletPrefab()
    {
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(BulletPath);
        if (existing != null)
            return existing;

        GameObject bullet = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bullet.name = "BasicBullet";
        bullet.transform.localScale = Vector3.one;
        DIFINDERStylizedAssets.BuildProjectile(bullet, false);
        Collider collider = bullet.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        bullet.AddComponent<BulletProjectile>();
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(bullet, BulletPath);
        Object.DestroyImmediate(bullet);
        return prefab;
    }

    private static GameObject CreateRocketPrefab()
    {
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(RocketPath);
        if (existing != null)
            return existing;

        GameObject rocket = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        rocket.name = "BasicRocket";
        rocket.transform.localScale = Vector3.one;
        DIFINDERStylizedAssets.BuildProjectile(rocket, true);
        Collider collider = rocket.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        rocket.AddComponent<RocketProjectile>();
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(rocket, RocketPath);
        Object.DestroyImmediate(rocket);
        return prefab;
    }

    private static GameObject CreateHeroPrefab(string path, string heroName, bool isCommando)
    {
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null)
            return existing;

        GameObject hero = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        hero.name = heroName;
        hero.transform.localScale = new Vector3(0.8f, 1f, 0.8f);
        DIFINDERStylizedAssets.BuildHero(hero, !isCommando);

        if (isCommando)
        {
            CommandoHero controller = hero.AddComponent<CommandoHero>();
            controller.heroName = heroName;
            controller.moveSpeed = 6f;
        }
        else
        {
            SniperHero controller = hero.AddComponent<SniperHero>();
            controller.heroName = heroName;
            controller.moveSpeed = 5.5f;
        }

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(hero, path);
        Object.DestroyImmediate(hero);
        return prefab;
    }

    private static GameObject[] CreateTowerPrefabs(GameObject bulletPrefab, GameObject rocketPrefab)
    {
        string[] names = { "MachineGunTower", "IceTower", "RocketTower", "LaserTower" };
        GameObject[] result = new GameObject[names.Length];

        for (int i = 0; i < names.Length; i++)
        {
            string path = ResourceRoot + "/Towers/" + names[i] + ".prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                // Refresh generated art in cached Cloud Build workspaces as well as clean checkouts.
                GameObject prefabContents = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    DIFINDERStylizedAssets.BuildTower(prefabContents, i);
                    Transform pivot = prefabContents.transform.Find("TurretPivot");
                    Transform firePoint = pivot != null ? pivot.Find("FirePoint") : null;
                    if (pivot == null || firePoint == null)
                        throw new BuildFailedException("DIFINDER tower visual rig is incomplete: " + names[i]);

                    if (i == 0)
                    {
                        MachineGunTower gun = prefabContents.GetComponent<MachineGunTower>();
                        if (gun == null) throw new BuildFailedException("MachineGunTower component is missing.");
                        gun.turretPivot = pivot;
                        gun.firePoint = firePoint;
                        gun.bulletPrefab = bulletPrefab;
                    }
                    else if (i == 1)
                    {
                        if (prefabContents.GetComponent<IceTower>() == null)
                            throw new BuildFailedException("IceTower component is missing.");
                    }
                    else if (i == 2)
                    {
                        RocketTower rocket = prefabContents.GetComponent<RocketTower>();
                        if (rocket == null) throw new BuildFailedException("RocketTower component is missing.");
                        rocket.turretPivot = pivot;
                        rocket.launchPoint = firePoint;
                        rocket.rocketPrefab = rocketPrefab;
                    }
                    else
                    {
                        LaserTower laser = prefabContents.GetComponent<LaserTower>();
                        if (laser == null) throw new BuildFailedException("LaserTower component is missing.");
                        laser.turretPivot = pivot;
                        laser.firePoint = firePoint;
                        LineRenderer line = prefabContents.GetComponent<LineRenderer>();
                        if (line == null) line = prefabContents.AddComponent<LineRenderer>();
                        line.positionCount = 2;
                        line.enabled = false;
                        laser.laserLine = line;
                    }

                    PrefabUtility.SaveAsPrefabAsset(prefabContents, path);
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(prefabContents);
                }

                result[i] = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                continue;
            }

            GameObject towerObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            towerObject.name = names[i];
            towerObject.transform.localScale = Vector3.one;
            DIFINDERStylizedAssets.BuildTower(towerObject, i);
            Tower tower = towerObject.AddComponent<Tower>();
            tower.towerName = names[i];
            tower.baseCost = i == 0 ? 100 : (i == 1 ? 140 : (i == 2 ? 180 : 220));
            tower.range = i == 0 ? 9f : 8f;
            tower.damage = i == 0 ? 18 : (i == 1 ? 10 : (i == 2 ? 45 : 8));
            tower.fireRate = i == 0 ? 2.5f : (i == 1 ? 1.2f : (i == 2 ? 0.7f : 4f));

            Transform pivotTransform = towerObject.transform.Find("TurretPivot");
            if (pivotTransform == null)
                throw new BuildFailedException("DIFINDER tower visual rig is missing TurretPivot: " + names[i]);
            Transform firePointTransform = pivotTransform.Find("FirePoint");
            if (firePointTransform == null)
                throw new BuildFailedException("DIFINDER tower visual rig is missing FirePoint: " + names[i]);

            if (i == 0)
            {
                MachineGunTower gun = towerObject.AddComponent<MachineGunTower>();
                gun.turretPivot = pivotTransform;
                gun.firePoint = firePointTransform;
                gun.bulletPrefab = bulletPrefab;
            }
            else if (i == 1)
            {
                IceTower ice = towerObject.AddComponent<IceTower>();
                ice.baseSlowPercent = 0.4f;
            }
            else if (i == 2)
            {
                RocketTower rocket = towerObject.AddComponent<RocketTower>();
                rocket.turretPivot = pivotTransform;
                rocket.launchPoint = firePointTransform;
                rocket.rocketPrefab = rocketPrefab;
            }
            else
            {
                LaserTower laser = towerObject.AddComponent<LaserTower>();
                laser.turretPivot = pivotTransform;
                laser.firePoint = firePointTransform;
                LineRenderer line = towerObject.AddComponent<LineRenderer>();
                line.positionCount = 2;
                line.enabled = false;
                laser.laserLine = line;
            }

            result[i] = PrefabUtility.SaveAsPrefabAsset(towerObject, path);
            Object.DestroyImmediate(towerObject);
        }

        return result;
    }

    private static Light CreateEnvironment()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "ArenaGround";
        ground.transform.position = new Vector3(0f, -0.1f, 0f);
        ground.transform.localScale = new Vector3(2f, 1f, 2f);

        GameObject lightObject = new GameObject("Directional Light");
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        return light;
    }

    private static Transform[] CreateRoute()
    {
        Vector3[] positions =
        {
            new Vector3(-8f, 0.8f, -5f),
            new Vector3(-2f, 0.8f, -5f),
            new Vector3(-2f, 0.8f, 4f),
            new Vector3(5f, 0.8f, 4f)
        };

        Transform[] points = new Transform[positions.Length];
        for (int i = 0; i < positions.Length; i++)
        {
            GameObject point = new GameObject("Route_Waypoint_" + (i + 1));
            point.transform.position = positions[i];
            points[i] = point.transform;
        }
        return points;
    }

    private static void CreateBuildNodes()
    {
        Vector3[] positions =
        {
            new Vector3(-5f, 0.55f, -1.5f),
            new Vector3(-5f, 0.55f, 2f),
            new Vector3(1f, 0.55f, -2f),
            new Vector3(2f, 0.55f, 6f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject node = GameObject.CreatePrimitive(PrimitiveType.Cube);
            node.name = "BuildNode_" + (i + 1);
            node.transform.position = positions[i];
            node.transform.localScale = new Vector3(1.2f, 0.5f, 1.2f);
            BuildNode buildNode = node.AddComponent<BuildNode>();
            // Place tower bottoms at the top surface of the build platform.
            buildNode.buildOffset = new Vector3(0f, 0.525f, 0f);
        }

        GameObject baseObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
        baseObject.name = "FortressBase";
        baseObject.transform.position = new Vector3(5f, 0.8f, 4f);
        baseObject.transform.localScale = new Vector3(2f, 1.6f, 2f);
        DIFINDERStylizedAssets.BuildFortress(baseObject);
    }

    private static void CreateManagers(Transform[] route, GameObject enemyPrefab, GameObject commandoPrefab, GameObject sniperPrefab, Light directionalLight)
    {
        GameObject systems = new GameObject("DIFINDER_Systems");
        systems.AddComponent<GameManager>();
        systems.AddComponent<ObjectPool>();
        systems.AddComponent<BuildManager>();
        systems.AddComponent<SaveSystem>();
        systems.AddComponent<ResearchManager>();
        systems.AddComponent<CampaignDirector>();

        LevelManager levelManager = systems.AddComponent<LevelManager>();
        SerializedObject levelSerialized = new SerializedObject(levelManager);
        levelSerialized.FindProperty("currentLevelIndex").intValue = 1;
        levelSerialized.FindProperty("directionalLight").objectReferenceValue = directionalLight;
        SerializedProperty levelEntries = levelSerialized.FindProperty("levels");
        string[] campaignTitles =
        {
            "Broken Perimeter", "The Lost Survey Team", "Ashes at Orchard Nine",
            "Red Dust Convoy", "Water for Kharon", "The Refinery Choice",
            "Whiteout Protocol", "No One Left in the Snow", "The Old Security Oath",
            "Nima's Route", "The Quiet Choir", "The Last Song", "Sera's Ledger",
            "The Shattered Moon", "A Crown of Echoes", "The Last Evacuation",
            "Beacon Reborn", "The Signal Beyond"
        };
        EnvironmentTheme[] campaignThemes =
        {
            EnvironmentTheme.Forest, EnvironmentTheme.Forest, EnvironmentTheme.Forest,
            EnvironmentTheme.Desert, EnvironmentTheme.Desert, EnvironmentTheme.Desert,
            EnvironmentTheme.SnowBase, EnvironmentTheme.SnowBase, EnvironmentTheme.SnowBase,
            EnvironmentTheme.Desert, EnvironmentTheme.AlienPlanet, EnvironmentTheme.AlienPlanet,
            EnvironmentTheme.AlienPlanet, EnvironmentTheme.AlienPlanet, EnvironmentTheme.AlienPlanet,
            EnvironmentTheme.Forest, EnvironmentTheme.AlienPlanet, EnvironmentTheme.AlienPlanet
        };
        levelEntries.arraySize = campaignTitles.Length;
        for (int levelIndex = 0; levelIndex < campaignTitles.Length; levelIndex++)
        {
            SerializedProperty entry = levelEntries.GetArrayElementAtIndex(levelIndex);
            entry.FindPropertyRelative("levelIndex").intValue = levelIndex + 1;
            entry.FindPropertyRelative("levelTitle").stringValue = campaignTitles[levelIndex];
            entry.FindPropertyRelative("sceneName").stringValue = "DIFINDER_Arena";
            entry.FindPropertyRelative("theme").enumValueIndex = (int)campaignThemes[levelIndex];
            entry.FindPropertyRelative("startingGold").intValue = 500 + (levelIndex * 35);
            entry.FindPropertyRelative("startingBaseHealth").intValue = 20 + Mathf.Min(10, levelIndex / 2);
            entry.FindPropertyRelative("researchPointsReward").intValue = 1 + (levelIndex / 3);
        }
        levelSerialized.ApplyModifiedPropertiesWithoutUndo();

        GameObject heroSpawnObject = new GameObject("HeroSpawnPoint");
        heroSpawnObject.transform.position = new Vector3(0f, 0.8f, -8f);
        HeroSpawner heroSpawner = systems.AddComponent<HeroSpawner>();
        SerializedObject heroSerialized = new SerializedObject(heroSpawner);
        heroSerialized.FindProperty("commandoPrefab").objectReferenceValue = commandoPrefab;
        heroSerialized.FindProperty("sniperPrefab").objectReferenceValue = sniperPrefab;
        heroSerialized.FindProperty("spawnPoint").objectReferenceValue = heroSpawnObject.transform;
        heroSerialized.ApplyModifiedPropertiesWithoutUndo();

        WaveManager wave = systems.AddComponent<WaveManager>();
        SerializedObject serialized = new SerializedObject(wave);
        serialized.FindProperty("routeWaypoints").arraySize = route.Length;
        for (int i = 0; i < route.Length; i++)
            serialized.FindProperty("routeWaypoints").GetArrayElementAtIndex(i).objectReferenceValue = route[i];

        SerializedProperty waves = serialized.FindProperty("waves");
        waves.arraySize = 3;
        for (int w = 0; w < waves.arraySize; w++)
        {
            SerializedProperty waveEntry = waves.GetArrayElementAtIndex(w);
            waveEntry.FindPropertyRelative("waveTitle").stringValue = "Wave " + (w + 1);
            SerializedProperty groups = waveEntry.FindPropertyRelative("groups");
            groups.arraySize = 1;
            SerializedProperty group = groups.GetArrayElementAtIndex(0);
            group.FindPropertyRelative("enemyPrefab").objectReferenceValue = enemyPrefab;
            group.FindPropertyRelative("count").intValue = 4 + w * 2;
            group.FindPropertyRelative("spawnInterval").floatValue = 1.1f;
            group.FindPropertyRelative("delayBeforeGroup").floatValue = 0f;
        }
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void CreateCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(-12f, 18f, -16f);
        cameraObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 12f;
        cameraObject.AddComponent<AudioListener>();
        IsometricCameraController controller = cameraObject.AddComponent<IsometricCameraController>();
        controller.yawAngle = 37f;
        controller.pitchAngle = 42f;
        controller.ApplyIsometricRotation();
    }

    private static void CreateQuickControls()
    {
        GameObject controls = new GameObject("DIFINDER_QuickControls");
        controls.AddComponent<DIFINDERQuickControls>();
        controls.AddComponent<CampaignProgressUI>();
    }
}
