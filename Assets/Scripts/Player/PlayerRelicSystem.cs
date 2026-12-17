using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Quản lý toàn bộ 5 Trang bị Bị động (chỉ 1 ô hoạt động) và 4 Trang bị Chủ động [R] (chỉ 1 ô hoạt động)
/// theo GDD Time Knight (Phần 5.5):
/// - Bị động (chỉ kích hoạt khi đang gắn vào ô Bị động):
///   1. Khớp Nối Kim Phút (+40% tầm chém kiếm)
///   2. Chuông Bảo Hộ (miễn 1 đòn chí mạng + đẩy lùi bán kính 5.5 + 0.6s i-frame, nạp lại tại Checkpoint)
///   3. Bánh Răng Gia Tốc (hồi 1 -> 1.5 mốc năng lượng mỗi đòn chém)
///   4. Chim Cúc Cu (mỗi 10s tự động phóng tấn công kẻ địch gần nhất 20 DMG)
///   5. Khăn Choàng Bóng Ma (i-frame trong lúc Dash, hồi chiêu 3s)
/// - Chủ động [R] (chỉ sử dụng được khi đang gắn vào ô Chủ động):
///   1. Kim Giờ (12 DMG tầm xa)
///   2. Gương Phản Chiếu (5 lượt/Checkpoint — tạo màn chắn phản xạ laser & đạn địch)
///   3. Bom Axit (3 lượt/Checkpoint — ném bình tạo làn sương axit 10 HP/s trong 15s)
///   4. Đồng Hồ Đếm Ngược (1 lượt/Checkpoint — 10s gây x2 DMG & nhận x2 DMG, hết giờ không gây sát thương sẽ tử vong)
/// </summary>
[DisallowMultipleComponent]
public class PlayerRelicSystem : MonoBehaviour
{
    [Header("Sprite tài nguyên (tự lấy từ ToolIconCatalog nếu để trống)")]
    [SerializeField] private Sprite clockNeedleSprite;
    [SerializeField] private Sprite cuckooBirdSprite;
    [SerializeField] private Sprite acidBombSprite;
    [SerializeField] private Sprite acidCloudSprite;
    [SerializeField] private Sprite reflectMirrorSprite;

    [Header("Phím sử dụng Trang bị Chủ động")]
    [SerializeField] private Key useActiveToolKey = Key.R;

    [Header("Thông số GDD")]
    [SerializeField] private float cuckooInterval = 10f;
    [SerializeField] private float cuckooRange = 18f;
    [SerializeField] private int cuckooDamage = 20;
    [SerializeField] private int clockNeedleDamage = 12;
    [SerializeField] private float clockNeedleSpeed = 34f;
    [SerializeField] private float mirrorDuration = 2.5f;
    [SerializeField] private float acidCloudDuration = 15f;
    [SerializeField] private float acidDamagePerSecond = 10f;
    [SerializeField] private float countdownWatchDuration = 10f;

    private PlayerHealth playerHealth;
    private PlayerClockEnergy clockEnergy;
    private float cuckooTimer;
    private bool wasCuckooEquipped;
    private float mirrorTimer;
    private float countdownTimer;
    private bool countdownActive;
    private bool countdownDealtDamage;
    private GameObject mirrorVisualObj;
    private GameObject countdownIndicatorObj;
    private TextMeshPro countdownTimerText;

