# TÀI LIỆU THIẾT KẾ MAP CHI TIẾT (MASTER LEVEL DESIGN DOCUMENT)

> **Dự án:** Time Knight *(2D Side-Scrolling Action-Platformer / Metroidvania)*  
> **Cơ sở thiết kế:** Chuyển thể trực tiếp 100% cấu trúc không gian từ bản vẽ phác thảo gốc của tác giả  
> **Hệ quy chiếu kỹ thuật:** Unity 2D URP — Grid `1 Tile = 1 Unity Unit` *(Tài liệu thiết lập gốc dùng `32×32 px, 32 PPU`; dự án Unity thực tế [PROJECT_SETUP_GUIDE.md](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Tile_project/PROJECT_SETUP_GUIDE.md) dùng `64×64 px, 64 PPU, Camera Size = 7` → `~25 × 14 ô/màn hình`)*  
> **Tài liệu liên quan trong dự án:** [Game_Map_Design_And_Art_Bible.md](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/game_map_design_and_art_bible.md) · [PROJECT_SETUP_GUIDE.md](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Tile_project/PROJECT_SETUP_GUIDE.md) · [Khu Ổ Chuột](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/chi_tiet_khu_vuc_o_chuot.md) · [Nhà Máy](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/chi_tiet_khu_vuc_nha_may.md) · [Cống Ngầm](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/chi_tiet_khu_vuc_cong_ngam.md) · [Khu Nhà Giàu](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Upper_District_Tileset_Art_Guide.md) · [Dinh Thự & Boss](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Mansion_And_Boss_Arena_Tileset_Guide.md)

---

## 1. GIẢI MÃ BẢN VẼ MINH HỌA & KIẾN TRÚC TỔNG THỂ

Bản vẽ phác thảo chia thế giới thành **5 khối không gian liên hoàn** theo trục dọc (Vertical Stratification) kết hợp vòng lặp kết nối ngầm (Metroidvania Shortcuts). Mọi đường nét, khoảng hở, mũi tên đứt đoạn và nhãn ghi chú trên bản vẽ đều mang ý nghĩa thiết kế gameplay cụ thể:

| Ký hiệu trên bản vẽ | Vị trí hình học trên ảnh gốc | Chức năng Level Design trong game 2D Side-Scrolling |
| :--- | :--- | :--- |
| **Khu ổ chuột** *(Cam)* | Khối chữ L ngược chiếm phần giữa-trái | Khu vực khởi đầu (Act 1), dạy nhảy/chiến đấu cơ bản, giải đố thu thập 2 chìa khóa mở Boss 1. |
| **Nhà** | Ô vuông góc trên-trái của Khu ổ chuột, hở 2 cạnh (dưới & phải) | **Phòng xuất phát (Spawn) & Điểm lưu (Save Hub)**. Cửa dưới tụt xuống mê cung ổ chuột; cửa phải dẫn tới vách `Đường ẩn`. |
| **Đường ẩn** *(Khối gạch chéo)* | Kẹp giữa `Nhà` và `Chợ` ở hành lang trên | **Tường giả / Vách gỗ mục có thể phá hủy** (Destructible Wall). Chém vỡ để đi thẳng từ `Nhà` sang `Chợ`, bỏ qua toàn bộ tuyến dưới. |
| **Chợ** | Hành lang trên-phải của Khu ổ chuột, thông sang giếng thang máy | **Vùng an toàn (Safe Hub)**: NPC nâng cấp kiếm, bán vật phẩm hồi phục, gợi ý lore. Thông thẳng sang điểm dừng giữa của `Thang máy`. |
| **Key 1** + mũi tên đứt | Góc đáy-trái Khu ổ chuột, mũi tên cong lên-phải về `Boss` | Chìa khóa 1/2 nằm ở bãi phế liệu ngập nước thấp nhất; sau khi nhặt, tuyến đường dẫn chéo lên đấu trường Boss 1. |
| **Key 2** + mũi tên đứt | Tầng lửng phía trên `Boss`, mũi tên chỉ thẳng xuống `Boss` | Chìa khóa 2/2 nằm trên gác xép kho hàng ngay trên trần phòng Boss 1; nhặt xong nhảy tụt xuống cổng `Boss`. |
| **Boss** *(trong Khu ổ chuột)* | Ô chữ nhật góc dưới-phải của thân trên Khu ổ chuột | **Đấu trường Boss 1 (Junk Goliath)**. Cần `Key 1 + Key 2` để mở cửa vào; hạ xong mở khóa **Wall Jump** và thông cửa phải ra `Thang máy`. |
| **Cửa cống** *(kèm vạch xanh)* | Mép đáy phần nhô xuống trái của Khu ổ chuột | Cổng sắt dẫn từ Khu ổ chuột xuống **Khu cống ngầm** (lối vào chính của tầng ngầm). |
| **Nắp cống** *(trái, chữ nhỏ)* | Kẹp ngoài góc trên-trái sát `Nhà`, nối vào rãnh xanh dọc mép trái | **Lối tắt một chiều từ dưới lên (Shortcut)**: Leo từ đáy Cống Ngầm theo khe đứng mép trái lên phá chốt để về thẳng hiên `Nhà`. |
| **2 vạch ngang màu xanh** *(trên tường trái Khu ổ chuột)* | Dọc vách ngăn giữa khe đứng Cống Ngầm và Khu ổ chuột | 2 cửa sổ song sắt / hốc nghỉ thông gió giúp người chơi nhìn thấy khe ống cống từ Khu ổ chuột (Foreshadowing), kích thích tò mò. |
| **Thang máy** + đường đứt đứng | Trục dọc chính giữa bản đồ, 1 hộp đáy + 2 hộp nét đứt ở giữa & đỉnh | **Trục xương sống kết nối 3 tầng**: Đáy (từ Boss 1) → Điểm dừng giữa (`Chợ` ↔ `Cửa chính`) → Điểm dừng đỉnh (`Thành phố`). |
| **Cửa chính** *(gạch chân đỏ)* | Vách trái tầng giữa của khối chữ nhật đứng bên phải | Lối vào chính thức của **Nhà Máy (The Factory)**, đối diện trực tiếp điểm dừng giữa của `Thang máy`. |
| **BOSS** *(khối chữ nhật phải)* | Buồng treo ở đỉnh trên cùng của khối phải | **Đấu trường Boss 2 (Overheated Core Automaton)**. Hạ xong nhận **Double Jump** + **Thẻ thang máy Tầng 3**. |
| **Nắp cống** *(phải, chữ nhỏ)* | Góc dưới-phải bên dưới sàn đáy khối Nhà Máy | **Lối thoát bí mật từ Tiền sảnh Nhà Máy xuống Cống Ngầm**, tạo vòng lặp backtrack không cần quay lại thang máy. |
| **Khu cống ngầm** *(Xanh lá)* | Bao bọc toàn bộ đáy bản đồ và uốn thành khe dọc mép trái | **Khu vực phụ Metroidvania (Non-linear Hub)** chứa hồ axit, Mini-Boss và đường tắt nối 3 vùng. |
| **Khu nhà giàu / Thành phố** *(Xanh dương)* | Khối ngang lớn ở trên-trái, nằm ngay trên `Khu ổ chuột` | **Act 3 (High-City)**: Khu phố thượng lưu đòi hỏi thuần thục cả `Wall Jump + Double Jump + Dash`. |
| **Dinh thự + Boss cuối** | Khối chữ L góc trên-trái của `Khu nhà giàu`, cửa mở phía trên-phải | **Chặng cuối (Climax)**: Lâu đài quý tộc và Phòng Ngai Vàng của **Boss Cuối (Lord of Time)**. |

### Sơ đồ liên kết không gian chuẩn (Spatial Connectivity Graph)

