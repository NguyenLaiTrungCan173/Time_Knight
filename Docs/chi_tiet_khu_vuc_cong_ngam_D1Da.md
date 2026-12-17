# THIẾT KẾ CHI TIẾT & BỐI CẢNH NGHỆ THUẬT: KHU CỐNG NGẦM (THE SUBTERRANEAN SEWERS)

> **Mã khu vực:** `ZONE-04` — Tầng Đáy *(Tuyến phòng nối tiếp thẳng ngang chạy dọc đáy bản đồ, kết nối trực tiếp từ `Cửa cống Khu Ổ Chuột (SLM-05)` sang `Nắp cống Tiền sảnh Nhà Máy (FAC-01)`)*  
> **Thể loại:** 2D Side-Scrolling Action-Platformer / Metroidvania  
> **Hệ quy chiếu kỹ thuật:** Unity 6 (`6000.6.0f1`) URP 2D — `Grid 1 Tile = 1 Unity Unit` (`64×64 px, PPU = 64, Camera Size = 7` → `~25 × 14 ô/màn hình` theo [PROJECT_SETUP_GUIDE.md](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Tile_project/PROJECT_SETUP_GUIDE.md))  
> **Chủ đề chính:** Nước thải hóa chất, sinh vật đột biến phát quang sinh học, đường ống gang rỉ sét & tuyến đường tắt ngầm nối thẳng Khu Ổ Chuột ↔ Nhà Máy  
> **Kỹ năng khuyến nghị:**  
> - **Nhảy bám tường (`Wall Jump / Wall Slide`)** *(hỗ trợ bật trụ ống trong Hồ Axít `SEW-02` và leo lên `Nắp cống phải` ở `SEW-04`)*  
> - **Nhảy đôi (`Double Jump`)** *(khuyến nghị vượt `Hồ Axít SEW-02` và đấu Mini-Boss `SEW-03` dễ dàng; vẫn có thể khám phá sớm bằng `Wall Jump + Dash`)*  
> **Phần thưởng cốt lõi:** **Mảnh Kim Đồng Hồ Cổ (`Ancient Clock Hand`)** *(+25% Stamina/Mana tối đa & giảm 20% hồi chiêu Dash)* + Tuyến đường tắt ngầm nối thẳng `Cửa cống Khu Ổ Chuột (SLM-05)` ↔ `Tiền sảnh Nhà Máy (FAC-01)`  
> **Tài liệu liên quan:** [Tai_Lieu_Thiet_Ke_Map_Chi_Tiet.md](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Tai_Lieu_Thiet_Ke_Map_Chi_Tiet.md) · [PROJECT_SETUP_GUIDE.md](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Tile_project/PROJECT_SETUP_GUIDE.md) · [Khu Ổ Chuột](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/chi_tiet_khu_vuc_o_chuot.md) · [Nhà Máy](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/chi_tiet_khu_vuc_nha_may.md)

---

## 1. BỐI CẢNH & KHÔNG KHÍ MÔI TRƯỜNG (ENVIRONMENTAL SETTING & LORE)

### 1.1. Bối cảnh thế giới (World Lore)
Nằm sâu dưới hàng ngàn tấn phế liệu và gạch đá của Khu Ổ Chuột là **Hệ thống Cống Ngầm Cổ (The Ancient Under-Drainage)**.
* Đây vốn là công trình thoát nước vĩ đại được xây dựng từ thời kỳ hoàng kim trước khi thành phố bị phân tầng giai cấp.
* Trải qua hàng thập kỷ hứng chịu nước thải hóa chất đậm đặc từ **Nhà Máy luyện kim** và rác thải sinh hoạt từ **Khu Ổ Chuột** xả xuống, nơi đây đã biến thành một hệ sinh thái đầm lầy công nghiệp độc hại.
* Nước cống chuyển sang màu xanh lục huỳnh quang bốc mùi lưu huỳnh và axit nồng nặc. Các loài sinh vật (chuột cống, ruồi độc, bọ cánh cứng, ốc sên) khi thích nghi với môi trường khắc nghiệt này đã hấp thụ phế liệu cơ khí (bánh răng, ống sắt) và chất độc để trở thành những sinh vật đột biến nguy hiểm.

### 1.2. Không khí nghệ thuật & Cảm xúc Platformer (Atmospheric Mood)
* **Cảm xúc mang lại:** Tù túng, ngột ngạt, ẩm thấp rùng rợn nhưng lại sở hữu vẻ đẹp ma mị của ánh sáng huỳnh quang xanh lục rực rỡ trong bóng đêm đặc quánh.
* **Sự tương phản với các vùng khác:** Nếu *Khu Ổ Chuột* mang màu cam gỉ sắt khô ráp và đèn sợi đốt vàng ấm, *Nhà Máy* rực lửa đỏ thiêu đốt, thì *Cống Ngầm* là **màu xanh lục bảo huỳnh quang lạnh lẽo** (`Toxic Emerald`), nhơ nhớp và ẩm ướt tuyệt đối.
* **Nhịp độ khám phá (Linear Gauntlet):** Đóng vai trò là tuyến hành lang ngầm nối thẳng 1 mạch dưới lòng đất — đi từ bóng tối ẩm ướt của `Cửa cống`, vượt áp lực bục chìm trên hồ axit, hạ gục Mini-Boss lấy cổ vật rồi trồi lên thẳng `Tiền sảnh Nhà Máy` (hoặc đi ngược từ Nhà Máy về Khu Ổ Chuột mà không cần qua Trục Thang Máy).

---

## 2. ĐỊNH HÌNH PHONG CÁCH NGHỆ THUẬT, ĐỒ HỌA & ÂM THANH (ART, GRAPHIC & AUDIO DIRECTION)

