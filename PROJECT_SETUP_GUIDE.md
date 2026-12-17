# Time_Knight — Hướng dẫn Setting & Quy chuẩn Dự án

Tài liệu này tổng hợp các thiết lập cốt lõi, quy ước thư mục, thông số kỹ thuật và quy trình dựng map nhiều scene để mọi thành viên trong nhóm làm việc đồng bộ trên dự án **Time_Knight**.

---

## 1. Thông số kỹ thuật chung (Core Settings)

| Hạng mục | Thiết lập hiện tại / Quy chuẩn | Ghi chú |
| :--- | :--- | :--- |
| **Unity Version** | `6000.6.0f1` (Unity 6) | Mở đúng phiên bản này để tránh xung đột scene/prefab. |
| **Render Pipeline** | URP 2D (`com.unity.render-pipelines.universal` `17.6.0`) | Dùng `Assets/Settings/UniversalRP.asset` và `Renderer2D.asset`. |
| **Độ phân giải chuẩn** | `1920 × 1080` (Tỉ lệ `16:9`) | Cài đặt cửa sổ Game view theo `16:9` hoặc `1920x1080` khi test map. |
| **Input System** | **New Input System** (`activeInputHandler = 1`) | Không dùng `Input.GetKey` cũ; dùng `UnityEngine.InputSystem` và `Assets/Settings/InputSystem_Actions.inputactions`. |
| **Packages 2D chính** | `2D Tilemap`, `2D Tilemap Extras`, `2D Aseprite`, `2D Animation`, `2D SpriteShape` | Đã cài sẵn trong `Packages/manifest.json`. |

---

## 2. Cấu trúc thư mục chuẩn (`Assets/`)

Mọi asset mới phải đặt đúng thư mục theo chức năng và 4 khu vực chuẩn (`Slums`, `Sewers`, `Factory`, `RichDistrict` + `Elevator`):