```mermaid
flowchart TB
    subgraph T3["TẦNG 3: KHU NHÀ GIÀU (X: 0..136, Y: 92..140)"]
        direction RL
        City["Thành Phố (X: 48..136)"] --> Mansion["Dinh Thự + BOSS CUỐI (X: 0..48, Y: 112..140)"]
    end

    subgraph SHAFT["TRỤC THANG MÁY (X: 136..168, Y: 32..140)"]
        E3["Điểm dừng 3: Tầng Thượng (Y: 96)"]
        E2["Điểm dừng 2: Tầng Giữa (Y: 68)"]
        E1["Buồng Đáy: Thang máy (Y: 34)"]
        E1 -. "Kích hoạt sau Boss 1" .-> E2
        E2 -. "Mở khóa bằng Key từ Boss 2" .-> E3
    end

    subgraph T2["TẦNG 2: THÁP NHÀ MÁY (X: 168..220, Y: 32..140)"]
        F_Boss["Đỉnh Tháp: BOSS 2 (Y: 118..138)"]
        F_Climb["Tháp Ống Khói & Lò Đúc (Y: 50..118)"]
        F_Main["Cửa Chính & Tiền Sảnh (Y: 34..76)"]
        F_Main --> F_Climb --> F_Boss
    end

    subgraph T1["TẦNG 1: KHU Ổ CHUỘT (X: 12..136, Y: 10..92)"]
        Home["Nhà (Spawn/Save)"]
        Secret["Đường Ẩn (Vách phá)"]
        Market["Chợ Đen (Safe Hub)"]
        Key1["Key 1 (Đáy trái)"]
        Key2["Key 2 (Gác lửng)"]
        Boss1["BOSS 1: Junk Goliath"]

        Home -- "Phá vách" --> Secret --> Market
        Home -- "Cửa đáy" --> Key1
        Home -- "Cửa đáy" --> Key2
        Market -- "Tụt xuống" --> Key2
        Key1 -. "Mũi tên 1" .-> Boss1
        Key2 -. "Mũi tên 2" .-> Boss1
        Boss1 -- "Cửa phải" --> E1
    end

    subgraph T0["TẦNG ĐÁY: KHU CỐNG NGẦM (CẬP NHẬT THEO BẢN PHÁC THẢO MỚI)"]
        S_Gate["Cửa vào từ Key 1 (trái)"]
        S_Pocket["SEW-01: Hốc Đáy Trái"]
        S_Main["SEW-02: Khoang Cống Chính (Hồ Axít)"]
        S_Boss["SEW-03: Phòng Boss (Góc dưới-phải)"]
        S_Loop["SEW-04: Hành Lang Chữ ┐ (Nóc Boss & Trục Phải)"]
        S_ManholeR["Cổng Nối Nhà Máy (↓ góc trên-phải)"]

        S_Gate --> S_Pocket <--> S_Main
        S_Main -->|"Cửa dưới-trái"| S_Boss
        S_Boss <-->|"Cửa dưới-phải"| S_Loop
        S_Loop <--> S_Main
        S_Loop <--> S_ManholeR
    end

    E3 --> City
    Market <--> E2
    E2 <--> F_Main
    F_Main <--> S_ManholeR
    Key1 --> S_Gate
```

---

## 2. QUY CHUẨN VẬT LÝ & THÔNG SỐ PLATFORMING (LEVEL METRICS)

Để mọi cú nhảy trong game 2D side-scrolling đều **chính xác, công bằng và có cảm giác điều khiển mượt mà**, toàn bộ kích thước phòng, khe hở, bề rộng tường và độ cao bục nhảy được tính toán trực tiếp từ `PlayerController.cs` trong [game_map_design_and_art_bible.md](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/game_map_design_and_art_bible.md).

### 2.1. Thông số nhân vật & cấu hình Unity khuyên dùng

| Thông số | Giá trị trong Code / Khuyến nghị | Diễn giải kỹ thuật |
| :--- | :--- | :--- |
| **Kích thước Sprite / Collider** | `32x48 px` (`1.0 × 1.5 Tiles`) | Rộng `0.85 u`, Cao `1.45 u` (CapsuleCollider2D). Lọt vừa hành lang cao tối thiểu `2.5–3 Tiles`. |
| **Grid chuẩn & PPU** | `32x32 px` · `32 PPU` | `1 Tile = 1.0 Unity Unit`. |
| **Tốc độ chạy (`moveSpeed`)** | `8.0 u/s` (`8 Tiles/giây`) | Chạy hết 1 màn hình rộng 21 Tiles mất ~2.6 giây. |
| **Lực nhảy (`jumpForce`)** | `13.0 u/s` | Đã định nghĩa trong `PlayerController.cs`. |
| **Trọng lực (`gravityScale`)** | **Khuyến nghị `2.5`** *(g = 24.525 m/s²)* | Tạo cảm giác nhảy đầm, ít lơ lửng; rơi nhanh hơn nhẹ (`fallMultiplier = 1.25`) giúp combat sắc nét. |
| **Nhảy đôi (`Double Jump`)** | `12.35 u/s` (`jumpForce * 0.95`) | Mở khóa sau **Boss 2**; kèm `Steam Thruster VFX`. |
| **Trượt tường (`wallSlidingSpeed`)** | `2.0 u/s` | Mở khóa cùng Wall Jump sau **Boss 1**. |
| **Bật tường (`wallJumpForce`)** | `(10.0, 13.0)` | Bật ngang mạnh, đủ vượt khe đứng rộng `4–6 Tiles`. |
| **Lướt né (`Dash` - Khuyến nghị)** | Tốc độ `18 u/s` trong `0.18s` (~`3.2 Tiles`) | Cooldown `0.6s`, có `i-frame` `0.15s` để né đòn quét và vượt bẫy laser. |
| **Camera (16:9, 1080p)** | `Orthographic Size = 6.0` | Vùng nhìn chuẩn: **Rộng `21.3 Tiles` × Cao `12 Tiles`**. |

### 2.2. Bảng giới hạn thiết kế địa hình (Golden Platforming Metrics)

Dựa trên $v_0 = 13$, $g = 24.525$, mọi Level Designer **bắt buộc** tuân thủ biên độ sau khi đặt Tile:

| Loại thao tác | Công thức / Giới hạn vật lý | Thông số đặt bục AN TOÀN (Design Limit) | Thông số tối đa tuyệt đối (Hard Limit) |
| :--- | :--- | :--- | :--- |
| **Nhảy đơn lên cao** | $H_1 = \frac{13^2}{2 \times 24.525} = 3.44\text{ Tiles}$ | **2.0 – 3.0 Tiles** | `3.2 Tiles` |
| **Nhảy đơn qua hố ngang** | $D_1 = 8 \times \frac{2 \times 13}{24.525} = 8.48\text{ Tiles}$ | **4.0 – 6.0 Tiles** | `7.5 Tiles` |
| **Nhảy đôi lên cao** | $H_2 \approx 3.44 + 3.11 = 6.55\text{ Tiles}$ | **4.5 – 5.5 Tiles** | `6.0 Tiles` |
| **Nhảy đôi qua hố ngang** | $D_2 \approx 16.5\text{ Tiles}$ (không Dash) | **9.0 – 12.0 Tiles** | `14.0 Tiles` |
| **Nhảy đôi + Dash ngang** | $D_{2+Dash} \approx 19.7\text{ Tiles}$ | **13.0 – 15.0 Tiles** | `17.5 Tiles` |
| **Khe Wall Jump Zic-Zac** | Tầm bật ngang `10 u/s` | Rộng **4.0 – 6.0 Tiles** / Bước cao **3.0 – 4.5 Tiles** | Rộng `7.0 Tiles` |
| **Chiều cao hành lang** | Tối thiểu `1.5 Tiles` (nhân vật) | **4.0 – 6.0 Tiles** (đủ chỗ nhảy né quái) | `3.0 Tiles` (ống chui/đường ẩn) |

> [!TIP]
> **Quy tắc Golden Gating (Chống gian lận nhảy sớm):**
> - Mọi bục bắt buộc dùng **Wall Jump** phải đặt ở độ cao **≥ 4.5 Tiles** (cao hơn `Hard Limit` nhảy đơn `3.2 Tiles`), hoặc thiết kế thành ống đứng hẹp không có bục bậc thang.
> - Mọi bục hoặc hố axit bắt buộc dùng **Double Jump** phải cao **≥ 5.0 Tiles** không có tường bám hai bên, hoặc hố rộng **≥ 9.0 Tiles** (lớn hơn `Hard Limit` nhảy đơn `7.5 Tiles`).

---

## 3. BẢN ĐỒ TỌA ĐỘ TỔNG THỂ (MASTER WORLD GRID: 220 × 140 TILES)

Toàn bộ thế giới được ghép liền mạch trong một Scene chính (hoặc Multi-Scene Additive Streaming) trên lưới **220 Tiles ngang × 140 Tiles cao** (`7040 × 4480 px`), với gốc tọa độ `(0, 0)` tại góc dưới-trái ngoài cùng của Khu Cống Ngầm:

