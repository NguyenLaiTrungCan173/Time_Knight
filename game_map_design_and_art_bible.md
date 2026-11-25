# GAME MAP DESIGN & ART BIBLE: TIME KNIGHT

**Dự án:** Time Knight (2D Metroidvania Action-Platformer)  
**Nhân vật chính:** Time Knight Boy (Cậu bé mang thanh kiếm kim đồng hồ khổng lồ)  
**Cấu trúc thế giới:** Phân tầng xã hội cực đoan theo chiều thẳng đứng (**Extreme Vertical Stratification**)  
**Quy chuẩn đồ họa:** 2D Dark Pixel Art Hiện Đại (32x32 Grid, 32 PPU) kết hợp Dynamic 2D Lighting (URP)  

---

## 1. SO SÁNH BẢN PHÁC THẢO & BẢN ĐỒ CONCEPT NGHỆ THUẬT

Cấu trúc không gian của bản đồ bám sát **100% bản vẽ tay gốc**, không làm thay đổi bất kỳ vị trí hình học hay mối liên kết phòng ốc nào:

````carousel
![Bản phác thảo cấu trúc gốc của tác giả](/C:/Users/Admin/.gemini/antigravity/brain/5044ea13-f5fc-4113-9b7c-6bbdfadc1f60/original_sketch_map.jpg)
<!-- slide -->
![Bản đồ Concept Art cắt lớp hoàn chỉnh (2D Cross-section Map)](/C:/Users/Admin/.gemini/antigravity/brain/5044ea13-f5fc-4113-9b7c-6bbdfadc1f60/concept_art_cross_section_map.jpg)
````

> [!IMPORTANT]
> **Cam kết thiết kế:** 
> - **Tầng 1 (Khu Ổ Chuột):** Nhà (góc trên trái), Đường ẩn (vách sập), Chợ (tầng trên), Key 1 (đáy trái), Key 2 (gác lửng trên Boss), Cửa cống (góc dưới phải), Nắp cống (sát Nhà), Boss 1 (Goliath Phế Liệu).
> - **Trục Trung Tâm:** Trục Thang Máy thẳng đứng đồ sộ kết nối 3 tầng thế giới.
> - **Tầng 2 (Nhà Máy):** Khối chữ nhật đứng bên phải, Cửa chính mở từ Thang Máy, thử thách leo cao zic-zac, Boss 2 (Cỗ Máy Lò Lửa Quá Tải) ở đỉnh tháp.
> - **Tầng 3 (Khu Nhà Giàu & Dinh Thự):** Thành phố lát đá cẩm thạch trắng, Dinh thự nguy nga bên trái và Phòng ngai vàng của Boss Cuối.
> - **Khu Cống Ngầm (Khu phụ ngầm):** Chạy viền quanh đáy toàn bộ bản đồ và bọc ngược lên mép trái, kết nối Nhà, Khu Ổ Chuột và Chân Nhà Máy qua hệ thống đường tắt ẩn.

---

## 2. ART BIBLE: ĐỊNH HÌNH PHONG CÁCH NGHỆ THUẬT TỔNG THỂ

### 2.1. Thẩm mỹ cốt lõi & Thế giới quan
Thế giới trong game là sự giao thoa độc đáo giữa **Clockpunk / Dieselpunk Dystopia** ở các tầng dưới và **Gothic Opulence / Neo-Baroque** ở tầng đỉnh cao:
* **Cống Ngầm (The Subterranean Sewers):** *Biopunk & Toxic Gothic* — Tăm tối, ẩm ướt, nhớt nhát với ánh sáng huỳnh quang sinh học của sinh vật đột biến.
* **Khu Ổ Chuột (The Slums):** *Gritty Dieselpunk & Scrap Punk* — Kim loại hoen gỉ, mái tôn lượn sóng mục nát, ánh đèn neon tím/hồng chớp tắt của khu chợ đen.
* **Nhà Máy (The Factory / Foundry):** *Heavy Metal Clockpunk & Brutal Industry* — Bánh răng lộ thiên, búa máy dập thủy lực, khói than bồ hóng và kim loại nung đỏ rực.
* **Khu Nhà Giàu & Dinh Thự (High-City & Grand Mansion):** *Gilded Neo-Baroque & High-Tech Cleanliness* — Đá cẩm thạch trắng tinh khôi, tượng thần dát vàng, đèn chùm pha lê nguy nga và hàng rào laser an ninh lạnh lẽo.

