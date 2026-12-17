# THIẾT KẾ CHI TIẾT KHU VỰC: NHÀ MÁY CÔNG NGHIỆP (THE FACTORY / THE FOUNDRY)

> **Khu vực:** Tầng 2 (Khối chữ nhật thẳng đứng bên phải bản đồ)  
> **Chủ đề:** Hơi nước, Lò đúc thép, Bánh răng cơ khí & Thử thách leo cao thẳng đứng  
> **Kết nối:** Nối trực tiếp từ **Trục Thang Máy Trung Tâm** (Cửa chính tầng 2), có đường xả thải bí mật xuống **Khu Cống Ngầm** (Nắp cống ngầm góc dưới bên phải).  
> **Kỹ năng trọng tâm:**  
> - Bắt buộc sở hữu: **Nhảy bám tường (Wall Jump)** *(đạt được từ Boss 1)*  
> - Phần thưởng mở khóa: **Nhảy đôi (Double Jump)** & **Chìa khóa Thang máy Tầng 3** *(sau khi hạ Boss 2)*  

---

## 1. BỐI CẢNH & Ý NIỆM THIẾT KẾ (LORE & DESIGN INTENT)

### 1.1. Bối cảnh thế giới
Nhà Máy là "quả tim cơ khí" của toàn bộ thành phố. Nơi đây hoạt động 24/7 để nghiền nát phế liệu thu gom từ Khu Ổ Chuột, nấu chảy thành kim loại tinh luyện và bơm khí nén, hơi nước, điện năng lên Khu Nhà Giàu ở tầng đỉnh.
- Không khí ở đây đặc quánh mùi lưu huỳnh, dầu máy cháy và muội than đen kịt.
- Công nhân phần lớn là cư dân ổ chuột bị biến đổi nửa người nửa máy (cyborg hóa cưỡng bức) nhằm chịu đựng nhiệt độ khắc nghiệt.
- Toàn bộ cơ chế vận hành được giám sát bởi **Cỗ Máy Lò Lửa Quá Tải (Boss 2)** đặt ở đỉnh tháp.

### 1.2. Mục đích trong Level Design (Metroidvania Gauntlet)
Nhà Máy đóng vai trò là **"Bài kiểm tra thuần thục (Mastery Test)"** cho kỹ năng **Nhảy bám tường (Wall Jump)**:
- Người chơi vừa lấy được Wall Jump từ Boss 1 ở Khu ổ chuột. Bước vào Nhà Máy, cấu trúc màn chơi chuyển dịch từ di chuyển ngang sang **chinh phục độ cao thẳng đứng (Vertical Ascent)**.
- Người chơi không thể hoàn thành màn này nếu chỉ dùng chạy nhảy cơ bản; mọi chướng ngại vật (trục thông gió, bánh răng quay, khe hẹp giữa hai lò hơi) đều ép người chơi phải bám tường, căn nhịp trượt và bật tường liên tục.

---

## 2. ĐỊNH HÌNH PHONG CÁCH ĐỒ HOẠ & NGHỆ THUẬT (ART STYLE & GRAPHIC DIRECTION)

### 2.1. Thẩm mỹ cốt lõi (Core Art Style & Visual Pillars)
Phong cách đồ họa của Nhà Máy được định hình theo trường phái **Dark Pixel Art Hiện Đại (High-Detail 2D Pixel Art)** kết hợp **Hệ thống ánh sáng 2D động (Dynamic 2D Lighting / URP 2D Pipeline)**:
* **Thể loại mỹ thuật:** **Industrial Clockpunk & Heavy-Metal Dieselpunk** — Sự tàn bạo của máy móc trần trụi, các khối thép đen tán đinh tán thô ráp, mạng lưới bánh răng cơ khí lộ thiên, muội than bám dày đặc và kim loại nóng chảy thiêu đốt.
* **Cảm xúc thị giác:** Ngột ngạt, căng thẳng, nguy hiểm rình rập và choáng ngợp trước quy mô khổng lồ của các cỗ máy công nghiệp.
* **Nguồn cảm hứng trực quan:**
  * *Dead Cells* (The Clock Tower & The Foundry): Băng chuyền chuyển động mượt mà, cấu trúc bánh răng ăn khớp đa tầng.
  * *The Last Faith* & *Blasphemous*: Độ chi tiết pixel gai góc, bóng tối sâu thẳm tương phản với các điểm sáng rực rỡ.
  * *Lies of P* (Venigni Works): Lò nung rực lửa, mương xỉ kim loại sôi sục và các automaton bọc thép nặng.
  * *Hollow Knight* (Crystal Peak): Cảm giác công xưởng cơ khí đe dọa với nhịp dập búa máy đều đặn.