### 2.1. Thẩm mỹ cốt lõi & Cảm hứng trực quan (Core Visual Pillars)
Phong cách đồ họa của Khu Cống Ngầm theo trường phái **Dark Pixel Art Hiện Đại (High-Detail 2D Pixel Art)** kết hợp **Dynamic URP 2D Lighting**:
* **Thể loại mỹ thuật:** **Bio-Industrial Subterranean Gothic & Toxic Clockpunk** — Vòm gạch đá cổ ẩm ướt bám rêu phát quang, đường ống gang rỉ sét rò rỉ nước thải và những cỗ van khóa đồng thau hoen ố.
* **Nguồn cảm hứng trực quan:**
  * *Dead Cells* (Toxic Sewers / Ancient Sewers): Tương phản sắc nét giữa đá ngầm tối sẫm và nước thải xanh lục phát quang.
  * *Hollow Knight* (Royal Waterways): Kiến trúc vòm ống cống hun hút, tiếng nước nhỏ giọt vang vọng và cảm giác mê cung nhiều tầng lối tắt.
  * *Blasphemous* (Desecrated Cistern): Không khí ngột ngạt, ẩm thấp, những bức tường gạch cổ nứt vỡ thấm nước.
  * *Arcane* (Zaun Under-Sump): Hệ thống ống áp suất, van khóa cơ khí và luồng khí xanh ma mị.

---

### 2.2. Quy chuẩn kỹ thuật Pixel Art & Kiểm kê Tileset thực tế (`64×64 px`)

| Thuộc tính kỹ thuật | Quy chuẩn dự án (`Tile_project`) | Ghi chú đồng bộ & triển khai |
| :--- | :--- | :--- |
| **Grid Spec (Lưới Tilemap)** | **`64×64 px`** (`1 Tile = 1 Unity Unit`) | Đồng bộ [PROJECT_SETUP_GUIDE.md](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Tile_project/PROJECT_SETUP_GUIDE.md). *(Tài liệu thiết kế gốc dùng `32×32 px`; tỉ lệ ô/màn hình vẫn giữ nguyên logic)* |
| **Pixels Per Unit (PPU)** | **`64 PPU`** | Áp dụng đồng bộ cho Tileset, Props và Sprite nhân vật/quái vật (`Player` cao `~1.8–2.2` units, Pivot `Bottom Center`). |
| **Import Settings Unity** | `Filter Mode = Point (no filter)`, `Compression = None` | Giữ pixel sắc nét tuyệt đối, không bị nhòe khi Camera zoom hoặc di chuyển. |
| **Line Art & Outlines** | **Dark Sludge / Moss Outlines (`#06120D` / `#0D1F17`)** | Không dùng đen thuần `#000000` để hòa quyện tự nhiên với ánh sáng phát quang xanh lục. |
| **Shading & Texture** | **Wet Masonry Dither & Bioluminescent Rim** | Vân gạch nứt ẩm, rêu chảy rủ dọc mép khối đá và viền phát quang `#6EE7B7` trên mọi mặt có thể đặt chân. |

#### Kiểm kê Bộ Tileset Cống Ngầm đã hoàn thiện trong dự án
* **File gốc & Spritesheet:** [Subterranean_Sewers_Sidescroller_64x64.aseprite](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Asset_map/Subterranean_Sewers_Sidescroller_64x64_Aseprite/Subterranean_Sewers_Sidescroller_64x64.aseprite) · [Subterranean_Sewers_Sidescroller_64x64.png](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Asset_map/Subterranean_Sewers_Sidescroller_64x64_Aseprite/Subterranean_Sewers_Sidescroller_64x64.png) (`640 × 640 px` = lưới **`10 × 10` ô `64×64 px`**):
  * **Hàng 0–2 (`Terrain & Liquids`):** Gạch đá vòm ẩm rêu (có viền rêu phát quang trên sàn & cạnh vách đứng), bục đá rêu rủ, nền tường gạch tối; **ô nước axit sủi bọt mặt trên**, **ô nước axit tầng sâu** và **ô lớp nhớt/dịch độc tím-xanh** (`Toxic Algae`).
  * **Hàng 3 (`One-Way Platforms`):** Ống gang ngang ghép đai (`3` biến thể), bục ván gỗ mục rỉ rêu / ván gỗ đỡ (`4` biến thể), phiến đá rêu mỏng (`3` biến thể).
  * **Hàng 4–5 (`Vertical Climb`):** `3` cột ống gang rỉ sét dựng đứng có vòng đai nối *(dùng vẽ vách `Wall Jump`)* và thang sắt rỉ dựng đứng (`Ladder`).
  * **Hàng 6–7 (`Interactables & Props`):**
    * **Nắp cống gang có chốt gài phía dưới** (trạng thái đóng & trạng thái đã bật mở) → dùng cho `Nắp cống phải (SEW-04 ↔ FAC-01)`.
    * **Cửa van mắt cáo kèm dây xích kéo ròng rọc** → dùng cho `Cửa cống Slum (SLM-05 ↔ SEW-01)`.
    * **Bánh đà van khóa nước đồng thau**, **miệng ống cống cong xả dịch axit** và **Rương kho báu phủ rêu** (đóng & mở → dùng cho rương thưởng `Mảnh Kim Đồng Hồ Cổ`).

---

### 2.3. Bảng màu chủ đạo, Độ dễ nhìn & Thiết lập URP 2D Lighting

```text
+-----------------------------------------------------------------------------------------------+
|                               BẢNG MÀU CHỦ ĐẠO KHU CỐNG NGẦM                                  |
|                                                                                               |
|   [ #06120D ]      [ #1A2E22 ]       [ #4A3B2C ]       [ #10B981 ]      [ #00FF66 ]           |
|  Đen bùn sâu     Đá ngầm ẩm rêu    Gang đúc rỉ sét    Lục bảo độc     Huỳnh quang rực sáng    |
| (Deep Sludge)    (Wet Moss Stone)   (Rusted Metal)    (Toxic Emerald)   (Neon Glow / Emissive) |
+-----------------------------------------------------------------------------------------------+
```

#### Phân bổ tỉ lệ màu sắc chiến lược (Quy tắc 60 - 25 - 15)
1. **Màu nền tảng (Base & Ambient) — 60% diện tích:**
   * Đen bùn sâu (`#06120D`), xanh rêu đá ẩm (`#1A2E22`), xám tro lòng cống (`#0E1C15`) giúp hậu cảnh chìm sâu, làm nổi bật lớp gameplay.