---

### 2.2. Bảng quy chuẩn kỹ thuật Pixel Art (Technical Pixel Art Standards)

| Tiêu chuẩn kỹ thuật | Thông số cấu hình | Chi tiết áp dụng thực tế |
| :--- | :--- | :--- |
| **Grid Base (Lưới cơ sở)** | **32x32 px** | Áp dụng cho toàn bộ Tilemap địa hình (sàn, dầm thép, tường leo, gờ đá). |
| **Props & Modules lớn** | **64x64, 128x128, 256x256 px** | Dành cho cụm bánh răng lớn, búa dập, lò phản ứng, tượng đài, Boss. |
| **PPU (Pixels Per Unit)** | **32 PPU** | Đồng nhất 100% trong toàn bộ Unity Project (không pha trộn độ phân giải). |
| **Line Art (Đường viền)** | **Selective Outlines (Tùy biến theo vùng)** | - *Slum/Factory:* Gang đen dầu sẫm (`#12141A`), không dùng `#000000`.<br>- *Sewers:* Xanh đen bùn lầy (`#061A12`).<br>- *High-City:* Xanh lam sẫm hoàng gia (`#0F172A`) viền vàng kim. |
| **Shading & Texture** | **Dithering & Gradients** | Dither mịn trên bề mặt kim loại nguội/vải rách; gradient 4-5 bước màu trên kim loại nóng chảy và ánh sáng laser. |

---

### 2.3. Ma trận bảng màu & Chiếu sáng 2D theo phân tầng (Master Color Matrix)

```
===================================================================================================
                                MA TRẬN BẢNG MÀU 4 PHÂN TẦNG
===================================================================================================
 [TẦNG 3: NHÀ GIÀU]    [#F8FAFC] Trắng ngà  ──  [#EAB308] Vàng kim  ──  [#1E40AF] Xanh hoàng gia
 [TẦNG 2: NHÀ MÁY]     [#1C1917] Đen muội   ──  [#EA580C] Cam rực   ──  [#DC2626] Đỏ dung nham
 [TẦNG 1: Ổ CHUỘT]     [#451A03] Nâu gỗ mục ──  [#D97706] Gỉ sắt    ──  [#E879F9] Neon tím chợ
 [TẦNG ĐÁY: CỐNG NGẦM] [#06120D] Đen bùn    ──  [#3E5C38] Rêu đồng  ──  [#00FF66] Lục huỳnh quang
===================================================================================================
```

#### Thiết lập Chiếu sáng 2D (Unity URP 2D Lighting Pipeline):
1. **Global Light:**
   - *Cống ngầm:* `#08120E` (Cường độ cực thấp: `0.15`).
   - *Khu ổ chuột:* `#1C130E` (Cường độ vừa: `0.35`).
   - *Nhà máy:* `#20242B` (Cường độ: `0.30`, tạo bóng đổ chiaroscuro gắt).
   - *Khu nhà giàu:* `#F1F5F9` (Cường độ sáng rực: `0.85`, tinh khiết, không bóng mờ bẩn thỉu).
2. **Point Lights & Emissive VFX:**
   - Nước axít cống ngầm phát sáng xanh lục tự nhiên (Bioluminescent Bloom).
   - Khe lò nung Nhà máy và mắt quái vật gắn script rung giật ánh sáng (*Flicker Light*).
   - Đèn neon Khu Ổ Chuột chớp tắt ngẫu nhiên mô phỏng nguồn điện chập chờn.

---

### 2.4. Thiết kế Âm thanh Môi trường (Soundscape & Audio Design)
* **Khu Ổ Chuột:** Tiếng gió lùa qua mái tôn, tiếng sắt va đập cọt kẹt, tiếng nước mưa rơi trên kim loại. Nhạc nền guitar acoustic mộc xen lẫn synthesizer lo-fi trầm buồn.
* **Cống Ngầm:** Tiếng nước rỏ giọt vang dội trong vòm đá rỗng, tiếng bùn sủi bọt khí, tiếng chuột rúc và âm bass sâu thẳm rùng rợn.
* **Nhà Máy:** Nhịp điệu bộ gõ công nghiệp nặng nề (Heavy Industrial Percussion) đập `THUMP... THUMP...`, tiếng xả van áp suất cao `XSSSHHHHH!` sắc lẹm, còi báo quá nhiệt rú từng hồi.
* **Khu Nhà Giàu & Dinh Thự:** Dàn nhạc giao hưởng hoàng gia (Violin, Cello, Harpsichord) quý phái kết hợp âm thanh tĩnh điện vô trùng của lưới điện laser và tiếng quạt drone cảnh vệ vo ve.