    public bool IsMirrorReflectActive => mirrorTimer > 0f;
    public bool IsCountdownWatchActive => countdownActive;
    public float CountdownRemaining => countdownTimer;
    public float DamageDealtMultiplier => countdownActive ? 2.0f : 1.0f;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
        clockEnergy = GetComponent<PlayerClockEnergy>();
        ResolveSpritesFromCatalog();
    }

    private void ResolveSpritesFromCatalog()
    {
        ToolIconCatalog catalog = ToolIconCatalog.Instance;
        if (catalog == null) return;
        if (clockNeedleSprite == null) clockNeedleSprite = catalog.clockNeedle;
        if (cuckooBirdSprite == null) cuckooBirdSprite = catalog.cuckooBird;
        if (acidBombSprite == null) acidBombSprite = catalog.acidBomb;
        if (reflectMirrorSprite == null) reflectMirrorSprite = catalog.reflectMirror;
    }

    private void OnEnable()
    {
        SlumWorldState.OnStateChanged += SyncPassiveRelics;
        if (playerHealth != null)
        {
            playerHealth.OnDied += HandlePlayerDied;
            playerHealth.OnRespawned += HandlePlayerRespawned;
        }
    }

    private void OnDisable()
    {
        SlumWorldState.OnStateChanged -= SyncPassiveRelics;
        if (playerHealth != null)
        {
            playerHealth.OnDied -= HandlePlayerDied;
            playerHealth.OnRespawned -= HandlePlayerRespawned;
        }
    }

    private void Start()
    {
        ResolveSpritesFromCatalog();
        SyncPassiveRelics();
        SlumWorldState.SyncHudActiveTool();
    }

    private void HandlePlayerDied()
    {
        EndCountdownWatch();
        DestroyMirrorVisual();
    }

    private void HandlePlayerRespawned()
    {
        EndCountdownWatch();
        DestroyMirrorVisual();
        SyncPassiveRelics();
    }

    private void SyncPassiveRelics()
    {
        // Chỉ trang bị đang gắn trong ô Bị động duy nhất mới được kích hoạt!
        if (playerHealth != null) playerHealth.SetGuardianBellOwned(SlumWorldState.IsGuardianBellActive);
        if (clockEnergy != null) clockEnergy.SetAccelerationGearOwned(SlumWorldState.IsAccelerationGearActive);

        bool cuckooNow = SlumWorldState.IsCuckooBirdActive;
        if (cuckooNow && !wasCuckooEquipped)
        {
            // Khi mới gắn Chim Cúc Cu, sẵn sàng phóng sau 1.5s rồi lặp mỗi 10s theo GDD
            cuckooTimer = 1.5f;
        }
        wasCuckooEquipped = cuckooNow;
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;
        if (playerHealth != null && playerHealth.IsDead) return;

        float dt = Time.deltaTime;

        // 1. Gương Phản Chiếu
        if (mirrorTimer > 0f)
        {
            mirrorTimer -= dt;
            if (mirrorVisualObj != null)
            {
                float facing = transform.localScale.x >= 0f ? 1f : -1f;
                mirrorVisualObj.transform.localPosition = new Vector3(facing * 1.55f, 2.2f, 0f);
                float pulse = 0.94f + 0.08f * Mathf.Sin(Time.time * 14f);
                mirrorVisualObj.transform.localScale = new Vector3(1.65f * pulse, 2.15f * pulse, 1f);
            }
            if (mirrorTimer <= 0f)
            {
                DestroyMirrorVisual();
            }
        }

        // 2. Đồng Hồ Đếm Ngược (10s)
        if (countdownActive)
        {
            countdownTimer -= dt;
            UpdateCountdownIndicator();
            if (countdownTimer <= 0f)
            {
                bool dealt = countdownDealtDamage;
                EndCountdownWatch();
                if (!dealt && playerHealth != null)
                {
                    if (GameplayHUDController.Instance != null)
                    {
                        GameplayHUDController.Instance.ShowNotification("ĐỒNG HỒ ĐẾM NGƯỢC HẾT GIỜ!", "Không gây sát thương trong 10 giây...");
                    }
                    playerHealth.KillInstant(bypassGuardianBell: false);
                }
                else if (GameplayHUDController.Instance != null)
                {
                    GameplayHUDController.Instance.ShowNotification("ĐỒNG HỒ ĐẾM NGƯỢC KẾT THÚC", "Đã sống sót an toàn qua 10 giây sinh tử!");
                }
            }
        }

        // 3. Chim Cúc Cu (Passive — CHỈ kích hoạt khi đang trang bị ở ô Bị động)
        if (SlumWorldState.IsCuckooBirdActive)
        {
            cuckooTimer -= dt;
            if (cuckooTimer <= 0f)
            {
                if (TryLaunchCuckooBird())
                {
                    cuckooTimer = cuckooInterval;
                }
                else
                {
                    cuckooTimer = 0.75f;
                }
            }
        }

        if (Keyboard.current == null || InventoryUIController.IsAnyOpen) return;

        // Phím R: Kích hoạt Trang bị Chủ động đang gắn
        if (Keyboard.current[useActiveToolKey].wasPressedThisFrame)
        {
            UseEquippedActiveTool();
        }
    }

    public void NotifyDealtDamage(GameObject targetObj)
    {
        if (!countdownActive) return;
        countdownDealtDamage = true;
        UpdateCountdownIndicator();

        // Nếu kẻ địch vừa chết -> kết thúc an toàn Đồng hồ đếm ngược (GDD)
        if (targetObj == null) return;
        EnemyHealth eh = targetObj.GetComponentInParent<EnemyHealth>();
        HealthSystem hs = targetObj.GetComponentInParent<HealthSystem>();
        if ((eh != null && eh.IsDead) || (hs != null && hs.IsDead))
        {
            EndCountdownWatch();
            if (GameplayHUDController.Instance != null)
            {
                GameplayHUDController.Instance.ShowNotification("ĐỒNG HỒ ĐẾM NGƯỢC - AN TOÀN!", "Đã hạ gục mục tiêu, kết thúc đặt cược sinh tử.");
            }
        }
    }

    public void OnMirrorBlockedHit(Vector2? sourcePosition)
    {
        if (GameplayHUDController.Instance != null)
        {
            GameplayHUDController.Instance.ShowNotification("GƯƠNG PHẢN CHIẾU!", "Phản đòn tầm xa ngược về phía kẻ địch!");
        }
        Vector2 dir = sourcePosition.HasValue
            ? (sourcePosition.Value - (Vector2)(transform.position + Vector3.up * 2f)).normalized
            : new Vector2(transform.localScale.x >= 0f ? 1f : -1f, 0f);
        if (dir.sqrMagnitude < 0.01f) dir = new Vector2(transform.localScale.x >= 0f ? 1f : -1f, 0f);
        int dmg = Mathf.RoundToInt(35 * DamageDealtMultiplier);
        SFXManager.Play("sfx_tool_mirror_reflect", 0.95f, 0.05f);
        SpawnLinearProjectile(dir, 38f, dmg, new Color(0.42f, 0.96f, 1f, 1f), clockNeedleSprite, "ReflectedBeam", 1.8f);
    }

    public bool UseEquippedActiveTool()
    {
        ResolveSpritesFromCatalog();
        GameplayHUDController.ActiveItemType tool = SlumWorldState.EquippedActiveTool;
        if (tool == GameplayHUDController.ActiveItemType.None || !SlumWorldState.OwnsActiveTool(tool))
        {
            if (GameplayHUDController.Instance != null)
                GameplayHUDController.Instance.ShowNotification("CHƯA TRANG BỊ CÔNG CỤ", "Mở Hành trang [B] để gắn 1 Trang bị Chủ động vào ô [R].");
            return false;
        }

        if (!SlumWorldState.TryConsumeActiveTool(tool))
        {
            if (GameplayHUDController.Instance != null)
                GameplayHUDController.Instance.ShowNotification("HẾT LƯỢT SỬ DỤNG", "Nghỉ tại Ghế Checkpoint hoặc ghé Chợ Đen để nạp lại.");
            return false;
        }

        int facing = transform.localScale.x >= 0f ? 1 : -1;
        switch (tool)
        {
            case GameplayHUDController.ActiveItemType.ClockNeedle:
            {
                int dmg = Mathf.RoundToInt(clockNeedleDamage * DamageDealtMultiplier);
                SFXManager.Play("sfx_tool_needle_throw", 0.82f, 0.07f);
                SpawnLinearProjectile(new Vector2(facing, 0f), clockNeedleSpeed, dmg, Color.white, clockNeedleSprite, "ClockNeedleProj", 1.35f, rotateToDir: true, baseSpriteAngleOffset: -45f);
                return true;
            }

            case GameplayHUDController.ActiveItemType.ReflectMirror:
                mirrorTimer = mirrorDuration;
                SpawnMirrorVisual();
                SFXManager.Play("sfx_tool_mirror_reflect", 0.80f, 0.04f);
                if (GameplayHUDController.Instance != null)
                    GameplayHUDController.Instance.ShowNotification("GƯƠNG PHẢN CHIẾU", "Màn chắn phản xạ laser & đạn trong 2.5 giây!");
                return true;

            case GameplayHUDController.ActiveItemType.AcidBomb:
                SpawnAcidBombProjectile(facing);
                SFXManager.Play("sfx_tool_needle_throw", 0.72f, 0.08f);
                if (GameplayHUDController.Instance != null)
                    GameplayHUDController.Instance.ShowNotification("BOM AXIT", "Ném bình axit tạo làn sương độc 10 HP/s trong 15 giây!");
                return true;

            case GameplayHUDController.ActiveItemType.CountdownWatch:
                countdownActive = true;
                countdownDealtDamage = false;
                countdownTimer = countdownWatchDuration;
                playerHealth?.SetDamageTakenMultiplier(2f);
                SpawnCountdownIndicator();
                SFXManager.Play("sfx_overdrive_activate", 0.88f, 0.03f);
                if (GameplayHUDController.Instance != null)
                    GameplayHUDController.Instance.ShowNotification("ĐỒNG HỒ ĐẾM NGƯỢC (10s)", "x2 Sát thương gây ra · x2 Sát thương nhận · Phải đánh trúng địch!");
                return true;
        }

        return false;
    }

    private void EndCountdownWatch()
    {
        countdownActive = false;
        countdownTimer = 0f;
        playerHealth?.SetDamageTakenMultiplier(1f);
        if (countdownIndicatorObj != null)
        {
            Destroy(countdownIndicatorObj);
            countdownIndicatorObj = null;
            countdownTimerText = null;
        }
    }

    private void SpawnCountdownIndicator()
    {
        if (countdownIndicatorObj != null) Destroy(countdownIndicatorObj);
        countdownIndicatorObj = new GameObject("CountdownWatchIndicator");
        countdownIndicatorObj.transform.SetParent(transform, false);
        countdownIndicatorObj.transform.localPosition = new Vector3(0f, 5.2f, 0f);

        countdownTimerText = countdownIndicatorObj.AddComponent<TextMeshPro>();
        TMP_FontAsset font = Resources.Load<TMP_FontAsset>("Fonts & Materials/SegoeUI SDF");
        if (font != null) countdownTimerText.font = font;
        countdownTimerText.fontSize = 4.2f;
        countdownTimerText.fontStyle = FontStyles.Bold;
        countdownTimerText.alignment = TextAlignmentOptions.Center;
        countdownTimerText.sortingLayerID = SortingLayer.NameToID("Player");
        countdownTimerText.sortingOrder = 30;
        UpdateCountdownIndicator();
    }

    private void UpdateCountdownIndicator()
    {
        if (countdownTimerText == null || countdownIndicatorObj == null) return;
        // Giữ chữ không bị lật ngược khi nhân vật quay trái
        float parentScaleX = transform.localScale.x < 0f ? -1f : 1f;
        countdownIndicatorObj.transform.localScale = new Vector3(parentScaleX, 1f, 1f);
        string state = countdownDealtDamage ? "AN TOÀN" : "PHẢI ĐÁNH ĐỊCH!";
        countdownTimerText.text = $"x2 DMG | {Mathf.Max(0f, countdownTimer):0.0}s ({state})";
        countdownTimerText.color = countdownDealtDamage
            ? new Color(1f, 0.85f, 0.30f, 1f)
            : new Color(1f, 0.34f, 0.32f, 1f);
    }

    private bool TryLaunchCuckooBird()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, cuckooRange);
        Transform nearest = null;
        float bestDistSq = float.MaxValue;
        foreach (Collider2D h in hits)
        {
            if (h == null || h.transform.IsChildOf(transform) || h.gameObject == gameObject) continue;
            IDamageable dmg = h.GetComponentInParent<IDamageable>();
            if (dmg == null) continue;
            EnemyHealth eh = h.GetComponentInParent<EnemyHealth>();
            if (eh != null && eh.IsDead) continue;
            HealthSystem hs = h.GetComponentInParent<HealthSystem>();
            if (hs != null && hs.IsDead) continue;

            float d = ((Vector2)h.transform.position - (Vector2)transform.position).sqrMagnitude;
            if (d < bestDistSq)
            {
                bestDistSq = d;
                nearest = h.transform;
            }
        }
        if (nearest == null) return false;

        Vector2 origin = (Vector2)transform.position + Vector2.up * 2.4f;
        Vector2 dir = ((Vector2)nearest.position - origin).normalized;
        int finalDmg = Mathf.RoundToInt(cuckooDamage * DamageDealtMultiplier);
        SpawnLinearProjectile(dir, 26f, finalDmg, Color.white, cuckooBirdSprite, "CuckooBirdProj", 1.55f, rotateToDir: false, homingTarget: nearest);
        return true;
    }

    private void SpawnLinearProjectile(
        Vector2 dir,
        float speed,
        int dmg,
        Color tint,
        Sprite sprite,
        string projName,
        float scale = 1.4f,
        bool rotateToDir = false,
        float baseSpriteAngleOffset = 0f,
        Transform homingTarget = null)
    {
        GameObject obj = new GameObject(projName);
        obj.transform.position = transform.position + new Vector3(dir.x * 1.4f, 2.1f, 0f);

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite != null ? sprite : CreateSoftCircleSprite();
        sr.color = tint;
        sr.sortingLayerName = "Player";
        sr.sortingOrder = 15;

        if (rotateToDir)
        {
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + baseSpriteAngleOffset;
            obj.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            obj.transform.localScale = new Vector3(scale, scale, 1f);
        }
        else
        {
            obj.transform.localScale = new Vector3(dir.x < 0f ? -scale : scale, scale, 1f);
        }

        CircleCollider2D col = obj.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.45f;

        Rigidbody2D rb = obj.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.simulated = true;

        PlayerToolProjectile proj = obj.AddComponent<PlayerToolProjectile>();
        proj.Initialize(dir, speed, dmg, gameObject, this, homingTarget);
    }

    private void SpawnAcidBombProjectile(int facing)
    {
        GameObject obj = new GameObject("AcidBombFlask");
        obj.transform.position = transform.position + new Vector3(facing * 1.1f, 2.3f, 0f);
        obj.transform.localScale = new Vector3(1.35f, 1.35f, 1f);

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = acidBombSprite != null ? acidBombSprite : CreateSoftCircleSprite();
        sr.color = Color.white;
        sr.sortingLayerName = "Player";
        sr.sortingOrder = 16;

        CircleCollider2D col = obj.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.42f;

        Rigidbody2D rb = obj.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.simulated = true;

        AcidBombProjectile flask = obj.AddComponent<AcidBombProjectile>();
        flask.Initialize(new Vector2(facing * 14.5f, 7.5f), gameObject, this);
    }

    public void SpawnAcidCloud(Vector3 pos)
    {
        GameObject obj = new GameObject("AcidCloudZone");
        obj.transform.position = pos;
        obj.transform.localScale = new Vector3(5.8f, 4.0f, 1f);

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = acidCloudSprite != null ? acidCloudSprite : CreateSoftCircleSprite();
        sr.color = new Color(0.24f, 0.94f, 0.38f, 0.56f);
        sr.sortingLayerName = "Player";
        sr.sortingOrder = 11;

        // Inner brighter toxic core
        GameObject core = new GameObject("AcidCore");
        core.transform.SetParent(obj.transform, false);
        core.transform.localScale = new Vector3(0.68f, 0.68f, 1f);
        SpriteRenderer coreSr = core.AddComponent<SpriteRenderer>();
        coreSr.sprite = CreateSoftCircleSprite();
        coreSr.color = new Color(0.45f, 1f, 0.35f, 0.42f);
        coreSr.sortingLayerName = "Player";
        coreSr.sortingOrder = 12;

        CircleCollider2D col = obj.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.52f;

        AcidCloudZone zone = obj.AddComponent<AcidCloudZone>();
        zone.Initialize(acidCloudDuration, acidDamagePerSecond, gameObject, this);
    }

    private void SpawnMirrorVisual()
    {
        DestroyMirrorVisual();
        float facing = transform.localScale.x >= 0f ? 1f : -1f;
        mirrorVisualObj = new GameObject("ReflectMirrorShield");
        mirrorVisualObj.transform.SetParent(transform, false);
        mirrorVisualObj.transform.localPosition = new Vector3(facing * 1.55f, 2.2f, 0f);
        mirrorVisualObj.transform.localScale = new Vector3(1.65f, 2.15f, 1f);

        // Glowing barrier aura behind the mirror icon
        GameObject aura = new GameObject("MirrorAura");
        aura.transform.SetParent(mirrorVisualObj.transform, false);
        aura.transform.localScale = new Vector3(1.45f, 1.35f, 1f);
        SpriteRenderer auraSr = aura.AddComponent<SpriteRenderer>();
        auraSr.sprite = CreateSoftCircleSprite();
        auraSr.color = new Color(0.36f, 0.92f, 1f, 0.42f);
        auraSr.sortingLayerName = "Player";
        auraSr.sortingOrder = 19;

        SpriteRenderer sr = mirrorVisualObj.AddComponent<SpriteRenderer>();
        sr.sprite = reflectMirrorSprite != null ? reflectMirrorSprite : CreateSoftCircleSprite();
        sr.color = new Color(0.86f, 0.98f, 1f, 0.94f);
        sr.sortingLayerName = "Player";
        sr.sortingOrder = 20;

        // Trigger collider chủ động chặn & phản xạ đạn/laser kẻ địch ngay khi chạm vào gương
        BoxCollider2D col = mirrorVisualObj.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1.4f, 1.8f);

        ReflectMirrorBarrier barrier = mirrorVisualObj.AddComponent<ReflectMirrorBarrier>();
        barrier.Initialize(gameObject, this);
    }

    private void DestroyMirrorVisual()
    {
        if (mirrorVisualObj != null)
        {
            Destroy(mirrorVisualObj);
            mirrorVisualObj = null;
        }
    }

    private static Sprite cachedSoftCircle;
    public static Sprite CreateSoftCircleSprite()
    {
        if (cachedSoftCircle == null)
        {
            const int size = 64;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            Color[] cols = new Color[size * size];
            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(1f - dist);
                    alpha = alpha * alpha;
                    cols[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }
            tex.SetPixels(cols);
            tex.Apply();
            cachedSoftCircle = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }
        return cachedSoftCircle;
    }

    public static bool IsSolidWorldLayer(int layer)
    {
        int ground = LayerMask.NameToLayer("Ground ");
        int groundTrim = LayerMask.NameToLayer("Ground");
        int wall = LayerMask.NameToLayer("WallJumpable");
        return (ground >= 0 && layer == ground)
            || (groundTrim >= 0 && layer == groundTrim)
            || (wall >= 0 && layer == wall);
    }
}

