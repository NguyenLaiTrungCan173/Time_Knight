# THIẾT KẾ CHI TIẾT KHU VỰC: KHU Ổ CHUỘT (THE SLUMS / THE RUST WARRENS)

> **Khu vực:** Tầng 1 (Khu vực khởi đầu của trò chơi, nằm phía trên Cống Ngầm và bên trái Thang Máy Trung Tâm)  
> **Chủ đề:** Mái tôn rỉ sét, giàn giáo gỗ mục, phế liệu máy móc, ánh đèn neon chớp tắt & sự sinh tồn khắc nghiệt  
> **Kỹ năng khởi đầu:** Chạy, Nhảy đơn, Tấn công kiếm cơ bản (Slash, Up-slash, Down-slash), Lướt né (Dash/Dodge)  
> **Phần thưởng mở khóa sau Boss 1:** **KỸ NĂNG NHẢY BÁM TƯỜNG (WALL JUMP / WALL SLIDE)**  
> **Mục tiêu cốt lõi:** Khám phá khu ổ chuột, tìm đủ 2 chìa khóa (**Key 1 & Key 2**), mở cổng buồng sắt tiêu diệt **Boss 1 (Junk Goliath)** để kích hoạt Trục Thang Máy lên Nhà Máy.  

---

## 1. BỐI CẢNH & KHÔNG KHÍ MÔI TRƯỜNG (SETTING & LORE)

### 1.1. Bối cảnh thế giới (World Lore)
Khu Ổ Chuột là vùng đất nằm ở đáy của xã hội nổi, nơi tụ tập của những cư dân nghèo khổ, công nhân bị sa thải và những thợ nhặt phế liệu (scavengers).
- **Kiến trúc chắp vá:** Toàn bộ khu dân cư được dựng nên từ những vật liệu phế thải rơi rụng từ Nhà Máy và Khu Nhà Giàu bên trên: các tấm tôn lượn sóng rỉ sét, dầm thép gãy, ván gỗ mục và các thùng chứa công nghiệp chồng chất lên nhau như một mê cung tổ ong.
- **Văn hóa phế liệu & Thời gian:** Người dân ở đây không có điện lưới chính thống; họ câu trộm dây điện từ trục thang máy để thắp sáng những bóng đèn dây tóc vàng vọt và các biển hiệu neon chắp vá. Nền kinh tế xoay quanh việc trao đổi bánh răng, lò xo và linh kiện đồng hồ cũ tại **Chợ Đen**.
- **Căn cứ của nhân vật chính:** Time Knight khởi đầu tại một căn phòng áp mái ọp ẹp (Nhà), sở hữu vũ khí là chiếc kim dài nhặt từ đồng hồ quả lắc vỡ (**Second-hand Clock Sword**).

### 1.2. Cảm xúc mang lại trong game Platformer
* **Giai đoạn đầu (Tutorial & Discovery):** Cảm giác chông chênh, nguy hiểm khi phải nhảy trên các thanh dầm thép hẹp và giàn giáo gỗ mục. Tiếng kim loại cọt kẹt theo từng bước chân.
* **Giai đoạn giữa (Exploration & Combat):** Sự tương phản rõ rệt giữa con hẻm tối tăm ngập rác bên dưới (nơi giấu Key 1) và ánh sáng ấm áp, nhộn nhịp của khu Chợ Đen phía trên.
* **Cao trào (Boss Gauntlet):** Sự nghẹt thở khi đối đầu với Cỗ Máy Goliath Phế Liệu khổng lồ trong buồng sắt kín mít.

---

## 2. ĐỊNH HÌNH PHONG CÁCH NGHỆ THUẬT & ĐỒ HOẠ (ART STYLE & GRAPHIC DIRECTION)