---

## 3. SƠ ĐỒ CẤU TRÚC KHÔNG GIAN TOÀN BẢN ĐỒ (MASTER MAP ARCHITECTURE)

```mermaid
graph TD
    subgraph T3["TẦNG 3: KHU THƯỢNG LƯU (Màu Xanh / Vàng Kim)"]
        City["Thành Phố (Đại lộ cẩm thạch & Drone cảnh vệ)"]
        Mansion["Dinh Thự + BOSS CUỐI (Phòng Ngai Vàng)"]
        City --> Mansion
    end

    subgraph T2["TẦNG 2: NHÀ MÁY CÔNG NGHIỆP (Màu Cam / Đỏ Rực)"]
        FactDoor["Cửa Chính (Nối từ Thang Máy)"]
        FactClimb["Thử Thách Leo Cao Zic-zac (Wall Jump)"]
        FactBoss["Đỉnh Tháp: BOSS 2 (Lò Lửa Quá Tải)"]
        FactDoor --> FactClimb --> FactBoss
    end

    subgraph SHAFT["TRỤC THANG MÁY TRUNG TÂM (Xương Sống Thẳng Đứng)"]
        Elev1["Tầng 1 (Khu Ổ Chuột)"]
        Elev2["Tầng 2 (Nhà Máy)"]
        Elev3["Tầng 3 (Khu Nhà Giàu)"]
        Elev1 -. Mở khóa sau Boss 1 .-> Elev2
        Elev2 -. Mở khóa sau Boss 2 .-> Elev3
    end

    subgraph T1["TẦNG 1: KHU Ổ CHUỘT (Màu Cam Gỉ / Vàng Sợi Đốt)"]
        Home["Nhà (Spawn / Điểm Lưu)"]
        SecPath["Đường Ẩn (Vách sập)"]
        Market["Chợ Đen (NPC Thợ Rèn & Lore)"]
        Key1["Key 1 (Bãi Phế Liệu Đáy Trái)"]
        Key2["Key 2 (Gác Lửng Kho Hàng)"]
        Boss1["Đấu Trường BOSS 1: Goliath Phế Liệu"]
        
        Home --> SecPath --> Market
        Home --> Key1
        Market --> Key2
        Key1 & Key2 --> Boss1
        Boss1 --> Elev1
    end

    subgraph T0["TẦNG ĐÁY & MẠN TRÁI: CỐNG NGẦM PHỤ (Màu Lục Huỳnh Quang)"]
        SewDoor["Cửa Cống Slum"]
        SewMain["Khoang Hồ Axít & Mini-Boss Dredger"]
        ManholeL["Nắp Cống Trái (Sau Nhà)"]
        ManholeR["Nắp Cống Phải (Dưới Nhà Máy)"]
        
        SewDoor --> SewMain
        SewMain -. Wall Jump leo lên mở chốt .-> ManholeL
        SewMain -. Thông sang chân móng .-> ManholeR
    end
```

---

## 4. CHI TIẾT TỪNG PHÂN KHU (ZONE-BY-ZONE SPECIFICATION)

### 4.1. Tầng 1: Khu Ổ Chuột (The Slums)
* **Nhà (Home / Starting Room):** 
  - Nằm ở góc trên cùng bên trái. Căn phòng gác xép ọp ẹp bằng mái tôn.
  - Chứa giường ngủ (Điểm lưu / Hồi máu) và chiếc đồng hồ quả lắc vỡ làm vũ khí khởi đầu (**Second-hand Clock Sword**).
* **Đường ẩn (Secret Passage):** 
  - Nằm ngay sát vách bên phải của Nhà.
  - Vách tường ván mục/ống gió nứt vỡ. Chém vỡ mảng tường này để mở đường tắt sang Chợ Đen, bỏ qua các hẻm dốc đầy quái.