```
Y = 140 +----------------------------------+-------+---------------+
        |  DINH THỰ +                      |       |               |
Y = 112 |  BOSS CUỐI      THÀNH PHỐ        |       |   [ BOSS 2 ]  |
        |  (X:0..48)      (KHU NHÀ GIÀU)   |       |  (X:178..210) |
Y =  92 +-------+--------------------------+ THANG |               |
        | C |Nhà|  Đường  |     Chợ        |       |   THÁP        |
        | Ố |   |   ẩn    |                |  MÁY  |   NHÀ MÁY     |
Y =  68 | N |   +---------+-----+          |       |  (Cửa chính   |
        | G |                   |  Key 2   |  [ ]  |<-- X:168)     |
        |   |   KHU Ổ CHUỘT     +----------+       |               |
Y =  32 | T |                   | BOSS 1   |-[TM]  +---------------+
        | R |                   +----------+-------+       Nắp cống|
Y =  10 | Á | Key 1    Cửa cống |     KHU CỐNG NGẦM (ĐÁY)          |
Y =   0 +---+-------------------+----------------------------------+
       X=0  12        68  78    136       168    208   220
```

### Bảng phân bổ tọa độ 5 Đại Khu Vực

| Mã khu vực | Tên phân khu | Tọa độ X (Tiles) | Tọa độ Y (Tiles) | Kích thước (Tiles / px) | Tương ứng trên bản vẽ |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **ZONE-01** | **Khu Ổ Chuột** | `12 → 136` | `10 → 92` *(lõm phải từ Y=32)* | `124 × 82` (`3968 × 2624 px`) | Khối cam trung tâm-trái |
| **ZONE-02** | **Trục Thang Máy** | `136 → 168` | `32 → 140` | `32 × 108` (`1024 × 3456 px`) | Trục đứng ở giữa |
| **ZONE-03** | **Tháp Nhà Máy** | `168 → 220` | `32 → 140` | `52 × 108` (`1664 × 3456 px`) | Khối chữ nhật đứng bên phải |
| **ZONE-04** | **Khu Cống Ngầm** | `0 → 220` | `0 → 32` *(+ khe `0..12, Y=10..92`)* | Bao đáy + sườn trái | Vùng viền xanh lá ở đáy & mép trái |
| **ZONE-05** | **Khu Nhà Giàu & Dinh Thự** | `0 → 136` | `92 → 140` | `136 × 48` (`4352 × 1536 px`) | Khối xanh dương trên-trái |

---

## 4. THIẾT KẾ CHI TIẾT TỪNG PHÂN KHU & TỪNG PHÒNG

### 4.1. ZONE-01: KHU Ổ CHUỘT (THE SLUMS)

> **Vai trò:** Khu vực khởi đầu (Act 1) · **Kỹ năng yêu cầu:** Chạy, Nhảy đơn, Chém (4 hướng), Dash  
> **Phần thưởng cốt lõi:** **Wall Jump** (từ Boss 1) · **Độ dài dự kiến:** 10–15 phút khám phá

#### Quy chuẩn độ rộng & gióng hàng thực tế theo `Tile_project` (`64×64 px`, `Camera Size = 7` → `25 × 14 ô/màn hình`)

Theo [PROJECT_SETUP_GUIDE.md](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Tile_project/PROJECT_SETUP_GUIDE.md) (`PPU = 64`, `Camera Orthographic Size = 7`, `moveSpeed = 7 ô/giây`), tổng độ rộng lý tưởng cho **toàn bộ Khu Ổ Chuột là `130 – 140 ô` (`~5.2 – 5.6` màn hình ngang)**. Các phòng được gióng thẳng hàng dọc theo 3 cột để vừa khớp bản vẽ phác thảo, vừa tối ưu cho cả **1 Scene lớn (`7 Camera Bounds`)** lẫn **nhiều Scene nối Portal**:

```text
|<-------------- 130 - 140 ô (5.2 - 5.6 màn hình) ------------->|
|<-- 30 ô -->|<----- 45 ô ----->|<----------- 55 ô ------------>|
+------------+------------------+-------------------------------+
|    NHÀ     |    ĐƯỜNG ẨN      |             CHỢ               | -> Thang máy
|  (28-30 ô) |    (45-50 ô)     |          (50-55 ô)            |    (Tầng giữa)
+------------+------------------+---------------+---------------+
|                                               |     KEY 2     |
|           KHU Ổ CHUỘT CHÍNH                   |   (45-50 ô)   |
|               (80-85 ô)                       +---------------+
|                                               |    BOSS 1     | -> Thang máy
+-----------------------------------+-----------+   (45-50 ô)   |    (Đáy)
|         VỰC KEY 1 & CỬA CỐNG      |           +---------------+
|              (75-80 ô)            |  (Khu Cống Ngầm bước lên)
+-----------------------------------+
```

> [!NOTE]
> Khi dựng mỗi Scene/Room thực tế trong Unity, vẽ dày thêm **`4–6 ô` tường biên ngoài** ở 4 phía ngoài vùng chơi để khi Camera chạm `CameraBounds` không bị lọt khoảng trống nền xanh.

#### Danh sách & kích thước khuyến nghị từng phòng Khu Ổ Chuột

| Mã phòng | Tên phòng | Độ rộng chuẩn (`Camera Size = 7`) | Quy đổi màn hình | Chiều cao gợi ý | Kết nối vào / ra | Vai trò gameplay |
| :--- | :--- | :---: | :---: | :---: | :--- | :--- |
| **SLM-01** | **Nhà (Home / Spawn)** | **`28 – 30 ô`** | `~1.2` màn hình | `14 – 16 ô` | Phải → `SLM-02` (vách phá); Dưới → `SLM-04`; Trái (khóa) ← `SEW-04` | Spawn, Save Bed, đồng hồ lấy kiếm, tạo cảm giác ấm cúng. |
| **SLM-02** | **Đường Ẩn (Secret Passage)** | **`45 – 50 ô`** | `~1.8 – 2.0` màn hình | `12 – 14 ô` *(ống cao `6–7 ô`)* | Trái ← `SLM-01` (vách phá); Phải → `SLM-03` | Hành lang đầu (`~15 ô`) + ống gạch chéo (`~30–35 ô`), 1 hố chông, thưởng `Silver Cog`. |
| **SLM-03** | **Chợ Đen (The Market)** | **`50 – 55 ô`** | `~2.0 – 2.2` màn hình | `16 – 18 ô` | Trái ← `SLM-02`; Dưới → `SLM-06`; Phải → `ELV-02` | Safe Hub: tách 2 NPC cách nhau `18–20 ô`, lối tụt xuống `Key 2`, thông Thang máy. |
| **SLM-04** | **Khu Ổ Chuột Chính** *(Hẻm giàn giáo)* | **`80 – 85 ô`** | `~3.2 – 3.4` màn hình | `32 – 38 ô` *(2–3 tầng)* | Trên ← `SLM-01`; Dưới → `SLM-05`; Phải → `SLM-06` | Dạy nhảy bục 1 chiều, bục sập, combat cơ bản (`~4–5` cụm thử thách). |
| **SLM-05** | **Vực Key 1 & Cửa Cống** *(Đáy trái)* | **`75 – 80 ô`** | `~3.0 – 3.2` màn hình | `20 – 24 ô` | Trên ← `SLM-04`; Dưới-phải → `SEW-01` (`Cửa cống`); Trên-phải → `SLM-07` | 3 nhịp: **`Key 1`** (trái) → bãi chông/cầu dầm (giữa) → **`Cửa cống`** & dốc lên Boss. |
| **SLM-06** | **Gác Lửng Key 2** *(Trên Boss)* | **`45 – 50 ô`** | `~1.8 – 2.0` màn hình | `18 – 22 ô` | Trái ← `SLM-04`; Trên ← `SLM-03`; Dưới → Cửa Boss `SLM-07` | Nửa đầu (`~22 ô`) vượt dây xích/ván mục; nửa sau (`~25 ô`) đánh `Slum Butcher` lấy **`Key 2`**. |
| **SLM-07** | **Đấu Trường Boss 1** *(Junk Goliath)* | **`45 – 50 ô`** *(+ `12 ô` tiền sảnh)* | `~1.8 – 2.0` màn hình | `18 – 22 ô` | Trên ← Cổng 2 Khóa (`SLM-06`); Trái ← dốc từ `SLM-05`; Phải → `ELV-01` | Đấu **Boss 1** trong khung rộng gấp đôi tầm nhìn Camera; thưởng **Wall Jump**. |

#### Hệ thống Parallax Background Khu Ổ Chuột (Đã hoàn thiện asset)

