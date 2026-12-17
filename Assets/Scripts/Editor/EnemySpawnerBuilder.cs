#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class EnemySpawnerBuilder
{
    private const string DataFolder = "Assets/ScriptableObjects/Enemies/RichDistrict/";

    [MenuItem("TimeKnight/Generate Enemies and Spawns")]
    public static void GenerateEnemiesAndSpawns()
    {
        if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects"))
            AssetDatabase.CreateFolder("Assets", "ScriptableObjects");
        if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects/Enemies"))
            AssetDatabase.CreateFolder("Assets/ScriptableObjects", "Enemies");
        if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects/Enemies/RichDistrict"))
            AssetDatabase.CreateFolder("Assets/ScriptableObjects/Enemies", "RichDistrict");

        // 1. Generate EnemyData ScriptableObjects
        var dataSlumNoble = GetOrCreateData("EnemyData_SlumNobleMutant", "Slum-Noble Mutant", EnemyType.Normal, 160, 20, 2f, 3.2f, 7f, 1.6f, 1.8f, 0.1f, 15, 18);
        var dataGatekeeper = GetOrCreateData("EnemyData_DeformedGatekeeper", "Deformed Gatekeeper", EnemyType.Normal, 160, 20, 2.2f, 3.6f, 8f, 2.0f, 1.6f, 0.2f, 15, 18);
        var dataCourier = GetOrCreateData("EnemyData_HunchbackCourier", "Hunchback Courier", EnemyType.Normal, 150, 20, 3.5f, 5.0f, 8f, 1.6f, 1.5f, 0.1f, 15, 18);
        var dataServant = GetOrCreateData("EnemyData_CrazedServant", "Crazed Servant", EnemyType.Normal, 160, 20, 3.0f, 4.5f, 7f, 1.4f, 1.6f, 0.15f, 15, 18);

        var dataExecutioner = GetOrCreateData("EnemyData_ClockworkExecutioner", "Clockwork Executioner", EnemyType.Elite, 700, 40, 1.8f, 2.8f, 9f, 2.2f, 2.2f, 0.9f, 80, 80);
        var dataGuardian = GetOrCreateData("EnemyData_RuinedTempleGuardian", "Ruined Temple Guardian", EnemyType.Elite, 700, 40, 1.5f, 2.5f, 9f, 2.4f, 2.5f, 0.8f, 80, 80, explode: true);
        var dataTaxCollector = GetOrCreateData("EnemyData_GearTaxCollector", "Gear Tax Collector", EnemyType.Elite, 700, 40, 1.8f, 3.0f, 10f, 2.2f, 2.2f, 0.75f, 80, 80);

        AssetDatabase.SaveAssets();

        // 2. Spawn Enemies into SampleScene
        GameObject enemiesRoot = GameObject.Find("Enemies");
        if (enemiesRoot == null)
        {
            enemiesRoot = new GameObject("Enemies");
            Undo.RegisterCreatedObjectUndo(enemiesRoot, "Create Enemies Root");
        }

        // Zone 1 Enemies (Street: X = 0 to 30)
        SpawnEnemy<EnemyBase>("Enemy_SlumNoble_1", enemiesRoot, new Vector3(12f, -1.6f, 0), dataSlumNoble);
        SpawnEnemy<EnemyBase>("Enemy_CrazedServant_1", enemiesRoot, new Vector3(20f, -1.6f, 0), dataServant);

        // Zone 2 Enemies (Manor Gate: X = 30 to 65)
        SpawnEnemy<DeformedGatekeeperAI>("Enemy_Gatekeeper_1", enemiesRoot, new Vector3(38f, -1.6f, 0), dataGatekeeper);
        SpawnEnemy<HunchbackCourierAI>("Enemy_Courier_1", enemiesRoot, new Vector3(48f, -1.6f, 0), dataCourier);
        SpawnEnemy<ClockworkExecutionerAI>("Elite_Executioner_Gate", enemiesRoot, new Vector3(58f, -1.5f, 0), dataExecutioner, isElite: true);

        // Zone 3 Enemies (Manor Interior: X = 65 to 100)
        SpawnEnemy<EnemyBase>("Enemy_SlumNoble_2", enemiesRoot, new Vector3(70f, -1.1f, 0), dataSlumNoble);
        SpawnEnemy<DeformedGatekeeperAI>("Enemy_Gatekeeper_2", enemiesRoot, new Vector3(78f, -1.1f, 0), dataGatekeeper);
        SpawnEnemy<RuinedTempleGuardianAI>("Elite_Guardian_Manor", enemiesRoot, new Vector3(88f, -1.1f, 0), dataGuardian, isElite: true);
        SpawnEnemy<GearTaxCollectorAI>("Elite_TaxCollector_Manor", enemiesRoot, new Vector3(95f, -1.1f, 0), dataTaxCollector, isElite: true);

        EditorUtility.SetDirty(enemiesRoot);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(enemiesRoot.scene);

        Debug.Log("Enemies and Elites generated and placed in Area 04!");
    }

    private static EnemyData GetOrCreateData(string fileName, string name, EnemyType type, int hp, int dmg, float move, float chase, float detect, float atkR, float cooldown, float knockResist, int rMin, int rMax, bool explode = false)
    {
        string path = DataFolder + fileName + ".asset";
        EnemyData asset = AssetDatabase.LoadAssetAtPath<EnemyData>(path);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<EnemyData>();
            AssetDatabase.CreateAsset(asset, path);
        }

        asset.enemyName = name;
        asset.enemyType = type;
        asset.maxHealth = hp;
        asset.attackDamage = dmg;
        asset.moveSpeed = move;
        asset.chaseSpeed = chase;
        asset.detectionRange = detect;
        asset.attackRange = atkR;
        asset.attackCooldown = cooldown;
        asset.knockbackResistance = knockResist;
        asset.rewardFragmentsMin = rMin;
        asset.rewardFragmentsMax = rMax;
        asset.explodeOnDeath = explode;
        EditorUtility.SetDirty(asset);

        return asset;
    }

    private static void SpawnEnemy<T>(string name, GameObject parent, Vector3 pos, EnemyData data, bool isElite = false) where T : EnemyBase
    {
        Transform existing = parent.transform.Find(name);
        GameObject obj;
        if (existing == null)
        {
            obj = new GameObject(name);
            obj.transform.SetParent(parent.transform);
            Undo.RegisterCreatedObjectUndo(obj, $"Create {name}");
        }
        else
        {
            obj = existing.gameObject;
        }

        obj.transform.position = pos;
        obj.tag = "Untagged";

        // Rigidbody2D
        var rb = obj.GetComponent<Rigidbody2D>();
        if (rb == null) rb = obj.AddComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.gravityScale = 1f;

        // BoxCollider2D
        var col = obj.GetComponent<BoxCollider2D>();
        if (col == null) col = obj.AddComponent<BoxCollider2D>();
        col.size = isElite ? new Vector2(1.8f, 2.6f) : new Vector2(1.0f, 2.0f);

        // SpriteRenderer
        var sr = obj.GetComponent<SpriteRenderer>();
        if (sr == null) sr = obj.AddComponent<SpriteRenderer>();
        sr.color = isElite ? new Color(0.9f, 0.3f, 0.3f, 1f) : new Color(0.8f, 0.5f, 0.5f, 1f);
        sr.sortingOrder = 5;

        // HealthSystem
        var health = obj.GetComponent<HealthSystem>();
        if (health == null) health = obj.AddComponent<HealthSystem>();

        // KnockbackSystem
        var knock = obj.GetComponent<KnockbackSystem>();
        if (knock == null) knock = obj.AddComponent<KnockbackSystem>();

        // AI Component
        var ai = obj.GetComponent<T>();
        if (ai == null) ai = obj.AddComponent<T>();

        // Assign data
        SerializedObject so = new SerializedObject(ai);
        so.FindProperty("data").objectReferenceValue = data;
        so.FindProperty("playerLayer").intValue = LayerMask.GetMask("Default", "Player");
        so.ApplyModifiedProperties();
    }
}
#endif