2. **Màu kết cấu cơ khí & Rỉ sét (Structure & Contrast) — 25% diện tích:**
   * Nâu sắt gỉ hoen ố (`#4A3B2C`), đồng thau xỉn màu (`#6E5034`), vàng đất nung ngâm nước (`#80593D`) đánh dấu các vật thể nhân tạo (ống cống, van nước, thang leo, nắp cống).
3. **Màu phát quang & Cảnh báo (Emissive & Hazards) — 15% diện tích:**
   * *Nước axít & bọt khí độc:* Xanh lục neon chói lòa (`#00FF66`), xanh lục bảo rực sáng (`#10B981`).
   * *Màu tương phản của kẻ địch:* Tím dị biến (`#6E44FF` trên `Goo Spitter`), đỏ ngầu hung tợn (`#FF1E27` mắt `Pipe Rat`), vàng chanh thợ lặn (`#FACC15` kính lặn Mini-Boss `Sunken Dredger`).

#### Thủ thuật nhận diện mép địa hình (Platform Edge Readability)
* Dọc theo toàn bộ mép trên của các khối đá và mặt trên của ống gang có thể đứng được luôn có **đường viền rêu phát quang sáng mỏng (`#A7F3D0` / `#6EE7B7`)** *(đã vẽ sẵn trong tileset `64×64`)*. Nhờ đó người chơi vẫn định vị chính xác 100% vị trí đặt chân khi di chuyển tốc độ cao trong bóng tối.

#### Thiết lập ánh sáng 2D (URP 2D Lighting Setup)
* **Global Light 2D:** Tone xanh đen ẩm lạnh (`#0A1C15`), cường độ thấp (`0.22 – 0.28`) để tạo cảm giác lòng đất sâu thẳm.
* **Freeform / Sprite Light 2D (Mặt hồ axit & thác nước thải):** Màu `#00FF66` → `#10B981`, cường độ `0.85 – 1.1`, `Falloff` rộng chiếu hắt ngược lên vòm đá và gầm bục nhảy.
* **Point Light 2D (Điểm nhấn dẫn đường):**
  * Ánh sáng lục nhạt (`#6EE7B7`, bán kính `2–3` units) tại các cụm rêu phát quang, bánh đà van và bụng ruồi `Muckfly`.
  * Ánh sáng vàng ấm yếu (`#FFB74D`) hắt qua lưới sắt `Cửa cống` trên trần đầu phòng `SEW-01`, gợi nhắc hướng quay lên Khu Ổ Chuột.
  * Ánh sáng cam nóng âm ỉ (`#FF6B1A`) hắt từ trần xuống ở phòng cuối `SEW-04` ngay dưới chân Lò Nhà Máy, tạo tín hiệu chuyển vùng trực quan.

---

### 2.4. Hiệu ứng VFX & Shader đặc trưng trong Unity
1. **Shader Nước Axít Sủi Bọt (Toxic Acid Water 2D Shader):**
   * Mặt nước dao động tự nhiên theo hàm sin + bọt khí nổ lách tách ngẫu nhiên.
   * Kênh Emission phát quang `#00FF66` kết hợp URP Post-Processing Bloom tạo viền sáng rực rỡ.
2. **Particle System Giọt Nước & Axit Rơi (Dripping VFX):**
   * Hạt nước/axit rơi theo chu kỳ từ trần đá vỡ tan khi chạm sàn kèm vòng sóng nhỏ và SFX tí tách.
3. **Particle System Màn Sương Độc Là Đà (Toxic Mist VFX):**
   * Lớp sương khói xanh nhạt trôi bồng bềnh cách mặt hồ axit `0.5 – 1.0` units, tạo cảm giác ẩm thấp ngột ngạt.
4. **Wall-Slide Wet Sparks & Acid Splash VFX:**
   * Khi trượt tường trên các trụ ống gang ẩm (`SEW-02`, `SEW-04`), phát ra tia lửa yếu xen lẫn hạt nước văng; khi rơi xuống hồ axit hoặc thùng phuy chìm, bắn tung các giọt axit huỳnh quang.

---

### 2.5. Âm thanh môi trường & Âm nhạc (Audio Design)
* **Âm thanh môi trường chi tiết (Ambient SFX):**
  * Tiếng nước nhỏ giọt vang vọng (`Reverb`) liên hồi trong các vòm đá trống.
  * Tiếng thác nước thải xối ầm ầm dưới miệng `Cửa cống (SEW-01)`.
  * Tiếng bọt axit sôi xèo xèo trầm đục trên mặt hồ `SEW-02` và tiếng hơi dầu rít nóng ở `SEW-04`.
  * Tiếng xích sắt lắc lư va chạm nhẹ khi người chơi đu bám hoặc khi ống áp suất xả khí.
* **Nhạc nền (BGM Theme):**
  * *Khám phá (`bgm_sewers_ambient`):* Dark Ambient tối giản kết hợp tiếng trầm sâu (`sub-bass`), bộ gõ ống kim loại vang vọng (`metallic pipe percussion`) và lớp synth lạnh ma mị.
  * *Đấu Mini-Boss (`bgm_sunken_dredger`):* Tăng tốc nhịp trống công nghiệp nặng nề kết hợp tiếng kéo xích sắt và còi hơi trầm đục dưới nước khi bước vào phòng `SEW-03`.

---

## 3. CHẤT LIỆU & ĐẶC TÍNH BỀ MẶT PLATFORMING SIDESCROLL (SURFACES & MATERIALS)

Mỗi chất liệu trong Khu Cống Ngầm gắn liền với đặc tính vật lý cụ thể tác động trực tiếp đến cảm giác điều khiển (`PlayerController.cs`):