```text
Assets/
├── Animations/                 # Toàn bộ AnimationClip (.anim) & AnimatorController (.controller)
│   ├── Bosses/                 # Factory/
│   ├── Enemies/                # Factory/, RichDistrict/, Sewers/, Slums/
│   ├── Environment/            # Cửa, piston, van hơi, FoundryGate/
│   ├── Items/
│   └── Player/                 # Clip & controller chính (+ Legacy/)
├── Art/                        # Toàn bộ hình ảnh, sprite, tilemap, font, material
│   ├── Backgrounds/            # Parallax background: Factory/, RichDistrict/, Slums/
│   ├── Characters/
│   │   ├── Bosses/             # Factory/
│   │   ├── Enemies/            # Factory/, RichDistrict/ (Extracted, Source), Sewers/, Slums/
│   │   ├── NPCs/
│   │   └── Player/             # .aseprite chính, RichDistrict/, Legacy/
│   ├── Environment/            # Props & môi trường: Elevator/, Factory/, RichDistrict/, Sewers/
│   ├── Fonts/                  # Font chữ (.ttf)
│   ├── Items/                  # Relics/
│   ├── Materials/              # Material VFX / Shader 2D
│   ├── Tilemaps/               # Thống nhất toàn bộ Tilemap tại một nơi
│   │   ├── Palettes/           # Tile Palette (.prefab): Factory/, RichDistrict/, Slums/
│   │   ├── Tiles/              # Tile assets (.asset): Factory/, RichDistrict/, Slums/
│   │   └── Tilesets/           # File gốc .aseprite / .png: Factory/, RichDistrict/, Sewers/, Slums/
│   ├── UI/                     # Icon, thanh máu, khung UI, TimeKnight_Tools.aseprite
│   └── VFX/                    # PixelFX/
├── Audio/                      # Nhạc nền (BGM) & hiệu ứng âm thanh (SFX)
├── Prefabs/
│   ├── Enemies/                # Factory/, RichDistrict/, Sewers/, Slums/, Projectiles/
│   ├── Environment/            # Factory/, Hazards/, Mechanics/
│   ├── Level/                  # NextLevel, ScenePortal, SpawnPoint, CameraBounds...
│   ├── Managers/               # GameManager, AudioManager (DontDestroyOnLoad)
│   ├── Player/                 # Player.prefab
│   ├── UI/                     # GameplayUI, PauseMenu, màn hình chuyển cảnh
│   └── VFX/                    # PF_VFX_*
├── Resources/                  # Chỉ chứa asset cần Resources.Load() (VD: ToolIconCatalog.asset)
├── Scenes/
│   ├── Levels/
│   │   ├── Slums/              # Slum_Room_01, Slums_Combined...
│   │   ├── Elevator/           # ElevatorShaft
│   │   ├── Sewers/             # Sewers_Combined...
│   │   ├── Factory/            # Level101 .. Level105
│   │   └── RichDistrict/       # RichDistrictMap
│   ├── Templates/              # Level_Template dùng để nhân bản scene mới
│   └── UI/                     # MainMenu, Loading...
├── ScriptableObjects/          # Toàn bộ ScriptableObject dữ liệu gameplay
│   ├── Enemies/                # Factory/, RichDistrict/, Sewers/, Slums/
│   └── Player/                 # DefaultPlayerData.asset
├── Scripts/
│   ├── Core/                   # HealthSystem, Camera/, Combat/, Data/, Managers/, Systems/
│   ├── Editor/                 # Công cụ Unity Editor (tên thư mục bắt buộc là Editor)
│   ├── Enemies/                # AI/, Bosses/, Core/, Factory/, Projectiles/, RichDistrict/
│   ├── Level/                  # Script level + Environment/, Hazards/, Mechanics/
│   ├── Player/                 # PlayerController, PlayerCombat, PlayerHealth...
│   ├── UI/                     # HUD, Menu, Inventory, HealthBar, ToolIconCatalog...
│   └── VFX/                    # DashAfterImageGhost, OneShotSpriteVFX
├── Settings/                   # Thiết lập hệ thống Unity (URP, Renderer2D, InputSystem, Physics2D)
└── TextMesh Pro/               # Gói tài nguyên chuẩn của TextMesh Pro (không di chuyển)
```

> **Quy tắc Git & Meta:** Luôn di chuyển hoặc đổi tên file **bên trong cửa sổ Project của Unity Editor** (không kéo thả ngoài Windows Explorer) để không làm đứt liên kết file `.meta`.

---

## 3. Import Settings cho Art & Tileset (Pixel Art 64×64)

Để lưới Tilemap khớp chính xác `1 ô = 1 Unity unit` và giữ sắc nét cho pixel art:

1. **Tilesets (`64×64` — `.aseprite` / `.png`)**:
   - **Pixels Per Unit (PPU)**: `64`
   - **Filter Mode**: `Point (no filter)`
   - **Compression**: `None`
2. **Nhân vật & Quái vật**:
   - Đặt chung **PPU = `64`** để tỉ lệ khớp với gạch (nhân vật cao khoảng `1.8 – 2.2` units ≈ `115 – 140 px`).
   - Đặt **Pivot** thống nhất: nhân vật đứng trên mặt đất nên để `Bottom` (hoặc `Bottom Center`) để dễ căn trên nền gạch.

---

## 4. Tags, Physics Layers & Sorting Layers

### 4.1. Tags hiện có (`TagManager.asset`)
- `Ground`
- *(Khi mở rộng thêm)*: nên bổ sung `Player`, `Enemy`, `Interactable`, `Hazard`, `Portal`.

### 4.2. Physics Layers (Dùng cho va chạm & Raycast/Overlap)
Trong `ProjectSettings/TagManager.asset` hiện đang có các layer:
- Layer `6`: `Background `
- Layer `7`: `Tilemap_BG `
- Layer `8`: `Ground ` *(Dùng cho `groundLayer` trong `PlayerController.cs`)*
- Layer `9`: `Player `
- Layer `10`: `Foreground `