* **Chợ (The Black Market):** 
  - Nằm ở tầng trên bên phải Khu Ổ Chuột.
  - Safe zone lợp bạt sặc sỡ, đèn neon tím. Nơi gặp NPC Thợ Cơ Khí nâng cấp kiếm và NPC Kẻ Buôn Tin gợi ý vị trí 2 chiếc chìa khóa.
* **Vị trí 2 Chiếc Chìa Khóa:**
  - 🗝️ **Key 1:** Góc tận cùng đáy trái khu ổ chuột (bãi rác kim loại ngập nước ngổn ngang dầm thép gãy). Canh giữ bởi bầy Quạ Sắt và Nhện Lon Thiếc.
  - 🗝️ **Key 2:** Tầng lửng gác xép kho hàng ở giữa-phải, ngay phía trên phòng Boss 1. Canh giữ bởi Lính Đồ Tể (Slum Butcher).
* **Đấu Trường Boss 1: Goliath Phế Liệu (Junk Goliath):**
  - Buồng sắt bọc thép góc dưới phải Slum. Cần cắm đủ 2 Key để mở khóa cửa.
  - Boss dập đất và quăng khối kim loại.
  - **Phần thưởng:** Mở khóa **KỸ NĂNG NHẢY BÁM TƯỜNG (WALL JUMP / WALL SLIDE)**.

---

### 4.2. Trục Thang Máy Trung Tâm (Central Industrial Shaft)
* Trục lồng thép thẳng đứng đồ sộ chạy dọc chính giữa thế giới, kết nối Tầng 1 -> Tầng 2 -> Tầng 3.
* **Tiến trình mở khóa:**
  - Ban đầu lồng thang máy nằm chết ở Tầng 1 do mất điện.
  - Sau khi hạ Boss 1, người chơi dùng **Wall Jump** leo lên giàn giáo cao khởi động máy phát điện. Thang máy đưa nhân vật lên **Tầng 2 (Nhà Máy)**.
  - Nút bấm lên Tầng 3 bị khóa thẻ từ mạ vàng (yêu cầu chìa khóa từ Boss 2).

---

### 4.3. Tầng 2: Nhà Máy Công Nghiệp (The Foundry)
* **Cửa chính:** Lối vào mở trực tiếp từ Thang Máy sang mạn phải.
* **Cấu trúc màn chơi (Vertical Mastery Gauntlet):**
  - Màn chơi thử thách kỹ năng leo cao thẳng đứng:
    1. *Hố Bánh Răng & Piston Thủy Lực:* Bám tường giữa hai bánh răng xoay ngược chiều, né piston dập.
    2. *Lò Luyện Thép & Mương Xỉ:* Băng chuyền kim loại cuốn trôi ngược chiều, van xả hơi nóng ngắt quãng.
    3. *Tháp Ống Khói Thông Gió:* Chuỗi zic-zac Wall Jump liên hoàn 6-8 nhịp né gai thép.
* **Đấu Trường Boss 2 (Đỉnh Tháp Nhà Máy):**
  - **Boss 2:** Cỗ Máy Lò Lửa Quá Tải (**Overheated Core Automaton**).
  - Giai đoạn 2: Toàn bộ mặt sàn nung đỏ rực, bắt buộc người chơi phải liên tục bám tường hai bên để sinh tồn.
  - **Phần thưởng:**
    - 🗝️ **Chìa khóa Thang máy Tầng 3:** Thẻ từ mạ vàng của giới quý tộc.
    - 💨 **KỸ NĂNG NHẢY ĐÔI (DOUBLE JUMP):** Ống đẩy phản lực hơi nước mini gắn sau lưng.

---

### 4.4. Tầng 3: Khu Nhà Giàu & Dinh Thự (High-City & Grand Mansion)
* **Thành phố Thượng Lưu (The High-City):**
  - Lối ra từ Thang Máy tầng 3. Đại lộ lát đá cẩm thạch trắng, tượng mạ vàng, đài phun nước phát sáng.
  - **Thử thách Platforming:** Kết hợp nhuần nhuyễn cả **Wall Jump + Double Jump + Dash** để nhảy giữa các ban công nhà cao tầng, né hàng rào laser an ninh và drone cảnh vệ.