| Chất liệu bề mặt | Hình ảnh mô tả | Đặc tính cơ chế trong Game Platformer | Âm thanh va chạm (SFX) |
| :--- | :--- | :--- | :--- |
| **Gạch Đá Vòm Cổ Ẩm Ướt (Wet Ancient Masonry)** | Gạch khối xám xanh xếp so le, nứt nẻ, mép trên phủ viền rêu phát quang `#6EE7B7`. | **Mặt sàn chính (`Solid Ground`):** Ma sát tiêu chuẩn (`Friction = 1.0`). Tạo độ bám vững chắc cho chạy đà, chiến đấu và canh nhịp nhảy. | Tiếng giày sắt nện xuống sàn ướt: `Bộp... bộp...` kèm tiếng nước bắn nhẹ. |
| **Ống Gang Rỉ Sét (Rusted Cast-Iron Pipes)** | Ống gang nâu đen loang lổ vết rỉ cam cháy, có vòng đai siết đinh tán lồi. | **Bề mặt Nhảy Bám Tường (`Wall Jump / Slide`):** Tốc độ trượt tường nhanh hơn **15%** so với Nhà Máy (`~2.3 u/s` so với chuẩn `2.0 u/s`) do bề mặt ẩm ướt; phát tia lửa yếu lẫn bọt nước. | Tiếng kim loại cọ xát rít đanh gọn: `Krrrk... xẹt...`. |
| **Rêu Độc Trơn Nhẫy (Toxic Algae Slime)** | Mảng rêu nhầy màu xanh thẫm/tím phủ trên các mỏm đá vát nghiêng. | **Bề mặt trơn trượt (`Low Friction`):** `PhysicsMaterial2D` giảm ma sát còn `0.25`. Tiếp đất sẽ trượt quán tính một đoạn ngắn, buộc canh cự ly dừng chuẩn. | Tiếng nhớt lép nhép trơn tuột: `Slurrrp...`. |
| **Thùng Phuy & Ván Gỗ Mục (Sinking Platforms)** | Thùng phuy rỉ sét móp méo và bè gỗ ghép trôi dập dềnh trên mặt hồ axit. | **Bục chìm tạm thời (`Sinking Platform`):** Khi chạm chân sẽ rung nhẹ và chìm dần sau **`1.5 – 2.0s`**, tự nổi lại sau `3.0s`. Ép người chơi nhảy chuyền liên tục. | Tiếng gỗ ọp ẹp và nước ọc ọc: `Cót két... glub...`. |
| **Dây Xích & Thang Sắt (Chains & Ladders)** | Dây xích sắt bọc rêu, rễ cây rủ xuống và thang sắt rỉ bám tường. | **Điểm đu bám & leo trèo (`Climbable`):** Cho phép leo dọc hoặc chuyền ngang qua các khoảng hố axit rộng không có bục đỡ. | Tiếng mắt xích kim loại lách cách: `Clink... clank...`. |
| **Hồ Nước Axít Huỳnh Quang (Acid Hazard Volume)** | Chất lỏng xanh lục neon gợn sóng, bọt khí nổ lách tách. | **Vùng nguy hiểm (`Hazard Volume`, `IsTrigger = true`):** Không bơi được! Chạm vào mất `1 HP` (hoặc rút máu mỗi `0.5s`) và bật ngược (`Knockback` / dịch chuyển an toàn) về `Safe Respawn Marker` gần nhất. | Tiếng xèo xèo sôi sục bỏng rát: `Tssss... sizzle...`. |

---

## 4. CHI TIẾT BỐI CẢNH, PROPS & CẠM BẪY MÔI TRƯỜNG (PROPS & HAZARDS)

```text
[ HỆ THỐNG PROPS & CHI TIẾT MÔI TRƯỜNG CỐNG NGẦM ]
├── 1. CHI TIẾT CƠ KHÍ & ĐƯỜNG ỐNG (Tích hợp sẵn trong Tileset 64×64)
│     ├── Cửa van mắt cáo kéo bằng dây xích ròng rọc (Cửa cống nối SLM-05 ↔ SEW-01).
│     ├── Nắp cống gang đúc có then cài bên trong (Nắp cống cuối tuyến SEW-04 ↔ FAC-01).
│     ├── Bánh đà van khóa nước đồng thau có tay quay (hạ cầu sắt tắt qua hồ axit SEW-02).
│     ├── Miệng ống cống cong xả dòng nước thải xối xả (chướng ngại đẩy lệch cú nhảy).
│     └── Rương kho báu phủ rêu (giấu Mảnh Kim Đồng Hồ Cổ sau Mini-Boss SEW-03).
│
├── 2. CHI TIẾT SINH HỌC & ĐỘT BIẾN
│     ├── Đám rêu phát quang sinh học thở sáng phập phồng nhẹ nhàng trong bóng tối.
│     ├── Rễ cây đại thụ từ tầng trên đâm toác trần vòm đá rủ xuống tạo điểm leo.
│     ├── Bọc trứng nhớt nhầy của ruồi Muckfly bám trên vòm cống (chém vỡ rơi tài nguyên nhỏ).
│     └── Nấm mốc phát sáng lấm tấm đánh dấu đường đi chính và ngách bí mật.
│
└── 3. BẪY & CẠM BẪY MÔI TRƯỜNG (ENVIRONMENTAL HAZARDS)
      ├── Giọt axit nhỏ theo nhịp 2.0s/lần từ thạch nhũ đá trên trần (có vòng sáng báo trước).
      ├── Ống xả áp suất khí ngầm xì luồng khí độc ngắt quãng màu xanh nhạt (báo trước 1.2s).
      └── Dòng chảy ngầm cuốn trôi ở đoạn mương hẹp đẩy nhân vật về phía chông sắt hoặc hồ axit.
```

---

## 5. PHÂN TẦNG CHIỀU SÂU ĐỒ HỌA 2D (PARALLAX LAYERING SYSTEM — ĐÃ HOÀN THIỆN ASSET)

Bộ **3 lớp Parallax Cống Ngầm (`1376 × 768 px`)** đã được tạo sẵn tại `Asset_map/Subterranean_Sewers_Sidescroller_64x64_Aseprite/Subterranean_Sewers_Parallax_Pack/`, đồng bộ với hệ thống Sorting Layers trong [PROJECT_SETUP_GUIDE.md](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Tile_project/PROJECT_SETUP_GUIDE.md):

