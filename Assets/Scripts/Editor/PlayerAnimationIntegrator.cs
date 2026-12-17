#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

public static class PlayerAnimationIntegrator
{
    private const string AssetDir = "Assets/Art/Characters/Player/RichDistrict/";
    private const string AnimDir = "Assets/Animations/Player/";
    private const string PlayerDataPath = "Assets/ScriptableObjects/Player/DefaultPlayerData.asset";
    private const string InputActionsPath = "Assets/Settings/InputSystem_Actions.inputactions";

    [MenuItem("TimeKnight/Rebuild Player From Assets")]
    public static void RebuildPlayer()
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.isLoaded || scene.name != "RichDistrictMap")
            throw new InvalidOperationException("Open RichDistrictMap before rebuilding the Player.");

        EnsureFolders();
        DeleteGeneratedAnimationAssets();

        SliceTexture(AssetDir + "sprite_asset_256px_6x1_1792424930090.png", 6, 1, "player_idle");
        SliceTexture(AssetDir + "boy_run_frame_1.png", 8, 1, "player_run");
        SliceTexture(AssetDir + "boy_jump_frame_1 (1).png", 6, 1, "player_jump");
        SliceTexture(
            AssetDir + "sprite_asset_1024px_2x3_1792418751430.png",
            2,
            3,
            "player_attack",
            pixelsPerUnit: 362f,
            pivot: new Vector2(0.5f, 0.449f),
            maxTextureSize: 4096
        );
        SliceTexture(AssetDir + "sprite_asset_256px_8x2_1792429208363.png", 8, 2, "player_hurt_death");
        AssetDatabase.Refresh();

        Sprite[] idleSprites = LoadSprites(AssetDir + "sprite_asset_256px_6x1_1792424930090.png");
        Sprite[] runSprites = LoadSprites(AssetDir + "boy_run_frame_1.png");
        Sprite[] jumpSprites = LoadSprites(AssetDir + "boy_jump_frame_1 (1).png");
        Sprite[] attackSprites = LoadSprites(AssetDir + "sprite_asset_1024px_2x3_1792418751430.png");
        Sprite[] hurtDeathSprites = LoadSprites(AssetDir + "sprite_asset_256px_8x2_1792429208363.png");
        ValidateSpriteCounts(idleSprites, runSprites, jumpSprites, attackSprites, hurtDeathSprites);

        AnimationClip clipIdle = CreateClip(AnimDir + "Player_Idle.anim", new[] { idleSprites[0] }, 8f, true);
        AnimationClip clipRun = CreateClip(AnimDir + "Player_Run.anim", runSprites, 12f, true);
        Sprite[] jumpUp = SubArray(jumpSprites, 0, 3);
        Sprite[] fallDown = SubArray(jumpSprites, 3, 3);
        AnimationClip clipJump = CreateClip(AnimDir + "Player_Jump.anim", jumpUp, 8f, false);
        AnimationClip clipFall = CreateClip(AnimDir + "Player_Fall.anim", fallDown, 8f, true);
        AnimationClip clipAttack = CreateClip(AnimDir + "Player_Attack.anim", attackSprites, 16f, false);
        AnimationClip clipHurt = CreateClip(AnimDir + "Player_Hurt.anim", SubArray(hurtDeathSprites, 0, 4), 10f, false);
        AnimationClip clipDeath = CreateClip(AnimDir + "Player_Death.anim", SubArray(hurtDeathSprites, 8, 8), 8f, false);

        AssetDatabase.SaveAssets();
        AnimatorController controller = CreateController(
            clipIdle, clipRun, clipJump, clipFall, clipAttack, clipHurt, clipDeath
        );
        PlayerData data = CreateOrResetPlayerData();
        InputActionAsset inputActions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
        if (inputActions == null)
            throw new InvalidOperationException("Input Actions asset is missing: " + InputActionsPath);

        RebuildScenePlayer(scene, idleSprites[0], controller, data, inputActions);
        AssetDatabase.SaveAssets();
        Debug.Log("Player rebuilt from source art and saved to RichDistrictMap.");
    }

    private static void EnsureFolders()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Animations"))
            AssetDatabase.CreateFolder("Assets", "Animations");
        if (!AssetDatabase.IsValidFolder(AnimDir.TrimEnd('/')))
            AssetDatabase.CreateFolder("Assets/Animations", "Player");
    }

    private static void DeleteGeneratedAnimationAssets()
    {
        string[] paths =
        {
            AnimDir + "Player_Idle.anim",
            AnimDir + "Player_Run.anim",
            AnimDir + "Player_Jump.anim",
            AnimDir + "Player_Fall.anim",
            AnimDir + "Player_Attack.anim",
            AnimDir + "Player_Hurt.anim",
            AnimDir + "Player_Death.anim",
            AnimDir + "PlayerAnimatorController.controller"
        };

        foreach (string path in paths)
        {
            if (AssetDatabase.LoadMainAssetAtPath(path) != null && !AssetDatabase.DeleteAsset(path))
                throw new InvalidOperationException("Could not replace generated Player asset: " + path);
        }

        AssetDatabase.Refresh();
    }

    private static void SliceTexture(
        string path,
        int columns,
        int rows,
        string prefix,
        float pixelsPerUnit = 100f,
        Vector2? pivot = null,
        int maxTextureSize = 2048)
    {
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
            throw new InvalidOperationException("Player source texture is missing: " + path);

        Vector2 targetPivot = pivot ?? new Vector2(0.5f, 0.5f);

        bool needsReimportBeforeSlice = importer.maxTextureSize != maxTextureSize;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.spritePixelsPerUnit = pixelsPerUnit;
        importer.maxTextureSize = maxTextureSize;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        if (needsReimportBeforeSlice)
        {
            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();
        }

        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (texture == null)
            throw new InvalidOperationException("Could not load Player source texture: " + path);

        float cellWidth = (float)texture.width / columns;
        float cellHeight = (float)texture.height / rows;
        var metadata = new List<SpriteMetaData>(columns * rows);

        for (int row = rows - 1; row >= 0; row--)
        {
            for (int column = 0; column < columns; column++)
            {
                metadata.Add(new SpriteMetaData
                {
                    name = prefix + "_" + metadata.Count,
                    rect = new Rect(column * cellWidth, row * cellHeight, cellWidth, cellHeight),
                    alignment = (int)SpriteAlignment.Custom,
                    pivot = targetPivot
                });
            }
        }

        importer.spritesheet = metadata.ToArray();
        EditorUtility.SetDirty(importer);
        importer.SaveAndReimport();
    }

    private static Sprite[] LoadSprites(string path)
    {
        var sprites = AssetDatabase.LoadAllAssetsAtPath(path)
            .OfType<Sprite>()
            .OrderBy(sprite => GetFrameIndex(sprite.name))
            .ToArray();

        if (sprites.Length == 0)
            throw new InvalidOperationException("No sliced Player sprites found in " + path);

        return sprites;
    }

    private static int GetFrameIndex(string spriteName)
    {
        int separator = spriteName.LastIndexOf('_');
        return separator >= 0 && int.TryParse(spriteName.Substring(separator + 1), out int index)
            ? index
            : int.MaxValue;
    }

    private static void ValidateSpriteCounts(
        Sprite[] idle,
        Sprite[] run,
        Sprite[] jump,
        Sprite[] attack,
        Sprite[] hurtDeath)
    {
        if (idle.Length != 6 || run.Length != 8 || jump.Length != 6 ||
            attack.Length != 6 || hurtDeath.Length != 16)
        {
            throw new InvalidOperationException(
                $"Unexpected Player sprite counts: idle={idle.Length}, run={run.Length}, " +
                $"jump={jump.Length}, attack={attack.Length}, hurt/death={hurtDeath.Length}."
            );
        }
    }

    private static AnimationClip CreateClip(string path, Sprite[] sprites, float frameRate, bool loop)
    {
        var clip = new AnimationClip { frameRate = frameRate };
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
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
            keyframes[i] = new ObjectReferenceKeyframe { time = i / frameRate, value = sprites[i] };

        AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);
        AssetDatabase.CreateAsset(clip, path);
        EditorUtility.SetDirty(clip);
        return clip;
    }

    private static AnimatorController CreateController(
        AnimationClip idle,
        AnimationClip run,
        AnimationClip jump,
        AnimationClip fall,
        AnimationClip attack,
        AnimationClip hurt,
        AnimationClip death)
    {
        const string controllerPath = AnimDir + "PlayerAnimatorController.controller";
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        controller.AddParameter("MoveX", AnimatorControllerParameterType.Float);
        controller.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
        controller.AddParameter("VelocityY", AnimatorControllerParameterType.Float);
        controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Hurt", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Dead", AnimatorControllerParameterType.Bool);

        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        AnimatorState idleState = AddState(machine, "Idle", idle, true);
        AnimatorState runState = AddState(machine, "Run", run);
        AnimatorState jumpState = AddState(machine, "Jump", jump);
        AnimatorState fallState = AddState(machine, "Fall", fall);
        AnimatorState attackState = AddState(machine, "Attack", attack);
        AnimatorState hurtState = AddState(machine, "Hurt", hurt);
        AnimatorState deathState = AddState(machine, "Death", death);

        AddConditionTransition(idleState, runState, AnimatorConditionMode.Greater, 0.1f, "MoveX");
        AddConditionTransition(runState, idleState, AnimatorConditionMode.Less, 0.1f, "MoveX");

        AnimatorStateTransition toJump = machine.AddAnyStateTransition(jumpState);
        toJump.hasExitTime = false;
        toJump.duration = 0.05f;
        toJump.canTransitionToSelf = false;
        toJump.AddCondition(AnimatorConditionMode.IfNot, 0, "Grounded");
        toJump.AddCondition(AnimatorConditionMode.Greater, 0.1f, "VelocityY");

        AddConditionTransition(jumpState, fallState, AnimatorConditionMode.Less, 0.1f, "VelocityY");
        AddConditionTransition(fallState, idleState, AnimatorConditionMode.If, 0, "Grounded");

        AddTriggerTransition(machine, attackState, "Attack");
        AddTriggerTransition(machine, hurtState, "Hurt");
        AddTriggerTransition(machine, deathState, "Dead");
        AddExitTransition(attackState, idleState);
        AddExitTransition(hurtState, idleState);

        EditorUtility.SetDirty(controller);
        return controller;
    }

    private static AnimatorState AddState(
        AnimatorStateMachine machine,
        string name,
        Motion motion,
        bool isDefault = false)
    {
        AnimatorState state = machine.AddState(name);
        state.motion = motion;
        if (isDefault) machine.defaultState = state;
        return state;
    }

    private static void AddConditionTransition(
        AnimatorState from,
        AnimatorState to,
        AnimatorConditionMode mode,
        float threshold,
        string parameter)
    {
        AnimatorStateTransition transition = from.AddTransition(to);
        transition.hasExitTime = false;
        transition.duration = 0.05f;
        transition.AddCondition(mode, threshold, parameter);
    }

    private static void AddTriggerTransition(
        AnimatorStateMachine machine,
        AnimatorState state,
        string parameter)
    {
        AnimatorStateTransition transition = machine.AddAnyStateTransition(state);
        transition.hasExitTime = false;
        transition.duration = 0f;
        transition.canTransitionToSelf = false;
        transition.AddCondition(AnimatorConditionMode.If, 0, parameter);
    }

    private static void AddExitTransition(AnimatorState from, AnimatorState to)
    {
        AnimatorStateTransition transition = from.AddTransition(to);
        transition.hasExitTime = true;
        transition.exitTime = 0.9f;
        transition.duration = 0.05f;
    }

    private static PlayerData CreateOrResetPlayerData()
    {
        PlayerData data = AssetDatabase.LoadAssetAtPath<PlayerData>(PlayerDataPath);
        if (data == null)
        {
            if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects"))
                AssetDatabase.CreateFolder("Assets", "ScriptableObjects");
            if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects/Player"))
                AssetDatabase.CreateFolder("Assets/ScriptableObjects", "Player");
            data = ScriptableObject.CreateInstance<PlayerData>();
            AssetDatabase.CreateAsset(data, PlayerDataPath);
        }

        data.moveSpeed = 7f;
        data.jumpForce = 12f;
        data.maxHealth = 6;
        data.attackDamage = 1;
        data.attackCooldown = 0.5f;
        data.attackRange = 1.5f;
        data.attackAngle = 60f;
        data.knockbackForce = 5f;
        data.knockbackDuration = 0.2f;
        data.invincibilityDuration = 0.8f;
        data.groundCheckRadius = 0.2f;
        data.groundLayer = LayerMask.GetMask("Ground");
        if (data.groundLayer.value == 0)
            throw new InvalidOperationException("The Ground layer is not configured in TagManager.");

        EditorUtility.SetDirty(data);
        return data;
    }

    private static void RebuildScenePlayer(
        UnityEngine.SceneManagement.Scene scene,
        Sprite idleSprite,
        RuntimeAnimatorController controller,
        PlayerData data,
        InputActionAsset inputActions)
    {
        GameObject[] taggedPlayers = GameObject.FindGameObjectsWithTag("Player");
        if (taggedPlayers.Length > 1)
            throw new InvalidOperationException("More than one active Player is in the open scene.");

        GameObject oldPlayer = taggedPlayers.Length == 1
            ? taggedPlayers[0]
            : GameObject.Find("player") ?? GameObject.Find("Player");
        Vector3 position = oldPlayer != null ? oldPlayer.transform.position : new Vector3(2.75f, 2.05f, 0f);
        CameraFollow cameraFollow = Camera.main != null
            ? Camera.main.GetComponent<CameraFollow>()
            : null;
        if (cameraFollow == null) cameraFollow = UnityEngine.Object.FindAnyObjectByType<CameraFollow>();

        if (oldPlayer != null)
            Undo.DestroyObjectImmediate(oldPlayer);

        var player = new GameObject("Player");
        Undo.RegisterCreatedObjectUndo(player, "Rebuild Player");
        player.tag = "Player";
        player.transform.position = position;

        Rigidbody2D rb = Undo.AddComponent<Rigidbody2D>(player);
        rb.gravityScale = 1f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        BoxCollider2D collider = Undo.AddComponent<BoxCollider2D>(player);
        collider.offset = new Vector2(-0.02f, 0f);
        collider.size = new Vector2(0.951f, 2.29f);

        SpriteRenderer spriteRenderer = Undo.AddComponent<SpriteRenderer>(player);
        spriteRenderer.sprite = idleSprite;
        spriteRenderer.sortingOrder = 5;

        Animator animator = Undo.AddComponent<Animator>(player);
        animator.runtimeAnimatorController = controller;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        animator.applyRootMotion = false;

        HealthSystem health = Undo.AddComponent<HealthSystem>(player);
        SetSerializedInt(health, "maxHealth", data.maxHealth);

        KnockbackSystem knockback = Undo.AddComponent<KnockbackSystem>(player);
        SetSerializedFloat(knockback, "knockbackForce", data.knockbackForce);
        SetSerializedFloat(knockback, "knockbackDuration", data.knockbackDuration);
        SetSerializedFloat(knockback, "invincibilityDuration", data.invincibilityDuration);
        SetSerializedBool(knockback, "useInvincibility", true);
        SetSerializedObject(knockback, "spriteRenderer", spriteRenderer);

        Transform attackPoint = CreateChild(player.transform, "AttackPoint", new Vector3(0.8f, 0f, 0f));
        Transform groundCheck = CreateChild(player.transform, "GroundCheck", new Vector3(0f, -1.202f, 0f));

        PlayerCombat combat = Undo.AddComponent<PlayerCombat>(player);
        SetSerializedObject(combat, "data", data);
        SetSerializedObject(combat, "attackPoint", attackPoint);
        SetSerializedInt(combat, "enemyLayer", Physics2D.DefaultRaycastLayers);

        PlayerController playerController = Undo.AddComponent<PlayerController>(player);
        SetSerializedObject(playerController, "data", data);
        SetSerializedObject(playerController, "groundCheck", groundCheck);
        SetSerializedObject(playerController, "spriteRenderer", spriteRenderer);
        SetSerializedObject(playerController, "animator", animator);
        SetSerializedObject(playerController, "inputActionAsset", inputActions);

        if (cameraFollow != null)
        {
            cameraFollow.SetTarget(player.transform);
            EditorUtility.SetDirty(cameraFollow);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene))
            throw new InvalidOperationException("Could not save the rebuilt Player scene.");
    }

    private static Transform CreateChild(Transform parent, string name, Vector3 localPosition)
    {
        var child = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(child, "Create Player " + name);
        Undo.SetTransformParent(child.transform, parent, "Parent Player " + name);
        child.transform.localPosition = localPosition;
        return child.transform;
    }

    private static void SetSerializedObject(UnityEngine.Object target, string propertyName, UnityEngine.Object value)
    {
        var serializedObject = new SerializedObject(target);
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property == null)
            throw new InvalidOperationException($"Serialized field '{propertyName}' was not found on {target.name}.");
        property.objectReferenceValue = value;
        serializedObject.ApplyModifiedProperties();
    }

    private static void SetSerializedInt(UnityEngine.Object target, string propertyName, int value)
    {
        var serializedObject = new SerializedObject(target);
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property == null)
            throw new InvalidOperationException($"Serialized field '{propertyName}' was not found on {target.name}.");
        property.intValue = value;
        serializedObject.ApplyModifiedProperties();
    }

    private static void SetSerializedFloat(UnityEngine.Object target, string propertyName, float value)
    {
        var serializedObject = new SerializedObject(target);
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property == null)
            throw new InvalidOperationException($"Serialized field '{propertyName}' was not found on {target.name}.");
        property.floatValue = value;
        serializedObject.ApplyModifiedProperties();
    }

    private static void SetSerializedBool(UnityEngine.Object target, string propertyName, bool value)
    {
        var serializedObject = new SerializedObject(target);
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property == null)
            throw new InvalidOperationException($"Serialized field '{propertyName}' was not found on {target.name}.");
        property.boolValue = value;
        serializedObject.ApplyModifiedProperties();
    }

    private static Sprite[] SubArray(Sprite[] sprites, int index, int length)
    {
        if (index >= sprites.Length) return Array.Empty<Sprite>();
        int count = Mathf.Min(length, sprites.Length - index);
        var result = new Sprite[count];
        Array.Copy(sprites, index, result, 0, count);
        return result;
    }
}
#endif