### 2.1. Thẩm mỹ cốt lõi & Cảm hứng trực quan (Core Visual Pillars)
Phong cách đồ họa của Khu Ổ Chuột được định hình theo trường phái **Dark Pixel Art Hiện Đại (High-Detail 2D Pixel Art)** kết hợp **Hệ thống ánh sáng 2D động (Dynamic 2D Lighting / URP 2D Pipeline)**:
* **Thể loại mỹ thuật:** **Gritty Dieselpunk & Scrap-Punk kết hợp Clockpunk Gutter Aesthetics** — Vẻ đẹp thô ráp của kim loại rỉ sét loang lổ, gạch vữa mục nát, dây điện lòng thòng đan xen với các biển hiệu neon chớp tắt đầy chất thơ của thế giới ngầm.
* **Cảm xúc thị giác:** Bụi bặm, nghèo khổ, chắp vá nhưng tràn đầy sức sống bền bỉ và hơi ấm le lói của con người nơi đáy xã hội.
* **Nguồn cảm hứng trực quan:**
  * *Arcane: League of Legends* (Khu Zaun ổ chuột dưới lòng Piltover): Sự đối lập giữa phế liệu rỉ sét và các dải đèn neon tím/xanh ngọc lộng lẫy trong bóng tối.
  * *Katana Zero*: Ánh sáng neon chớp nháy cô độc chiếu qua những con hẻm ổ chuột hoang tàn.
  * *Dead Cells* (Prison Quarters / Promenade): Chi tiết pixel gai góc, giàn giáo gỗ chênh vênh và rác rưởi ngổn ngang.
  * *The Last Faith* & *Blasphemous*: Độ tương phản chiaroscuro gắt gao giữa bóng tối sâu thẳm và nguồn sáng điểm ấm áp.

---

### 2.2. Quy chuẩn kỹ thuật Pixel Art (Technical Pixel Art Standards)

| Thuộc tính kỹ thuật | Quy chuẩn cấu hình | Mô tả chi tiết ứng dụng |
| :--- | :--- | :--- |
| **Grid Spec (Lưới Tilemap)** | **32x32 px** | Chuẩn lưới cơ sở cho địa hình: sàn dầm thép, mái tôn lượn sóng, bậc thang gỗ mục, vách gạch nứt. |
| **Props & Modules lớn** | **64x64, 96x96 px** | Dành cho cụm lán trại tôn chắp vá, quầy hàng Chợ Đen, lò rèn thợ cơ khí, Lính Đồ Tể (64x64) và Boss Goliath (96x96). |
| **Pixels Per Unit (PPU)** | **32 PPU** | Cố định 32 PPU trên toàn bộ Camera và Sprite để triệt tiêu hiện tượng vỡ hình hoặc lệch độ phân giải (no mixed resolution). |
| **Line Art & Outlines** | **Dark Rust / Earth Outlines** | Viền ngoài sắc nét sử dụng tone nâu đen rỉ sắt (`#1A110B`), **không dùng viền đen tuyệt đối `#000000`** giúp nhân vật và địa hình hòa nhập êm dịu vào ánh sáng vàng ấm của đèn dây tóc. |
| **Shading & Texture** | **Dithered Rust & Cross-Hatching** | Kỹ thuật dither hạt thô trên bề mặt gỗ mục và tôn rỉ; vệt rạn nứt pixel trên kính đồng hồ và kim loại cũ. |

---

### 2.3. Bảng màu chủ đạo & Phân cấp thị giác (Color Palette & Lighting)

Bảng màu của Khu Ổ Chuột là bản giao hưởng giữa **màu nâu đất gỉ sét của phế liệu** và **ánh sáng vàng ấm áp xen lẫn neon tím**:

```
+-----------------------------------------------------------------------------------------------+
|                               BẢNG MÀU CHỦ ĐẠO KHU Ổ CHUỘT                                    |
|                                                                                               |
|   [ #1C130E ]      [ #451A03 ]       [ #D97706 ]       [ #FDE047 ]      [ #E879F9 ]           |
|  Đen bóng tối    Nâu gỗ mục nát    Cam rỉ sét đinh    Vàng bóng sợi đốt  Neon hồng tím chợ    |
| (Deep Shadow)     (Rotten Wood)     (Rusted Metal)    (Incandescent)     (Black Market Neon)  |
+-----------------------------------------------------------------------------------------------+
```

#### Phân cấp 3 nhóm màu chiến lược:
1. **Khối kiến trúc & Đổ bóng (Base & Shadow Structures) — Chiếm 65%:**
   * *Nâu đen bóng tối hẻm hẹp:* `#1C130E`, `#120C09`.
   * *Nâu gỗ mục & ván đóng đinh:* `#451A03`, `#2E1404`.
   * *Xám tôn kẽm bám bụi:* `#334155`, `#1E293B`.
2. **Kim loại phế liệu & Bề mặt cơ khí (Mechanical Midtones) — Chiếm 25%:**
   * *Cam gỉ sắt & đinh tán:* `#D97706`, `#B45309`.
   * *Đồng đỏ cũ & bánh răng oxy hóa:* `#78350F`, `#9A3412`.