---

### 2.2. Quy chuẩn kỹ thuật Pixel Art (Technical Pixel Art Standards)

| Thuộc tính kỹ thuật | Quy chuẩn cấu hình | Mô tả chi tiết ứng dụng |
| :--- | :--- | :--- |
| **Grid Spec (Lưới Tilemap)** | **32x32 px** | Chuẩn lưới cơ sở cho toàn bộ địa hình: sàn lưới thép, dầm chịu lực, tường trèo. |
| **Props & Modules lớn** | **64x64, 128x128, 256x256 px** | Dành cho bánh răng cỡ đại, máy dập piston thủy lực, lò luyện kim và buồng Boss. |
| **Pixels Per Unit (PPU)** | **32 PPU** | Giữ đồng nhất tuyệt đối trên toàn bộ dự án để không bị hiện tượng méo tỷ lệ pixel (no mixed resolution). |
| **Line Art & Outlines** | **Dark Metallic Outlines** | Viền ngoài sắc nét sử dụng tone gang đen dầu mỡ (`#12141A`), **không dùng màu đen thuần túy `#000000`** nhằm giúp nhân vật và địa hình hòa nhập tự nhiên vào lớp sương khói. |
| **Shading & Texture** | **Dithered Shading & Heat Gradients** | Kỹ thuật dither hạt mịn trên bề mặt kim loại nguội; dải gradient nhiệt 4-5 bước chuyển màu liên tục trên kim loại nung đỏ. |

---

### 2.3. Bảng màu chủ đạo & Phân cấp thị giác (Color Palette & Lighting)

Bảng màu của Nhà Máy được xây dựng dựa trên sự xung đột thị giác gay gắt giữa **sắc đen lạnh của kim loại dầu mỡ** và **sắc cam đỏ chói lòa của nhiệt lượng**:

```
+-----------------------------------------------------------------------------------------+
|                                  BẢNG MÀU CHỦ ĐẠO NHÀ MÁY                               |
|                                                                                         |
|  [ #12141A ]   [ #252B36 ]   [ #4F3628 ]   [ #A85A26 ]   [ #FF5A18 ]   [ #FFE66D ]      |
|  Gang đen dầu   Thép nguội    Sắt gỉ sét   Đồng xỉn màu  Cam đỏ nóng   Vàng chói lõi    |
|  (Cast Iron)   (Oily Steel)  (Rusted Iron) (Tarnished)   (Molten Red)  (Furnace Core)   |
+-----------------------------------------------------------------------------------------+
```

#### Phân cấp nhóm màu:
1. **Khối kiến trúc & Địa hình chịu lực (Structures):**
   * *Gang đen & thép nguội phủ dầu máy:* `#12141A`, `#252B36`.
   * *Sắt rỉ sét & đồng thau hoen ố:* `#4F3628`, `#80593D`.
   * *Tường gạch chịu lửa lò cao:* `#33221B`, nứt nẻ và bám muội than đen kịt `#1B1614`.
2. **Nguồn nhiệt năng & Mối nguy hiểm (Emissive & Hazards):**
   * *Dòng kim loại nóng chảy (Molten Metal):* Lõi sôi màu vàng chói `#FFE66D`, thân dung nham cam rực `#FF5A18`, viền xỉ than đóng vảy đỏ thẫm `#8B1E0F`.
   * *Tia lửa hàn & Đèn cảnh báo quá nhiệt:* Đỏ cam rực `#FF3D00` và đỏ tươi báo động `#FF1E27`.
3. **Khí thải & Hơi nước (Steam & Smog):**
   * *Hơi nước áp suất cao:* Trắng đục ngả xanh lơ nhạt lạnh lẽo (`#E8F4F8`).
   * *Khói lò than tầng sâu:* Xám tro đậm nghẹt thở (`#1F2124`, `#2D3136`).