```text
[ LỚP TIỀN CẢNH / FOREGROUND ] (Sorting Layer: Foreground, Order: +20) — Parallax: 1.20
  ├── Asset: 03_Sewer_Foreground_Layer+2.png (1376 × 768 px, PNG RGBA trong suốt)
  ├── Khung vòm đá tối, ống gang rỉ cắt viền khung máy, rèm rêu ướt nhỏ giọt.
  └── Đống lưới sắt gãy & rương cổ ở hai góc dưới tạo cảm giác chiều sâu ống kính.
        │
[ LỚP GAMEPLAY / MAIN ACTION ] (Sorting Layer: Ground & Player, Order: 0) — Parallax: 1.00
  ├── Asset: Subterranean_Sewers_Sidescroller_64x64.png (640 × 640 px, 64 PPU)
  ├── 100% bục đá có viền rêu phát quang, ống Wall Jump, thùng phuy chìm, hồ axit có Collider.
  └── Nhân vật Time Knight, Quái vật (Pipe Rat, Muckfly, Goo Spitter, Cog Snail, Sunken Dredger).
        │
[ LỚP HẬU CẢNH GẦN / BACKGROUND NEAR ] (Sorting Layer: Tilemap_BG, Order: -10) — Parallax: 0.70
  ├── Asset: 02_Sewer_Background_Near_Layer-1.png (1376 × 768 px)
  ├── Tường gạch vòm cổ nứt rò dịch xanh, 2 miệng ống xả thác nước thải sủi bọt.
  └── Đường ống gang rỉ sét chạy ngang-dọc, đồng hồ đo áp suất, bánh đà van khóa xích & cần gạt.
        │
[ LỚP HẬU CẢNH XA / BACKGROUND FAR ] (Sorting Layer: Background, Order: -20) — Parallax: 0.25
  ├── Asset: 01_Sewer_Background_Far_Layer-2.png (1376 × 768 px)
  ├── Các vòm cống đá hun hút xếp lớp sâu thăm thẳm trong bóng tối.
  └── Dòng sông thải phát quang xanh lục rực phía xa, màn sương độc & đốm sáng sinh học lơ lửng.
```

* **Liên kết nhanh bộ Asset Parallax:**
  * **Layer -2 (`Background_Far`):** [01_Sewer_Background_Far_Layer-2.png](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Asset_map/Subterranean_Sewers_Sidescroller_64x64_Aseprite/Subterranean_Sewers_Parallax_Pack/01_Sewer_Background_Far_Layer-2.png)
  * **Layer -1 (`Background_Near`):** [02_Sewer_Background_Near_Layer-1.png](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Asset_map/Subterranean_Sewers_Sidescroller_64x64_Aseprite/Subterranean_Sewers_Parallax_Pack/02_Sewer_Background_Near_Layer-1.png)
  * **Layer +2 (`Foreground`):** [03_Sewer_Foreground_Layer+2.png](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Asset_map/Subterranean_Sewers_Sidescroller_64x64_Aseprite/Subterranean_Sewers_Parallax_Pack/03_Sewer_Foreground_Layer+2.png)

> [!TIP]
> **Lưu ý kỹ thuật trước khi đưa bộ Parallax vào Unity:**
> 1. Cả 3 ảnh hiện có dấu sao watermark nhỏ ở góc dưới bên phải — cần tẩy sạch (inpaint/xóa pixel) trước khi lặp ngang (`Tile / Repeat`) để tránh lặp vết sáng trên màn hình.
> 2. Với `02_Sewer_Background_Near_Layer-1.png`, nếu muốn nhìn xuyên vòm đá xuống `01_Sewer_Background_Far_Layer-2.png`, cần khoét trong suốt phần lòng vòm tối ở giữa; hoặc dùng riêng `02_Near` cho các hành lang kín (`SEW-01`, `SEW-04`) và `01_Far` cho không gian mở rộng lớn (`SEW-02 Hồ Axít`, `SEW-03 Đấu Trường Mini-Boss`).
> 3. Giảm độ mờ (`Alpha ~0.5`) hoặc tạm tắt `03_Sewer_Foreground_Layer+2.png` trong phòng đấu **Mini-Boss Sunken Dredger (`SEW-03`)** để không che khuất quỹ đạo mỏ neo.

---

## 6. BỐ CỤC KHÔNG GIAN TUYẾN THẲNG, KÍCH THƯỚC PHÒNG & CHỐNG KẸT (LINEAR ROOM-BY-ROOM BREAKDOWN)

### 6.1. Sơ đồ tuyến thẳng ngang theo chuẩn `Tile_project` (`64×64 px`, `Camera Size = 7`)

Toàn bộ Khu Cống Ngầm được thiết kế tối giản và dễ dựng trong Unity/Tiled gồm **4 phòng ngang nối tiếp nhau theo một đường thẳng duy nhất (`Trái ↔ Phải`)**, không rẽ nhánh và không uốn trục đứng phức tạp. Chiều cao mỗi phòng đồng đều trong khoảng **`16 – 22 ô`** (`~1.1 – 1.5` màn hình cao khi `Camera Size = 7`, với `1 màn hình ≈ 25 × 14 ô`):

```text
 [SLM-05: Cửa Cống]                                                                     [FAC-01: Nắp Cống Phải]
   (Khu Ổ Chuột)                                                                           (Tiền Sảnh Nhà Máy)
         |                                                                                          ^
         v                                                                                          |
+--------------------+       +-------------------------+       +--------------------+       +--------------------+
|      SEW-01        |       |         SEW-02          |       |      SEW-03        |       |      SEW-04        |
|  CỬA NGÕ CỐNG NGẦM | <===> |  HỒ AXÍT & THÙNG PHUY   | <===> |   ĐẤU TRƯỜNG       | <===> |  MƯƠNG DẦU & LỐI   |
|                    |       |                         |       |   MINI-BOSS        |       |  LÊN NHÀ MÁY       |
|  55 - 65 ô ngang   |       |  75 - 85 ô ngang        |       |  45 - 55 ô ngang   |       |  50 - 60 ô ngang   |
|  16 - 18 ô cao     |       |  18 - 22 ô cao          |       |  18 - 20 ô cao     |       |  18 - 20 ô cao     |
+--------------------+       +-------------------------+       +--------------------+       +--------------------+
   (Bậc 2.5T leo về)         (Đảo đá, thùng phuy 1.5s,          (Sunken Dredger +            (Chuyển sắc cam nóng,
                              bánh đà cầu tắt & Save)            Rương Cổ Vật)                thang/ống lên FAC-01)
```