3. **Nguồn sáng điểm & Biển hiệu phát quang (Emissive & Lights) — Chiếm 10%:**
   * *Vàng ấm dây tóc (`#FDE047` / `#FACC15`):* Ánh sáng đèn sợi đốt trước hiên Nhà, đống lửa sưởi trong thùng phuy — nơi mang lại cảm giác bình yên, cứu rỗi.
   * *Neon tím hồng & Xanh lơ (`#E879F9` / `#38BDF8`):* Biển hiệu chớp tắt của khu Chợ Đen, đánh dấu vùng an toàn (Safe Zone) và giao thương.
   * *Vàng kim cổ vật (`#FBBF24`):* Quả tim đồng hồ quả lắc của Boss Junk Goliath và thanh kiếm kim đồng hồ của nhân vật chính.

#### Thiết lập ánh sáng 2D (URP 2D Lighting Setup):
* **Global Light:** Tone xám nâu tối (`#1E1612`), cường độ trung bình yếu (`0.32 - 0.38`), đủ để thấy hình khối nhưng vẫn đậm chất bóng đêm ngầm.
* **Point Lights (Bóng đèn dây tóc & Thùng phuy lửa):** Bán kính tỏa sáng 3-5m, màu vàng ấm (`#FFB74D`), gắn script rung nhẹ (*Light Flicker Script*) mô phỏng điện chập chờn hoặc ngọn lửa lập lòe.
* **Spot Lights (Đèn rọi mái hiên):** Chiếu hình nón vàng bụi bặm qua làn sương mờ từ trần nhà xuống các bục nhảy.

---

### 2.4. Hiệu ứng đồ họa đặc biệt & Shaders (Visual VFX & Shaders)

1. **Hiệu ứng Phát quang Neon (Neon Glow & Emission Shader):**
   * Các ống đèn neon uốn chữ tại khu Chợ Đen (chữ *MARKET*, *BAR*, biển chỉ dẫn) được gán kênh Emission kết hợp hiệu ứng Bloom trong URP Post-Processing, tỏa vầng hào quang tím/hồng huyền ảo ra xung quanh.
2. **Script Đèn Chớp Tắt Tự Động (Flicker Light Script):**
   * Một số bóng đèn sợi đốt treo lơ lửng trên dây điện thỉnh thoảng chớp tắt ngẫu nhiên kèm tia lửa điện xẹt li ti (*Zzzzt...*), làm tăng độ chân thực của khu ổ chuột câu trộm điện.
3. **Hiệu ứng Hạt Môi Trường (Particle Systems):**
   * *Hạt bụi & Muội than lơ lửng (Dust Motes):* Các đốm bụi vàng li ti bay lững lờ dưới luồng ánh sáng đèn rọi.
   * *Khói thùng phuy sưởi (Barrel Smoke):* Cột khói xám mỏng bốc lên cuộn tròn từ các thùng phuy cháy than ở góc phố.
   * *Tia lửa ma sát kiếm (Slash & Parry Sparks):* Khi kiếm kim đồng hồ chém vào giáp sắt của quái vật hoặc cửa lò nung của Lính Đồ Tể, tia lửa vàng cam tóe ra rực rỡ.

---

### 2.5. Âm thanh môi trường & Âm nhạc (Audio Design)
* **Âm thanh môi trường chi tiết:**
  - Tiếng gió rít lùa qua các khe tôn lượn sóng rỗng.
  - Tiếng kim loại cọt kẹt của giàn giáo gỗ và dây phơi quần áo rung lắc.
  - Tiếng búa đập phế liệu xa xa vọng lại từ xưởng rèn Chợ Đen.
  - Tiếng còi hú tàu hỏa hoặc động cơ hơi nước trầm đục từ các tầng trên vọng xuống.
* **Nhạc nền (BGM Theme):**
  - Giai điệu mộc mạc của đàn guitar acoustic kết hợp với tiếng gõ gỉ sắt (metallic percussion) và synthesizer lo-fi rè rè.
  - Tại khu Chợ Đen, giai điệu trở nên ấm áp, du dương hơn; khi bước xuống vực bãi rác đáy trái (nơi có Key 1), âm nhạc chuyển sang trầm buồn, căng thẳng và cô quạnh.

---

