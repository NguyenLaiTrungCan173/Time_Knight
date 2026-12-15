#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SewersEnemyBuilder
{
    private const string EnemyDataFolder = "Assets/Settings/EnemyData";
    private const string SewerArtFolder = "Assets/Art/Asset_Cong/Subterranean_Sewers_Sidescroller_64x64_Aseprite/Sewer_monster/";

    [MenuItem("TimeKnight/Build Sewers Enemies")]
    public static void BuildSewersEnemies()
    {
        Scene scene = EditorSceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.isLoaded || scene.name != "SewersDistrictMap")
        {
            throw new InvalidOperationException("Open SewersDistrictMap before building its enemies.");
        }

        if (EditorApplication.isPlaying)
        {
            throw new InvalidOperationException("Stop Play Mode before building Sewers enemies.");
        }

        GameObject root = GameObject.Find("SewersEnemies");
        if (root == null)
        {
            root = new GameObject("SewersEnemies");
            Undo.RegisterCreatedObjectUndo(root, "Create Sewers Enemies");
            SceneManager.MoveGameObjectToScene(root, scene);
        }

        EnemyData pipeRat = CreateEnemyData(
            "SewerEnemyData_PipeRat", "Pipe Rat", EnemyType.Normal,
            90, 12, 2.2f, 4.2f, 8f, 1.3f, 1.3f, 0.1f, 10, 14);
        EnemyData cogSnail = CreateEnemyData(
            "SewerEnemyData_CogSnail", "Cog Snail", EnemyType.Normal,
            150, 16, 1.1f, 1.8f, 7f, 1.5f, 2f, 0.45f, 14, 20);
        EnemyData muckfly = CreateEnemyData(
            "SewerEnemyData_Muckfly", "Muckfly", EnemyType.Normal,
            70, 10, 2.5f, 3.4f, 8f, 1.2f, 1.5f, 0f, 8, 12);
        EnemyData gooSpitter = CreateEnemyData(
            "SewerEnemyData_GooSpitter", "Goo Spitter", EnemyType.Normal,
            125, 18, 1.4f, 2.2f, 8f, 1.6f, 1.8f, 0.2f, 15, 20);
        EnemyData dredger = CreateEnemyData(
            "SewerEnemyData_SunkenDredger", "Sunken Dredger", EnemyType.Boss,
            700, 32, 1.5f, 2.6f, 10f, 2.4f, 1.7f, 0.65f, 80, 100);

        AssetDatabase.SaveAssets();

        Sprite ratSprite = LoadFirstSprite("pipe_rat_move.aseprite");
        Sprite snailSprite = LoadFirstSprite("snail_move.png");
        Sprite muckflySprite = LoadFirstSprite("The-green-bellied-mosquito-hovers-in-place-before-its-abdome-export.png");
        Sprite gooSprite = LoadFirstSprite("The-dark-beetle-like-insect-with-glowing-red-eyes-creeps-for-sheet.png");
        Sprite dredgerSprite = LoadFirstSprite("SewerBoss_attack_3.png");

        int created = 0;
        created += AddEnemy(root, "PipeRat_SEW01_A", pipeRat, ratSprite, new Vector2(18f, 1.7f), new Vector2(0.9f, 0.8f), 0.8f);
        created += AddEnemy(root, "PipeRat_SEW01_B", pipeRat, ratSprite, new Vector2(42f, 1.7f), new Vector2(0.9f, 0.8f), 0.8f);
        created += AddEnemy(root, "CogSnail_SEW01", cogSnail, snailSprite, new Vector2(54f, 1.7f), new Vector2(1.2f, 0.9f), 1f);

        created += AddEnemy(root, "Muckfly_SEW02_A", muckfly, muckflySprite, new Vector2(78f, 4.5f), new Vector2(0.8f, 0.8f), 0.8f, isFlying: true);
        created += AddEnemy(root, "Muckfly_SEW02_B", muckfly, muckflySprite, new Vector2(101f, 5f), new Vector2(0.8f, 0.8f), 0.8f, isFlying: true);
        created += AddEnemy(root, "GooSpitter_SEW02", gooSpitter, gooSprite, new Vector2(126f, 1.7f), new Vector2(1.1f, 1.1f), 1.1f);

        created += AddEnemy(root, "SunkenDredger_SEW03", dredger, dredgerSprite, new Vector2(167f, 1.7f), new Vector2(2.2f, 2.2f), 2.2f, isElite: true);

        created += AddEnemy(root, "PipeRat_SEW04", pipeRat, ratSprite, new Vector2(219f, 1.7f), new Vector2(0.9f, 0.8f), 0.8f);
        created += AddEnemy(root, "GooSpitter_SEW04", gooSpitter, gooSprite, new Vector2(240f, 1.7f), new Vector2(1.1f, 1.1f), 1.1f);

        EditorUtility.SetDirty(root);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene))
        {
            throw new InvalidOperationException("Could not save SewersDistrictMap after building enemies.");
        }

        Debug.Log($"Built {created} Sewers enemies in SewersDistrictMap.");
    }

    private static EnemyData CreateEnemyData(
        string fileName,
        string enemyName,
        EnemyType type,
        int health,
        int damage,
        float moveSpeed,
        float chaseSpeed,
        float detectionRange,
        float attackRange,
        float attackCooldown,
        float knockbackResistance,
        int rewardMin,
        int rewardMax)
    {
        string path = $"{EnemyDataFolder}/{fileName}.asset";
        EnemyData data = AssetDatabase.LoadAssetAtPath<EnemyData>(path);
        if (data == null)
        {
            data = ScriptableObject.CreateInstance<EnemyData>();
            AssetDatabase.CreateAsset(data, path);
        }

        data.enemyName = enemyName;
        data.enemyType = type;
        data.maxHealth = health;
        data.attackDamage = damage;
        data.moveSpeed = moveSpeed;
        data.chaseSpeed = chaseSpeed;
        data.detectionRange = detectionRange;
        data.attackRange = attackRange;
        data.attackCooldown = attackCooldown;
        data.knockbackResistance = knockbackResistance;
        data.rewardFragmentsMin = rewardMin;
        data.rewardFragmentsMax = rewardMax;
        EditorUtility.SetDirty(data);
        return data;
    }

    private static Sprite LoadFirstSprite(string fileName)
    {
        string path = SewerArtFolder + fileName;
        Sprite sprite = AssetDatabase.LoadAllAssetsAtPath(path)
            .OfType<Sprite>()
            .OrderBy(item => item.name, StringComparer.Ordinal)
            .FirstOrDefault();

        if (sprite == null)
        {
            throw new InvalidOperationException($"No imported Sprite found at {path}.");
        }

        return sprite;
    }

    private static int AddEnemy(
        GameObject parent,
        string name,
        EnemyData data,
        Sprite sprite,
        Vector2 position,
        Vector2 colliderSize,
        float visualHeight,
        bool isFlying = false,
        bool isElite = false)
    {
        if (parent.transform.Find(name) != null)
        {
            return 0;
        }

        var enemy = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(enemy, $"Create {name}");
        enemy.transform.SetParent(parent.transform);
        enemy.transform.position = position;

        var body = Undo.AddComponent<Rigidbody2D>(enemy);
        body.freezeRotation = true;
        body.gravityScale = isFlying ? 0f : 1f;

        var collider = Undo.AddComponent<BoxCollider2D>(enemy);
        collider.size = colliderSize;

        var visual = new GameObject("Visual");
        Undo.RegisterCreatedObjectUndo(visual, $"Create {name} Visual");
        visual.transform.SetParent(enemy.transform, false);

        var spriteRenderer = Undo.AddComponent<SpriteRenderer>(visual);
        spriteRenderer.sprite = sprite;
        spriteRenderer.sortingOrder = 5;
        spriteRenderer.color = isElite ? Color.white : new Color(0.9f, 0.95f, 0.88f, 1f);
        float spriteHeight = sprite.bounds.size.y;
        if (spriteHeight <= 0f)
        {
            throw new InvalidOperationException($"Sprite {sprite.name} has no usable height.");
        }
        visual.transform.localScale = Vector3.one * (visualHeight / spriteHeight);

        Undo.AddComponent<HealthSystem>(enemy);
        var knockback = Undo.AddComponent<KnockbackSystem>(enemy);
        var ai = Undo.AddComponent<EnemyBase>(enemy);

        var knockbackSerialized = new SerializedObject(knockback);
        knockbackSerialized.FindProperty("spriteRenderer").objectReferenceValue = spriteRenderer;
        knockbackSerialized.ApplyModifiedProperties();

        var aiSerialized = new SerializedObject(ai);
        aiSerialized.FindProperty("data").objectReferenceValue = data;
        aiSerialized.FindProperty("spriteRenderer").objectReferenceValue = spriteRenderer;
        aiSerialized.FindProperty("playerLayer").intValue = LayerMask.GetMask("Default", "Player");
        aiSerialized.ApplyModifiedProperties();

        return 1;
    }
}
#endif