> [!NOTE]
> * **Tổng chiều dài toàn tuyến:** `~225 – 265 ô` ngang (`~9.0 – 10.6` màn hình), có thể chia thành **4 Scene độc lập** nối bằng `ScenePortal` (`Cửa Trái ↔ Cửa Phải` cao `4 – 5 ô`) hoặc dựng liền mạch trong 1 Scene với `4 CameraBounds`.
> * Khi dựng từng Room trong Unity, luôn vẽ dày thêm **`4 – 6 ô` tường biên ngoài** ở 4 phía để `CameraBounds` không bị lọt nền trống ngoài map.

### 6.2. Bảng thông số kích thước chuẩn 4 phòng nối tiếp

| Thứ tự | Mã phòng | Tên phòng | Kích thước chuẩn (`Size = 7`) | Quy đổi màn hình | Kết nối vào / ra | Vai trò gameplay |
| :---: | :--- | :--- | :---: | :---: | :--- | :--- |
| **1** | **SEW-01** | **Cửa Ngõ Cống Ngầm** | **`55 – 65` × `16 – 18 ô`** | `~2.2–2.6` ngang × `1.2` cao | Trên-trái ↔ `SLM-05` (`Cửa cống`); Phải ↔ `SEW-02` | Điểm hạ cánh tầng ngầm; dạy nền rêu trơn (`Friction = 0.25`), `Pipe Rat`, `Cog Snail` và bậc leo quay về an toàn. |
| **2** | **SEW-02** | **Hành Lang Hồ Axít & Thùng Phuy** | **`75 – 85` × `18 – 22 ô`** | `~3.0–3.4` ngang × `1.4` cao | Trái ↔ `SEW-01`; Phải ↔ `SEW-03` | Thử thách platforming cốt lõi trên mặt hồ axit (đảo đá, thùng phuy chìm `1.5s`, dây xích, `Muckfly`, `Goo Spitter`) + **Mini-Checkpoint** ở cuối phòng. |
| **3** | **SEW-03** | **Đấu Trường Mini-Boss** | **`45 – 55` × `18 – 20 ô`** | `~1.8–2.2` ngang × `1.3` cao | Trái ↔ `SEW-02`; Phải ↔ `SEW-04` *(mở sau Boss)* | Đấu trường bằng phẳng rộng `~38–42 ô` cho **Mini-Boss Sunken Dredger**; rương thưởng **Mảnh Kim Đồng Hồ Cổ**. |
| **4** | **SEW-04** | **Mương Dầu & Nắp Cống Nhà Máy** | **`50 – 60` × `18 – 20 ô`** | `~2.0–2.4` ngang × `1.3` cao | Trái ↔ `SEW-03`; Trên-phải ↔ `FAC-01` (`Nắp cống phải`) | Chuyển sắc từ xanh axit sang váng dầu nóng đỏ; vượt mương ống hơi ngắn rồi leo lên `Tiền sảnh Nhà Máy`. |

---

### 6.3. Thiết kế chi tiết từng phòng trên tuyến thẳng

#### 1) `SEW-01`: Cửa Ngõ Cống Ngầm (Slum Gateway Corridor — `55 – 65 × 16 – 18 ô`)
* **Đầu trái — Điểm nối `Cửa cống` từ `SLM-05`:** Cổng van mắt cáo kéo bằng ròng rọc ở trên trần đầu trái phòng, dòng nước thải xối xuống làm dấu hiệu định hướng.
* **Lối quay về an toàn:** Ngay dưới `Cửa cống` bố trí **bậc đá leo cao `2.5 Tiles`** *(trong giới hạn nhảy đơn an toàn)* để người chơi xuống sớm trước khi có `Wall Jump` vẫn nhảy ngược lên `SLM-05` dễ dàng.
* **Tiến độ sang phải (`→ SEW-02`):**
  * Nửa đầu phòng là hành lang gạch ẩm rộng rãi làm quen không khí, đặt `2× Pipe Rat` nấp trong miệng ống ngang và `1× Cog Snail` bò dọc trần/sàn.
  * Nửa sau xuất hiện mảng **rêu độc trơn (`Friction = 0.25`)** đầu tiên cùng vũng axit nhỏ rộng `4 Tiles` (nhảy đơn qua dễ dàng) trước khi bước vào cổng phải sang `SEW-02`.

#### 2) `SEW-02`: Hành Lang Hồ Axít & Thùng Phuy (Acid Cistern — `75 – 85 × 18 – 22 ô`)
* **Mặt hồ axit liên tục dọc đáy phòng (`cao 3 – 4 ô`):** Buộc người chơi di chuyển xuyên suốt trên hệ thống bục nổi và đảo đá nhỏ.
* **3 cụm thử thách nối tiếp từ trái sang phải:**
  * *Cụm A (`~25 ô`):* Các đảo đá cách nhau **`7 – 9 Tiles`**, đặt `1` **thùng phuy nổi chìm sau `1.5s`** ở giữa kèm `2× Muckfly` bay zic-zac.
  * *Cụm B (`~30 ô`):* Khoảng hố rộng hơn kết hợp **dây xích treo trần / trụ ống gang bám tường ngắn** để người chơi vượt bằng `Double Jump` hoặc `Wall Jump + Dash`; trên bệ cao đặt `1× Goo Spitter` bắn cầu dịch parabol.
  * *Cụm C (`~20 ô` cuối phòng):* Bờ đá khô ráo đặt **1 Bánh đà van đồng thau** (xoay để hạ cầu sắt cố định giúp quay lại nhanh hơn) và **Mini-Checkpoint (Đèn dầu rêu phát quang)** ngay trước cổng phải vào phòng Mini-Boss `SEW-03`.

#### 3) `SEW-03`: Đấu Trường Mini-Boss Sunken Dredger (`45 – 55 × 18 – 20 ô`)
* **Bố cục chiến đấu sạch, dễ đọc:**
  * Sàn đảo đá rộng **`38 – 42 ô`** (`~1.6` màn hình) bằng phẳng, hai mép ngoài cùng sát cổng là dải nước axit hẹp (`2–3 ô`) tạo cảm giác đảo ngầm mà không gây khó chịu khi chiến đấu.
  * Đặt `2` trụ ống gang lơ lửng cao `4 ô` gần hai bên đấu trường (hỗ trợ bật `Wall Jump` né đòn quét mỏ neo nếu chưa có `Double Jump`).