## 3. CHẤT LIỆU & ĐẶC TÍNH BỀ MẶT PLATFORMING (SURFACES & MATERIALS)

Mỗi chất liệu trong Khu Ổ Chuột được thiết kế tỉ mỉ để phục vụ cơ chế di chuyển và phản hồi xúc giác trong một tựa game **2D Side-scrolling Platformer**:

| Chất liệu bề mặt | Hình ảnh mô tả | Đặc tính cơ chế trong Game Platformer | Âm thanh va chạm (SFX) |
| :--- | :--- | :--- | :--- |
| **Tôn Lượn Sóng Rỉ Sét (Corrugated Rust Tin)** | Các tấm tôn kim loại mỏng màu nâu cam gỉ sét, đập đinh nhấp nhô. | **Bục nhảy một chiều (One-Way Platform):** Cho phép người chơi nhảy xuyên từ dưới lên và nhấn `Xuống + Space` để rơi xuống tầng dưới. Khi nhảy lên, mép tôn hơi rung nhẹ. | Tiếng kim loại mỏng rung rỗng: `Boong... coong...`. |
| **Dầm Thép Chữ I Gỉ Sét (Heavy Rusted I-Beams)** | Khung thép đen ngả màu rỉ cam sẫm, liên kết bằng đinh tán to bản. | **Mặt sàn chịu lực chính (Solid Ground):** Độ ma sát tiêu chuẩn (`Friction = 1.0`). Đây là nơi diễn ra các pha chiến đấu chính diện và canh cự ly lướt né (Dash). | Tiếng sắt nặng nện đanh thép: `Keng... cạch...`. |
| **Giàn Giáo Gỗ Mục (Rotten Wood Scaffolding)** | Các thanh gỗ xẻ cũ kỹ ghép bằng dây thừng, nhiều mảng bị nứt toác. | **Bục nứt sập (Collapsible Platform):** Khi nhân vật đứng lên quá 1.5 giây hoặc khi bị gạch của *Rubble Lobber* ném trúng, bục gỗ sẽ gãy vụn làm người chơi rơi xuống hố, tự hồi lại sau 3 giây. | Tiếng gỗ mục rạn nứt: `Rắc... gãy vụn...`. |
| **Đống Rác Sắt Lởm Chởm (Scrap Spikes Hazard)** | Bãi chông tự chế gồm tôn sắc nhọn, đinh rỉ và sắt vụn chĩa ngược lên. | **Bẫy chông sát thương (Hazard Spikes):** Tiếp xúc sẽ dính sát thương ngay lập tức và nảy ngược lại (Knockback) về bục an toàn gần nhất. | Tiếng kim loại đâm xé: `Chát... keng!`. |
| **Vách Tường Ván Mục (Destructible Wood Walls)** | Mảng tường gạch nứt chèn ván gỗ cũ ngăn cách giữa Nhà và Chợ. | **Vật thể có thể phá hủy (Destructible Barrier):** Chém 2-3 nhát kiếm sẽ vỡ toang, để lộ lối vào **Đường ẩn (Secret Passage)**. | Tiếng gỗ ván vỡ tung: `Rầm... loảng xoảng...`. |
| **Dây Cáp Điện & Dây Phơi (Dangling Cables)** | Dây điện bọc cao su rách chằng chịt giữa các mái nhà, thỉnh thoảng đánh lửa. | **Chi tiết tương tác (Interactable Props):** Nhân vật nhảy qua sẽ làm dây đung đưa theo quán tính vật lý (Verlet rope physics). | Tiếng rít cao su và tiếng tẹt lửa: `Zzzzt...`. |

---

## 4. BỐ CỤC & KÍCH THƯỚC CÁC PHÂN KHU HÌNH HỌC (ROOM-BY-ROOM BREAKDOWN)

Bố cục không gian tuân thủ **100% bản vẽ tay phác thảo** và đồng bộ với quy chuẩn `64×64 px, PPU = 64, Camera Size = 7` (`~25 × 14 ô/màn hình`) trong [PROJECT_SETUP_GUIDE.md](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Tile_project/PROJECT_SETUP_GUIDE.md). Tổng độ rộng toàn **Khu Ổ Chuột đạt `130 – 140 ô` (`~5.2 – 5.6` màn hình ngang)**:

