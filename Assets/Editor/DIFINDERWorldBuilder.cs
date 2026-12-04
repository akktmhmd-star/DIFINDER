using UnityEditor;
using UnityEngine;

/// <summary>
/// Builds the authored, in-game battlefield dressing from real Unity meshes and materials.
/// This is deliberately geometry/material based (not a screenshot, UI mockup, or billboard).
/// </summary>
public static class DIFINDERWorldBuilder
{
    private const string MaterialRoot = "Assets/Resources/DIFINDER/Materials/";
    private static Material terrain, road, roadEdge, foliage, foliageLight, wood, rock, pad, padGlow, water;

    public static void Build(Transform[] route)
    {
        LoadMaterials();
        GameObject rootObject = GameObject.Find("DIFINDER_WorldArt");
        if (rootObject != null) Object.DestroyImmediate(rootObject);
        rootObject = new GameObject("DIFINDER_WorldArt");
        Transform root = rootObject.transform;

        GameObject ground = GameObject.Find("ArenaGround");
        if (ground != null)
        {
            Renderer renderer = ground.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = terrain;
        }

        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.48f, 0.61f, 0.58f);
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 28f;
        RenderSettings.fogEndDistance = 62f;
        RenderSettings.ambientLight = new Color(0.56f, 0.62f, 0.59f);