Bộ **4 lớp Parallax (`1376 × 768 px`, PNG RGBA tách nền trong suốt)** lưu tại `Asset_map/Khu_O_chuot/Parallax/`, lặp ngang `2–3` tấm là phủ kín độ rộng `130–140 ô`:

* **Bản ghép xem trước:** [00_Slums_Parallax_Composite.png](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Asset_map/Khu_O_chuot/Parallax/00_Slums_Parallax_Composite.png)
* **Layer -3 (`Background_Far`, Parallax `0.15`):** [01_DeepCavern_Layer-3.png](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Asset_map/Khu_O_chuot/Parallax/01_DeepCavern_Layer-3.png) — Vòm đá đỡ Khu Nhà Giàu, tháp Trục Thang Máy trong khói bụi, luồng sáng vàng.
* **Layer -2 (`Background_Mid`, Parallax `0.40`):** [02_FarSlumRoofs_Layer-2.png](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Asset_map/Khu_O_chuot/Parallax/02_FarSlumRoofs_Layer-2.png) — Bóng mái tôn chắp vá, ống khói, ánh đèn cửa sổ & cụm neon từ xa.
* **Layer -1 (`Background_Near`, Parallax `0.70`):** [03_NearSlumAlley_Layer-1.png](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Asset_map/Khu_O_chuot/Parallax/03_NearSlumAlley_Layer-1.png) — Nhà gạch đỏ nâu, mảng tôn rỉ, cầu thang thoát hiểm, dây điện, thùng phuy lửa & biển neon.
* **Layer +1 (`Foreground`, Parallax `1.20`):** [04_ForegroundFraming_Layer+1.png](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Asset_map/Khu_O_chuot/Parallax/04_ForegroundFraming_Layer+1.png) — Dầm thép chữ I, dây xích móc sắt, ống rỉ và lưới sắt viền khung *(nên tắt/giảm bớt trong Safe Hub `Chợ Đen`)*.

---

#### Chi tiết Blockout từng phòng Khu Ổ Chuột

> *Lưu ý hệ tọa độ: Tọa độ `(X, Y)` trong blockout bên dưới tham chiếu theo lưới Master World Grid `220 × 140` ở Mục 3; khi dựng thực tế trong `Tile_project` (`64×64 px, PPU = 64, Camera Size = 7`), áp dụng kích thước từng room theo bảng chuẩn `130–140 ô` ở trên.*

##### 1) `SLM-01`: Nhà & Hiên Nắp Cống (`22 × 18 Tiles` | `X: 12..34, Y: 74..92`)
* **Mặt bằng cắt lớp (Side-view Blockout):**
```text
Y=92 ######################################################
     #  [Cửa Sổ]           (Mái tôn & xà gỗ)              #
     #            [Đồng Hồ Vỡ]                            #
     #  [Giường]   (Lấy Kiếm)       [Vách Mục]            | -> Kẹt tới SLM-02 (Đường ẩn)
     #  (Save)                      [Có Vết Nứt]          |
Y=74 ###########................###########################
     ^         |   Lỗ tụt 1-way  |
  (Tường trái   |   xuống SLM-04  |
   giáp SEW-04  v                 v
   có Nắp Cống  Y=74..72: Mái tôn xuyên qua)
```
* **Chi tiết thiết kế:**
  * **Nắp cống trái (`X: 10..13, Y: 76..80`):** Trên bản vẽ, chữ `Nắp cống` nằm ngoài mép trên-trái sát vách `Nhà`. Đây là cửa sập kim loại gắn chốt bên phía `SEW-04` (Cống Ngầm). Người chơi mới chơi sẽ thấy biểu tượng khóa chốt khi lại gần vách trái, tạo câu hỏi tò mò cho tới khi họ leo từ Cống Ngầm lên mở được lối tắt này.
  * **Lối ra 1 (Mặc định):** Lỗ sàn rộng `4 Tiles` (`X: 20..24, Y: 74`) lát tấm tôn `PlatformEffector2D` (One-Way), ngay dưới là hiên mái an toàn ở `SLM-04` (`Y=70`).
  * **Lối ra 2 (Đường ẩn):** Vách tường phải (`X: 33..35, Y: 75..80`) có 3 vết nứt phát sáng nhẹ khi chém trúng. Chém **3 nhát** sẽ vỡ toang mở thông sang `SLM-02`.
  * **Camera:** Khóa cứng trong khung `22 × 18`, ánh sáng ấm `PointLight2D` màu vàng `#FFB74D` từ đèn dầu đầu giường.

##### 2) `SLM-02`: Đường Ẩn (`44 × 14 Tiles` | `X: 34..78, Y: 78..92`)
* **Khớp bản vẽ:** Nằm ở phần hành lang trên, đúng khối chữ nhật gạch chéo `Đường ẩn` kẹp giữa khoảng trống cạnh `Nhà` và `Chợ`.
* **Cấu trúc chia 2 nhịp:**
  * **Đoạn A — Hành lang tối (`X: 34..48, Y: 78..92`):** Khoảng trống ngay phải `Nhà` (trên bản vẽ có khoảng trắng trước khối gạch chéo). Đặt **1 bọ `Tin Can Scuttler`** tuần tra để dạy người chơi chém/Dash qua đòn lăn.
  * **Đoạn B — Ống thông gió gạch chéo (`X: 48..78, Y: 80..90`):** Cao chỉ `4–5 Tiles` (trần thấp, nhiều thanh dầm chéo tiền cảnh giống nét gạch sọc trên ảnh). Giữa ống có **1 hố chông sắt rộng `4 Tiles`** phải nhảy đơn vượt qua và **1 Rương Bí Mật** chứa `Silver Cog (+15% sát thương kiếm)` ở ngách nhỏ phía trên (`Y=86..90`, đặt bục tôn `1-way` để nhảy lên).
  * **Đầu ra (`X: 78`):** Một tấm lưới quạt thông gió gỉ sét chém 1 nhát là rơi ra ngoài, thông thẳng vào `Chợ`.

##### 3) `SLM-03`: Chợ Đen (`58 × 18 Tiles` | `X: 78..136, Y: 74..92`)
* **Thiết kế không gian Safe Hub:**
  * Không có kẻ địch. Nền dầm thép chắc chắn ở `Y=74`, lều bạt chắp vá màu tím/đỏ làm mái che `One-Way Platform` ở `Y=79` và `Y=84` (cho phép nhảy lên lấy các mảnh lore/ghi chú dán tường).
  * **Vị trí NPC:**
    * `X=90, Y=75`: **Thợ Cơ Khí (The Tinkerer)** cạnh lò rèn phát sáng — nhận nâng cấp kiếm bằng `Silver Cog` và bán `Oil Flask`.
    * `X=108, Y=75`: **Kẻ Buôn Tin (Whispering Scavenger)** cạnh thùng phuy lửa — thoại chỉ dẫn: *"Key 1 chìm dưới bãi rác đáy trái, Key 2 nằm trên gác xép ngay trên đầu con quái sắt!"*.
  * **2 Cửa kết nối quan trọng:**
    * **Cửa phải (`X: 136, Y: 74..80`):** Thông ngang qua giếng thang máy **tại điểm dừng giữa (`ELV-02`)**! Trên bản vẽ, hành lang `Chợ` mở thẳng sang ô nét đứt ở giữa trục thang máy. Khi cầu thang máy chưa lên tầng giữa, mép cửa này là ban công nhìn sang khoảng không giếng thang máy (và thấy lờ mờ `Cửa chính` Nhà Máy bên kia bờ!). Khi kích hoạt thang máy, người chơi đi thẳng từ Chợ → Thang máy → `Cửa chính` Nhà Máy chỉ trong 3 giây!
    * **Lối tụt xuống `SLM-06` (`X: 118..124, Y: 74`):** Sàn tôn One-Way cho phép người chơi tụt thẳng xuống tầng lửng `Key 2` (khớp hình vẽ đoạn hở của đường sàn dưới chữ `Chợ`).