```text
|<-------------- 130 - 140 ô (5.2 - 5.6 màn hình) ------------->|
|<-- 30 ô -->|<----- 45 ô ----->|<----------- 55 ô ------------>|
+------------+------------------+-------------------------------+
|    NHÀ     |    ĐƯỜNG ẨN      |             CHỢ ĐEN           | -> Thang máy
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

| Phân khu / Room | Độ rộng (`Size = 7`) | Quy đổi màn hình | Chiều cao gợi ý | Ghi chú triển khai (`+4–6 ô` tường biên ngoài) |
| :--- | :---: | :---: | :---: | :--- |
| **1. Nhà (Spawn/Save)** | `28 – 30 ô` | `~1.2` màn hình | `14 – 16 ô` | Vừa đủ Giường Save, bàn đồng hồ và vách phá `Đường ẩn`. |
| **2. Đường Ẩn (Secret)** | `45 – 50 ô` | `~1.8 – 2.0` màn hình | `12 – 14 ô` | `~15 ô` hành lang đầu + `~30–35 ô` ống chui gạch chéo. |
| **3. Chợ Đen (Safe Hub)** | `50 – 55 ô` | `~2.0 – 2.2` màn hình | `16 – 18 ô` | Tách 2 NPC (`18–20 ô`), lối tụt xuống `Key 2`, cửa ra Thang máy. |
| **4. Khu Ổ Chuột Chính** | `80 – 85 ô` | `~3.2 – 3.4` màn hình | `32 – 38 ô` | Gồm 2–3 tầng giàn giáo/mái tôn, 4–5 cụm thử thách & quái. |
| **5. Vực Key 1 & Cửa Cống** | `75 – 80 ô` | `~3.0 – 3.2` màn hình | `20 – 24 ô` | `Key 1` (trái) → cầu bẫy chông (giữa) → `Cửa cống` & dốc lên Boss (phải). |
| **6. Gác Lửng Key 2** | `45 – 50 ô` | `~1.8 – 2.0` màn hình | `18 – 22 ô` | `~22 ô` hành lang dây xích + `~25 ô` sân đấu `Slum Butcher`. |
| **7. Đấu Trường Boss 1** | `45 – 50 ô` *(+ `12 ô` sảnh)* | `~1.8 – 2.0` màn hình | `18 – 22 ô` | Rộng gấp đôi Camera (`25 ô`), có 2 vách tường phẳng test Wall Jump. |

---

### Phân khu 1: Nhà (Home / Spawn Room - Góc trên cùng bên trái)
* **Vị trí:** Căn gác xép nhỏ bé nằm ở độ cao an toàn nhất của Khu Ổ Chuột.
* **Chi tiết bối cảnh:**
  - Giường ngủ bằng nệm rách bọc bao tải: Đóng vai trò là **Điểm Lưu Game (Save Point) & Hồi Máu Toàn Phần**.
  - Bàn làm việc ngổn ngang bánh răng, kính lúp và chiếc đồng hồ quả lắc vỡ toang — nơi cậu bé hiệp sĩ nhặt được thanh kiếm kim đồng hồ (**Second-hand Clock Sword**).
  - Cửa sổ nhỏ nhìn ra toàn cảnh những mái tôn nhấp nhô của khu ổ chuột mờ ảo trong khói bụi.
* **Nắp cống sát Nhà (Manhole Shortcut):** 
  - Ngay ngoài hiên bên trái căn nhà có một nắp cống tròn bằng gang dày cộp.
  - Ban đầu bị khóa chốt từ phía dưới cống ngầm. Đây là điểm kết nối cực kỳ thông minh: sau khi khám phá Cống Ngầm và có Wall Jump, người chơi leo từ dưới lên đập chốt để mở lối thoát hiểm về thẳng giường ngủ!

### Phân khu 2: Đường Ẩn (Secret Passage - Cạnh vách Nhà)
* **Vị trí:** Nằm kẹp giữa Nhà và Chợ Đen.
* **Chi tiết bối cảnh:**
  - Một đường ống thông gió công nghiệp cũ kỹ bị che lấp bởi các tấm vách ván mục có các vạch nứt sập (đúng như ký hiệu gạch chéo trên bản vẽ phác thảo).
  - Người chơi dùng kiếm chém vỡ mảng tường này để mở ra con đường tắt bí mật sang Chợ Đen, cho phép bỏ qua con dốc dài đầy rẫy quái vật tuần tra bên dưới.
  - Bên trong đường ẩn giấu một rương phế liệu chứa **Bánh Răng Bạc (Silver Cog)** dùng để nâng cấp sát thương kiếm.

### Phân khu 3: Chợ Đen (The Slum Black Market - Góc trên bên phải)
* **Vị trí:** Tầng trên cùng bên phải khu ổ chuột, ngay trước cửa Trục Thang Máy.
* **Chi tiết bối cảnh:**
  - **Khu vực an toàn (Safe Hub):** Không có quái vật. Đèn lồng neon hồng tím lung linh, các lều bạt sặc sỡ che mưa.
  - **NPC Thợ Rèn Cơ Khí (The Tinkerer):** Đứng cạnh lò rèn than, nhận nâng cấp độ sắc bén cho thanh kiếm kim đồng hồ và bán bình dầu bôi trơn hồi máu.
  - **NPC Kẻ Buôn Tin (The Whispering Scavenger):** Ngồi bên đống lửa thùng phuy, cung cấp manh mối lore: *"Muốn mở buồng sắt của con Quái Thú Phế Liệu kia, nhóc phải lặn xuống đáy bãi rác tìm Key 1, và trèo lên gác xép của gã Đồ Tể để cướp Key 2!"*.

### Phân khu 4: Vùng Đáy Bãi Rác & Key 1 (The Lower Junkyard & Key 1)
* **Vị trí:** Góc tận cùng bên trái dưới đáy Khu Ổ Chuột.
* **Chi tiết bối cảnh & Gameplay:**
  - Một vùng trũng ngập nước đen và dầu mỡ. Các thanh dầm thép gãy mục cắm ngổn ngang tạo thành những bục nhảy bấp bênh trên bãi chông phế liệu.
  - **Thử thách Platforming:** Canh cự ly nhảy giữa các dầm thép rung lắc, né các đòn bổ nhào từ trên không của bầy **Quạ Sắt (Scrap Crow)** và né gạch của **Rubble Lobber**.
  - **Vị trí Key 1:** Chiếc chìa khóa sắt to bản cắm trên một khối động cơ rỉ sét ngập nửa thân dưới nước. Nhặt Key 1 sẽ kích hoạt 1/2 cơ cấu mở cửa phòng Boss.

### Phân khu 5: Kho Phế Liệu Gác Lửng & Key 2 (The Scrap Loft & Key 2)
* **Vị trí:** Tầng lửng ở giữa-phải, nằm ngay trên nóc đấu trường Boss 1.
* **Chi tiết bối cảnh & Gameplay:**
  - Một nhà kho bỏ hoang có các dây xích treo móc sắt lắc lư qua lại theo chu kỳ (chạm vào sẽ bị dính sát thương).
  - Các bục ván gỗ mục nứt nẻ buộc người chơi phải di chuyển liên tục không được đứng yên.
  - **Kẻ canh giữ (Mini-Boss / Elite):** **Lính Đồ Tể (Slum Butcher)**. Hắn cầm cánh cửa lò nung làm khiên chặn mọi đòn đánh chính diện và vung xẻng sắt đẫm máu quét sàn. Người chơi phải nhảy lướt qua đầu hắn ra sau lưng để chém vào điểm yếu.
  - **Vị trí Key 2:** Treo lơ lửng trên sợi dây xích phía sau chỗ Lính Đồ Tể đứng gác.

### Phân khu 6: Đấu Trường Boss 1 (Junk Goliath Arena - Góc dưới bên phải)
* **Vị trí:** Buồng giam kim loại kiên cố góc dưới phải Khu Ổ Chuột.
* **Cánh cổng 2 khóa:** Cánh cửa thép đúc dày đặc có 2 ổ khóa cơ học to lớn. Khi người chơi thu thập đủ Key 1 và Key 2, cắm vào hai bên ổ khóa, các bánh răng trên cửa sẽ quay rầm rộ và cánh cổng nâng lên.
* **Đấu trường Boss:**
  - Căn phòng sắt khép kín có hai bức tường kim loại phẳng đứng ở hai bên.
  - **Boss 1: Goliath Phế Liệu (Junk Goliath)** — Cỗ máy khổng lồ cao 96px lắp ráp từ giáp sắt tôn, có hai ống khói sau lưng xả khói trắng, cánh tay piston đấm sấm sét và trái tim là chiếc **Đồng hồ quả lắc vàng rực (Clockwork Core)** phát sáng giữa ngực.
  - **Phần thưởng chiến thắng:** Khi Goliath sụp đổ, trái tim đồng hồ vỡ ra giải phóng mô-tơ pít-tông thủy lực, nhân vật chính hấp thụ vào đôi giày và thanh kiếm, **MỞ KHÓA KỸ NĂNG NHẢY BÁM TƯỜNG (WALL JUMP / WALL SLIDE)**.

### Phân khu 7: Cửa Cống Khu Ổ Chuột (Slum Sewer Gate - Góc dưới cùng bên phải)
* Nằm ở mép dưới bên phải, ngay dưới sàn đấu Boss 1.
* Một cánh cổng van sắt đan mắt cáo dẫn xuống vực thẳm Cống Ngầm. Có ròng rọc xích để kéo cửa mở ra, là con đường đưa người chơi thâm nhập vào thế giới cống ngầm ẩm ướt.

---

## 5. HỆ SINH THÁI KẺ ĐỊCH KHU Ổ CHUỘT (SLUM BESTIARY)

Tất cả kẻ địch đều được thiết kế dựa trên các sprite có sẵn trong dự án:

| Kẻ địch | Sprite & Kích thước | Hành vi & Chiêu thức Platformer | Chiến thuật đối phó |
| :--- | :--- | :--- | :--- |
| **Quạ Sắt (Scrap Crow)** | 32x32 px<br>Quạ máy mắt kính bánh răng vàng đỏ, giáp ngực bằng tôn rỉ. | Đậu trên các thanh dầm cao, khi người chơi nhảy qua sẽ sà xuống mổ trộm theo góc xéo 45 độ. | Đứng yên đợi hắn lao tới rồi tung đòn **Up-slash (chém hất lên)** hoặc nhảy bổ củi từ trên cao xuống. |
| **Bọ Lon Thiếc (Tin Can Scuttler)** | 32x24 px<br>Bọ hung chui vào lon thiếc rỉ sét làm mai bảo vệ. | Bò tuần tra dọc các mái tôn; khi thấy người chơi sẽ thu mình lăn tròn như bánh xe lao tới. | Nhảy lên né cú lăn tròn, khi hắn đâm vào tường bị choáng thì quay lại chém kết liễu. |
| **Kẻ Lang Thang Cầm Gậy (Slum Scavenger)** | 48x48 px<br>Kẻ trùm áo tải rách rưới, mắt trắng dã, vung gậy gỗ đóng đinh rỉ. | Tuần tra trên mặt sàn dầm thép; vung gậy đập mạnh về phía trước tạo tầm đánh xa. | Lướt né (Dash) qua người hắn khi hắn vung gậy, chém 2 nhát từ sau lưng. |
| **Chuột Ném Gạch (Rubble Lobber)** | 48x48 px<br>Chuột mập nhiều lông, hai tay bê khối gạch đỏ lớn trên đầu. | Đứng cố định trên các bục gỗ cao; ném các viên gạch đỏ bay theo đường vòng cung về phía người chơi. | Dùng kiếm chém bật viên gạch dội ngược lại (Parry projectile) hoặc áp sát hạ gục nhanh. |
| **Lính Đồ Tể (Slum Butcher - Elite)** | 64x64 px<br>Gã khổng lồ đeo mặt nạ sắt, cầm khiên cửa lò nung và xẻng sắt đẫm máu. | - **Chặn đòn:** Khiên cửa lò chặn 100% sát thương chính diện.<br>- **Quét xẻng:** Vung xẻng xúc cát nóng và chém quét sàn tầm rộng. | Nhảy vượt qua đầu hắn (Jump-over) hoặc đợi hắn bổ xẻng xuống sàn bị kẹt 1.5s để dồn sát thương phía sau. |
| **BOSS 1: Goliath Phế Liệu (Junk Goliath)** | 96x96 px<br>Cỗ máy khổng lồ gầm rú, ống khói xả hơi, tim đồng hồ quả lắc rực sáng. | - **Piston Slam:** Đấm hai nắm đấm xuống đất tạo sóng xung kích.<br>- **Scrap Toss:** Bốc đống phế liệu ném bay ngang màn hình.<br>- **Overdrive:** Tim đồng hồ tích điện đập liên hồi khi máu dưới 40%. | Nhảy né sóng xung kích, chém vào tim đồng hồ quả lắc giữa ngực khi boss cúi người hồi sức. |

---

## 6. PHÂN TẦNG CHIỀU SÂU ĐỒ HỌA 2D (PARALLAX LAYERING SYSTEM)

Bộ asset Parallax `1376 × 768 px` (PNG RGBA tách nền trong suốt) đã được xuất hoàn chỉnh tại `Asset_map/Khu_O_chuot/Parallax/` (xem trước: [00_Slums_Parallax_Composite.png](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Asset_map/Khu_O_chuot/Parallax/00_Slums_Parallax_Composite.png)):

```
[ LỚP TIỀN CẢNH / FOREGROUND ] (Sorting Layer: Foreground, +20) - Parallax: 1.20
  ├── Asset: 04_ForegroundFraming_Layer+1.png
  ├── Các dây xích móc sắt, dây điện đứt, mái tôn rỉ & ống dẫn rủ sát góc máy.
  └── Khung dầm thép chữ I tán đinh cắt góc (tắt/giảm mật độ tại Safe Hub Chợ Đen).
        │