* **Dinh Thự (The Grand Mansion):**
  - Lâu đài Baroque xa hoa lộng lẫy ở góc trên cùng bên trái.
  - Đèn chùm pha lê khổng lồ, thảm nhung đỏ thêu chỉ vàng.
* **Đấu Trường Boss Cuối (The Throne Room):**
  - Ngai vàng tại đỉnh tháp Dinh thự.
  - Trận chiến đỉnh cao nhiều giai đoạn với Lãnh Chúa Độc Tài thao túng năng lượng thời gian. Yêu cầu vận dụng 100% các kỹ năng di chuyển và phản đòn kiếm.

---

### 4.5. Khu Cống Ngầm Phụ (The Subterranean Sewers)
* **Đặc tính Metroidvania:** Khu vực phi tuyến tính (Non-linear Hub) chạy bọc đáy và sườn trái bản đồ.
* **Hệ thống 3 điểm kết nối bí mật:**
  1. *Cửa cống:* Nối từ góc dưới phải Khu Ổ Chuột.
  2. *Nắp cống trái:* Nối lên sát hiên Nhà. Ban đầu bị chốt trong, cần dùng Wall Jump leo từ đáy cống lên đập then cài để mở lối tắt về Nhà.
  3. *Nắp cống phải:* Nối lên chân móng Nhà Máy, cho phép nhảy tắt từ Nhà Máy xuống cống ngầm.
* **Khoang Trung Tâm Hồ Axít & Mini-Boss:**
  - Hồ nước độc rút máu cực nhanh, các bục thùng phuy chìm dần khi dẫm lên.
  - Đảo đá ngầm nơi ngự trị của **Mini-Boss Sunken Dredger** (Thợ lặn cổ bọc giáp đồng cầm mỏ neo khổng lồ).
  - Phần thưởng: Rương chứa **Mảnh Kim Đồng Hồ Cổ** (Tăng Stamina/Mana tối đa).

---

## 5. TIẾN TRÌNH GAMEPLAY & KHÓA KỸ NĂNG (PROGRESSION & ABILITY GATING)

```
[ START: NHÀ KHỞI ĐẦU ]
   │
   ▼
[ KHÁM PHÁ KHU Ổ CHUỘT ] ──► Thu thập Key 1 (Đáy trái) & Key 2 (Gác lửng)
   │
   ▼
[ CỔNG PHÒNG BOSS 1 ] ─────► Tra 2 Key mở cổng sắt
   │
   ▼
[ HẠ BOSS 1: JUNK GOLIATH ]
   │
   ├──► MỞ KHÓA: NHẢY BÁM TƯỜNG (WALL JUMP)
   │
   ▼
[ KÍCH HOẠT THANG MÁY ] ───► Leo giàn giáo bật cầu dao ──► Lên Tầng 2
   │
   ▼
[ LEO THÁP NHÀ MÁY ] ──────► Vận dụng Wall Jump zic-zac qua hơi nóng & bánh răng
   │
   ▼
[ HẠ BOSS 2: LÒ LỬA ]
   │
   ├──► MỞ KHÓA: NHẢY ĐÔI (DOUBLE JUMP)
   └──► NHẬN: CHÌA KHÓA THANG MÁY TẦNG 3
   │
   ├──────────────────────────────┬──────────────────────────────┐
   ▼                              ▼                              ▼
[ KHÁM PHÁ CỐNG NGẦM ]    [ ĐI THANG MÁY LÊN TẦNG 3 ]    [ BACKTRACK NHÀ ]
• Nhảy đôi qua hồ axit     • Vượt Thành phố thượng lưu    • Mở nắp cống trái
• Diệt Mini-Boss Dredger   • Đột nhập Dinh Thự            • Lưu game tại Nhà
• Nhặt Mảnh Kim Cổ         • TIÊU DIỆT BOSS CUỐI
```

---

## 6. HỆ THỐNG KẺ ĐỊCH TOÀN THẾ GIỚI (BESTIARY ROSTER)