##### 4) `SLM-04`: Hẻm Giàn Giáo & Dốc Rác (`66 × 42 Tiles` | `X: 12..78, Y: 32..74`)
* **Nhịp điệu Platforming (Pacing Beat):**
  * **Tầng trên (`Y=60..72`):** Từ cửa đáy `Nhà` nhảy qua 3 mái tôn `One-Way` khoảng cách `3–4 Tiles`. Đặt **2 `Scrap Crow`** đậu trên xà ngang (`Y=68`) để người chơi tập chém hất lên (`Up-slash`).
  * **Tầng giữa (`Y=46..60`):** Tuyến zic-zac đi xuống qua các **giàn giáo gỗ mục sập sau `1.5s`** (`Collapsible Platform`). Có 2 lựa chọn rõ ràng:
    * Đi **xuống trái** (`X: 14..30, Y: 32..46`) → Vực bãi rác `Key 1`.
    * Nhảy **sang phải** (`X: 74..78, Y: 56..64`) → Vào `SLM-06` (Khu `Key 2`).
  * **2 Cửa sổ ngó sang khe Cống Ngầm (`X=12, Y=58` và `X=12, Y=40`):** Khớp đúng **2 vạch ngang màu xanh lá** vẽ trên tường trái Khu ổ chuột! Đây là hai khung cửa chấn song rỉ sét rò rỉ khói xanh từ khe đứng `SEW-04` bay vào, vừa làm điểm nhấn thị giác vừa báo trước lối tắt bí mật phía sau bức tường.
  * **Quái vật:** `2× Tin Can Scuttler`, `2× Slum Scavenger`, `1× Rubble Lobber` đứng trên bệ cao `X=56, Y=52` ném gạch xuống cản đường.

##### 5) `SLM-05`: Vực Bãi Rác — Key 1 & Cửa Cống (`66 × 22 Tiles` | `X: 12..78, Y: 10..32`)
* **Khớp bản vẽ:** Đây là phần đáy nhô xuống bên trái của Khu ổ chuột, chứa `Key 1` ở góc trái và `Cửa cống` ở góc dưới-phải (ngay mép bước nhảy lên bậc của Khu Cống Ngầm).
* **Layout chi tiết:**
```text
Y=32  [Từ SLM-04 xuống]                         [Lên hướng Boss 1 ->]
      #  === (Tôn)       === (Bục gỗ)    === (Dầm thép)   /~~~~~~~\
      #                                                  /   Độ    \
      # [KEY 1]   [Chông]    [Rác]     [Chông]          /   dốc    |
      #  (Bệ máy)  ^^^^^   (Scuttler)   ^^^^^   [Rubble]           |
Y=10  ##########################################........############
                                                ^ Cửa Cống (X: 66..74)
                                                (Mở xuống Khu Cống Ngầm)
```
* **Thử thách & Tiến trình:**
  * Tại góc trái `X=18, Y=13`: **Key 1 (Rusted Gear Key)** cắm trên khối động cơ ngập dầu. Ngay khi nhặt Key 1, 2 con `Scrap Crow` lao xuống từ trần tối.
  * **Tuyến đi tiếp (khớp mũi tên nét đứt từ Key 1 → Boss):** Từ bệ Key 1, người chơi nhảy sang phải qua 2 bãi chông (`rộng 4 Tiles`), đánh/né `Rubble Lobber` ở `X=58, Y=14`, leo theo bậc dầm thép chéo lên `X=72..78, Y=30..36` dẫn vào tiền phòng trước cửa **Boss 1**.
  * **Cửa Cống (`X: 66..74, Y: 10`):** Một cổng van mắt cáo khóa bằng cần gạt ròng rọc ở ngay bên cạnh (`X=63, Y=12`). Gạt cần mở lưới sắt, người chơi có thể nhảy thẳng xuống **Khu Cống Ngầm (`SEW-01`)** bất cứ lúc nào (tùy chọn khám phá sớm hoặc đợi có Double Jump).

##### 6) `SLM-06`: Kho Gác Lửng & Key 2 (`58 × 22 Tiles` | `X: 78..136, Y: 52..74`)
* **Khớp bản vẽ:** Nằm ngay trên đỉnh buồng `Boss`, dưới `Chợ`, với mũi tên đứt từ `Key 2` chỉ thẳng xuống `Boss`.
* **Thử thách Platforming:**
  * Vượt hành lang treo **3 cụm dây xích móc sắt đung đưa** (chu kỳ `2.4s`, phạm vi lắc `3 Tiles`) bên trên hố chông.
  * Sân đấu gác lửng (`X: 98..130, Y=55`): **Lính Đồ Tể (`Slum Butcher` - Elite)** đứng canh. Người chơi buộc phải **Dash xuyên qua** hoặc **nhảy qua đầu** khi hắn bổ xẻng kẹt xuống sàn (`1.5s` sơ hở) để chém vào lưng.
  * **Vị trí Key 2 (`X=128, Y=57`):** Lấy được `Key 2 (Brass Boiler Key)` ngay sau lưng Đồ Tể.
  * **Cửa sập xuống Boss (khớp mũi tên đứng):** Tại `X: 102..108, Y: 52`, kéo cần gạt/tụt qua bục tôn để rơi xuống sảnh ngoài phòng Boss (nơi giao với mũi tên từ `Key 1`).

##### 7) `SLM-07`: Cổng 2 Khóa & Đấu Trường Boss 1 (`58 × 20 Tiles` | `X: 78..136, Y: 32..52`)
* **Tiền sảnh Cổng 2 Khóa (`X: 78..94, Y: 32..52`):**
  * Cánh cửa sắt khổng lồ đặt tại `X=94, Y=32..42` với **2 ổ khóa sáng đèn** (Trái: Key 1, Phải: Key 2). Có 1 **Bình hồi máu / Trạm nghỉ nhỏ** trước cổng để không bị ức chế khi thử lại Boss.
* **Buồng Đấu Trường (`X: 94..136, Y: 32..52` — Rộng `42 Tiles`, Cao `20 Tiles`):**
  * Sàn bằng phẳng tuyệt đối tại `Y=32`, hai vách tường thép thẳng đứng tại `X=95` và `X=135` (sẵn sàng cho **Wall Jump** thử nghiệm ngay sau khi thắng!).
  * **Boss 1: Goliath Phế Liệu (`Junk Goliath`, `96×96 px` = `3×3 Tiles`):**
    * *Phase 1 (100%–40% HP):* `Piston Slam` (sóng xung kích chạy sát sàn cao `1.5 Tiles` → nhảy đơn qua), `Scrap Toss` (ném cục sắt bay ngang → chém dội lại hoặc nhảy né), `Charge Tackle` (húc tường tự choáng `2s`).
    * *Phase 2 (<40% HP):* Lõi đồng hồ trước ngực bốc tia lửa vàng, ra đòn `Double Slam` liên tiếp 2 nhịp.
  * **Phần thưởng & Mở khóa tiến trình:**
    * Nhặt **Core Pít-tông Đồng Hồ** → Mở khóa vĩnh viễn **Wall Jump & Wall Slide**.
    * Cửa thép bên phải (`X: 136, Y: 32..38`) tự động mở toang, nối thẳng vào **Buồng Đáy Thang Máy (`ELV-01`)**!

---

### 4.2. ZONE-02: TRỤC THANG MÁY TRUNG TÂM (CENTRAL ELEVATOR SHAFT)

> **Tọa độ:** `X: 136..168, Y: 32..140` (`32 × 108 Tiles`) · **Camera:** Orthographic Size `6.5`

Trục Thang Máy là **xương sống dọc** nối 3 tầng thế giới, bám sát 3 khối vẽ trên sơ đồ: 1 hộp `Thang máy` ở đáy + 2 hộp nét đứt ở tầng giữa và tầng đỉnh.

| Điểm dừng | Tọa độ (X, Y) | Kết nối Trái | Kết nối Phải | Điều kiện mở khóa |
| :--- | :--- | :--- | :--- | :--- |
| **ELV-01 (Đáy)** | `X: 144..160, Y: 32..44` | `SLM-07` (Phòng Boss 1) | *(Tường kín đỉnh Nhà Máy)* | Mở cửa vào từ `Boss 1`; dùng **Wall Jump** leo giàn giáo trong trục lên bật cầu dao ở `Y=54` để cấp điện. |
| **ELV-02 (Giữa - nét đứt)** | `X: 144..160, Y: 68..80` | `SLM-03` (`Chợ Đen`, `Y=74`) | `FAC-01` (`Cửa chính`, `Y=68..76`) | Tự động mở khi cấp điện ở `ELV-01`. Là bến trung chuyển giữa Chợ Đen và Nhà Máy! |
| **ELV-03 (Đỉnh - nét đứt)** | `X: 144..160, Y: 96..108` | `UPP-01` (`Thành phố`, `Y=92..102`) | *(Tường thép Nhà Máy)* | Yêu cầu **Thẻ Từ Mạ Vàng (Gilded Elevator Key)** rơi từ **Boss 2**! |