* **Trận đấu & Mở tiến trình:**
  * Khi bước vào giữa phòng, cửa van sắt hai đầu đóng lại kích hoạt **Mini-Boss Sunken Dredger (`96×96 px`)**.
  * Hạ xong Boss, cửa van bên phải bật mở sang `SEW-04`, đồng thời rương phủ rêu xuất hiện chứa **Mảnh Kim Đồng Hồ Cổ (`Ancient Clock Hand`)** *(+25% Stamina/Mana tối đa & hồi chiêu Dash nhanh hơn 20%)*.

#### 4) `SEW-04`: Mương Dầu & Nắp Cống Nhà Máy (Factory Outflow — `50 – 60 × 18 – 20 ô`)
* **Chuyển tiếp môi trường:** Nước thải chuyển dần sang màu đen loang dầu nóng, ánh sáng cam hắt từ trên trần xuống báo hiệu đã tới ngay dưới chân **Tháp Nhà Máy (`ZONE-03`)**.
* **Cấu trúc tuyến thẳng cuối phòng:**
  * Đi ngang qua `~35 ô` mương dầu với 2 bẫy **ống xả khí áp suất ngắt quãng** (báo trước `1.2s`) và `1× Pipe Rat` + `1× Goo Spitter`.
  * `~15–20 ô` cuối bên phải là khu thang sắt rỉ + 2 nhịp bậc tường ngắn dẫn thẳng lên **`Nắp cống phải`** trên trần (`Portal` thông trực tiếp lên tầng trệt **Tiền sảnh Nhà Máy `FAC-01`**, ngay sát **Save Bench lò than**). Nắp cống mở được từ cả hai phía (chém chốt từ dưới lên hoặc phá lưới sàn từ `FAC-01` xuống).

---

### 6.4. Kiểm soát Anti-Softlock (Đảm bảo không bao giờ kẹt màn chơi)
1. **Xuống `SEW-01` sớm trước khi có `Wall Jump`:** Luôn giữ **bậc đá cao `2.5 Tiles`** ngay dưới `Cửa cống` để nhảy đơn quay ngược lên `SLM-05`.
2. **Đi ngược tuyến thẳng bất cứ lúc nào:** Các cổng ngang giữa `SEW-01 ↔ SEW-02 ↔ SEW-03 ↔ SEW-04` nằm đồng mức độ cao, không có bậc cao 1 chiều chặn lối lùi khi người chơi muốn rút lui về chuẩn bị lại.
3. **Điểm hồi sinh an toàn trên mặt hồ (`Safe Respawn Marker`):** Mỗi đảo đá cố định trong `SEW-02` và `SEW-04` đều gắn `RespawnPoint`; chạm hồ axit chỉ trừ `1 HP` và đưa nhân vật về đảo gần nhất thay vì chết lập tức.
4. **Lưu vĩnh viễn tiến trình:** Trạng thái mở `Cửa cống`, `Cầu van sắt`, `Mini-Boss`, `Mảnh Kim Đồng Hồ Cổ` và `Nắp cống phải` được ghi ngay vào `WorldState`.

---

## 7. HỆ SINH THÁI QUÁI VẬT CỐNG NGẦM (SEWER BESTIARY)

Tất cả sinh vật Cống Ngầm đều đã có bản concept & pixel art trong thư mục dự án ([sewer_monsters_concept_sheet.jpg](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/sewer_monsters_concept_sheet.jpg) · [sewer_monsters_pixel_art.jpg](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/sewer_monsters_pixel_art.jpg)):

| Quái vật | Tài nguyên tham chiếu | Kích thước gốc *(khi đưa vào `64 PPU`)* | Hành vi trong Màn chơi Sidescroll | Chiến thuật đối phó |
| :--- | :--- | :--- | :--- | :--- |
| **Pipe Rat (Chuột Ống Gang)** | [enemy_pipe_rat.jpg](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/enemy_pipe_rat.jpg) | `48×32 px` *(~`1.5 × 1.0` u)* | Nấp trong ống cống hở, lao vụt ra cắn xé. Đầu bọc ống gang **miễn nhiễm sát thương trực diện từ phía trước**. | Nhảy qua đầu chém sau lưng hoặc dụ đâm vào tường bị choáng rồi phản đòn. |
| **Muckfly (Ruồi Độc Huỳnh Quang)** | [enemy_muckfly.jpg](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/enemy_muckfly.jpg) | `32×32 px` *(~`1.0 × 1.0` u)* | Bay lượn zic-zac trên mặt hồ axit. Bụng phát quang `#00FF66`. Khi chết **phát nổ văng axit diện rộng**. | Bổ củi (`Down-slash`) từ trên cao hoặc chém xong lập tức `Dash` né vụ nổ. |
| **Goo Spitter (Bọ Bắn Dịch Độc)** | [enemy_goo_spitter.jpg](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/enemy_goo_spitter.jpg) | `48×48 px` *(~`1.5 × 1.5` u)* | Đứng trên mỏm đá cao, bắn chùm cầu axit tím/xanh hình parabol tạo vũng độc tồn tại `4s`. | Dùng `Wall Jump` / `Dash` áp sát triệt hạ trước khi hắn tích đạn đợt 2. |
| **Cog Snail (Ốc Sên Bánh Răng)** | [enemy_cog_snail.jpg](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/enemy_cog_snail.jpg) | `40×32 px` *(~`1.25 × 1.0` u)* | Bò chậm dọc sàn và trần đá; rút vào vỏ bánh răng giảm **80%** sát thương; để lại vệt nhớt làm chậm `50%` tốc độ chạy. | Dùng đòn hất tung (`Up-slash`) lật ngửa vỏ ốc rồi chém dồn vào bụng mềm. |
| **MINI-BOSS: Sunken Dredger** | [elite_sunken_dredger.jpg](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/elite_sunken_dredger.jpg) | `96×96 px` *(~`3.0 × 3.0` u)* | Thợ lặn cổ khổng lồ bọc đồng rêu phong. Quét mỏ neo `180°`, quăng xích mỏ neo kéo thân lao tới và ném bom bùn nổ chậm. | Nhảy đôi né quét mỏ neo, chém dồn sát thương khi mỏ neo kẹt vào sàn/vách đá (`2.0s` sơ hở). |