> **Lưu ý quan trọng:** Các Layer `6–10` hiện đang có **1 khoảng trắng (`' '`) ở cuối tên** trong `TagManager.asset`. Khi gán Layer qua Inspector thì chọn bình thường, nhưng nếu sau này viết code gọi `LayerMask.NameToLayer("Ground")`, nhóm cần xóa khoảng trắng thừa trong `Edit > Project Settings > Tags and Layers` (sửa thành `Background`, `Tilemap_BG`, `Ground`, `Player`, `Foreground`) để tránh lỗi không tìm thấy Layer.

*(Gợi ý bổ sung thêm Layer)*: `Enemy`, `Portal`, `OneWayPlatform`, `CameraBounds`.

### 4.3. Sorting Layers (Thứ tự hiển thị từ sau ra trước)
Đã cấu hình sẵn trong `TagManager.asset`:
1. `Default`
2. `Background` (Nền trời / cảnh xa parallax)
3. `Tilemap_BG` (Tường nền phía sau, cột trụ, chi tiết không va chạm)
4. `Ground` (Đất, tường, bệ đứng có va chạm)
5. `Player` (Nhân vật chính, quái vật, vật thể tương tác chính)
6. `Foreground` (Tiền cảnh che nhẹ phía trước như dây leo, bóng tối, bụi cỏ)

---

## 5. Camera & Kích thước Room (Phong cách Hollow Knight)

### 5.1. Camera chuẩn
- **Projection**: `Orthographic`
- **Orthographic Size khuyến nghị**: **`7`** (tỉ lệ `16:9` — hiện tại `SampleScene.unity` đang để mặc định `5`, nên nâng lên `7` khi dựng map chính để có tầm nhìn rộng kiểu Hollow Knight).
- Với `Size = 7` và `1 tile = 1 unit`:
  - **1 màn hình nhìn thấy** = **`~25` ô ngang × `14` ô cao** (`24.89 × 14` units).
- **Camera Bounds (Confiner)**: Mỗi scene cần có vùng giới hạn (PolygonCollider2D / BoxCollider2D đặt ở layer riêng không va chạm với Player) để khóa camera không quay ra khoảng trống ngoài mép map.

### 5.2. Kích thước khuyến nghị theo từng loại Room (Scene)

| Loại Room | Số màn hình (khi `Camera Size = 7`) | Kích thước theo ô Tile (`64×64`) | Công dụng |
| :--- | :--- | :--- | :--- |
| **Phòng nhỏ / Bench / Shop / NPC** | `1 – 1.5` ngang × `1` cao | **`25–38` × `14–16` ô** | Phòng nghỉ, lưu game, phòng chuyển tiếp. |
| **Phòng Boss** | `1.5 – 2.5` ngang × `1 – 1.5` cao | **`38–62` × `14–21` ô** | Đủ rộng để né đòn nhưng vẫn bao quát toàn bộ Boss. |
| **Hành lang / Room khám phá ngang** | `3 – 6` ngang × `1.5 – 2.5` cao | **`75–150` × `21–35` ô** | Nối các khu vực, có quái, bẫy và đường tắt. |
| **Giếng dọc (Vertical Shaft)** | `1 – 1.8` ngang × `4 – 8` cao | **`25–45` × `56–112` ô** | Trục dọc nối nhiều cửa rẽ trái/phải sang các room khác. |
| **Room lớn / Quảng trường trung tâm** | `4 – 6` ngang × `3 – 5` cao | **`100–150` × `42–70` ô** | Giao lộ nhiều nhánh đường, nhiều tầng platform. |

### 5.3. Tỉ lệ bên trong Room
- **Chiều cao hành lang tối thiểu**: `5 – 6` ô.
- **Chiều cao phòng thông thường**: `8 – 12` ô.
- **Kích thước cửa chuyển Scene (Portal)**: cao `4 – 5` ô (cửa ngang) hoặc rộng `4 – 6` ô (hố chuyển dọc).
- **Độ dày tường biên ngoài Room**: Vẽ thêm **`4 – 6` ô** ra ngoài vùng chơi được ở cả 4 phía để khi Camera chạm biên không bị hở nền xanh.