        BuildRoad(root, route);
        BuildForestEdge(root);
        BuildRockFormations(root);
        StyleBuildPads();
        BuildWaterFeature(root);
        Debug.Log("DIFINDER world art generated: terrain materials, route mesh, forest, rock formations, build pads and water.");
    }

    private static void LoadMaterials()
    {
        terrain = MakeMaterial("World_Terrain", new Color(0.24f, 0.39f, 0.27f), 0f, 0.12f);
        road = MakeMaterial("World_Road", new Color(0.43f, 0.34f, 0.24f), 0f, 0.08f);
        roadEdge = MakeMaterial("World_Road_Edge", new Color(0.20f, 0.25f, 0.23f), 0.05f, 0.2f);
        foliage = MakeMaterial("World_Foliage", new Color(0.12f, 0.30f, 0.20f), 0f, 0.18f);
        foliageLight = MakeMaterial("World_Foliage_Light", new Color(0.30f, 0.48f, 0.25f), 0f, 0.16f);
        wood = MakeMaterial("World_Wood", new Color(0.28f, 0.17f, 0.10f), 0f, 0.12f);
        rock = MakeMaterial("World_Rock", new Color(0.31f, 0.36f, 0.36f), 0.08f, 0.22f);
        pad = MakeMaterial("World_BuildPad", new Color(0.16f, 0.25f, 0.28f), 0.35f, 0.38f);
        padGlow = MakeMaterial("World_BuildPad_Glow", new Color(0.10f, 0.78f, 0.72f), 0.2f, 0.45f);
        water = MakeMaterial("World_Water", new Color(0.08f, 0.36f, 0.43f), 0.55f, 0.72f);
    }

    private static Material MakeMaterial(string name, Color color, float metallic, float smoothness)
    {
        string path = MaterialRoot + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            material = new Material(shader);
            material.name = name;
            AssetDatabase.CreateAsset(material, path);
        }
        material.color = color;
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void BuildRoad(Transform root, Transform[] route)
    {
        if (route == null || route.Length < 2) return;
        CreateRibbon(root, "Road_Edge", route, 2.55f, roadEdge, 0.018f);
        CreateRibbon(root, "Road_Surface", route, 2.20f, road, 0.035f);
        for (int i = 0; i < route.Length; i++)
        {
            Vector3 p = route[i].position;
            CreatePrimitive(root, PrimitiveType.Cylinder, "Road_Marker_" + i,
                new Vector3(p.x, 0.045f, p.z), new Vector3(0.11f, 0.025f, 0.11f), foliageLight);
        }
    }

    private static void CreateRibbon(Transform parent, string name, Transform[] points, float width, Material material, float y)
    {
        int count = points.Length;
        Vector3[] vertices = new Vector3[count * 2];
        Vector2[] uv = new Vector2[count * 2];
        int[] triangles = new int[(count - 1) * 6];
        for (int i = 0; i < count; i++)
        {
            Vector3 previous = points[Mathf.Max(0, i - 1)].position;
            Vector3 next = points[Mathf.Min(count - 1, i + 1)].position;
            Vector3 tangent = (next - previous).normalized;
            Vector3 side = new Vector3(-tangent.z, 0f, tangent.x) * (width * 0.5f);
            Vector3 center = new Vector3(points[i].position.x, y, points[i].position.z);
            vertices[i * 2] = center - side;
            vertices[i * 2 + 1] = center + side;
            uv[i * 2] = new Vector2(0f, i);
            uv[i * 2 + 1] = new Vector2(1f, i);
            if (i < count - 1)
            {
                int t = i * 6;
                int v = i * 2;
                triangles[t] = v; triangles[t + 1] = v + 1; triangles[t + 2] = v + 2;
                triangles[t + 3] = v + 1; triangles[t + 4] = v + 3; triangles[t + 5] = v + 2;
            }
        }
        Mesh mesh = new Mesh();
        mesh.name = name + "_Mesh";
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        GameObject strip = new GameObject(name);
        strip.transform.SetParent(parent, false);
        MeshFilter filter = strip.AddComponent<MeshFilter>();
        filter.sharedMesh = mesh;
        MeshRenderer renderer = strip.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = true;
    }

    private static void BuildForestEdge(Transform root)
    {
        Vector3[] positions =
        {
            new Vector3(-9.0f,0f,-8.0f), new Vector3(-5.8f,0f,-8.8f), new Vector3(-1.0f,0f,-8.7f),
            new Vector3(3.0f,0f,-8.8f), new Vector3(8.0f,0f,-7.6f), new Vector3(9.0f,0f,-3.2f),
            new Vector3(9.0f,0f,1.0f), new Vector3(8.7f,0f,7.5f), new Vector3(3.0f,0f,8.8f),
            new Vector3(-2.0f,0f,8.7f), new Vector3(-7.0f,0f,7.8f), new Vector3(-9.0f,0f,3.8f),
            new Vector3(-9.0f,0f,-1.0f)
        };
        for (int i = 0; i < positions.Length; i++)
        {
            Vector3 p = positions[i];
            float scale = 0.78f + (i % 3) * 0.16f;
            CreatePrimitive(root, PrimitiveType.Cylinder, "Pine_Trunk_" + i,
                p + Vector3.up * (0.58f * scale), new Vector3(0.16f, 0.68f, 0.16f) * scale, wood);
            CreatePrimitive(root, PrimitiveType.Sphere, "Pine_Canopy_" + i,
                p + Vector3.up * (1.55f * scale), new Vector3(0.95f, 1.35f, 0.95f) * scale,
                i % 2 == 0 ? foliage : foliageLight);
            CreatePrimitive(root, PrimitiveType.Sphere, "Pine_Canopy_Top_" + i,
                p + Vector3.up * (2.12f * scale), new Vector3(0.65f, 0.86f, 0.65f) * scale, foliage);
        }
    }

    private static void BuildRockFormations(Transform root)
    {
        Vector3[] positions =
        {
            new Vector3(-9.4f,0f,-5.0f), new Vector3(-9.5f,0f,1.8f), new Vector3(-7.8f,0f,8.8f),
            new Vector3(0.0f,0f,9.3f), new Vector3(7.8f,0f,9.0f), new Vector3(9.4f,0f,4.6f),
            new Vector3(9.5f,0f,-5.8f), new Vector3(5.5f,0f,-9.0f)
        };
        for (int i = 0; i < positions.Length; i++)
        {
            float s = 0.75f + (i % 3) * 0.22f;
            GameObject boulder = CreatePrimitive(root, PrimitiveType.Sphere, "Rock_Outcrop_" + i,
                positions[i] + Vector3.up * (0.34f * s),
                new Vector3(1.25f, 0.78f, 1.05f) * s, rock);
            boulder.transform.rotation = Quaternion.Euler(i * 7f, i * 31f, i * 11f);
        }
    }

    private static void StyleBuildPads()
    {
        GameObject[] nodes = GameObject.FindGameObjectsWithTag("Untagged");
        for (int i = 0; i < nodes.Length; i++)
        {
            GameObject node = nodes[i];
            if (node == null || !node.name.StartsWith("BuildNode_")) continue;

            Renderer renderer = node.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = pad;

            // Cloud Build can run this generator more than once in the same workspace.
            // Keep the art pass idempotent instead of stacking duplicate rings and lights.
            Transform previousArt = node.transform.Find("DIFINDER_PadArt");
            if (previousArt != null)
                Object.DestroyImmediate(previousArt.gameObject);

            GameObject artRoot = new GameObject("DIFINDER_PadArt");
            artRoot.transform.SetParent(node.transform, false);

            CreatePrimitive(artRoot.transform, PrimitiveType.Cylinder, "Pad_Rim",
                new Vector3(0f, 0.40f, 0f), new Vector3(1.12f, 0.035f, 1.12f), padGlow);
            CreatePrimitive(artRoot.transform, PrimitiveType.Cylinder, "Pad_Inset",
                new Vector3(0f, 0.425f, 0f), new Vector3(0.88f, 0.025f, 0.88f), pad);
            for (int corner = 0; corner < 4; corner++)
            {
                float x = corner % 2 == 0 ? -0.43f : 0.43f;
                float z = corner < 2 ? -0.43f : 0.43f;
                CreatePrimitive(artRoot.transform, PrimitiveType.Sphere, "Pad_Light_" + corner,
                    new Vector3(x, 0.46f, z), Vector3.one * 0.09f, padGlow);
            }
        }
    }

    private static void BuildWaterFeature(Transform root)
    {
        GameObject pool = CreatePrimitive(root, PrimitiveType.Cylinder, "Outpost_Water_Basin",
            new Vector3(-7.0f, 0.045f, 5.6f), new Vector3(2.1f, 0.035f, 1.25f), water);
        pool.transform.rotation = Quaternion.Euler(0f, -24f, 0f);
        GameObject rim = CreatePrimitive(root, PrimitiveType.Cylinder, "Outpost_Water_Rim",
            new Vector3(-7.0f, 0.005f, 5.6f), new Vector3(2.28f, 0.06f, 1.42f), rock);
        rim.transform.rotation = Quaternion.Euler(0f, -24f, 0f);
    }

    private static GameObject CreatePrimitive(Transform parent, PrimitiveType type, string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject item = GameObject.CreatePrimitive(type);
        item.name = name;
        item.transform.SetParent(parent, false);
        item.transform.localPosition = position;
        item.transform.localScale = scale;
        Renderer renderer = item.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = material;
        Collider collider = item.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        return item;
    }
}