#### Thiết lập ánh sáng 2D (URP 2D Lighting Pipeline):
* **Global Light:** Tone xám khói tối (`#20242B`), cường độ vừa phải (`0.28 - 0.35`) để tạo độ tương phản sâu.
* **Point Lights nhiệt (Lò nung, mương xỉ):** Màu cam ấm (`#FF6B1A`), gắn script nhấp nháy ngẫu nhiên (*Flicker Light*) mô phỏng ngọn lửa đang sôi trào.
* **Spot Lights (Đèn rọi công nghiệp):** Đèn lồng sắt treo từ trần nhà chiếu luồng sáng vàng bụi bặm xuyên qua màn khói lơ lửng.

---

### 2.4. Hệ thống phân tầng chiều sâu thị giác (Layering & Parallax System)

Để tạo cảm giác một siêu công xưởng hùng vĩ có chiều sâu vô tận, bản đồ được phân chia thành 5 lớp Layer rõ rệt:

```
[ LỚP TIỀN CẢNH / FOREGROUND ] (Sorting Layer: Foreground, +2)
  ├── Dầm thép chữ I tán đinh đen chắn ngang góc máy.
  ├── Xích treo công nghiệp khổng lồ rủ xuống từ trần nhà.
  └── Dây cáp điện đứt đánh tia lửa điện tí tách.
        │
[ LỚP GAMEPLAY CHÍNH / PLAYER & TERRAIN ] (Sorting Layer: Default, 0)
  ├── Sàn lưới thép chống trượt (dập hoa văn quả trám, nhìn xuyên thấu xuống dưới).
  ├── Tường dầm thép chịu lực (bề mặt nhẵn bóng hỗ trợ kỹ năng Wall Jump).
  ├── Băng chuyền kim loại cuốn trôi đồ vật.
  └── Kẻ địch, Boss 2 và Nhân vật chính Time Knight.
        │
[ LỚP HẬU CẢNH GẦN / BACKGROUND NEAR ] (Sorting Layer: Background_Near, -1)
  ├── Ống dẫn hơi nước đan chằng chịt, van áp suất bằng đồng thau.
  ├── Tường gạch chịu lửa nứt nẻ, lò ủ than âm ỉ khói.
  └── Băng ghế nghỉ (Save Bench) an toàn.
        │
[ LỚP HẬU CẢNH GIỮA / BACKGROUND MID ] (Sorting Layer: Background_Mid, -2)
  ├── Bánh răng cơ khí ăn khớp khổng lồ (đường kính 10-15m) quay chậm chạp.
  └── Hệ thống xích tải kéo các gàu múc quặng sắt nung đỏ di chuyển ngang màn hình.
        │
[ LỚP HẬU CẢNH XA / BACKGROUND FAR ] (Sorting Layer: Background_Far, -3)
  ├── Hố sâu hun hút của lòng lò cao với ánh sáng đỏ cam mờ ảo.
  └── Ống khói khổng lồ vươn ngút tầm mắt trong làn sương khói muội than.
```

---

### 2.5. Hiệu ứng đồ họa đặc biệt & Shaders (Visual VFX & Shaders)

1. **Shader Biến Dạng Nhiệt (Heat Distortion / Heat Haze Shader):**
   * Áp dụng cho vùng không gian phía trên các mương thép nóng chảy và ống xả của Boss 2.
   * Tạo hiệu ứng gợn sóng khúc xạ ánh sáng (gợn sóng nhiệt) khiến các vật thể phía sau bị méo mó, tăng cảm giác chân thực về cái nóng thiêu đốt.
2. **Hiệu ứng Hạt (Particle Systems):**
   * *Tro than & Tàn lửa (Embers):* Các hạt đốm lửa vàng cam bay bồng bềnh từ dưới bốc lên, tắt dần khi lên cao.
   * *Luồng hơi nước áp suất cao (High-pressure Steam):* Cột khói trắng phun thẳng với vận tốc lớn, bung rộng dạng hình nón và tan nhanh trong không khí.
   * *Tia lửa ma sát bám tường (Wall-Slide Sparks):* Khi nhân vật kích hoạt kỹ năng **Wall Jump / Wall Slide** trên các vách tường kim loại, tia lửa hàn vàng chói xẹt tung tóe dưới gót giày/lưỡi kiếm.