public class ReflectMirrorBarrier : MonoBehaviour
{
    private GameObject owner;
    private PlayerRelicSystem relicSystem;

    public void Initialize(GameObject ownerObj, PlayerRelicSystem relics)
    {
        owner = ownerObj;
        relicSystem = relics;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null || other.gameObject == owner || (owner != null && other.transform.IsChildOf(owner.transform)))
            return;

        int projLayer = LayerMask.NameToLayer("EnemyProjectile");
        EnemyProjectile enemyProj = other.GetComponent<EnemyProjectile>() ?? other.GetComponentInParent<EnemyProjectile>();
        bool isEnemyProj = enemyProj != null
            || (projLayer >= 0 && other.gameObject.layer == projLayer)
            || other.GetComponent<EnemyBrickProjectile>() != null
            || other.GetComponentInParent<EnemyBrickProjectile>() != null;

        if (!isEnemyProj) return;

        Vector2 srcPos = enemyProj != null ? enemyProj.CasterPosition : (Vector2)other.transform.position;
        relicSystem?.OnMirrorBlockedHit(srcPos);
        Destroy(enemyProj != null ? enemyProj.gameObject : other.gameObject);
    }
}

public class AcidBombProjectile : MonoBehaviour
{
    private Vector2 velocity;
    private GameObject owner;
    private PlayerRelicSystem relicSystem;
    private float life = 0.55f;
    private bool exploded;