| Khu vực | Tên quái vật / Boss | Vai trò | Kích thước | Đặc điểm chiến đấu & Khắc chế |
| :--- | :--- | :--- | :--- | :--- |
| **Khu Ổ Chuột** | **Scrap Crow** | Quái bay | 32x32 | Sà xuống mổ trộm; bổ củi trên không để tiêu diệt. |
| | **Tin Can Scuttler** | Cận chiến | 32x24 | Nhện lon thiếc bò nhanh; chém thường hoặc lướt né. |
| | **Slum Butcher** | Quái tinh anh | 64x64 | Cầm móc sắt nặng gác Key 2; né đòn quét rồi chém sau lưng. |
| | **BOSS 1: Junk Goliath** | Boss Tầng 1 | 96x96 | Cỗ máy dập đất; thưởng **Wall Jump**. |
| **Nhà Máy** | **Cog Scuttler** | Bò tường | 32x32 | Bò trên tường dầm thép; chém trước khi bám tường. |
| | **Cyborg Foundryman** | Cận chiến giáp | 48x48 | Tạp dề bọc chì chống chém trước; nhảy qua đầu chém bình khí sau lưng. |
| | **Furnace Drone** | Quái bay phun lửa | 32x32 | Phun rèm lửa hẹp; bổ củi tiêu diệt. |
| | **BOSS 2: Overheated Core** | Boss Tầng 2 | 128x128 | Sàn đấu nung đỏ ép Wall Jump; thưởng **Double Jump + Key 3**. |
| **Cống Ngầm** | **Pipe Rat** | Phục kích | 48x32 | Đầu đội ống gang chống chém thẳng; né hắn đâm đầu vào tường rồi đánh. |
| | **Muckfly** | Quái bay nổ axit | 32x32 | Bụng phát quang `#00FF66`, nổ văng axit khi chết; chém rồi Dash né. |
| | **Goo Spitter** | Đánh xa | 48x48 | Bọ tím bắn chùm axit cầu vồng; tiếp cận nhanh bằng Dash. |
| | **Cog Snail** | Phòng thủ | 40x32 | Vỏ bánh răng cản đòn, vệt nhớt làm chậm; dùng Up-slash lật ngửa vỏ. |
| | **MINI-BOSS: Sunken Dredger** | Mini-Boss Cống | 96x96 | Thợ lặn cổ cầm mỏ neo quét sàn; thưởng **Mảnh Kim Đồng Hồ Cổ**. |
| **Khu Nhà Giàu** | **Security Drone** | Tuần tra | 32x32 | Quét tia laser xanh; dùng Double Jump né tia quét. |
| | **Palace Automaton** | Cận chiến cao cấp | 48x64 | Kiếm sĩ mạ vàng phản đòn nhanh; yêu cầu canh chuẩn nhịp parry. |
| | **FINAL BOSS: Lord of Time** | Boss Cuối | 128x128 | Ngự trị phòng ngai vàng Dinh thự; trận đánh 3 giai đoạn đỉnh cao. |

---

## 7. HƯỚNG DẪN TRIỂN KHAI VÀO UNITY (UNITY IMPLEMENTATION GUIDE)

### 7.1. Cấu trúc Tilemap & Sorting Layers trong Unity
Tổ chức hệ thống phân lớp theo đúng chuẩn đồ họa chiều sâu:

```
Camera (Orthographic Size: 5.5 - 6.5)
├── Sorting Layer: Background_Far  (Order: -30) -> Khói bồ hóng, thành phố xa xăm
├── Sorting Layer: Background_Mid  (Order: -20) -> Bánh răng lớn, ống dẫn nước
├── Sorting Layer: Background_Near (Order: -10) -> Tường gạch nung, van khóa, đèn lồng
├── Sorting Layer: Default         (Order: 0)   -> Tilemap_Ground, Tilemap_Walls, Hazard
├── Sorting Layer: Entities        (Order: +10) -> Player (Time Knight), Enemies, Bosses
└── Sorting Layer: Foreground      (Order: +20) -> Dầm thép tiền cảnh, rèm rêu rủ
```

### 7.2. Script Điều Khiển Nhân Vật Hoàn Chỉnh (`PlayerController.cs`)
Dưới đây là bộ logic C# hoàn chỉnh tích hợp sẵn cơ chế **Wall Slide**, **Wall Jump** và **Double Jump** điều kiện hóa theo tiến trình nhặt kỹ năng:

```csharp
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Di chuyển & Tốc độ")]
    public float moveSpeed = 8f;
    public float jumpForce = 13f;

    [Header("Kỹ năng mở khóa theo tiến trình")]
    public bool hasWallJump = false;    // Mở khóa sau khi hạ Boss 1 (Khu Ổ Chuột)
    public bool hasDoubleJump = false;  // Mở khóa sau khi hạ Boss 2 (Nhà Máy)

    [Header("Wall Jump Settings")]
    public Transform wallCheck;
    public LayerMask wallLayer;
    public float wallCheckRadius = 0.25f;
    public float wallSlidingSpeed = 2f;
    public Vector2 wallJumpForce = new Vector2(10f, 13f);
    public GameObject wallSlideSparksVFX; // Prefab tia lửa ma sát

    [Header("Ground Check")]
    public Transform groundCheck;
    public LayerMask groundLayer;
    public float groundCheckRadius = 0.2f;

    private Rigidbody2D rb;
    private float moveX;
    private bool isGrounded;
    private bool isTouchingWall;
    private bool isWallSliding;
    private bool canDoubleJump;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 1. Nhận phím di chuyển A/D hoặc Mũi tên
        moveX = 0f;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveX = -1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveX = 1f;

            // 2. Nhảy cơ bản & Nhảy đôi (Double Jump)
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                if (isGrounded)
                {
                    Jump(jumpForce);
                }
                else if (isWallSliding && hasWallJump)
                {
                    // Wall Jump bật ngược ra khỏi tường
                    float jumpDir = -transform.localScale.x;
                    rb.linearVelocity = new Vector2(jumpDir * wallJumpForce.x, wallJumpForce.y);
                }
                else if (canDoubleJump && hasDoubleJump)
                {
                    // Kích hoạt Double Jump giữa không trung
                    Jump(jumpForce * 0.95f);
                    canDoubleJump = false;
                    // Play Steam Thruster VFX & Sound!
                }
            }
        }

        // 3. Quay mặt nhân vật
        if (moveX > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (moveX < 0) transform.localScale = new Vector3(-1, 1, 1);

        // 4. Quản lý trạng thái Wall Slide
        if (hasWallJump && isTouchingWall && !isGrounded && rb.linearVelocity.y < 0)
        {
            isWallSliding = true;
            if (wallSlideSparksVFX != null) wallSlideSparksVFX.SetActive(true);
        }
        else
        {
            isWallSliding = false;
            if (wallSlideSparksVFX != null) wallSlideSparksVFX.SetActive(false);
        }
    }

    void FixedUpdate()
    {
        // Kiểm tra tiếp đất & chạm tường
        if (groundCheck != null)
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (wallCheck != null)
            isTouchingWall = Physics2D.OverlapCircle(wallCheck.position, wallCheckRadius, wallLayer);

        if (isGrounded)
        {
            canDoubleJump = true; // Reset lại cú nhảy đôi khi chạm đất
        }

        // Áp dụng di chuyển
        if (isWallSliding)
        {
            // Trượt chậm dọc theo tường
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Clamp(rb.linearVelocity.y, -wallSlidingSpeed, float.MaxValue));
        }
        else
        {
            rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);
        }
    }

    private void Jump(float force)
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, force);
    }
}
```

---

## 8. DANH MỤC TÀI LIỆU & FILE TRONG PROJECT

Tất cả các tài liệu, code và hình ảnh bản đồ đã được đồng bộ tại thư mục dự án của bạn:

* 📄 **File Tổng Hợp Master Này:** [Game_Map_Design_And_Art_Bible.md](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/Game_Map_Design_And_Art_Bible.md)
* 🗺️ **Bản Đồ Tương Tác Trực Quan (Interactive HTML Viewer):** [interactive_level_map.html](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/interactive_level_map.html)
* 🎨 **Ảnh Concept Art Cắt Lớp Toàn Map:** [concept_art_cross_section_map.jpg](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/concept_art_cross_section_map.jpg)
* 🏭 **Tài Liệu Chi Tiết Nhà Máy:** [chi_tiet_khu_vuc_nha_may.md](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/chi_tiet_khu_vuc_nha_may.md)
* 🧪 **Tài Liệu Chi Tiết Cống Ngầm:** [chi_tiet_khu_vuc_cong_ngam.md](file:///c:/Users/Admin/Documents/Game/Unity%20Acess/chi_tiet_khu_vuc_cong_ngam.md)