* **Thiết kế tương tác trong Giếng Thang Máy (`Shaft Mechanics`):**
  * Ban đầu khi vừa bước ra khỏi phòng Boss 1 (`X=136, Y=32`), buồng thang máy `ELV-01` tối om, mất điện. Người chơi phải vận dụng **Wall Jump** vừa học để bật qua lại giữa hai vách giếng (`X=138` và `X=166`, cách nhau 28 Tiles ở ngoài nhưng có **2 cột trụ dầm phụ ở `X=146` và `X=154`**, tạo thành 2 khe Wall Jump chuẩn `6 Tiles`!) leo lên độ cao `Y=54` gạt **Cầu Dao Tổng**.
  * Khi kéo cầu dao, đèn trong cabin thang máy bật sáng vàng rực, dây cáp ròng rọc chạy ầm ầm. Người chơi có thể đứng trên cabin bấm nút chọn tầng (`Tầng 1 - Ổ Chuột`, `Tầng 2 - Chợ / Nhà Máy`, `Tầng 3 - Khu Nhà Giàu` khi có thẻ từ).
  * **Bí mật ẩn trong giếng:** Tại độ cao `Y=86` bên vách phải giếng (`X=162..167`), có một hốc nhỏ chỉ nhảy tới được khi đứng trên nóc cabin lúc thang máy đang chạy giữa Tầng 2 và Tầng 3, giấu **Mảnh Đồng Hồ Cổ #1 (+1 Máu tối đa)**.

---

### 4.3. ZONE-03: THÁP NHÀ MÁY (THE FACTORY / FOUNDRY — KHỐI PHẢI)

> **Vai trò:** Act 2 — Bài kiểm tra thuần thục **Wall Jump** theo chiều thẳng đứng  
> **Tọa độ:** `X: 168..220, Y: 32..140` (`52 × 108 Tiles`)  
> **Phần thưởng cốt lõi:** **Double Jump (Steam Thruster)** & **Thẻ Thang Máy Tầng 3**

#### Danh sách các tầng leo trong Tháp Nhà Máy (Từ dưới lên trên)

| Mã phòng | Tên phân khu | Tọa độ (X, Y) | Độ cao leo | Cơ chế & Thử thách Platforming |
| :--- | :--- | :--- | :--- | :--- |
| **FAC-01** | **Tiền Sảnh Cửa Chính & Nắp Cống** | `X: 168..220, Y: 32..76` | *(Lối vào `Y=68` → tụt xuống đáy `Y=32`)* | Điểm vào từ `Cửa chính`, Save Bench lò than (`X=182, Y=34`), lưới sàn phá hủy mở **`Nắp cống` phải** (`X: 210..216, Y: 32`) nối xuống `SEW-03`. |
| **FAC-02** | **Hố Bánh Răng & Piston** | `X: 168..220, Y: 54..78` *(cánh phải)* | `+24 Tiles` | 2 bánh răng xoay ngược chiều (`6 Tiles` đường kính) + 3 Piston dập chu kỳ `3.0s`; quái `Cog Scuttler` bò trên tường bám. |
| **FAC-03** | **Lò Đúc & Mương Thép Nóng** | `X: 168..220, Y: 78..98` | `+20 Tiles` | Đáy mương dung nham (`Y=78`, chạm mất 1 máu & respawn ở bục gần nhất), 3 băng chuyền chạy ngược hướng, van xả hơi nóng báo trước `1.5s`, `Cyborg Foundryman`. |
| **FAC-04** | **Tháp Ống Khói Zic-Zac** | `X: 168..220, Y: 98..118` | `+20 Tiles` | 2 ống khói song song rộng **`5.5 Tiles`**, 7 nhịp Wall Jump liên hoàn né gai thép xen kẽ + `Furnace Drone` phun rèm lửa; hốc ẩn chứa `Cog Relic (+10% tốc độ tụ kiếm)`. |
| **FAC-05** | **Đấu Trường BOSS 2** | `X: 174..214, Y: 118..138` | `40 × 20` | Buồng treo đỉnh tháp (khớp hình hộp `BOSS` trên bản vẽ). Có **Save Bench mini** ngay ngoài cửa vào (`X=170, Y=118`). |

#### Chi tiết đường đi bên trong Tháp Nhà Máy (Flow từ `Cửa chính` đến `BOSS`)

```text
Y=138 +----------------------------------------------------+
      |      +--------------------------------------+      |
      |      |        ĐẤU TRƯỜNG BOSS 2             |      | <-- Khối BOSS treo đỉnh
Y=118 | [SB] |   (Sàn nung đỏ -> ép Wall Jump)      |      |     (Có khe tường 2 bên)
      +------+--------------[Cổng]------------------+------+
      |  ^   |  Gai  |     |  Gai  |     |   [Relic] |     |
Y=98  |  |  FAC-04: Ống khói Zic-Zac (Rộng 5.5T)     |     |
      +--+---+-------+-----+-------+-----+-----------+-----+
      |  [Băng chuyền <---]  [Van hơi]  [Băng chuyền <---] |
Y=78  |  ~~~~~~ Mương Thép Nóng Chảy (Hazard) ~~~~~~~~~~~~ |
      +----------------------------------------------------+
Y=68  | [CỬA CHÍNH] ---> Tiền sảnh & Lối chia 2 nhánh:     |
      |   (Từ Thang máy)   ├── Nhánh lên: Bánh răng FAC-02 |
      |                    └── Nhánh xuống: Save & Nắp cống|
Y=32  +-----------------------------------------[NẮP CỐNG]-+
```

> [!IMPORTANT]
> **Giải thích bố cục `Cửa chính` & `Nắp cống` trên bản vẽ:**
> Trên bản vẽ gốc, `Cửa chính` nằm ở **khoảng 1/3–1/2 chiều cao** cạnh trái khối phải, còn `Nắp cống` nằm ở **góc đáy-phải** bên dưới sàn. Thiết kế tầng `FAC-01` như một đại sảnh hai tầng: bước qua `Cửa chính` ở độ cao `Y=68`, người chơi thấy cầu thang sắt đi xuống tầng trệt (`Y=34`) nơi đặt **Save Bench** và **lưới sàn dẫn xuống `Nắp cống` phải**, đồng thời thấy cầu thang máy phía bên phải dẫn ngược lên **Hố Bánh Răng (`FAC-02`)**. Việc đặt Save Bench ở tầng trệt ngay gần cả cửa chính lẫn lối tắt cống ngầm giúp người chơi không bao giờ phải đi đường dài khi chết ở các bẫy phía trên!

* **Thiết kế Đấu Trường Boss 2 (`X: 174..214, Y: 118..138`):**
  * **Kiến trúc:** Hình hộp rộng `40 Tiles`, cao `20 Tiles`, khớp với ô chữ nhật `BOSS` nằm lọt ở đỉnh khối phải. Hai vách trái-phải (`X=175` và `X=213`) được ốp tấm dẫn nhiệt phẳng nhẵn để **Wall Slide / Wall Jump** dễ dàng, kèm 2 bục xà treo nhỏ (`1-way`) ở độ cao `Y=125` cách tường `6 Tiles`.
  * **Boss 2: Overheated Core Automaton (`128×128 px` = `4×4 Tiles`):**
    * *Phase 1 (100%–50% HP):* Búa tạ dập sóng xung kích, `Steam Breath` quét ngang sàn (leo tường + chém bổ củi `Down-slash` xuống đầu), `Rolling Cogs`.
    * *Phase 2 (<50% HP):* **Sàn Nung Đỏ (Molten Floor)** kích hoạt trong `8 giây` (rút máu nếu đứng dưới sàn), ép người chơi liên tục **Wall Jump** qua lại giữa hai vách và 2 bục xà treo trong khi né tia laser ngắm bắn, chờ Boss kiệt sức (`Stagger 4s`) để dồn sát thương.
  * **Phần thưởng:** Nhặt **Double Jump (Steam Thruster)** + **Thẻ Từ Tầng 3**. Từ đỉnh tháp có **đường trượt ống thải một chiều** (`Shortcut Pipe` bên mép trái `X=170`) trượt vèo thẳng xuống ngay cửa `Cửa chính` (`Y=70`), giúp người chơi thử ngay cảm giác `Double Jump` bay qua các hố mà trước đây phải vất vả leo!

---

### 4.4. ZONE-04: KHU CỐNG NGẦM (THE SUBTERRANEAN SEWERS — CẬP NHẬT BỐ CỤC MỚI)