3. **Vật liệu tự phát sáng (Emission & Bloom):**
   * 100% các điểm nứt lò nung, mắt robot tuần tra, hoa văn trên kiếm kim đồng hồ và tim lò phản ứng của Boss 2 đều có kênh Emission kết hợp hiệu ứng Bloom (URP Post-Processing) để phát sáng rực rỡ trong bóng tối.

---

### 2.6. Âm thanh môi trường & Âm nhạc (Audio Design)
- **Nhịp điệu công nghiệp nặng (Heavy Industrial Rhythm):** Âm thanh búa thủy lực dập định kỳ `THUMP... THUMP...` với tần số thấp tạo áp lực tâm lý.
- **Âm thanh cơ khí chi tiết:**
  - Tiếng xả van hơi nén `XSSSHHHHH!` sắc lẹm báo hiệu bẫy hơi nước sắp phun.
  - Tiếng kim loại cọ xát rít lên rợn người của các bánh răng rỉ sét thiếu dầu bôi trơn.
  - Còi báo động quá nhiệt (Overheat Siren) rú từng hồi từ xa khi người chơi lên càng cao.
- **Nhạc nền (BGM):** Nhạc nền pha trộn giữa Industrial Rock và Dark Ambient; tiếng trống đập sắt thép, tiếng synth méo mó và nhịp bass dồn dập mô phỏng nhịp tim nghẹt thở trong lò lửa.

---

## 3. BẢN ĐỒ CHI TIẾT TỪNG PHÂN KHU (SUB-ZONES BREAKDOWN)

Cấu trúc hình học của Nhà máy là **một khối chữ nhật đứng đồ sộ**, được chia thành 5 phân tầng từ thấp lên cao:

```mermaid
flowchart TD
    subgraph BOSS_CHAMBER["ĐỈNH THÁP (TẦNG 5)"]
        Arena["Đấu Trường BOSS 2: Cỗ Máy Lò Lửa Quá Tải"]
        Reward["🗝️ Nhận Chìa Khóa Tầng 3 + 💨 Kỹ Năng Nhảy Đôi"]
        Arena --> Reward
    end

    subgraph FLUE_SHAFT["THÁP ỐNG KHÓI & THÔNG GIÓ (TẦNG 4)"]
        ShaftClimb["Thử thách Wall Jump zic-zac liên hoàn né van hơi"]
    end

    subgraph SMELTING_VATS["LÒ ĐÚC & MƯƠNG THÉP LỎNG (TẦNG 3)"]
        SlagRiver["Băng chuyền di động & Mương thép nóng chảy (Rơi = Chết)"]
    end

    subgraph GEAR_CHASM["HỐ BÁNH RĂNG CƠ KHÍ (TẦNG 2)"]
        CogPlatforms["Bục bánh răng xoay & Piston dập thẳng đứng"]
    end

    subgraph ENTRANCE_DECK["TIỀN SẢNH CỬA CHÍNH (TẦNG 1)"]
        MainDoor["Cửa Chính (Nối từ Thang Máy Trung Tâm)"]
        SavePoint["Điểm lưu: Băng ghế bên lò ấp than"]
        SewerHatch["Nắp cống ngầm bí mật (Lối thoát xuống Sewer)"]
        MainDoor --> SavePoint
        SavePoint -. Đường bí mật đáy .-> SewerHatch
    end

    ENTRANCE_DECK --> GEAR_CHASM
    GEAR_CHASM --> SMELTING_VATS
    SMELTING_VATS --> FLUE_SHAFT
    FLUE_SHAFT --> BOSS_CHAMBER
```

---

### Phân khu 1: Tiền sảnh & Cửa chính (The Entrance Deck & Foundry Gate)
- **Vị trí:** Tọa độ mở cửa sang Trục thang máy trung tâm (nằm ở tầng giữa, phía bên trái khối nhà máy).
- **Mô tả chi tiết:**
  - Cửa vào là một vòm thép bọc đinh tán dày cộm. Ngay khi bước vào, cánh cửa kim loại phía sau đóng sập tạo cảm giác cô lập.
  - **Điểm Lưu Game (Checkpoint / Save Bench):** Chiếc băng ghế cơ khí đặt cạnh lò ủ than ấm áp. Người chơi ngồi nghỉ sẽ hồi đầy bình máu và cập nhật bản đồ vùng Nhà Máy.
  - **Lối tắt xuống Cống Ngầm (Nắp cống ngầm góc phải):** 
    - Ở góc dưới cùng bên phải của tiền sảnh là một mảng lưới sắt rỉ sét bị mục. Đập vỡ lưới sắt này sẽ mở ra **Nắp cống ngầm**, dẫn thẳng xuống hệ thống cống ngầm phụ (Khu cống ngầm bên dưới).
    - Đây là đường thoát hiểm một chiều cực kỳ quan trọng giúp người chơi backtrack về lại Khu Ổ Chuột mà không cần đi ngược qua Thang máy.