    public void Initialize(Vector2 initialVelocity, GameObject ownerObj, PlayerRelicSystem relics)
    {
        velocity = initialVelocity;
        owner = ownerObj;
        relicSystem = relics;
    }

    private void Update()
    {
        if (exploded) return;
        float dt = Time.deltaTime;
        velocity.y -= 28f * dt;
        transform.position += (Vector3)(velocity * dt);
        transform.Rotate(0f, 0f, (velocity.x >= 0f ? -420f : 420f) * dt);

        life -= dt;
        if (life <= 0f)
        {
            Explode();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (exploded || other == null || other.gameObject == owner || (owner != null && other.transform.IsChildOf(owner.transform)))
            return;

        IDamageable target = other.GetComponent<IDamageable>() ?? other.GetComponentInParent<IDamageable>();
        if (target != null || (!other.isTrigger && PlayerRelicSystem.IsSolidWorldLayer(other.gameObject.layer)))
        {
            Explode();
        }
    }

    private void Explode()
    {
        if (exploded) return;
        exploded = true;
        SFXManager.Play("sfx_tool_acid_bomb", 0.88f, 0.05f);
        relicSystem?.SpawnAcidCloud(transform.position);
        Destroy(gameObject);
    }
}

public class PlayerToolProjectile : MonoBehaviour
{
    private Vector2 velocity;
    private float speed;
    private int damage;
    private GameObject owner;
    private PlayerRelicSystem relicSystem;
    private Transform homingTarget;
    private float life = 3.5f;