---

## 6. Thiết lập Physics 2D & Cấu trúc chuẩn của 1 Scene

### 6.1. Physics 2D (`Physics2DSettings.asset`)
- **Gravity mặc định**: `(0, -9.81)`
- Trên `Player` (`PlayerController.cs` đang có `moveSpeed = 7`, `jumpForce = 12`):
  - Lưu ý: nếu để `Rigidbody2D.GravityScale = 1`, nhân vật sẽ bay khá cao (~7.3 ô) và nhẹ. Trước khi chốt thiết kế độ cao trần/hố nhảy cho các scene, hãy thống nhất `GravityScale` (khuyến nghị `2.5 – 3.5` và điều chỉnh `jumpForce` tương ứng) trên **`Player.prefab`**.

### 6.2. Cấu trúc Hierarchy chuẩn trong mỗi Scene (`Level_Template`)
Khi tạo scene mới, nhân bản từ `Assets/Scenes/Templates/Level_Template` với cấu trúc sau:

```text
SceneName (VD: Slums_01)
├── --- MANAGERS ---
│   ├── LevelManager
│   └── SpawnPoints          # Chứa các điểm xuất phát khi đi từ scene khác tới
├── --- LIGHTING ---
│   └── Global Light 2D      # Ánh sáng URP 2D
├── --- WORLD ---
│   └── Grid (Cell Size: 1, 1, 0)
│       ├── Background_Tilemap   (Sorting: Background, không Collider)
│       ├── Tilemap_BG           (Sorting: Tilemap_BG, không Collider)
│       ├── Ground_Tilemap       (Layer: Ground, Sorting: Ground, có Collider)
│       └── Foreground_Tilemap   (Sorting: Foreground, không Collider)
├── --- ENTITIES ---
│   ├── Player (Prefab)
│   └── Enemies
└── --- TRANSITIONS ---
    └── Portals              # Các cổng Trigger chuyển sang scene kế tiếp
```

**Cài đặt bắt buộc trên `Ground_Tilemap`:**
- Gắn `Tilemap Collider 2D` → tick chọn **`Used By Composite`** (hoặc `Composite Operation: Merge`).
- Gắn `Composite Collider 2D`.
- Gắn `Rigidbody2D` → đặt **Body Type = `Static`** (tránh map bị rơi xuống dưới!).
- Đặt **Layer = `Ground`** để `groundCheck` của `PlayerController` nhận diện được mặt đất.

---

## 7. Quy trình tạo Scene mới cho thành viên

1. **Nhân bản Scene mẫu**: Copy `Level_Template` vào đúng thư mục khu vực (VD: `Assets/Scenes/Levels/Slums/Slums_01.unity`).
2. **Đăng ký Build**: Mở `File > Build Profiles` (hoặc `Build Settings`), kéo scene mới vào **Scene List** để `SceneManager.LoadScene()` hoạt động được.
3. **Graybox trước, Art sau**:
   - Bước 1: Vẽ khung địa hình bằng `Ground_Tilemap`, đặt `SpawnPoints` và `Portals`, bấm **Play** test cảm giác nhảy và khoảng cách bệ.
   - Bước 2: Đặt quái vật, bẫy, vật phẩm tương tác.
   - Bước 3: Vẽ `Tilemap_BG`, `Background_Tilemap`, `Foreground_Tilemap`, đặt `Light 2D` và `Camera Bounds`.
4. **Không sửa trực tiếp thông số Player trong Scene**: Mọi thay đổi về tốc độ, lực nhảy, collider của nhân vật phải **Apply vào `Player.prefab`** (hoặc sửa thẳng trong Prefab Mode) để áp dụng đồng bộ cho toàn bộ các scene.