### Phân khu 2: Hố Bánh Răng & Piston Thủy Lực (The Cogwheel Chasm)
- **Mục tiêu gameplay:** Dạy người chơi cách kết hợp Wall Jump với các bề mặt chuyển động.
- **Thử thách:**
  - Hai bánh răng khổng lồ quay ngược chiều nhau tạo thành một hẻm hẹp dựng đứng. Người chơi phải căn nhịp nhảy bám vào nan hoa bánh răng, trượt xuống và bật tường sang bên đối diện.
  - Bẫy Piston dập: Những khối thép vuông giáng mạnh từ trần nhà xuống sàn mỗi 3 giây. Người chơi phải canh lúc piston vừa nâng lên để bám tường vượt qua hốc máy.
- **Kẻ địch xuất hiện:** *Nhện Răng Cưa (Cog Scuttler)* bò bám dọc thân tường sắt, cản trở đường nhảy bám tường.

### Phân khu 3: Lò Luyện Thép & Mương Xỉ Nóng Chảy (The Smelting Vats)
- **Mục tiêu gameplay:** Thử thách độ chính xác khi di chuyển trên không, không có mặt đất an toàn.
- **Môi trường nguy hiểm:**
  - Dưới đáy không phải vực thẳm thông thường mà là dòng kim loại nóng chảy sôi sùng sục. Rơi xuống sẽ mất máu ngay lập tức và hồi sinh tại mép bục gần nhất.
  - **Băng chuyền kim loại:** Các thanh sắt trôi nổi trên băng chuyền di chuyển ngược hướng nhảy của người chơi, đòi hỏi phải nhảy liên tục để không bị cuốn trôi vào máy nghiền.
  - **Van xả hơi nóng:** Cứ sau tiếng rít báo hiệu 1.5 giây, một cột hơi nước nhiệt độ cao sẽ phụt ngang qua đường đi. Bị trúng hơi nước sẽ bị đẩy văng ra xa và dính sát thương bỏng.

### Phân khu 4: Tháp Ống Khói Thông Gió Thẳng Đứng (The Vertical Flue Shaft)
- **Mục tiêu gameplay:** Thử thách đỉnh cao về Wall Jump trước trận đấu Boss.
- **Thiết kế:**
  - Một ống dẫn khói hình trụ cao vút, bề mặt hai bên là tường kim loại rỉ sét.
  - Khoảng cách giữa 2 bức tường được đo đạc chuẩn xác bằng đúng tầm nhảy bật tường tối đa của nhân vật.
  - Người chơi phải thực hiện chuỗi **Zic-zac Wall Jump liên hoàn 6-8 nhịp** liên tục để leo lên cao.
  - Xen kẽ giữa các nhịp bám tường là các gờ gai thép nhọn gắn cố định, buộc người chơi phải thay đổi độ cao trượt tường (Wall Slide) trước khi quyết định bật người sang vách đối diện.
  - Trên đường leo có một hốc bí mật chứa **Mảnh Bánh Răng Cổ Ngũ Giác (Cog Relic)** - tăng vĩnh viễn 10% tốc độ tích năng lượng kiếm.

### Phân khu 5: Buồng Lõi Năng Lượng & Đấu Trường Boss 2 (The Overheated Foundry Core)
- **Vị trí:** Đỉnh cao nhất của Nhà Máy (góc trên bên phải bản đồ).
- **Thiết kế đấu trường:**
  - Căn phòng hình tròn khổng lồ có mái vòm kính đen bị nứt toác nhìn thấy khói đen cuộn trào bên ngoài.
  - Sàn đấu làm bằng sàn thép đục lỗ chịu nhiệt. Hai bên vách có các thanh dầm kim loại thẳng đứng phục vụ cho cơ chế bám tường khi đấu boss.
  - Giữa đấu trường là một lò phản ứng hình cầu phát sáng rực lửa được kết nối với cỗ máy chiến đấu cơ khí khổng lồ.