    public void Initialize(Vector2 dir, float moveSpeed, int dmg, GameObject ownerObj, PlayerRelicSystem relics, Transform target = null)
    {
        speed = moveSpeed;
        velocity = dir.normalized * moveSpeed;
        damage = dmg;
        owner = ownerObj;
        relicSystem = relics;
        homingTarget = target;
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        if (homingTarget != null)
        {
            Vector2 toTarget = ((Vector2)homingTarget.position - (Vector2)transform.position).normalized;
            if (toTarget.sqrMagnitude > 0.01f)
            {
                velocity = Vector2.Lerp(velocity.normalized, toTarget, 7f * dt).normalized * speed;
                Vector3 ls = transform.localScale;
                ls.x = Mathf.Abs(ls.x) * (velocity.x < 0f ? -1f : 1f);
                transform.localScale = ls;
            }
        }
        transform.position += (Vector3)(velocity * dt);
        life -= dt;
        if (life <= 0f) Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null || other.gameObject == owner || (owner != null && other.transform.IsChildOf(owner.transform)))
            return;

        DestructibleWall wall = other.GetComponent<DestructibleWall>();
        if (wall != null)
        {
            wall.TakeHit(1, transform.position);
            Destroy(gameObject);
            return;
        }

        IDamageable target = other.GetComponent<IDamageable>() ?? other.GetComponentInParent<IDamageable>();
        if (target != null)
        {
            if (target.TakeDamage(damage, transform.position))
            {
                relicSystem?.NotifyDealtDamage(other.gameObject);
            }
            Destroy(gameObject);
            return;
        }