> **Vai trò:** Khu vực ngầm tầng đáy nối thẳng **`Key 1` (Khu Ổ Chuột)** ↔ **Khoang `Cống`** ↔ **`Phòng Boss` (dưới-phải)** ↔ **`Nhà Máy` (góc trên-phải `↓`)**  
> **Quy chuẩn địa hình:** 100% platform đặc (**Solid Ground**), **không dùng platform đi xuyên qua (`PlatformEffector2D`)**  
> **Kỹ năng khuyên dùng:** Wall Jump (leo trục đứng phải & lối lên nóc Boss) + Double Jump / Dash (vượt hồ axit & né đòn Sunken Dredger)

```text
                ┌───────────────────┬───────────────────┐                    ┌─────────────────────────────┐
                │ Khu ổ chuột chính │  Slum Phòng Boss  │     Thang máy      │           Nhà máy        ↓  │
                ├───────────────────┴───────────────────┘                    ├─────────────────────────┐   │
     Key 1   ──►│                                                                                      │   │
┌───────────────┘              KHOANG CỐNG CHÍNH (SEW-02)             ◄══════╪═══ Hành lang nóc (SEW-04)   │
│  Hốc đáy trái      (Hồ axit, bục đá solid, thùng phuy, quái)               ┌─────────────────────┐   │   │
│   (SEW-01)                                                                 │                     │   │Trục
│                                                                     (Vào)  │  PHÒNG BOSS CỐNG    │   │đứng
│                                                                       ──►  │  Sunken Dredger     │◄──┤phải
│                                                                            │    (SEW-03)         │   │(SEW
└────────────────────────────────────────────────────────────────────────────┴─────────────────────┴───┴-04)
```

#### Danh sách 4 phân khu Cống Ngầm (Theo sơ đồ cập nhật)

| Mã phòng | Tên phân khu | Vị trí tương đối | Cơ chế & Kết nối |
| :--- | :--- | :--- | :--- |
| **SEW-01** | **Hốc Đáy Trái & Cửa `Key 1`** | Góc dưới-trái, nằm ngay dưới `Key 1` | Đóng kín tường trái (bỏ trục đứng mạn trái cũ). Cửa từ `Key 1` đi sang phải vào `Cống`; hốc đáy dưới là vùng an toàn / đặt Bench Checkpoint hoặc Relic bí mật. |
| **SEW-02** | **Khoang Cống Chính (Hồ Axít)** | Trải ngang dưới `Khu ổ chuột chính` → `Slum Boss` → `Thang máy` | Khoang rộng chứa hồ axit, đảo đá solid, thùng phuy chìm `1.5s` và quái (`Pipe Rat`, `Muckfly`, `Goo Spitter`, `Cog Snail`). Mép phải tách 2 hướng: tầng dưới vào cửa trái `SEW-03`, tầng trên thông sang hành lang nóc `SEW-04B`. |
| **SEW-03** | **Phòng Boss Cống Ngầm** | Phòng hộp góc dưới-phải, nằm dưới `Nhà Máy` | Đấu trường Mini-Boss **Sunken Dredger** có tường bao và trần riêng (chính là sàn của hành lang trên nóc). Cửa dưới-trái vào từ `SEW-02`, cửa dưới-phải mở sang trục đứng phải `SEW-04A` sau khi hạ Boss + nhận **Mảnh Kim Đồng Hồ Cổ**. |
| **SEW-04** | **Hành Lang Vòng Chữ ┐ (`SEW-04A` + `SEW-04B`)** | Ôm sát phía trên nóc & cạnh phải `SEW-03` | Cổng **`↓`** góc trên-phải nối trực tiếp với **`Nhà Máy`**. **Trục đứng phải (`SEW-04A`)** đi xuống cửa phải `SEW-03`; **Hành lang nóc (`SEW-04B`)** chạy ngang trên trần `SEW-03` nối thẳng sang trái về khoang `SEW-02`. |

* **Nguyên tắc chống kẹt (Anti-Softlock) trên bố cục mới:**
  * Ngay dưới cửa vào từ **`Key 1`** luôn có bậc đá solid vừa tầm nhảy đơn để người chơi quay ngược lại `Key 1` bất cứ lúc nào.
  * Toàn bộ platform trong `SEW-02` và trục đứng `SEW-04A` dùng **địa hình solid** (kết hợp bậc nghỉ so le hoặc thang leo sắt), đảm bảo leo lên/tụt xuống không cần platform đi xuyên qua.
  * Khi hạ **Mini-Boss Sunken Dredger** ở `SEW-03`, cả cửa trái & cửa phải phòng Boss đều mở vĩnh viễn để thông trọn vòng lặp `Key 1 ↔ Cống ↔ Phòng Boss ↔ Nhà Máy`.

---

### 4.5. ZONE-05: KHU NHÀ GIÀU & DINH THỰ + BOSS CUỐI (THE UPPER DISTRICT)

> **Vai trò:** Act 3 (Đỉnh cao & Kết thúc) · **Tọa độ:** `X: 0..136, Y: 92..140` (`136 × 48 Tiles`)  
> **Kỹ năng bắt buộc:** Thành thạo toàn bộ **Wall Jump + Double Jump + Dash**

#### Danh sách các phân khu (Khớp khối xanh dương trên bản vẽ)

| Mã phòng | Tên phân khu | Tọa độ (X, Y) | Kích thước | Cơ chế & Bố cục |
| :--- | :--- | :--- | :--- | :--- |
| **UPP-01** | **Thành Phố Đêm (High-City)** | `X: 48..136, Y: 92..140` *(và phần dưới Dinh thự `X: 0..48, Y: 92..112`)* | Chữ L rộng `136 × 48` | Đại lộ cẩm thạch dưới cơn mưa đêm. Người chơi đi từ cửa ra `ELV-03` (`X=136, Y=96`) sang trái, vượt các mái vòm nhà cao tầng, ban công sắt rèn, hàng rào laser tuần hoàn và drone cảnh vệ để leo lên cửa vào `Dinh thự` ở góc trên-phải của khối nội thất (`X=48, Y=126..136`). |
| **UPP-02** | **Đại Sảnh Dinh Thự (Grand Mansion)** | `X: 28..48, Y: 112..140` | `20 × 28` | Tiền sảnh xa hoa nối từ cửa trên-phải (`X=48, Y=128`), cầu thang thảm nhung đỏ đi xuống sàn `Y=114`, đèn chùm pha lê rung lắc làm bục nhảy, `Palace Automaton` canh gác và **Save Bench Hoàng Gia cuối cùng** (`X=32, Y=114`). |
| **UPP-03** | **Phòng Ngai Vàng — BOSS CUỐI** | `X: 0..28, Y: 112..140` | `28 × 28` | Đấu trường Boss Cuối (`Lord of Time`) ở góc cực tây-bắc bản đồ. |

#### Giải mã hình học chữ L của `Dinh thự + Boss cuối` trên bản vẽ
Nhìn kỹ đường viền xanh dương của ô `Dinh thự + Boss cuối` ở góc trên-trái:
* Đường đáy chạy ngang từ mép trái (`X=0`) sang phải đến `X=48` ở độ cao `Y=112`.
* Đường phải đi thẳng đứng từ `Y=112` lên tới `Y=126`, **để trống một khoảng hở từ `Y=126` lên trần `Y=140`**!
* **Ý nghĩa Level Design:** Người chơi không thể đi bộ thẳng từ mặt đường `Thành phố` (`Y=94`) xuyên qua tường vào tầng trệt Dinh thự (`Y=112`). Thay vào đó, người chơi phải thực hiện chuỗi **platforming leo cao trên các mái ngói, cột đèn và ban công sắt rèn ở khu `Thành phố` (`X: 0..136, Y: 92..126`)**, bay vòng qua hành lang trên cao (né laser & `Security Drone`) để đột nhập vào **cửa sổ ban công tầng 2 của Dinh thự tại `X=48, Y=126..136`**, rồi mới tụt cầu thang đỏ xuống đại sảnh `UPP-02` và tiến sang trái vào phòng **Boss Cuối (`UPP-03`)**!