---

## 4. CHI TIẾT TRẬN ĐẤU BOSS 2: CỖ MÁY LÒ LỬA QUÁ TẢI (THE OVERHEATED CORE)

```
================================================================================
                    BOSS 2: CỖ MÁY LÒ LỬA QUÁ TẢI
             (Tên gọi cơ khí: Type-04 Overheated Core Automaton)
================================================================================
 Thanh máu: 2 Giai đoạn (Phases)
 Vũ khí: Búa thủy lực khổng lồ, Tay súng phun tia lửa hàn, Lò nung lõi ngực
 Cơ chế bắt buộc: Sử dụng Nhảy bám tường (Wall Jump) để né sàn đấu nung đỏ
================================================================================
```

### 4.1. Giai đoạn 1: Nện Thép & Hơi Nước Áp Suất (100% - 50% HP)
- **Đòn đánh 1 - Búa Tạ Dập Đất (Hammer Slam):** Boss giơ cao búa tạ và đập mạnh xuống sàn, tạo ra sóng xung kích kim loại lan tỏa sang hai bên.  
  *Cách né:* Nhảy đơn hoặc bám vào tường hai bên đấu trường để tránh sóng xung kích dưới đất.
- **Đòn đánh 2 - Phun Khí Nén Quá Nhiệt (Steam Breath):** Boss ngửa đầu xả một luồng hơi nước hình nón quét ngang sàn đấu.  
  *Cách né:* Trèo lên bức tường cao nhất bằng Wall Jump và chém đòn tấn công trên không (Down-slash / Bổ củi) xuống đầu boss.
- **Đòn đánh 3 - Bánh Răng Lăn (Rolling Cogs):** Boss phóng ra 2 bánh răng cơ khí lăn dọc sàn rồi nảy lên tường.

### 4.2. Giai đoạn 2: Lò Nung Quá Tải & Sàn Kim Loại Nóng Chảy (50% - 0% HP)
- Khi máu xuống 50%, còi báo động rú inh ỏi, lõi ngực của Boss nứt vỡ bốc cháy đỏ rực.
- **Cơ chế môi trường đặc biệt (Sàn đấu chết chóc):**  
  Toàn bộ mặt sàn thép của đấu trường nóng đỏ lên trong 8 giây (Gây sát thương liên tục nếu người chơi chạm chân xuống đất).
  - **Bắt buộc:** Người chơi phải **Nhảy bám tường (Wall Jump)** qua lại liên tục giữa 2 bức tường hai bên đấu trường để giữ mình lơ lửng trên không trung.
  - Trong lúc bám tường, boss sẽ dùng súng hàn ngắm bắn tia laser đỏ vào tường. Người chơi phải canh thời điểm tia laser chuẩn bị bắn để bật tường sang vách bên kia.
- Khi giai đoạn quá nhiệt kết thúc, Boss sẽ bị kiệt sức (Stagger) gục xuống trong 4 giây, để lộ lõi năng lượng màu vàng - thời cơ vàng để dồn sát thương kết liễu.

### 4.3. Phần thưởng sau khi hạ gục Boss 2

1. 🗝️ **Chìa Khóa Thang Máy Tầng 3 (The Gilded Elevator Key):**
   - Một chiếc thẻ từ mạ vàng chạm khắc tinh xảo mang phù hiệu của giới quý tộc.
   - Dùng để cắm vào bảng điều khiển của Trục Thang Máy Trung Tâm, mở quyền hạn đưa cabin vượt qua tầng mây đen lên thẳng **Tầng 3: Khu Nhà Giàu**.
2. 💨 **Kỹ Năng: NHẢY ĐÔI (DOUBLE JUMP - STEAM THRUSTER):**
   - Cậu bé hấp thụ ống đẩy áp suất hơi nước mini từ lõi của Boss và lắp vào sau thắt lưng.
   - **Tác dụng:** Cho phép nhân vật nhấn phím Nhảy lần thứ hai khi đang ở giữa không trung để kích hoạt một luồng hơi nén đẩy cơ thể bay vọt lên cao thêm một đoạn nữa.
   - **Âm thanh & Hiệu ứng:** Tiếng phụt hơi sắc lẹm kèm theo một cụm khói trắng bung ra dưới chân nhân vật.