[ LỚP GAMEPLAY / MAIN PLATFORMS ] (Sorting Layer: Default / Ground, 0)
  ├── Mái tôn lượn sóng, dầm thép I-Beam, sàn gỗ mục có Collider.
  ├── Nhân vật Time Knight, Kẻ địch, Bẫy chông sắt, Key 1, Key 2 và Boss 1.
  └── Mép bục nhảy luôn có vệt rỉ vàng sáng nổi bật đảm bảo độ dễ nhìn (Readability).
        │
[ LỚP HẬU CẢNH GẦN / BACKGROUND NEAR ] (Sorting Layer: BG_Near, -10) - Parallax: 0.70
  ├── Asset: 03_NearSlumAlley_Layer-1.png
  ├── Nhà gạch đỏ nâu, mảng tôn lượn sóng rỉ, cầu thang thoát hiểm zic-zac, dây phơi.
  └── Thùng phuy cháy, bóng đèn sợi đốt vàng ấm và biển neon chợ đen.
        │
[ LỚP HẬU CẢNH GIỮA / BACKGROUND MID ] (Sorting Layer: BG_Mid, -20) - Parallax: 0.40
  ├── Asset: 02_FarSlumRoofs_Layer-2.png
  ├── Bóng dãy mái tôn chắp vá, tháp giàn giáo, ống khói bốc khói xa xa.
  └── Ánh đèn cửa sổ vàng và cụm ánh sáng neon tím/lơ mờ ảo.
        │
