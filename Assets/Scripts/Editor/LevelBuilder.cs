#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class LevelBuilder
{
    private const string ParallaxPath = "Assets/Art/rea04_RichDistrict/Asset_Map_KhuNhaGiau/Asset_Map_KhuNhaGiau/Parallax/";

    [MenuItem("TimeKnight/Build Area 04 Level")]
    public static void BuildArea04Level()
    {
        Debug.Log("Starting Area 04 Level Generation...");

        // 1. Get or create Roots
        GameObject envRoot = GetOrCreateRoot("Environment");
        GameObject geoRoot = GetOrCreateRoot("LevelGeometry");
        GameObject itemsRoot = GetOrCreateRoot("LevelInteractables");

        // Set Layer 6 (Ground)
        int groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer == -1) groundLayer = 0;

        // 2. Setup Parallax 5 Layers
        SetupParallax(envRoot);

        // 3. Build Ground Segments (Total length: 150 units, divided into 5 zones)
        // Zone 1: Noble Street (X: -5 to 30)
        CreateGroundSegment(geoRoot, "Ground_Zone1_NobleStreet", new Vector3(12.5f, -2.5f, 0), new Vector2(35f, 1.2f), groundLayer);
        // Zone 2: Manor Gate (X: 30 to 65)
        CreateGroundSegment(geoRoot, "Ground_Zone2_ManorGate", new Vector3(47.5f, -2.5f, 0), new Vector2(35f, 1.2f), groundLayer);
        // Zone 3: Manor Interior (X: 65 to 100)
        CreateGroundSegment(geoRoot, "Ground_Zone3_ManorInterior", new Vector3(82.5f, -2.0f, 0), new Vector2(35f, 1.2f), groundLayer);
        // Zone 4: Boss Arena (X: 100 to 135)
        CreateGroundSegment(geoRoot, "Ground_Zone4_BossArena", new Vector3(117.5f, -2.5f, 0), new Vector2(35f, 1.2f), groundLayer);
        // Zone 5: Sanctuary / Exit (X: 135 to 155)
        CreateGroundSegment(geoRoot, "Ground_Zone5_Sanctuary", new Vector3(145f, -2.0f, 0), new Vector2(20f, 1.2f), groundLayer);

        // 4. Floating Platforms
        // Zone 1 platforms
        CreatePlatform(geoRoot, "Platform_Street_1", new Vector3(8f, 0.5f, 0), new Vector2(4f, 0.5f), groundLayer);
        CreatePlatform(geoRoot, "Platform_Street_2", new Vector3(16f, 2.2f, 0), new Vector2(4.5f, 0.5f), groundLayer);
        CreatePlatform(geoRoot, "Platform_Street_3", new Vector3(24f, 0.8f, 0), new Vector2(4f, 0.5f), groundLayer);

        // Zone 2 platforms (Manor Gate Steps)
        CreatePlatform(geoRoot, "Platform_Gate_1", new Vector3(36f, 1.0f, 0), new Vector2(5f, 0.5f), groundLayer);
        CreatePlatform(geoRoot, "Platform_Gate_2", new Vector3(44f, 2.8f, 0), new Vector2(4f, 0.5f), groundLayer);
        CreatePlatform(geoRoot, "Platform_Gate_3", new Vector3(53f, 1.5f, 0), new Vector2(5f, 0.5f), groundLayer);
        CreatePlatform(geoRoot, "Platform_Gate_4", new Vector3(60f, 3.2f, 0), new Vector2(4.5f, 0.5f), groundLayer);

        // Zone 3 platforms (Manor Interior Balconies)
        CreatePlatform(geoRoot, "Platform_Manor_Balcony1", new Vector3(72f, 1.2f, 0), new Vector2(6f, 0.5f), groundLayer);
        CreatePlatform(geoRoot, "Platform_Manor_Balcony2", new Vector3(82f, 3.0f, 0), new Vector2(7f, 0.5f), groundLayer);
        CreatePlatform(geoRoot, "Platform_Manor_Balcony3", new Vector3(92f, 1.5f, 0), new Vector2(6f, 0.5f), groundLayer);

        // 5. Left & Right Boundaries (Prevent falling off world)
        CreateWall(geoRoot, "Boundary_Left", new Vector3(-6f, 5f, 0), new Vector2(1.5f, 20f));
        CreateWall(geoRoot, "Boundary_Right", new Vector3(156f, 5f, 0), new Vector2(1.5f, 20f));

        // 6. Checkpoints
        CreateCheckpoint(itemsRoot, "Checkpoint_NobleStreet", new Vector3(29f, -1.5f, 0));
        CreateCheckpoint(itemsRoot, "Checkpoint_ManorInterior", new Vector3(98f, -1.0f, 0));

        // 7. Level Exit (Sanctuary)
        CreateLevelExit(itemsRoot, "LevelExit_Gate", new Vector3(150f, -0.8f, 0));

        // 8. Update Camera Bounds
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            var follow = mainCam.GetComponent<CameraFollow>();
            if (follow != null)
            {
                SerializedObject so = new SerializedObject(follow);
                so.FindProperty("useBounds").boolValue = true;
                so.FindProperty("minX").floatValue = 0f;
                so.FindProperty("maxX").floatValue = 150f;
                so.FindProperty("minY").floatValue = -3f;
                so.FindProperty("maxY").floatValue = 8f;
                so.ApplyModifiedProperties();
            }
        }

        // Remove old standalone prototype Ground if still exists
        GameObject oldGround = GameObject.Find("Ground");
        if (oldGround != null && oldGround.transform.parent == null)
        {
            Undo.DestroyObjectImmediate(oldGround);
        }

        EditorUtility.SetDirty(envRoot);
        EditorUtility.SetDirty(geoRoot);
        EditorUtility.SetDirty(itemsRoot);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(mainCam.scene);

        Debug.Log("Area 04 Level Built Successfully! Total length: 150 units, 5 Zones, Parallax configured.");
    }

    private static GameObject GetOrCreateRoot(string name)
    {
        GameObject obj = GameObject.Find(name);
        if (obj == null)
        {
            obj = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(obj, $"Create {name}");
        }
        return obj;
    }

    private static void SetupParallax(GameObject root)
    {
        ParallaxBackground parallax = root.GetComponent<ParallaxBackground>();
        if (parallax == null) parallax = root.AddComponent<ParallaxBackground>();

        string[] fileNames = {
            "01_DeepSkybox_Layer-4.png",
            "02_FarBackground_Layer-3.png",
            "03_MidBackground_Layer-2.png",
            "04_NearBackground_Layer-1.png",
            "05_Foreground_Layer+1.png"
        };

        string[] layerNames = {
            "Layer-4_DeepSkybox",
            "Layer-3_FarBackground",
            "Layer-2_MidBackground",
            "Layer-1_NearBackground",
            "Layer+1_Foreground"
        };

        int[] sortingOrders = { -40, -30, -20, -10, 20 };
        float[] factorsX = { 0.05f, 0.15f, 0.35f, 0.60f, 1.15f };
        float[] factorsY = { 0.02f, 0.05f, 0.10f, 0.15f, 0.20f };

        Transform[] layerTransforms = new Transform[5];

        for (int i = 0; i < 5; i++)
        {
            Transform child = root.transform.Find(layerNames[i]);
            GameObject layerObj;
            if (child == null)
            {
                layerObj = new GameObject(layerNames[i]);
                layerObj.transform.SetParent(root.transform);
                Undo.RegisterCreatedObjectUndo(layerObj, $"Create {layerNames[i]}");
            }
            else
            {
                layerObj = child.gameObject;
            }

            layerObj.transform.position = new Vector3(0f, 2f, 0f);
            layerTransforms[i] = layerObj.transform;

            SpriteRenderer sr = layerObj.GetComponent<SpriteRenderer>();
            if (sr == null) sr = layerObj.AddComponent<SpriteRenderer>();

            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ParallaxPath + fileNames[i]);
            if (sprite != null)
            {
                sr.sprite = sprite;
                sr.sortingOrder = sortingOrders[i];
            }
        }

        // Configure ParallaxBackground properties via SerializedObject
        SerializedObject so = new SerializedObject(parallax);
        so.FindProperty("cameraTransform").objectReferenceValue = Camera.main.transform;
        SerializedProperty layersProp = so.FindProperty("layers");
        layersProp.arraySize = 5;

        for (int i = 0; i < 5; i++)
        {
            SerializedProperty elem = layersProp.GetArrayElementAtIndex(i);
            elem.FindPropertyRelative("layerName").stringValue = layerNames[i];
            elem.FindPropertyRelative("layerTransform").objectReferenceValue = layerTransforms[i];
            elem.FindPropertyRelative("parallaxFactorX").floatValue = factorsX[i];
            elem.FindPropertyRelative("parallaxFactorY").floatValue = factorsY[i];
            elem.FindPropertyRelative("textureWidth").floatValue = 21.5f;
            elem.FindPropertyRelative("infiniteHorizontal").boolValue = true;
        }

        so.ApplyModifiedProperties();
    }

    private static void CreateGroundSegment(GameObject parent, string name, Vector3 pos, Vector2 size, int layer)
    {
        Transform child = parent.transform.Find(name);
        GameObject obj = child != null ? child.gameObject : new GameObject(name);
        obj.transform.SetParent(parent.transform);
        obj.transform.position = pos;
        obj.layer = layer;
        obj.tag = "Ground";

        BoxCollider2D col = obj.GetComponent<BoxCollider2D>();
        if (col == null) col = obj.AddComponent<BoxCollider2D>();
        col.size = size;

        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr == null) sr = obj.AddComponent<SpriteRenderer>();
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = size;
        sr.color = new Color(0.2f, 0.18f, 0.22f, 1f); // Dark gothic stone tone
        sr.sortingOrder = 0;
    }

    private static void CreatePlatform(GameObject parent, string name, Vector3 pos, Vector2 size, int layer)
    {
        Transform child = parent.transform.Find(name);
        GameObject obj = child != null ? child.gameObject : new GameObject(name);
        obj.transform.SetParent(parent.transform);
        obj.transform.position = pos;
        obj.layer = layer;
        obj.tag = "Ground";

        BoxCollider2D col = obj.GetComponent<BoxCollider2D>();
        if (col == null) col = obj.AddComponent<BoxCollider2D>();
        col.size = size;

        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr == null) sr = obj.AddComponent<SpriteRenderer>();
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = size;
        sr.color = new Color(0.35f, 0.3f, 0.38f, 1f); // Elevated manor platform
        sr.sortingOrder = 1;
    }

    private static void CreateWall(GameObject parent, string name, Vector3 pos, Vector2 size)
    {
        Transform child = parent.transform.Find(name);
        GameObject obj = child != null ? child.gameObject : new GameObject(name);
        obj.transform.SetParent(parent.transform);
        obj.transform.position = pos;

        BoxCollider2D col = obj.GetComponent<BoxCollider2D>();
        if (col == null) col = obj.AddComponent<BoxCollider2D>();
        col.size = size;
    }

    private static void CreateCheckpoint(GameObject parent, string name, Vector3 pos)
    {
        Transform child = parent.transform.Find(name);
        GameObject obj = child != null ? child.gameObject : new GameObject(name);
        obj.transform.SetParent(parent.transform);
        obj.transform.position = pos;

        BoxCollider2D col = obj.GetComponent<BoxCollider2D>();
        if (col == null) col = obj.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1.5f, 2.5f);
        col.isTrigger = true;

        if (obj.GetComponent<Checkpoint>() == null)
            obj.AddComponent<Checkpoint>();
    }

    private static void CreateLevelExit(GameObject parent, string name, Vector3 pos)
    {
        Transform child = parent.transform.Find(name);
        GameObject obj = child != null ? child.gameObject : new GameObject(name);
        obj.transform.SetParent(parent.transform);
        obj.transform.position = pos;

        BoxCollider2D col = obj.GetComponent<BoxCollider2D>();
        if (col == null) col = obj.AddComponent<BoxCollider2D>();
        col.size = new Vector2(2.5f, 4f);
        col.isTrigger = true;

        if (obj.GetComponent<LevelExit>() == null)
            obj.AddComponent<LevelExit>();
    }
}
#endif