---

## 5. HỆ SINH THÁI QUÁI VẬT NHÀ MÁY (BESTIARY)

| Tên quái vật | Loại hình | Hành vi & Đòn tấn công | Cách khắc chế |
| :--- | :--- | :--- | :--- |
| **Nhện Răng Cưa (Cog Scuttler)** | Quái thường (Bò tường) | Bò dọc theo các mảng tường kim loại, phóng đinh tán nhỏ khi thấy người chơi leo lên. | Chém chéo hoặc đánh từ xa trước khi bám vào mảng tường đó. |
| **Thợ Luyện Kim Nửa Người Nửa Máy (Cyborg Foundryman)** | Cận chiến hạng nặng | Cầm kẹp sắt nung đỏ, miễn nhiễm đòn đánh chính diện nhờ tạp dề bọc chì. | Nhảy bám tường qua đầu hắn ra phía sau rồi chém vào ba-lô hơi nước sau lưng. |
| **Drone Phun Lửa (Furnace Drone)** | Quái bay | Bay lơ lửng ở các hố thẳng đứng, phun lửa hình rèm cản trở đường nhảy. | Bổ nhào từ trên cao xuống hoặc dụ bắn trượt rồi phản đòn. |
| **Đồ Tể Thủy Lực (Hydraulic Smiter - Mini Boss)** | Quái tinh anh (Elite) | Cánh tay máy piston kéo dài toàn màn hình, tạo chấn động rung chuyển trần nhà làm rơi đinh ốc nhọn. | Cần dụ hắn đấm kẹt tay vào vách đá rồi leo lên người hắn chém điểm yếu. |

---

## 6. SỰ VẬN DỤNG KỸ NĂNG SAU KHI HOÀN THÀNH NHÀ MÁY

Ngay sau khi nhận được **Nhảy đôi (Double Jump)**, người chơi được trải nghiệm cảm giác "Out trình màn chơi" (Metroidvania Power Fantasy):
1. **Rời khỏi Nhà Máy một cách thanh thoát:** 
   - Trên đường quay trở lại thang máy, các khoảng cách hố rộng mà trước đây cần nhảy bám tường khổ sở thì nay chỉ cần một cú Double Jump nhẹ nhàng là bay qua.
2. **Lấy các vật phẩm bí mật trên trần nhà:**
   - Tại Phân khu 2 và Phân khu 3 có những hốc trần nhà cao vời vợi chứa các hộp linh kiện hiếm trước đây không tài nào với tới, nay đã nằm trong tầm tay nhờ cú Double Jump.
3. **Mở khóa hướng thám hiểm Khu Cống Ngầm & Nhà Giàu:**
   - Tại Khu Cống Ngầm bên dưới, có những vách đá ngập axít quá rộng không có tường để bám. Double Jump chính là chiếc chìa khóa vật lý để vượt qua vùng đầm lầy độc hại này.
   - Tại Tầng 3 (Khu Nhà Giàu), các ban công biệt thự và dàn đèn chùm sang trọng đều được thiết kế dựa trên tầm với của cú Double Jump.

---

## 7. CHECKLIST TRIỂN KHAI VÀO UNITY CHO NHÀ MÁY

- [ ] **Prefabs Môi trường:**
  - `Hazard_SteamJet.prefab` (Hệ thống hạt Particle System + Trigger Collider 2D có script bật/tắt theo timer).
  - `Hazard_LavaSlag.prefab` (Vùng thép lỏng gây instant death hoặc dính sát thương nảy ngược lại).
  - `Platform_ConveyorBelt.prefab` (Platform có `SurfaceEffector2D` kéo người chơi theo chiều x).
  - `Obstacle_RotatingCog.prefab` (Bánh răng quay có đính kèm gờ đứng và răng cưa nhọn sát thương).
- [ ] **Âm thanh (Audio Clips):**
  - `sfx_steam_burst.wav`
  - `sfx_hammer_clang.wav`
  - `sfx_double_jump_jet.wav`
  - `bgm_foundry_theme.ogg`
- [ ] **Boss Controller:**
  - `OverheatedCoreBoss.cs` (Quản lý 2 Phase, State Machine: Idle, HammerSlam, SteamBreath, FloorHeatMode, Stagger).