[ LỚP HẬU CẢNH XA / BACKGROUND FAR ] (Sorting Layer: BG_Far, -30) - Parallax: 0.15
  ├── Asset: 01_DeepCavern_Layer-3.png
  ├── Vòm đá đỡ tầng trên và bóng tháp Trục Thang Máy Trung Tâm sừng sững trong khói bụi.
  └── Luồng sáng vàng bụi lọc qua kẽ trần khu nhà giàu phía trên.
```

---

## 7. CHECKLIST TRIỂN KHAI VÀO UNITY CHO KHU Ổ CHUỘT

- [ ] **Tilemap Prefabs:**
  - `Tilemap_Slum_RustMetal` (Dầm thép chịu lực, CompositeCollider2D).
  - `Tilemap_Slum_TinRoofs` (Mái tôn 1-way platform có PlatformEffector2D).
  - `Platform_CollapsibleWood.prefab` (Bục gỗ nứt sập theo timer).
  - `Hazard_ScrapSpikes.prefab` (Gai chông phế liệu gây damage).
- [ ] **Interactive Mechanics:**
  - `Wall_Destructible.prefab` (Vách gỗ mục có thể chém vỡ mở Đường ẩn).
  - `Door_BossTwoKeys.prefab` (Cửa sắt nhận 2 Key để mở).
  - `SavePoint_Bed.prefab` (Giường ngủ tại Nhà hồi máu và lưu vị trí).
- [ ] **Enemy Prefabs (Gắn Sprite có sẵn):**
  - `Enemy_ScrapCrow.prefab`
  - `Enemy_TinCanScuttler.prefab`
  - `Enemy_SlumScavenger.prefab`
  - `Enemy_RubbleLobber.prefab`
  - `Elite_SlumButcher.prefab`
  - `Boss_JunkGoliath.prefab`
- [ ] **Audio Clips:**
  - `sfx_tin_roof_step.wav`
  - `sfx_wood_break.wav`
  - `sfx_goliath_smash.wav`
  - `bgm_slums_theme.ogg`