        if (!other.isTrigger && PlayerRelicSystem.IsSolidWorldLayer(other.gameObject.layer))
        {
            Destroy(gameObject);
        }
    }
}

public class AcidCloudZone : MonoBehaviour
{
    private float remainingTime;
    private float dps;
    private float tickTimer;
    private GameObject owner;
    private PlayerRelicSystem relicSystem;
    private Vector3 baseScale;

    public void Initialize(float duration, float damagePerSec, GameObject ownerObj, PlayerRelicSystem relics)
    {
        remainingTime = duration;
        dps = damagePerSec;
        owner = ownerObj;
        relicSystem = relics;
        baseScale = transform.localScale;
        // Gây sát thương ngay nhịp đầu tiên khi bình vỡ (sau 0.1s) rồi mỗi 1.0s
        tickTimer = 0.1f;
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        remainingTime -= dt;
        if (remainingTime <= 0f) { Destroy(gameObject); return; }

        // Hiệu ứng sương axit phập phồng nhẹ
        float pulse = 1f + 0.05f * Mathf.Sin(Time.time * 4.5f);
        transform.localScale = new Vector3(baseScale.x * pulse, baseScale.y * pulse, 1f);

        tickTimer -= dt;
        if (tickTimer <= 0f)
        {
            tickTimer = 1.0f;
            float mult = relicSystem != null ? relicSystem.DamageDealtMultiplier : 1f;
            int tickDmg = Mathf.Max(1, Mathf.RoundToInt(dps * mult));
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 3.0f);
            foreach (Collider2D h in hits)
            {
                if (h == null || h.gameObject == owner || (owner != null && h.transform.IsChildOf(owner.transform))) continue;
                IDamageable target = h.GetComponent<IDamageable>() ?? h.GetComponentInParent<IDamageable>();
                if (target != null && target.TakeDamage(tickDmg, transform.position, 0f))
                {
                    relicSystem?.NotifyDealtDamage(h.gameObject);
                }
            }
        }
    }
}