* **Thiết kế Đấu Trường Boss Cuối (`UPP-03`: `28 × 28 Tiles`, `X: 0..28, Y: 112..140`):**
  * **Sàn đấu:** Đá hắc diện thạch khắc mặt đồng hồ hoàng đạo (`Y=112`), rộng `28 Tiles` đủ để giao chiến tốc độ cao.
  * **Địa hình phụ trợ:** 2 ban công gỗ sồi `One-Way` tại `Y=119` (`X: 4..9` và `X: 19..24`) + 1 đèn chùm pha lê treo chính giữa tại `X=14, Y=125` (nối bằng `Double Jump`) + 2 bức tường cột đá hai bên (`X=1` và `X=27`) phục vụ **Wall Jump**.
  * **Boss Cuối: Chúa Tể Thời Gian (`Lord of Time`, `128×128 px`):**
    * *Phase 1 (100%–65% HP):* Đấu kiếm cận chiến tốc độ cao, chém lưỡi liềm thời gian tầm xa và triệu hồi 2 `Palace Automaton` phụ trợ (hoặc bóng ảnh dư ảnh).
    * *Phase 2 (65%–30% HP):* **Ngưng đọng & Tua ngược thời gian (Time Dilation):** Vùng sàn giữa biến thành trường làm chậm 50%; người chơi phải nhảy lên **ban công / đèn chùm** dùng Double Jump & Dash tấn công từ trên không.
    * *Phase 3 (<30% HP):* Cửa sổ hoa hồng vỡ nát, sấm chớp giật liên hồi, Boss bay lơ lửng phóng mưa kim đồng hồ từ trần nhà xuống — bắt buộc phối hợp `Wall Jump + Double Jump + Dash` di chuyển 3 chiều toàn buồng đấu để tung đòn kết liễu!

---

## 5. TIẾN TRÌNH CHƠI, ĐỘ KHÓ & KIỂM SOÁT CHỐNG KẸT (PROGRESSION & ANTI-SOFTLOCK)

### 5.1. Đường đi chính (Golden Path) & Đường tối ưu (Speedrun / Exploration)

| Giai đoạn | Tuyến đường chính (Standard Route) | Tuyến tắt / Bí mật (Shortcut & Sequence Break) | Kỹ năng mở khóa / Thu hoạch |
| :--- | :--- | :--- | :--- |
| **Act 1** | `SLM-01 (Nhà)` → `SLM-04` → `SLM-05 (Key 1)` → `SLM-06 (Key 2)` → `SLM-07 (Boss 1)` | Chém vách `SLM-02 (Đường ẩn)` đi thẳng từ `Nhà` sang `Chợ` lấy `Silver Cog`, tụt xuống `Key 2` trước rồi lấy `Key 1` sau. | Kiếm khởi đầu, Nâng cấp kiếm, **Wall Jump** |
| **Chuyển tiếp** | `SLM-07` → `ELV-01 (Thang máy)` → Wall Jump bật cầu dao → Lên `ELV-02` | Ghé `Chợ Đen` (`SLM-03`) nâng cấp trước khi sang `Cửa chính` Nhà Máy. | Kết nối Tầng 1 ↔ Tầng 2 |
| **Act 2** | `FAC-01 (Cửa chính)` → `FAC-02` → `FAC-03` → `FAC-04` → `FAC-05 (Boss 2)` | Đập lưới đáy `FAC-01` mở **`Nắp cống` phải** xuống cống ngầm sớm. | **Double Jump** + **Key Tầng 3** + `Cog Relic` |
| **Act 2.5 (Tùy chọn)** | `Cửa cống (SLM-05)` → `SEW-01` → `SEW-02 (Mini-Boss)` → `SEW-04` → `Nắp cống trái` | Có thể đi từ `Nắp cống phải (Nhà Máy)` sang trái dọn sạch cống ngầm rồi chui lên `Nhà` lưu game. | **Mảnh Kim Đồng Hồ Cổ**, mở toàn bộ vòng lặp bản đồ |
| **Act 3** | `ELV-02` → `ELV-03` → `UPP-01 (Thành phố)` → `UPP-02 (Dinh thự)` → `UPP-03 (Boss Cuối)` | Quay lại `Thợ Rèn` tại Chợ Đen mua max đồ qua thang máy trước khi lên Tầng 3. | **Kết thúc game (Ending)** |

### 5.2. Kiểm tra Anti-Softlock (Đảm bảo không bao giờ bị kẹt màn chơi)

1. **Rơi xuống Cống Ngầm trước khi có `Double Jump`:**
   * Nếu người chơi mở `Cửa cống` ở `SLM-05` xuống `SEW-01` khi chưa đánh Boss 1 (chưa có `Wall Jump`), hành lang `SEW-01` phải có **một bục bậc thang cao `2.5 Tiles`** dẫn ngược lên lại `Cửa cống` (khác với `SEW-04` yêu cầu Wall Jump), để người chơi quay về `SLM-05` an toàn.
   * Tương tự tại `SEW-02` (Hồ axit), không đặt tường cao 1 chiều chặn lối quay lại `SEW-01` nếu chưa mở được `Nắp cống` phải hoặc trái.
2. **Mất `Key 1` / `Key 2` khi chết:**
   * Các chìa khóa và kỹ năng được lưu ngay vào `WorldState` vĩnh viễn tại thời điểm nhặt (không rơi mất khi chết), và cánh cổng `Boss 1` giữ trạng thái đã mở sau khi tra khóa lần đầu.
3. **Điểm lưu (Save Points / Checkpoints) được bố trí chuẩn xác:**
   * **Save #1:** Giường ngủ tại `Nhà` (`SLM-01`).
   * **Save #2:** Thùng phuy lửa ấm cạnh Thợ Rèn tại `Chợ` (`SLM-03`) *(hoặc trạm đèn nhỏ ngay trước cổng Boss 1 `SLM-07`)*.
   * **Save #3:** Băng ghế lò ủ than tại Tiền sảnh Nhà Máy (`FAC-01`) + Mini-checkpoint ngay ngoài cửa Boss 2 (`FAC-05`).
   * **Save #4:** Trạm đèn đầu đại lộ `Thành phố` (`UPP-01`) + Băng ghế nhung đỏ tại Đại sảnh Dinh Thự (`UPP-02`).

---

## 6. QUY CHUẨN TRIỂN KHAI TRONG UNITY (PRODUCTION CHECKLIST)

### 6.1. Cấu trúc Hierarchy & Tilemap Layers cho một Scene Bản Đồ

```text
World_Master_Grid (Grid: Cell Size 1 x 1 x 0, 32 PPU)
├── TM_BG_Far        (Sorting: -30, Parallax 0.15) - Đường chân trời, hố lò, vòm tối
├── TM_BG_Mid        (Sorting: -20, Parallax 0.40) - Bánh răng lớn, ống dẫn, tòa nhà xa
├── TM_BG_Near       (Sorting: -10, Parallax 0.70) - Tường gạch, giấy dán Damask, cửa sổ
├── TM_Ground_Solid  (Sorting: 0, Layer: Ground, CompositeCollider2D) - Sàn & tường chính
├── TM_Wall_Climb    (Sorting: 0, Layer: Wall, CompositeCollider2D)   - Vách hỗ trợ Wall Jump
├── TM_OneWay        (Sorting: +1, PlatformEffector2D 180°)           - Mái tôn, ban công, đèn chùm
├── TM_Hazards       (Sorting: +2, Layer: Hazard, IsTrigger = true)   - Gai chông, hồ axit, thép lỏng
├── TM_Foreground    (Sorting: +20) - Dầm thép cắt góc, rèm rêu, dây điện đứt
└── Room_Triggers    (Cinemachine Confiner2D PolygonCollider2D cho từng phòng SLM-01..UPP-03)
```

### 6.2. Ma trận trạng thái lưu trữ (`WorldState` Flags)

Mọi yếu tố thay đổi trạng thái địa hình trên bản vẽ cần gắn ID lưu vĩnh viễn:
* `slum_secret_wall_broken` (`SLM-02` — Đường ẩn đã phá vách)
* `slum_key1_collected` (`SLM-05`) & `slum_key2_collected` (`SLM-06`)
* `slum_boss1_defeated` → Mở khóa `hasWallJump` + Mở cửa sang `ELV-01`
* `slum_sewer_gate_opened` (`Cửa cống` `SLM-05`)
* `elevator_power_restored` (`ELV-01` cầu dao đã bật)
* `elevator_tier3_unlocked` (đã có thẻ từ từ Boss 2)
* `factory_manhole_opened` (`Nắp cống` phải ở `FAC-01`)
* `factory_boss2_defeated` → Mở khóa `hasDoubleJump` + Nhận `Gilded Elevator Key`
* `sewer_left_manhole_opened` (`Nắp cống` trái ở `SEW-04` nối thẳng `Nhà`)
* `sewer_miniboss_defeated` (`Sunken Dredger` ở `SEW-02`)
* `mansion_final_boss_defeated` (`UPP-03`)
