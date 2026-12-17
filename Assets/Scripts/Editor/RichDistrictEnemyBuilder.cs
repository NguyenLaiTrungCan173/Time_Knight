#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class RichDistrictEnemyBuilder
{
    private const string ExtractedDir = "Assets/Art/Characters/Enemies/RichDistrict/Extracted/";
    private const string AnimRoot = "Assets/Animations/Enemies/RichDistrict/";
    private const string DataRoot = "Assets/ScriptableObjects/Enemies/RichDistrict/";
    private const string PrefabRoot = "Assets/Prefabs/Enemies/RichDistrict/";

    [MenuItem("TimeKnight/Build All Enemies & Boss")]
    public static void BuildAll()
    {
        EnsureFolder("Assets/Animations", "Enemies");
        EnsureFolder("Assets/Animations/Enemies", "RichDistrict");
        EnsureFolder("Assets", "ScriptableObjects");
        EnsureFolder("Assets/ScriptableObjects", "Enemies");
        EnsureFolder("Assets/ScriptableObjects/Enemies", "RichDistrict");
        EnsureFolder("Assets", "Prefabs");
        EnsureFolder("Assets/Prefabs", "Enemies");
        EnsureFolder("Assets/Prefabs/Enemies", "RichDistrict");

        // Ensure extracted sprites exist
        if (AssetDatabase.LoadAssetAtPath<Texture2D>(ExtractedDir + "BossBaron_Sheet.png") == null)
        {
            EnemySpriteExtractor.ExtractAll();
        }

        // Load VFX sprites
        Sprite gearSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ExtractedDir + "VFX_Gear.png");
        Sprite waveSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ExtractedDir + "VFX_Wave.png");
        Sprite firePillarSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ExtractedDir + "VFX_FirePillar.png");
        Sprite laserSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ExtractedDir + "VFX_Laser.png");
        Sprite memoryFragSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ExtractedDir + "VFX_MemoryFragment.png");

        // 1. Build Animator Controllers
        var ctrlNoble1 = BuildStandardEnemyController("Noble1", ExtractedDir + "Noble1_Sheet.png",
            new[] { "idle_0" },
            new[] { "walk_0", "walk_1", "walk_2", "walk_3" },
            new[] { "attack_0", "attack_1", "attack_2", "attack_3", "attack_4", "attack_5" },
            new[] { "hurt_0", "hurt_1", "hurt_2", "hurt_3" },
            new[] { "dead_0", "dead_1", "dead_2", "dead_3", "dead_4" },
            attackFps: 11f);

        var ctrlNoble2 = BuildStandardEnemyController("Noble2", ExtractedDir + "Noble2_Sheet.png",
            new[] { "idle_0", "idle_1" },
            new[] { "walk_0", "walk_1", "walk_2", "walk_3" },
            new[] { "attack_0", "attack_1", "attack_2", "attack_3", "attack_4" },
            new[] { "hurt_0", "hurt_1", "hurt_2", "hurt_3" },
            new[] { "dead_0", "dead_1", "dead_2" },
            attackFps: 11f);

        var ctrlServant = BuildStandardEnemyController("CrazedServant", ExtractedDir + "CrazedServant_Sheet.png",
            new[] { "idle_0" },
            new[] { "walk_0", "walk_1", "walk_2" },
            new[] { "attack_0", "attack_1", "attack_2", "attack_3", "attack_4", "attack_5", "attack_6", "attack_7" },
            new[] { "hurt_0" },
            new[] { "dead_0", "dead_1", "dead_2", "dead_3", "dead_4" },
            attackFps: 12f);

        var ctrlButcher = BuildStandardEnemyController("ButcherElite", ExtractedDir + "ButcherElite_Sheet.png",
            new[] { "idle_0" },
            new[] { "walk_0", "walk_1", "walk_2", "walk_3" },
            new[] { "attack_0", "attack_1", "attack_2", "attack_3", "attack_4" },
            new[] { "hurt_0", "hurt_1", "hurt_2", "hurt_3" },
            new[] { "dead_0", "dead_1", "dead_2", "dead_3", "dead_4" },
            attackFps: 9f);

        var ctrlBoss = BuildBossController();

        // 2. Create EnemyData ScriptableObjects matching user table
        var dataNoble1 = CreateOrUpdateEnemyData(
            "EnemyData_ClockworkNoble1", "Quý tộc cơ khí 1", EnemyType.Normal,
            hp: 160, dmg: 1, moveSpeed: 2.2f, chaseSpeed: 3.4f, detectRange: 8f, atkRange: 1.85f,
            cooldown: 1.6f, knockResist: 0.15f, rewardMin: 25, rewardMax: 25, explode: false, expDmg: 0);

        var dataNoble2 = CreateOrUpdateEnemyData(
            "EnemyData_ClockworkNoble2", "Quý tộc cơ khí 2", EnemyType.Normal,
            hp: 180, dmg: 1, moveSpeed: 2.3f, chaseSpeed: 3.8f, detectRange: 9f, atkRange: 4.0f,
            cooldown: 2.0f, knockResist: 0.25f, rewardMin: 30, rewardMax: 30, explode: false, expDmg: 0);

        var dataServant = CreateOrUpdateEnemyData(
            "EnemyData_CrazedServant", "Kẻ hầu cận điên cuồng", EnemyType.Normal,
            hp: 160, dmg: 1, moveSpeed: 2.8f, chaseSpeed: 4.3f, detectRange: 8.5f, atkRange: 1.9f,
            cooldown: 1.75f, knockResist: 0.1f, rewardMin: 25, rewardMax: 25, explode: false, expDmg: 0);

        var dataButcher = CreateOrUpdateEnemyData(
            "EnemyData_ButcherNobleElite", "Quý tộc đồ tể", EnemyType.Elite,
            hp: 700, dmg: 2, moveSpeed: 1.8f, chaseSpeed: 2.9f, detectRange: 10.5f, atkRange: 4.5f,
            cooldown: 2.2f, knockResist: 0.85f, rewardMin: 120, rewardMax: 120, explode: false, expDmg: 2);

        var dataBoss = CreateOrUpdateEnemyData(
            "EnemyData_BaronVonTempoBoss", "Đức ông quý tộc", EnemyType.Boss,
            hp: 3200, dmg: 2, moveSpeed: 2.8f, chaseSpeed: 4.2f, detectRange: 13f, atkRange: 3.5f,
            cooldown: 1.4f, knockResist: 1.0f, rewardMin: 1000, rewardMax: 1000, explode: false, expDmg: 0);

        AssetDatabase.SaveAssets();

        // 3. Build Prefabs
        var prefabNoble1 = BuildEnemyPrefab<ClockworkNoble1AI>(
            "Enemy_ClockworkNoble1", ExtractedDir + "Noble1_Sheet.png", "idle_0",
            ctrlNoble1, dataNoble1, new Vector2(0.95f, 1.90f), new Vector2(0f, -0.21f), new Vector3(1.1f, -0.1f, 0f));

        var prefabNoble2 = BuildEnemyPrefab<ClockworkNoble2AI>(
            "Enemy_ClockworkNoble2", ExtractedDir + "Noble2_Sheet.png", "idle_0",
            ctrlNoble2, dataNoble2, new Vector2(1.0f, 2.05f), new Vector2(0f, -0.14f), new Vector3(1.25f, -0.1f, 0f));

        var prefabServant = BuildEnemyPrefab<CrazedServantAI>(
            "Enemy_CrazedServant", ExtractedDir + "CrazedServant_Sheet.png", "idle_0",
            ctrlServant, dataServant, new Vector2(0.9f, 1.80f), new Vector2(0f, -0.28f), new Vector3(1.0f, -0.2f, 0f));

        var prefabButcher = BuildEnemyPrefab<ButcherNobleEliteAI>(
            "Elite_ButcherNoble", ExtractedDir + "ButcherElite_Sheet.png", "idle_0",
            ctrlButcher, dataButcher, new Vector2(1.55f, 2.85f), new Vector2(0f, -0.46f), new Vector3(1.5f, -0.4f, 0f),
            ai =>
            {
                var so = new SerializedObject(ai);
                so.FindProperty("shockwaveSprite").objectReferenceValue = waveSprite;
                so.FindProperty("gearSprite").objectReferenceValue = gearSprite;
                so.ApplyModifiedProperties();
            });

        var prefabBoss = BuildBossPrefab(
            "Boss_BaronVonTempo", ExtractedDir + "BossBaron_Sheet.png", "p1_idle_0",
            ctrlBoss, dataBoss, new Vector2(1.35f, 2.50f), new Vector2(0f, -0.38f),
            waveSprite, gearSprite, laserSprite, firePillarSprite, memoryFragSprite);

        AssetDatabase.SaveAssets();

        // 4. Spawn into active RichDistrictMap scene
        var scene = EditorSceneManager.GetActiveScene();
        if (scene.IsValid() && scene.isLoaded)
        {
            GameObject enemiesRoot = GameObject.Find("Enemies");
            if (enemiesRoot == null)
            {
                enemiesRoot = new GameObject("Enemies");
                Undo.RegisterCreatedObjectUndo(enemiesRoot, "Create Enemies Root");
            }
            else
            {
                for (int i = enemiesRoot.transform.childCount - 1; i >= 0; i--)
                    Undo.DestroyObjectImmediate(enemiesRoot.transform.GetChild(i).gameObject);
            }

            InstantiateUnder(prefabNoble1, "Enemy_QuýTộcCơKhí1_1", enemiesRoot.transform, new Vector3(22f, 1.2f, 0f));
            InstantiateUnder(prefabNoble2, "Enemy_QuýTộcCơKhí2_1", enemiesRoot.transform, new Vector3(38f, 1.2f, 0f));
            InstantiateUnder(prefabServant, "Enemy_KẻHầuCậnĐiênCuồng_1", enemiesRoot.transform, new Vector3(54f, 1.2f, 0f));
            InstantiateUnder(prefabNoble1, "Enemy_QuýTộcCơKhí1_2", enemiesRoot.transform, new Vector3(72f, 1.2f, 0f));
            InstantiateUnder(prefabNoble2, "Enemy_QuýTộcCơKhí2_2", enemiesRoot.transform, new Vector3(88f, 1.2f, 0f));
            InstantiateUnder(prefabButcher, "Elite_QuýTộcĐồTể", enemiesRoot.transform, new Vector3(104f, 1.9f, 0f));
            InstantiateUnder(prefabBoss, "Boss_ĐứcÔngQuýTộc", enemiesRoot.transform, new Vector3(150f, 1.7f, 0f));

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        Debug.Log("All 5 Area 04 enemies & Boss (animations, data, prefabs, scene spawns) built successfully!");
    }

    private static void InstantiateUnder(GameObject prefab, string instanceName, Transform parent, Vector3 pos)
    {
        var inst = PrefabUtility.InstantiatePrefab(prefab, parent) as GameObject;
        if (inst != null)
        {
            inst.name = instanceName;
            inst.transform.position = pos;
            Undo.RegisterCreatedObjectUndo(inst, "Spawn " + instanceName);
        }
    }

    private static AnimatorController BuildStandardEnemyController(
        string key,
        string sheetPath,
        string[] idleFrames,
        string[] walkFrames,
        string[] attackFrames,
        string[] hurtFrames,
        string[] deadFrames,
        float attackFps = 10f)
    {
        string folder = AnimRoot + key + "/";
        EnsureFolder(AnimRoot.TrimEnd('/'), key);

        var spriteMap = LoadSpriteMap(sheetPath);
        AnimationClip cIdle = CreateClip(folder + key + "_Idle.anim", ResolveSprites(spriteMap, idleFrames), 6f, true);
        AnimationClip cWalk = CreateClip(folder + key + "_Walk.anim", ResolveSprites(spriteMap, walkFrames), 8f, true);
        AnimationClip cAtk = CreateClip(folder + key + "_Attack.anim", ResolveSprites(spriteMap, attackFrames), attackFps, false);
        AnimationClip cHurt = CreateClip(folder + key + "_Hurt.anim", ResolveSprites(spriteMap, hurtFrames), 10f, false);
        AnimationClip cDead = CreateClip(folder + key + "_Dead.anim", ResolveSprites(spriteMap, deadFrames), 8f, false);

        string ctrlPath = folder + key + "_Controller.controller";
        if (AssetDatabase.LoadMainAssetAtPath(ctrlPath) != null)
            AssetDatabase.DeleteAsset(ctrlPath);

        AnimatorController ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        ctrl.AddParameter("MoveSpeed", AnimatorControllerParameterType.Float);
        ctrl.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("Hurt", AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("Dead", AnimatorControllerParameterType.Bool);

        AnimatorStateMachine sm = ctrl.layers[0].stateMachine;
        AnimatorState sIdle = AddState(sm, "Idle", cIdle, true);
        AnimatorState sWalk = AddState(sm, "Walk", cWalk);
        AnimatorState sAtk = AddState(sm, "Attack", cAtk);
        AnimatorState sHurt = AddState(sm, "Hurt", cHurt);
        AnimatorState sDead = AddState(sm, "Dead", cDead);

        AddCondTrans(sIdle, sWalk, AnimatorConditionMode.Greater, 0.1f, "MoveSpeed");
        AddCondTrans(sWalk, sIdle, AnimatorConditionMode.Less, 0.1f, "MoveSpeed");

        AddAnyTrigger(sm, sAtk, "Attack");
        AddAnyTrigger(sm, sHurt, "Hurt");

        var toDead = sm.AddAnyStateTransition(sDead);
        toDead.hasExitTime = false;
        toDead.duration = 0f;
        toDead.canTransitionToSelf = false;
        toDead.AddCondition(AnimatorConditionMode.If, 0, "Dead");

        AddExitTrans(sAtk, sIdle);
        AddExitTrans(sHurt, sIdle);

        EditorUtility.SetDirty(ctrl);
        return ctrl;
    }

    private static AnimatorController BuildBossController()
    {
        const string key = "BossBaron";
        string folder = AnimRoot + key + "/";
        EnsureFolder(AnimRoot.TrimEnd('/'), key);

        var map = LoadSpriteMap(ExtractedDir + "BossBaron_Sheet.png");

        var cP1Idle = CreateClip(folder + "Boss_P1_Idle.anim", ResolveSprites(map, new[] { "p1_idle_0" }), 6f, true);
        var cP1Walk = CreateClip(folder + "Boss_P1_Walk.anim", ResolveSprites(map, new[] { "p1_walk_0", "p1_walk_1", "p1_walk_2", "p1_walk_3", "p1_walk_4", "p1_walk_5" }), 9f, true);
        var cP1Atk = CreateClip(folder + "Boss_P1_Attack.anim", ResolveSprites(map, new[] { "p1_attack_0", "p1_attack_1", "p1_attack_2", "p1_attack_3", "p1_attack_4", "p1_attack_5" }), 12f, false);
        var cP1Skill = CreateClip(folder + "Boss_P1_Skill.anim", ResolveSprites(map, new[] { "p1_skill_0", "p1_skill_1", "p1_skill_2", "p1_skill_3", "p1_skill_4", "p1_skill_5", "p1_skill_6", "p1_skill_7", "p1_skill_8" }), 11f, false);
        var cP1Hurt = CreateClip(folder + "Boss_P1_Hurt.anim", ResolveSprites(map, new[] { "p1_hurt_0", "p1_hurt_1", "p1_hurt_2", "p1_hurt_3" }), 10f, false);

        var cTrans = CreateClip(folder + "Boss_P2_Transform.anim", ResolveSprites(map, new[] { "p2_trans_0", "p2_trans_1", "p2_trans_2", "p2_trans_3", "p2_trans_4", "p2_trans_5" }), 7f, false);
        var cP2Idle = CreateClip(folder + "Boss_P2_Idle.anim", ResolveSprites(map, new[] { "p2_idle_0" }), 6f, true);
        var cP2Atk = CreateClip(folder + "Boss_P2_Attack.anim", ResolveSprites(map, new[] { "p2_attack_0", "p2_attack_1", "p2_attack_2", "p2_attack_3", "p2_attack_4", "p2_attack_5" }), 14f, false);
        var cP2Fire = CreateClip(folder + "Boss_P2_SkillFire.anim", ResolveSprites(map, new[] { "p2_skill_0", "p2_skill_1", "p2_skill_2" }), 7f, false);
        var cP2Gears = CreateClip(folder + "Boss_P2_SkillGears.anim", ResolveSprites(map, new[] { "p2_skill_3", "p2_skill_4", "p2_skill_5" }), 7f, false);
        var cP2Laser = CreateClip(folder + "Boss_P2_SkillLaser.anim", ResolveSprites(map, new[] { "p2_skill_6", "p2_skill_7" }), 5f, false);
        var cP2Hurt = CreateClip(folder + "Boss_P2_Hurt.anim", ResolveSprites(map, new[] { "p2_hurt_0", "p2_hurt_1", "p2_hurt_2", "p2_hurt_3" }), 10f, false);
        var cDead = CreateClip(folder + "Boss_Dead.anim", ResolveSprites(map, new[] { "dead_0", "dead_1", "dead_2", "dead_3", "dead_4", "dead_5", "dead_6", "dead_7", "dead_8" }), 8f, false);

        string ctrlPath = folder + "BossBaron_Controller.controller";
        if (AssetDatabase.LoadMainAssetAtPath(ctrlPath) != null)
            AssetDatabase.DeleteAsset(ctrlPath);

        AnimatorController ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        ctrl.AddParameter("MoveSpeed", AnimatorControllerParameterType.Float);
        ctrl.AddParameter("IsPhase2", AnimatorControllerParameterType.Bool);
        ctrl.AddParameter("P1Attack", AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("P1Skill", AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("Transform", AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("P2Attack", AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("P2SkillFire", AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("P2SkillGears", AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("P2SkillLaser", AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("Hurt", AnimatorControllerParameterType.Trigger);
        ctrl.AddParameter("Dead", AnimatorControllerParameterType.Bool);

        AnimatorStateMachine sm = ctrl.layers[0].stateMachine;
        var sP1Idle = AddState(sm, "P1_Idle", cP1Idle, true);
        var sP1Walk = AddState(sm, "P1_Walk", cP1Walk);
        var sP1Atk = AddState(sm, "P1_Attack", cP1Atk);
        var sP1Skill = AddState(sm, "P1_Skill", cP1Skill);
        var sP1Hurt = AddState(sm, "P1_Hurt", cP1Hurt);

        var sTrans = AddState(sm, "P2_Transform", cTrans);
        var sP2Idle = AddState(sm, "P2_Idle", cP2Idle);
        var sP2Atk = AddState(sm, "P2_Attack", cP2Atk);
        var sP2Fire = AddState(sm, "P2_SkillFire", cP2Fire);
        var sP2Gears = AddState(sm, "P2_SkillGears", cP2Gears);
        var sP2Laser = AddState(sm, "P2_SkillLaser", cP2Laser);
        var sP2Hurt = AddState(sm, "P2_Hurt", cP2Hurt);
        var sDead = AddState(sm, "Dead", cDead);

        AddCondTrans(sP1Idle, sP1Walk, AnimatorConditionMode.Greater, 0.1f, "MoveSpeed");
        AddCondTrans(sP1Walk, sP1Idle, AnimatorConditionMode.Less, 0.1f, "MoveSpeed");

        // Switch P1 Idle -> P2 Idle if IsPhase2
        var p1ToP2 = sP1Idle.AddTransition(sP2Idle);
        p1ToP2.hasExitTime = false;
        p1ToP2.duration = 0f;
        p1ToP2.AddCondition(AnimatorConditionMode.If, 0, "IsPhase2");

        AddAnyTrigger(sm, sP1Atk, "P1Attack");
        AddAnyTrigger(sm, sP1Skill, "P1Skill");
        AddAnyTrigger(sm, sTrans, "Transform");
        AddAnyTrigger(sm, sP2Atk, "P2Attack");
        AddAnyTrigger(sm, sP2Fire, "P2SkillFire");
        AddAnyTrigger(sm, sP2Gears, "P2SkillGears");
        AddAnyTrigger(sm, sP2Laser, "P2SkillLaser");

        var toP1Hurt = sm.AddAnyStateTransition(sP1Hurt);
        toP1Hurt.hasExitTime = false; toP1Hurt.duration = 0f; toP1Hurt.canTransitionToSelf = false;
        toP1Hurt.AddCondition(AnimatorConditionMode.If, 0, "Hurt");
        toP1Hurt.AddCondition(AnimatorConditionMode.IfNot, 0, "IsPhase2");

        var toP2Hurt = sm.AddAnyStateTransition(sP2Hurt);
        toP2Hurt.hasExitTime = false; toP2Hurt.duration = 0f; toP2Hurt.canTransitionToSelf = false;
        toP2Hurt.AddCondition(AnimatorConditionMode.If, 0, "Hurt");
        toP2Hurt.AddCondition(AnimatorConditionMode.If, 0, "IsPhase2");

        var toDead = sm.AddAnyStateTransition(sDead);
        toDead.hasExitTime = false; toDead.duration = 0f; toDead.canTransitionToSelf = false;
        toDead.AddCondition(AnimatorConditionMode.If, 0, "Dead");

        AddExitTrans(sP1Atk, sP1Idle);
        AddExitTrans(sP1Skill, sP1Idle);
        AddExitTrans(sP1Hurt, sP1Idle);

        AddExitTrans(sTrans, sP2Idle);
        AddExitTrans(sP2Atk, sP2Idle);
        AddExitTrans(sP2Fire, sP2Idle);
        AddExitTrans(sP2Gears, sP2Idle);
        AddExitTrans(sP2Laser, sP2Idle);
        AddExitTrans(sP2Hurt, sP2Idle);

        EditorUtility.SetDirty(ctrl);
        return ctrl;
    }

    private static EnemyData CreateOrUpdateEnemyData(
        string fileName,
        string displayName,
        EnemyType type,
        int hp,
        int dmg,
        float moveSpeed,
        float chaseSpeed,
        float detectRange,
        float atkRange,
        float cooldown,
        float knockResist,
        int rewardMin,
        int rewardMax,
        bool explode,
        int expDmg)
    {
        string path = DataRoot + fileName + ".asset";
        EnemyData asset = AssetDatabase.LoadAssetAtPath<EnemyData>(path);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<EnemyData>();
            AssetDatabase.CreateAsset(asset, path);
        }

        asset.enemyName = displayName;
        asset.enemyType = type;
        asset.maxHealth = hp;
        asset.attackDamage = dmg;
        asset.moveSpeed = moveSpeed;
        asset.chaseSpeed = chaseSpeed;
        asset.detectionRange = detectRange;
        asset.attackRange = atkRange;
        asset.attackCooldown = cooldown;
        asset.knockbackResistance = knockResist;
        asset.rewardFragmentsMin = rewardMin;
        asset.rewardFragmentsMax = rewardMax;
        asset.explodeOnDeath = explode;
        asset.explosionDamage = expDmg;
        EditorUtility.SetDirty(asset);
        return asset;
    }

    private static GameObject BuildEnemyPrefab<T>(
        string prefabName,
        string sheetPath,
        string idleSpriteName,
        AnimatorController ctrl,
        EnemyData data,
        Vector2 colSize,
        Vector2 colOffset,
        Vector3 attackPointLocal,
        Action<T> extraConfig = null) where T : EnemyBase
    {
        var spriteMap = LoadSpriteMap(sheetPath);
        Sprite idleSprite = spriteMap[idleSpriteName];

        var go = new GameObject(prefabName);
        go.layer = 0;

        var rb = go.AddComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.gravityScale = 1.5f;

        var col = go.AddComponent<BoxCollider2D>();
        col.size = colSize;
        col.offset = colOffset;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = idleSprite;
        sr.sortingOrder = 5;

        var anim = go.AddComponent<Animator>();
        anim.runtimeAnimatorController = ctrl;
        anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;

        var hs = go.AddComponent<HealthSystem>();
        var hsSo = new SerializedObject(hs);
        hsSo.FindProperty("maxHealth").intValue = data.maxHealth;
        hsSo.ApplyModifiedProperties();
        go.AddComponent<KnockbackSystem>();

        var atkPt = new GameObject("AttackPoint");
        atkPt.transform.SetParent(go.transform);
        atkPt.transform.localPosition = attackPointLocal;

        var ai = go.AddComponent<T>();
        var so = new SerializedObject(ai);
        so.FindProperty("data").objectReferenceValue = data;
        so.FindProperty("attackPoint").objectReferenceValue = atkPt.transform;
        so.FindProperty("spriteRenderer").objectReferenceValue = sr;
        so.FindProperty("animator").objectReferenceValue = anim;
        so.FindProperty("playerLayer").intValue = LayerMask.GetMask("Default");
        so.ApplyModifiedProperties();

        extraConfig?.Invoke(ai);

        string prefabPath = PrefabRoot + prefabName + ".prefab";
        GameObject saved = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
        UnityEngine.Object.DestroyImmediate(go);
        return saved;
    }

    private static GameObject BuildBossPrefab(
        string prefabName,
        string sheetPath,
        string idleSpriteName,
        AnimatorController ctrl,
        EnemyData data,
        Vector2 colSize,
        Vector2 colOffset,
        Sprite waveSprite,
        Sprite gearSprite,
        Sprite laserSprite,
        Sprite firePillarSprite,
        Sprite memoryFragSprite)
    {
        var spriteMap = LoadSpriteMap(sheetPath);
        Sprite idleSprite = spriteMap[idleSpriteName];

        var go = new GameObject(prefabName);
        go.layer = 0;

        var rb = go.AddComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.gravityScale = 1.5f;

        var col = go.AddComponent<BoxCollider2D>();
        col.size = colSize;
        col.offset = colOffset;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = idleSprite;
        sr.sortingOrder = 6;

        var anim = go.AddComponent<Animator>();
        anim.runtimeAnimatorController = ctrl;
        anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;

        var hs = go.AddComponent<HealthSystem>();
        var hsSo = new SerializedObject(hs);
        hsSo.FindProperty("maxHealth").intValue = data.maxHealth;
        hsSo.ApplyModifiedProperties();
        go.AddComponent<KnockbackSystem>();

        var atkPt = new GameObject("AttackPoint");
        atkPt.transform.SetParent(go.transform);
        atkPt.transform.localPosition = new Vector3(1.5f, -0.2f, 0f);

        var bossAI = go.AddComponent<BaronVonTempoBossAI>();
        var so = new SerializedObject(bossAI);
        so.FindProperty("data").objectReferenceValue = data;
        so.FindProperty("playerLayer").intValue = LayerMask.GetMask("Default");
        so.FindProperty("spriteRenderer").objectReferenceValue = sr;
        so.FindProperty("animator").objectReferenceValue = anim;
        so.FindProperty("attackPoint").objectReferenceValue = atkPt.transform;
        so.FindProperty("waveSprite").objectReferenceValue = waveSprite;
        so.FindProperty("gearSprite").objectReferenceValue = gearSprite;
        so.FindProperty("laserSprite").objectReferenceValue = laserSprite;
        so.FindProperty("firePillarSprite").objectReferenceValue = firePillarSprite;
        so.FindProperty("memoryFragmentSprite").objectReferenceValue = memoryFragSprite;
        so.ApplyModifiedProperties();

        string prefabPath = PrefabRoot + prefabName + ".prefab";
        GameObject saved = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
        UnityEngine.Object.DestroyImmediate(go);
        return saved;
    }

    private static Dictionary<string, Sprite> LoadSpriteMap(string sheetPath)
    {
        return AssetDatabase.LoadAllAssetsAtPath(sheetPath)
            .OfType<Sprite>()
            .ToDictionary(s => s.name, s => s);
    }

    private static Sprite[] ResolveSprites(Dictionary<string, Sprite> map, string[] names)
    {
        return names.Select(n => map[n]).ToArray();
    }

    private static AnimationClip CreateClip(string path, Sprite[] sprites, float fps, bool loop)
    {
        if (AssetDatabase.LoadMainAssetAtPath(path) != null)
            AssetDatabase.DeleteAsset(path);

        var clip = new AnimationClip { frameRate = fps };
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        var binding = new EditorCurveBinding
        {
            type = typeof(SpriteRenderer),
            path = "",
            propertyName = "m_Sprite"
        };
        var keyframes = new ObjectReferenceKeyframe[sprites.Length];
        for (int i = 0; i < sprites.Length; i++)
            keyframes[i] = new ObjectReferenceKeyframe { time = i / fps, value = sprites[i] };

        AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);
        AssetDatabase.CreateAsset(clip, path);
        EditorUtility.SetDirty(clip);
        return clip;
    }

    private static AnimatorState AddState(AnimatorStateMachine sm, string name, Motion motion, bool isDefault = false)
    {
        var s = sm.AddState(name);
        s.motion = motion;
        if (isDefault) sm.defaultState = s;
        return s;
    }

    private static void AddCondTrans(AnimatorState from, AnimatorState to, AnimatorConditionMode mode, float threshold, string param)
    {
        var t = from.AddTransition(to);
        t.hasExitTime = false;
        t.duration = 0.05f;
        t.AddCondition(mode, threshold, param);
    }

    private static void AddAnyTrigger(AnimatorStateMachine sm, AnimatorState state, string param)
    {
        var t = sm.AddAnyStateTransition(state);
        t.hasExitTime = false;
        t.duration = 0f;
        t.canTransitionToSelf = false;
        t.AddCondition(AnimatorConditionMode.If, 0, param);
    }

    private static void AddExitTrans(AnimatorState from, AnimatorState to)
    {
        var t = from.AddTransition(to);
        t.hasExitTime = true;
        t.exitTime = 0.92f;
        t.duration = 0.05f;
    }

    private static void EnsureFolder(string parent, string child)
    {
        string full = parent + "/" + child;
        if (!AssetDatabase.IsValidFolder(full))
            AssetDatabase.CreateFolder(parent, child);
    }
}
#endif