---

## 8. CHECKLIST TRIỂN KHAI UNITY & MA TRẬN TRẠNG THÁI (`WORLDSTATE`)

### 8.1. Cấu trúc Scene & Tilemap Hierarchy chuẩn (`Assets/Scenes/Levels/Sewers/`)
Tuân thủ mẫu `Level_Template` trong [PROJECT_SETUP_GUIDE.md](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Tile_project/PROJECT_SETUP_GUIDE.md) — gồm **4 Scene ngang nối tiếp thẳng hàng** (`Sewers_01_Gateway` ↔ `Sewers_02_AcidCistern` ↔ `Sewers_03_MiniBoss` ↔ `Sewers_04_FactoryOutflow`) nối bằng `ScenePortal` trái/phải (hoặc ghép chung 1 Scene thẳng ngang dùng `4 CameraBounds`):

```text
Sewers_Scene (VD: Sewers_02_AcidCistern)
├── --- MANAGERS ---
│   ├── LevelManager & SafeRespawnManager
│   └── SpawnPoints               # Cổng Trái, Cổng Phải (và Cửa cống ở SEW-01 / Nắp cống ở SEW-04)
├── --- LIGHTING ---
│   ├── Global Light 2D           # #0A1C15, Intensity 0.25
│   └── Acid_Area_Lights          # Freeform Light 2D #00FF66 dọc mặt hồ
├── --- WORLD ---
│   ├── Parallax_Background       # 01_Far (0.25), 02_Near (0.70), 03_FG (1.20)
│   └── Grid (Cell Size: 1, 1, 0 — 64 PPU)
│       ├── Background_Tilemap    (Sorting: Background, không Collider)
│       ├── Tilemap_BG            (Sorting: Tilemap_BG, không Collider)
│       ├── Ground_Tilemap        (Layer: Ground, Sorting: Ground, CompositeCollider2D + Static RB2D)
│       ├── WallClimb_Tilemap     (Layer: Wall, Sorting: Ground, CompositeCollider2D — Ống gang trượt nhanh +15%)
│       ├── OneWay_Tilemap        (Layer: OneWayPlatform, Sorting: Ground +1, PlatformEffector2D 180°)
│       ├── Hazard_Acid_Tilemap   (Layer: Hazard, Sorting: Ground +2, IsTrigger = true)
│       └── Foreground_Tilemap    (Sorting: Foreground, không Collider)
├── --- ENTITIES ---
│   ├── Player (Prefab)
│   ├── Enemies                   # PipeRat, Muckfly, GooSpitter, CogSnail, SunkenDredger
│   └── Interactables             # SinkingBarrels, ValveBridge, SewerGate, ManholeRight, Chest_ClockHand
└── --- TRANSITIONS ---
    ├── Portals                   # Portal_Left ↔ Portal_Right (+ Cửa cống SEW-01 / Nắp cống SEW-04)
    └── CameraBounds              # PolygonCollider2D khóa camera theo từng phòng
```

### 8.2. Ma trận trạng thái lưu trữ (`WorldState` Flags)
* `slum_sewer_gate_opened` — Cửa van mắt cáo nối `SLM-05` ↔ `SEW-01` đã mở.
* `sewer_valve_bridge_lowered` — Cầu sắt cố định qua hồ axit `SEW-02` đã hạ bằng bánh đà van.
* `sewer_miniboss_defeated` — Mini-Boss `Sunken Dredger` ở `SEW-03` đã bị hạ gục.
* `sewer_clock_hand_collected` — Rương thưởng **Mảnh Kim Đồng Hồ Cổ** ở `SEW-03` đã mở.
* `factory_manhole_opened` — `Nắp cống phải` nối `SEW-04` ↔ `FAC-01` đã mở.

### 8.3. Checklist Production trong Unity
- [ ] **Art & Import (`Assets/Art/Tiles/Sewers/` & `Assets/Art/Backgrounds/`):**
  - Import `Subterranean_Sewers_Sidescroller_64x64.aseprite` / `.png` (`64 PPU`, `Point`, `No Compression`), tạo Tile Palette `Sewer_Palette.prefab`.
  - Xóa watermark dấu sao góc dưới-phải trên 3 file `Subterranean_Sewers_Parallax_Pack/*.png` và gắn `ParallaxController.cs`.
- [ ] **Environment & Hazard Prefabs (`Assets/Prefabs/Environment/`):**
  - `Platform_SinkingBarrel.prefab` (Lún dần `1.5–2.0s`, hồi lại `3.0s`).
  - `Surface_ToxicAlgae.asset` (`PhysicsMaterial2D`, `Friction = 0.25`).
  - `Hazard_AcidPool.prefab` (Shader sóng sin + Bloom + `AcidDamageTrigger` trả về `SafeRespawnMarker`).
  - `Hazard_AcidDrip.prefab` & `Hazard_SteamPipe.prefab` (Bẫy theo chu kỳ có báo trước).
  - `Interactable_SewerGate.prefab` (`SLM-05 ↔ SEW-01`) & `Interactable_ManholeRight.prefab` (`SEW-04 ↔ FAC-01`).
  - `Interactable_ValveWheel.prefab` (Hạ cầu tắt qua hồ `SEW-02`) & `Chest_ClockHand.prefab` (`SEW-03`).
- [ ] **Enemy Prefabs (`Assets/Prefabs/Enemies/`):**
  - `Enemy_PipeRat.prefab` · `Enemy_Muckfly.prefab` · `Enemy_GooSpitter.prefab` · `Enemy_CogSnail.prefab` · `MiniBoss_SunkenDredger.prefab`.
- [ ] **Audio Clips:**
  - `sfx_wet_stone_step.wav` · `sfx_wet_wall_slide.wav` · `sfx_acid_sizzle.wav` · `sfx_barrel_sink.wav` · `sfx_manhole_break.wav` · `sfx_dredger_anchor.wav`
  - `bgm_sewers_ambient.ogg` · `bgm_sunken_dredger.ogg`
