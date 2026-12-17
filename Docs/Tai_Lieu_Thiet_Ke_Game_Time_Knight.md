# TÀI LIỆU THIẾT KẾ TRÒ CHƠI (GAME DESIGN DOCUMENT — GDD)
# TIME KNIGHT

> **Đồ án môn học:** Thiết kế và Phát triển Trò chơi  
> **Đơn vị:** Trường Đại học Thủy Lợi — Khoa Công nghệ Thông tin  
> **Giảng viên hướng dẫn:** ThS. Trương Xuân Nam  
> **Nhóm thực hiện:** **Vua2D** · **Năm thực hiện:** 2026  
> **Thể loại:** 2D Side-Scrolling Action-Adventure / Metroidvania · **Engine:** Unity 6 (`6000.6.0f1` — URP 2D)  
> **Tài liệu nguồn tham chiếu:** [Vua2D_game (Google Docs)](https://docs.google.com/document/d/1t98-QOdWi6DhRTQvaM3o_RXdL_T_bYuwr8p1p-sRtCI/edit) *(bản gốc được giữ nguyên, tài liệu này là bản chuẩn hóa và mở rộng cho dự án)*

---

## Mục Lục

1. [Thông tin Đồ án & Nhóm Phát triển](#1-thông-tin-đồ-án--nhóm-phát-triển)
2. [Giới thiệu & Ý tưởng Cốt lõi (High Concept)](#2-giới-thiệu--ý-tưởng-cốt-lõi-high-concept)
3. [Tổng quan Trò chơi (Game Overview)](#3-tổng-quan-trò-chơi-game-overview)
4. [Cốt truyện, Bối cảnh & Hệ thống Nhân vật](#4-cốt-truyện-bối-cảnh--hệ-thống-nhân-vật)
5. [Gameplay & Hệ thống Cơ chế (Gameplay & Mechanics)](#5-gameplay--hệ-thống-cơ-chế-gameplay--mechanics)
6. [Thiết kế Thế giới, Màn chơi & Hệ sinh thái Quái vật](#6-thiết-kế-thế-giới-màn-chơi--hệ-sinh-thái-quái-vật)
7. [Giao diện Người dùng (UI/UX), Camera & Âm thanh](#7-giao-diện-người-dùng-uiux-camera--âm-thanh)
8. [Kiến trúc Kỹ thuật & Hiện trạng Triển khai Unity](#8-kiến-trúc-kỹ-thuật--hiện-trạng-triển-khai-unity)
9. [Tài liệu Liên kết & Hình ảnh Minh họa](#9-tài-liệu-liên-kết--hình-ảnh-minh-họa)

---

## 1. Thông tin Đồ án & Nhóm Phát triển

### 1.1. Thành viên Nhóm **Vua2D**

| STT | Họ và tên | Mã sinh viên | Vai trò | Phạm vi phụ trách chính |
| :---: | :--- | :---: | :--- | :--- |
| 1 | **Nguyễn Lại Trung Cần** | `2351060421` | **Nhóm trưởng** | Xây dựng ý tưởng & GDD; thiết kế nhân vật, kỹ năng, vật phẩm & hệ thống chiến đấu; thiết kế bản đồ, màn chơi & quái vật; xây dựng cốt truyện & bối cảnh; lập trình hệ thống lõi Unity. |
| 2 | **Hồ Diên Đạt** | `2351060424` | Thành viên | Thảo luận ý tưởng; xây dựng cốt truyện & bối cảnh; thiết kế bản đồ game, màn chơi & quái vật; cân bằng trải nghiệm khám phá. |
| 3 | **Trương Đắc Đại** | `2351060422` | Thành viên | Thảo luận ý tưởng; thiết kế bản đồ game, bố cục màn chơi & hệ sinh thái quái vật/Boss. |
| 4 | **Trần Vĩ Cầm** | `2151260825` | Thành viên | Thảo luận ý tưởng; thiết kế bản đồ game, màn chơi & quái vật; kiểm thử cảm giác điều khiển và độ khó. |

---

## 2. Giới thiệu & Ý tưởng Cốt lõi (High Concept)

### 2.1. High Concept (Tóm tắt 1 câu — Elevator Pitch)

> **TIME KNIGHT** là tựa game **2D Action-Platformer / Metroidvania** mang sắc thái **Psychological Dark Fantasy** về một cậu bé mồ côi cầm thanh kiếm kim đồng hồ dấn thân vào thành phố ký ức phân tầng, chiến đấu với những sinh vật cơ khí méo mó để thu thập các **Mảnh Ký Ức Thời Gian** với hy vọng níu giữ sự sống cho người bạn duy nhất — chú chó nhỏ của mình.

### 2.2. Ba Trụ Cột Thiết Kế (Design Pillars)

1. **Chiến đấu Nhịp điệu Đồng hồ (Clockwork Precision Combat):**  
   Mọi nhát chém, cú lướt và pha phản đòn đều xoay quanh **Đồng Hồ Năng Lượng 12 Mốc**. Người chơi liên tục phải cân nhắc chiến thuật giữa *phòng thủ/phản công (2 mốc)*, *hồi phục sinh mệnh (4 mốc)* hay *tích đầy để giải phóng sức mạnh (12 mốc)*.
2. **Thế giới Phân tầng Liên kết (Vertical Metroidvania Exploration):**  
   Bốn đại khu vực (**Khu Ổ Chuột → Cống Ngầm → Nhà Máy → Khu Thượng Lưu**) được kết nối chặt chẽ bằng **Trục Thang Máy Trung Tâm**, đường ẩn phá tường và hệ thống nắp cống tắt; mỗi kỹ năng di chuyển mới (*Wall Jump*, *Double Jump*) biến những nơi từng không thể tới thành lối đi mở rộng.
3. **Cảm xúc & Chiều sâu Tâm lý (Bittersweet Psychological Narrative):**  
   Đằng sau lớp vỏ hành động kịch tính là câu chuyện gần gũi về tình bạn, nỗi cô đơn, sự mất mát và khát khao níu giữ thời gian — dẫn đến cú ngoặt cảm xúc (plot twist) ở đoạn kết cùng hệ thống **đa kết cục** dựa trên mức độ khám phá ký ức của người chơi.

### 2.3. Điểm Khác Biệt (Unique Selling Points — USP)

- **Cơ chế tài nguyên 12 mốc dạng mặt đồng hồ vật lý:** Trực quan hóa ngay trên HUD, gắn chặt chủ đề *Thời gian* vào từng quyết định combat thay vì thanh mana truyền thống.
- **Tương phản thẩm mỹ 4 tầng xã hội:** Chuyển biến thị giác — âm thanh rõ rệt từ ẩm thấp huỳnh quang (*Cống Ngầm*), tôn rỉ neon chớp tắt (*Ổ Chuột*), lò lửa công nghiệp (*Nhà Máy*) đến cẩm thạch hoàng gia lạnh lẽo (*Khu Thượng Lưu*).
- **Kể chuyện qua môi trường và mảnh ký ức:** Mỗi Boss chính rơi ra một **Mảnh Ký Ức Thời Gian** kích hoạt hoạt cảnh hồi ức về cậu bé và chú chó, biến tiến trình gameplay thành hành trình chữa lành cảm xúc.

---

## 3. Tổng quan Trò chơi (Game Overview)

### 3.1. Hồ sơ Dự án (Game Identity)

| Thuộc tính | Chi tiết |
| :--- | :--- |
| **Tên trò chơi** | **TIME KNIGHT** |
| **Thể loại** | 2D Side-Scrolling Action-Adventure, Platformer, Metroidvania |
| **Chủ đề** | Tình bạn, sự mất mát, ký ức, hy vọng và sự chấp nhận trước vòng quay thời gian |
| **Phong cách (Tone & Aesthetic)** | Dark Pixel Art hiện đại kết hợp Clockpunk / Dieselpunk / Gothic; u buồn, thử thách, giàu tương phản ánh sáng |
| **Chế độ chơi** | Chơi đơn (Single-player), Offline |
| **Nền tảng mục tiêu** | PC (Windows — ưu tiên Bàn phím + Chuột; hỗ trợ mở rộng Tay cầm / Console / Mobile) |
| **Thời lượng trải nghiệm mục tiêu** | 2 – 4 giờ cho lần chơi đầu (tùy mức độ khám phá khu phụ & vật phẩm ẩn) |
| **Trò chơi tham chiếu (References)** | *Hollow Knight* (khám phá, checkpoint, nhịp combat, cảm xúc), *Celeste* (cảm giác nhảy nhạy), *Dead Cells* (tốc độ hành động & thẩm mỹ pixel lighting), *Katana Zero* (nhịp thời gian & chiều sâu tâm lý) |

### 3.2. Đối tượng Người chơi Mục tiêu (Target Audience)

- **Độ tuổi:** 13 – 30 tuổi (trọng tâm là học sinh, sinh viên và người chơi game indie).
- **Hồ sơ tâm lý & sở thích:**
  - Yêu thích các tựa game **Indie, Metroidvania, Action-Platformer, Story-driven** có chiều sâu cảm xúc.
  - Thích cảm giác chinh phục thử thách công bằng (học pattern quái vật & Boss, vượt địa hình chính xác) và niềm vui khám phá bí mật ẩn trên bản đồ.
  - Có sự đồng cảm tự nhiên với động vật (đặc biệt là thú cưng) và những câu chuyện nhân văn về tình bạn, gia đình.

### 3.3. Mục tiêu Trải nghiệm (Player Experience Goals)

- **Tò mò & Đồng cảm:** Thôi thúc người chơi đi tiếp không chỉ để mạnh hơn, mà để ghép lại toàn bộ bức tranh ký ức giữa cậu bé và chú chó.
- **Thử thách Công bằng (Fair Challenge):** Kẻ địch có dấu hiệu báo đòn (*telegraph*) rõ ràng; mỗi thất bại giúp người chơi hiểu thêm nhịp di chuyển và quay lại từ Checkpoint gần đó nhanh chóng.
- **Vỡ òa Thỏa mãn (Mastery & Catharsis):** Cảm giác bùng nổ khi hạ gục Boss, mở khóa kỹ năng di chuyển mới để "out trình" địa hình cũ, và lắng đọng sâu sắc khi sự thật cuối game được hé lộ.

### 3.4. Luồng Trò chơi Tổng thể (Game Flow)

```mermaid
flowchart TD
    Boot["Khởi động Game"] --> Menu["Menu Chính (Bắt đầu / Cài đặt / Thoát)"]
    Menu -->|"Bắt đầu"| SaveSelect["Chọn Ô Lưu (3 Save Slots)"]
    Menu -->|"Cài đặt"| Settings["Cài đặt (Game / Hình ảnh / Âm thanh / Điều khiển)"]
    Settings --> Menu
    SaveSelect -->|"File mới"| Intro["Cutscene Mở đầu (Khu Ổ Chuột & Giấc mơ mất chú chó)"]
    SaveSelect -->|"Tiếp tục"| Gameplay["Gameplay: Khám phá & Chiến đấu"]
    Intro --> Gameplay

    Gameplay --> LoopExplore["Khám phá bản đồ, phá tường ẩn, nhặt vật phẩm"]
    LoopExplore --> LoopCombat["Chiến đấu quái thường/Elite -> Nhận Mảnh Thời Gian"]
    LoopCombat --> Checkpoint["Nghỉ tại Ghế Checkpoint (Lưu, Hồi đầy máu, Cường hóa, Reset quái thường)"]
    Checkpoint --> Gameplay

    Gameplay -->|"Hết máu"| Death["Màn hình Gục ngã -> Hồi sinh tại Checkpoint gần nhất"]
    Death --> Gameplay

    Gameplay -->|"Đủ điều kiện mở cửa"| BossFight["Đấu Boss Khu vực"]
    BossFight -->|"Thất bại"| Death
    BossFight -->|"Chiến thắng"| Reward["Nhận Mảnh Ký Ức + Kỹ năng mới + Mở giới hạn cấp + Cutscene Ký ức"]
    Reward -->|"Chưa phải Boss Cuối"| Gameplay
    Reward -->|"Hạ Boss Cuối"| EndingCheck{"Kiểm tra số Mảnh Ký Ức & Kỷ vật"}
    EndingCheck -->|"3/4 Mảnh chính"| EndingA["Standard Ending: Kim Đồng Hồ Ngừng Quay"]
    EndingCheck -->|"4/4 Mảnh + Kỷ vật"| EndingB["True Ending: Phía Bên Kia Thời Gian"]
    EndingA --> Credits["Credits & Quay về Menu"]
    EndingB --> Credits
```

---

## 4. Cốt truyện, Bối cảnh & Hệ thống Nhân vật

> [!NOTE]
> **Điểm cải tiến so với bản nháp gốc:** Bản thiết kế này thống nhất hoàn toàn nguồn gốc chiếc đồng hồ (kỷ vật của người cha để lại, loại bỏ mâu thuẫn "nhặt ở thùng rác" giữa Phần 1 và Phần 4 bản cũ) đồng thời bổ sung hệ thống **2 Kết cục (Standard / True Ending)** tương ứng với tiến trình khám phá ký ức của người chơi.

### 4.1. Cốt truyện Chính (Narrative Arc)

#### Mở đầu — Ánh sáng cuối cùng nơi khu ổ chuột
Cậu bé từng lớn lên trong một gia đình nhỏ ấm áp. Sau một biến cố tàn khốc cướp đi cha mẹ, tất cả những gì còn lại bên cạnh cậu chỉ là **chiếc đồng hồ bỏ túi kỷ vật của người cha** và **chú chó nhỏ** trung thành. Hai sinh linh bé nhỏ nương tựa vào nhau sống lay lắt qua những mùa đông lạnh giá giữa khu ổ chuột hoang tàn — chia nhau từng mẩu bánh thừa, sưởi ấm cho nhau trong căn gác mái tôn rỉ. Với cậu bé, chú chó không chỉ là thú cưng mà là gia đình cuối cùng, là lý do duy nhất khiến thời gian còn ý nghĩa.

#### Biến cố — Giao kèo trong cơn mộng
Một đêm mưa lạnh, khi cái đói và cơn sốt kéo cậu chìm vào giấc ngủ sâu, cậu mơ thấy một thực thể cao lớn khoác áo choàng quý tộc xuất hiện giữa làn sương xám, kéo chú chó đi mất. Hắn lạnh lùng tuyên bố: *"Thời gian của sinh linh này đã cạn."*  
Cậu bé gào khóc, níu kéo trong tuyệt vọng. Trước sự ngoan cố của đứa trẻ, bóng đen dừng lại và đưa ra một giao kèo: *"Nếu muốn giữ nó lại, hãy đi khắp thành phố này và thu thập đủ những **Mảnh Ký Ức Thời Gian** mang đến cho ta."*

Cậu giật mình tỉnh dậy trong căn gác xép trống rỗng. Chú chó đã biến mất. Trên chiếc bàn gỗ cũ chỉ còn lại chiếc đồng hồ của cha đang phát sáng lam dịu, và bên cạnh nó là một **thanh kiếm rèn từ chiếc kim đồng hồ khổng lồ**. Mọi thứ xung quanh vừa quen thuộc đến nhói lòng, vừa méo mó lạ lẫm như thể thời gian ngoài cửa sổ đã đóng băng. Cầm thanh kiếm lên, cậu bước ra khỏi nhà bắt đầu hành trình giành lại người bạn của mình.

#### Hành trình — Bốn tầng ký ức vỡ vụn
Trên con đường xuyên qua thành phố câm lặng, mỗi con quái vật cơ khí kỳ dị cậu đối đầu đều là mảnh phản chiếu méo mó từ nỗi sợ, sự đói khát và ký ức tuổi thơ. Mỗi khi đánh bại một Boss lớn, một **Mảnh Ký Ức Thời Gian** rơi ra, mở lên những đoạn phim ngắn lấp lánh ánh sáng ấm áp: lần đầu cha đặt chú chó vào lòng cậu, buổi chiều hai đứa chạy dưới mưa, hay khoảnh khắc chú chó nằm cuộn tròn giữ ấm cho cậu trong đêm rét.

#### Cao trào & Cú Ngoặt (Climax & Plot Twist)
Tại quảng trường ngai vàng trên đỉnh Dinh Thự — dưới bóng **Chiếc Đồng Hồ Khổng Lồ** đã ngừng quay — cậu bé đối mặt với **Đức Ông Quý Tộc (Chúa Tể Thời Gian)**. Khi đòn kiếm cuối cùng giáng xuống, cả thế giới đột ngột chìm vào tĩnh lặng tuyệt đối. Những bánh răng khổng lồ bắt đầu quay ngược; các mảnh ký ức cậu thu thập suốt hành trình bay lên không trung, ghép thành một vòng tròn ánh sáng rực rỡ. Giữa làn ánh sáng ấy, chú chó hiện ra nguyên vẹn, vẫy đuôi chạy về phía cậu. Cậu ôm chặt lấy nó, nghẹn ngào hứa sẽ không bao giờ rời xa nhau nữa.

Và rồi sự thật lặng lẽ hiện ra: **toàn bộ thành phố kỳ ảo, những cỗ máy khổng lồ và cuộc chiến giành giật thời gian ấy đều là giấc mơ cận tử trong tâm trí cậu bé.** Ở thực tại lạnh lẽo ngoài kia, giữa căn gác mái khu ổ chuột, cậu bé đang dần lịm đi sau chuỗi ngày kiệt sức. Trước khi thời gian của chính mình thực sự dừng lại, tiềm thức của cậu đã dệt nên cả một hành trình anh hùng chỉ để một lần nữa được nắm giữ những khoảnh khắc hạnh phúc duy nhất đời mình — và được ôm người bạn thân thiết nhất lần cuối.

### 4.2. Hệ thống Đa Kết Cục (Multiple Endings)

| Kết cục | Điều kiện mở khóa | Diễn biến & Thông điệp |
| :--- | :--- | :--- |
| **Ending A: "Kim Đồng Hồ Ngừng Quay"** *(Standard Ending)* | Hạ Boss Cuối với **3/4 Mảnh Ký Ức** (hoàn thành tuyến chính: Ổ Chuột → Nhà Máy → Thượng Lưu). | Cậu bé ôm chú chó trong vòng tròn ký ức rực sáng, từ chối buông tay. Khung hình chuyển nhẹ về thực tại: chiếc đồng hồ trên bàn ngừng tích tắc đúng 12 giờ, tuyết rơi phủ kín khung cửa sổ nhỏ. Dư âm day dứt, u buồn. |
| **Ending B: "Phía Bên Kia Thời Gian"** *(True Ending)* | Thu thập đủ **4/4 Mảnh Ký Ức** (bao gồm hạ Mini-Boss *Kẻ Nạo Vét* dưới Cống Ngầm) + tìm thấy **Kỷ vật của Cha** ở phòng ẩn. | Ký ức trọn vẹn hiện lên cả giọng nói ấm áp của người cha. Cậu bé mỉm cười, không còn oán hận thời gian; thanh kiếm kim đồng hồ hóa thành bụi sáng tan vào bầu trời. Cậu nắm cổ chú chó bước qua cánh cổng ánh bình minh phía sau mặt đồng hồ khổng lồ — khép lại bằng sự bình yên và chữa lành (*bittersweet catharsis*). |

### 4.3. Bối cảnh Thế giới (Worldbuilding & Psychological Symbolism)

Thế giới trong **TIME KNIGHT** là một **đô thị phân tầng thẳng đứng (Extreme Vertical Stratification)** hình thành từ ký ức và tâm lý của cậu bé. Bầu trời vĩnh viễn phủ mây đen, kiến trúc đô thị đổ nát hòa quyện cùng những bánh răng khổng lồ, kim đồng hồ gãy và các cỗ máy thời gian ngừng chạy.

| Phân tầng | Thẩm mỹ & Bảng màu chủ đạo | Ý nghĩa ẩn dụ trong tâm lý cậu bé |
| :--- | :--- | :--- |
| **Tầng 1: Khu Ổ Chuột** *(The Slums)* | *Scrap-Punk / Dieselpunk:* Nâu gỗ mục (`#451A03`), cam rỉ sắt (`#D97706`), ánh đèn sợi đốt vàng (`#FDE047`) & neon tím chợ đêm (`#E879F9`). | Nơi cậu bé và chú chó thực sự từng sống — khắc nghiệt, chật vật nhưng vẫn còn hơi ấm của tình bạn và sự nương tựa. |
| **Tầng Đáy: Cống Ngầm** *(The Sewers)* | *Biopunk / Toxic Gothic:* Đen bùn (`#06120D`), đá ẩm rêu (`#1A2E22`), lục huỳnh quang (`#00FF66`). | Tầng ký ức bị đè nén sâu nhất: nỗi sợ bóng tối, đói rét, bệnh tật và sự ruồng bỏ. |
| **Tầng 2: Nhà Máy** *(The Foundry)* | *Industrial Clockpunk:* Gang đen dầu (`#12141A`), cam nóng chảy (`#FF5A18`), lõi vàng lò nung (`#FFE66D`). | Guồng quay nghiệt ngã của thời gian và đời sống công nghiệp — tiếng piston đập nhịp như đồng hồ đếm ngược sinh mệnh. |
| **Tầng 3: Khu Thượng Lưu & Dinh Thự** *(High-City & Grand Mansion)* | *Gilded Neo-Baroque:* Cẩm thạch trắng (`#F8FAFC`), vàng kim (`#EAB308`), xanh lam hoàng gia (`#1E40AF`). | Thế giới xa hoa lạnh lẽo ngoài tầm với trong ký ức trẻ thơ; nơi đặt **Chiếc Đồng Hồ Khổng Lồ** và phán quyết cuối cùng của Thời Gian. |

### 4.4. Hệ thống Nhân vật (Characters)

| Nhân vật | Vai trò | Mô tả tạo hình & Tính cách | Vai trò trong Gameplay |
| :--- | :--- | :--- | :--- |
| **Cậu Bé (Time Knight)** | Nhân vật chính (Playable) | Dáng người nhỏ nhắn, khoác áo cũ sờn, cầm thanh kiếm kim đồng hồ lớn hơn nửa thân người. Ít lời, kiên cường, giàu tình cảm. | Nhân vật duy nhất người chơi điều khiển; học kỹ năng mới và trưởng thành dần qua từng tầng thành phố. |
| **Chú Chó Nhỏ** | Động lực cốt truyện | Chú chó nhỏ trung thành, xuất hiện trong cutscene mở đầu, các mảnh hồi ức và cái kết. | Điểm neo cảm xúc; tạo động lực khám phá các Mảnh Ký Ức Thời Gian. |
| **Người Bán Hàng / Thợ Cơ Khí** *(The Tinkerer)* | NPC — Chợ Đen (`SLM-03`) | Ông lão thợ đồng hồ trầm tính ngồi cạnh lò rèn nhỏ và ánh đèn neon tím ở Khu Ổ Chuột. | Bán & nạp lại **Vật phẩm chủ động** (như *Kim Giờ*), cung cấp kiến thức về bánh răng và đồng hồ thời gian. |
| **Kẻ Buôn Tin** *(Whispering Scavenger)* | NPC — Chợ Đen (`SLM-03`) | Người nhặt phế liệu bí ẩn ngồi bên thùng phuy lửa. | Cung cấp manh mối khám phá (vị trí `Key 1`, `Key 2`, các bức tường nứt ẩn và lối xuống Cống Ngầm) để giảm cảm giác lạc đường. |
| **Đức Ông Quý Tộc** *(Baron Von Tempo — Lord of Time)* | Phản diện chính / Boss Cuối | Quý tộc cơ khí cao lớn mang phong thái lạnh lùng, sử dụng gậy/song kiếm, bánh răng vàng kim và năng lượng thời gian. | Thực thể bắt chú chó đi trong giấc mơ; thử thách cuối cùng kiểm tra 100% kỹ năng của người chơi. |

---

## 5. Gameplay & Hệ thống Cơ chế (Gameplay & Mechanics)

### 5.1. Vòng Lặp Gameplay Cốt Lõi (Core Gameplay Loop)

```mermaid
flowchart LR
    Explore["1. Khám phá & Vượt địa hình (Platforming, tường ẩn, cạm bẫy)"] --> Fight["2. Chiến đấu (Chém, Lướt, Phản đòn, tích Đồng hồ 12 mốc)"]
    Fight --> Loot["3. Thu thập (Mảnh Thời Gian, Vật phẩm, Chìa khóa)"]
    Loot --> Rest["4. Ghế Checkpoint (Lưu tiến trình, Hồi máu, Cường hóa Lv)"]
    Rest --> Boss["5. Chinh phục Boss (Mở kỹ năng mới, tăng Level Cap, mở khu vực mới)"]
    Boss --> Explore
```

### 5.2. Cơ chế Khám phá & Di chuyển (Movement & Exploration)

Hệ thống di chuyển được thiết kế nhạy, dứt khoát theo phong cách *Celeste / Hollow Knight* (có hỗ trợ **Coyote Time `0.12s`** và **Jump Buffer `0.12s`**):

| Cơ chế | Trạng thái mở khóa | Mô tả chi tiết & Thông số hiện tại (`Player.prefab`) |
| :--- | :---: | :--- |
| **Chạy ngang (Run)** | Mặc định | Tốc độ tối đa **`18` units/s**; gia tốc mặt đất **`140`**, gia tốc trên không **`90`**. |
| **Nhảy biến thiên (Variable Jump)** | Mặc định | Lực nhảy **`32`**, nhả `Space` sớm cắt 50% vận tốc đi lên (`jumpCutMultiplier = 0.5`). Trọng lực cơ bản **`6.4`**, rơi nhanh `×1.8` (`11.52`, vận tốc rơi tối đa `40`), giảm trọng lực tại đỉnh nhảy `×0.5` (`3.2` khi `|vy| < 4`). Độ cao nhảy tối đa thực tế **~`8.28` units** (~4.2 lần thân trên theo tỉ lệ cảnh), hỗ trợ **Coyote Time `0.12s`** và **Jump Buffer `0.12s`**. |
| **Tụt bục một chiều (Drop-through)** | Mặc định | Nhấn `S / ↓ + Space` để tụt xuyên qua mái tôn / sàn gỗ `PlatformEffector2D`. |
| **Lướt né đòn (Dash)** | Mặc định | Tốc độ **`38` units/s** trong **`0.20s`** (quãng đường ~`7.6` units, kết thúc giữ `45%` momentum ngang), **Cooldown `2.0s`**, hỗ trợ **`1` lần Air Dash** mỗi khi rời mặt đất (hồi khi chạm đất hoặc Pogo), tạo VFX xung khí + dư ảnh sprite (`0.038s`/ảnh). Mặc định không có i-frame cho đến khi trang bị *Khăn Choàng Bóng Ma* (`dashGrantsInvulnerability`). |
| **Chém 3 hướng & Đâm xuống (Slash / Up / Pogo)** | Mặc định | Chém ngang (`attackRange = 3.2`, hộp `3.7 × 3.8`, có đẩy lùi nhẹ *Hit Recoil* `12` trong `0.10s`), chém hất lên (`W + Đánh`, hộp `4.4 × 4.6`, offset `(0.8, 5.2)`), và kế hoạch bổ sung **Chém/Đâm hướng xuống trên không (`S + Đánh`)**: trúng quái hoặc vật cản kim loại sẽ bật nảy nhân vật lên cao (*Pogo*), đồng thời hồi lại Air Dash và Nhảy đôi. |
| **Bám tường, Leo thang & Nan bánh răng** | Hạ **Boss 1** (*Golem Phế Thải*) | Trượt chậm dọc tường phẳng (`WallJumpable`, tốc độ trượt tối đa `2.0`), bật tường (`Wall Jump` kèm `wallCoyoteTime = 0.15s`), bám xoay trên **nan bánh răng / thanh sắt (`IronBar`)** và leo thang công nghiệp (`Ladder`) trong Tháp Nhà Máy. |
| **Nhảy đôi (Double Jump)** | Hạ **Boss 2** (*Quái Vật Cơ Khí*) | Nhấn `Space` thêm 1 lần giữa không trung để kích hoạt luồng hơi nén nhảy tiếp, mở khóa toàn bộ đường vượt hồ axit Cống Ngầm và Khu Thượng Lưu. |
| **Tường nứt & Khu vực ẩn (Destructible Walls)** | Mặc định | Vách tường nứt phát ánh sáng mờ; chém 3 nhát để phá mở đường tắt hoặc phòng chứa cổ vật / Bánh Răng Bạc. |
| **Ghế Checkpoint (Save Bench)** | Mặc định | Ngồi nghỉ (`F`, tự lướt căn vị trí trong `0.12s`) để: (1) Lưu vị trí hồi sinh & tiến trình, (2) Hồi đầy 100% Máu & xóa debuff, (3) Nạp lại *Chuông Bảo Hộ*, (4) Mở quyền **Cường hóa Cấp độ**. **Đánh đổi:** Toàn bộ quái thường trên bản đồ sẽ hồi sinh (trừ Boss & Mini-Boss đã hạ). |

### 5.3. Hệ thống Chiến đấu & Chỉ số Nhân vật (Combat System)

#### Chỉ số hiện tại của Nhân vật (`Player.prefab` — Level 1)

| Nhóm | Thông số | Giá trị hiện tại | Ghi chú kỹ thuật |
| :--- | :--- | :---: | :--- |
| **Sinh mệnh** | **Máu tối đa (Max HP)** | **`100 HP`** (**5 tim**, `20 HP / tim`) | Đồng bộ theo cấp độ (`SlumWorldState`), nâng tối đa lên `200 HP` (**10 tim**) ở Lv.10. |
| | **Khung bất tử (i-frames)** | **`0.6s`** | Tính từ lúc nhận sát thương (`invulnerabilityDuration = 0.6` trên `Player.prefab`). |
| | **Đẩy lùi khi trúng đòn** | Ngang **`22`** · Dọc **`19`** · Khóa **`0.30s`** | Ngăn nhân vật di chuyển đè lên lực đẩy trong lúc vừa trúng đòn. |
| **Tấn công** | **Sát thương cơ bản (Lv.1)** | **`15 DMG`** | Tăng dần lên `50 DMG` ở Lv.10. |
| | **Nhịp đánh (`attackCooldown`)** | **`0.35s / đòn`** (~2.86 đòn/giây) | Thời gian khóa trạng thái `attackDuration = 0.32s`, hitbox active `0.18s`, `attackBufferTime = 0.12s`. |
| | **Vùng chém ngang** | Range **`3.2`** · Box **`3.7 × 3.8`** | Tâm hộp tại `pos + (facing × 1.664, 2.1)` → xóa điểm mù sát thân; Hit Recoil `12` trong `0.10s`. |
| | **Vùng chém lên (`UpAttack`)** | Offset **`(±0.8, 5.2)`** · Box **`4.4 × 4.6`** | Kích hoạt khi giữ `W` / `↑` + Đánh. |
| **Di chuyển & Lướt** | **Chạy / Nhảy / Trọng lực** | `moveSpeed = 18` · `jumpForce = 32` · `gravity = 6.4` | Tỉ lệ `Transform.localScale = (0.64, 0.64, 1)`; `BoxCollider2D` thực tế ~`1.90 × 4.68` units. |
| | **Lướt (`Dash`)** | Speed **`38`** · Duration **`0.20s`** · CD **`2.0s`** | Hỗ trợ Air Dash (`1` lần/lần rời đất); ngắt được phần hồi chiêu của đòn chém để lướt mượt. |
| **Đồng hồ & Hồi máu** | **Đồng hồ năng lượng** | **`12` mốc** (`+1` / đòn; `+1.5` khi có Bánh răng) | Giữ `R` **`1.0s`** (trên mặt đất) tốn **`4` mốc** → hồi **`2` tim (`40 HP`)**. |

> Bảng chi tiết đầy đủ toàn bộ thông số Component, Physics, Animator và Helper của `Player.prefab` xem tại [thong_so_nhan_vat.md](file:///c:/Users/Admin/Time_Knight/thong_so_nhan_vat.md).

#### Bảng Cường hóa Cấp độ (Level 1 → Level 10)

Người chơi dùng **Mảnh Thời Gian** (rơi từ quái/Boss) để cường hóa **chỉ khi đang ngồi tại Ghế Checkpoint**. Cấp tối đa bị khóa bởi Boss khu vực (**Initial Cap = Lv.4** → hạ Boss 1 mở **Lv.7** → hạ Boss 2 mở **Lv.10**):

| Cấp độ | Điều kiện mở khóa | Chi phí nâng cấp (Mảnh) | Tổng tích lũy | Máu tối đa (HP / Tim) | Sát thương cơ bản | Sát thương khi Overdrive (+60%) | DPS cơ bản *(~)* |
| :---: | :--- | :---: | :---: | :---: | :---: | :---: | :---: |
| **Lv.1** | Khởi đầu | `0` | `0` | `100 HP` (5 tim) | `15 DMG` | `24 DMG` | `42.9` |
| **Lv.2** | Khởi đầu (Cap 4) | `40` | `40` | `100 HP` (5 tim) | `18 DMG` | `29 DMG` | `51.4` |
| **Lv.3** | Khởi đầu (Cap 4) | `90` | `130` | `120 HP` (6 tim) | `21 DMG` | `34 DMG` | `60.0` |
| **Lv.4** | Khởi đầu (Cap 4) | `150` | `280` | `120 HP` (6 tim) | `25 DMG` | `40 DMG` | `71.4` |
| **Lv.5** | Hạ **Boss 1** (Cap 7) | `230` | `510` | `140 HP` (7 tim) | `29 DMG` | `46 DMG` | `82.9` |
| **Lv.6** | Hạ **Boss 1** (Cap 7) | `430` | `940` | `140 HP` (7 tim) | `33 DMG` | `53 DMG` | `94.3` |
| **Lv.7** | Hạ **Boss 1** (Cap 7) | `550` | `1,490` | `160 HP` (8 tim) | `37 DMG` | `59 DMG` | `105.7` |
| **Lv.8** | Hạ **Boss 2** (Cap 10) | `700` | `2,190` | `160 HP` (8 tim) | `41 DMG` | `66 DMG` | `117.1` |
| **Lv.9** | Hạ **Boss 2** (Cap 10) | `850` | `3,040` | `180 HP` (9 tim) | `45 DMG` | `72 DMG` | `128.6` |
| **Lv.10** | Hạ **Boss 2** (Cap 10) | `1,000` | `4,040` | `200 HP` (10 tim) | `50 DMG` | `80 DMG` | `142.9` |

### 5.4. Hệ thống Đồng Hồ Năng Lượng 12 Mốc (12-Tick Clock Energy)

Biểu thị bằng mặt đồng hồ **12 mốc giờ (0 → 12)** nằm bên trái thanh máu.
- **Cách tích lũy:** Mỗi nhát chém trúng kẻ địch hồi **`+1` mốc** (tối đa 1 lần/nhát chém; tăng lên **`+1.5` mốc** khi sở hữu *Bánh Răng Gia Tốc*). Khi chạm mốc 12h sẽ phát âm thanh `Ting!` báo sẵn sàng.

| Kỹ năng | Phím | Tiêu hao | Cơ chế & Công thức chi tiết |
| :--- | :---: | :---: | :--- |
| **Phản đòn Thời gian (Time Parry)** | `Chuột phải` | **2 mốc** | Đỡ đúng thời điểm đòn đánh kẻ địch sắp chạm vào (cửa sổ căn chuẩn `~0.22s`): chặn hoàn toàn sát thương và **đóng băng thời gian `0.4s`**. Đòn chém phản công ngay sau đó gây **200% sát thương cơ bản** ($\text{DMG}_{\text{Parry}} = 2 \times \text{DMG}_{\text{base}}$). |
| **Hồi phục Sinh mệnh (Mend Time)** | Giữ `R` (`1.0s`) | **4 mốc** | Đứng yên trên mặt đất và giữ `R` để hồi **2 tim (`40 HP`)**. **Rủi ro:** Nếu bị quái đánh trúng trong lúc đang tụ, quá trình hồi máu bị hủy, **vẫn mất 4 mốc năng lượng** và nhận sát thương như bình thường. |
| **Quá tải Thời gian (Time Overdrive)** | `Q` | **12 mốc** *(đầy bình)* | Giải phóng toàn bộ năng lượng trong đúng **12 giây** (kim đồng hồ lùi dần từ 12h về 0h):<br>- Sát thương tăng **+60%**: $\text{DMG}_{\text{OD}} = \text{DMG}_{\text{base}} \times 1.6$<br>- Chu kỳ đánh rút ngắn **-35%**: $\text{CD}_{\text{OD}} = \text{CD}_{\text{base}} \times 0.65 \approx 0.23\text{s/đòn}$ *(tăng tốc độ đánh ~1.54×, tổng DPS tăng ~2.46×!)*. |

### 5.5. Hệ thống Vật phẩm (Passive Relics & Active Tools)

#### A. Vật phẩm Bị động (Passive Relics — Hiệu lực tự động khi sở hữu/trang bị)

| Tên vật phẩm | Khu vực tìm thấy | Hiệu ứng & Thông số | Giá trị chiến thuật |
| :--- | :--- | :--- | :--- |
| **Khớp Nối Kim Phút** | Khu Ổ Chuột | Tăng **+40% tầm đánh** kiếm. | Giữ khoảng cách an toàn khi đánh quái phát nổ ở Cống Ngầm và Boss tầm rộng. |
| **Chuông Bảo Hộ** | Khu Ổ Chuột | Miễn **1 đòn chí mạng**, tạo sóng đẩy lùi toàn bộ kẻ địch trong bán kính **`5.5` units** (tốc độ đẩy `16`) + cấp `i-frame` **`0.6s`**. **Tự nạp lại khi ngồi Ghế Checkpoint.** | "Bảo hiểm" cực giá trị khi học pattern Boss mới. |
| **Bánh Răng Gia Tốc** | Nhà Máy | Tăng năng lượng hồi mỗi đòn chém từ **`1` → `1.5` mốc**. | Đạt mốc 12h chỉ sau **8 đòn chém** (thay vì 12 đòn), tối ưu lối chơi hồi máu & *Time Overdrive*. |
| **Chim Cúc Cu** | Cống Ngầm | Tự động phóng ra tấn công kẻ địch gần nhất mỗi **`10 giây`** *(đã hiệu chỉnh từ lỗi gõ `30s phút` ở bản gốc)*, gây **`20 DMG`** (khắc chế tốt quái bay). | Bổ trợ sát thương rảnh tay khi người chơi tập trung né đòn / nhảy bám tường. |
| **Khăn Choàng Bóng Ma** | Khu Thượng Lưu | Cấp **khung bất tử (`i-frame`) trong suốt thời gian Lướt (Dash)**; nội tại hồi chiêu **`3 giây`**. | Lướt xuyên qua đòn quét, tia laser và sóng xung kích của Boss Cuối. |

#### B. Vật phẩm Chủ động (Active Tools — Kích hoạt bằng phím `C`, đổi nhanh trong Hành trang)

> [!TIP]
> **Cải tiến cân bằng tài nguyên:** Để người chơi tự tin sử dụng vật phẩm thay vì "tích trữ mãi không dám dùng", *Kim Giờ* có thể mua bổ sung bất cứ lúc nào tại **Chợ Đen** (`5 mảnh/cái`), còn 3 công cụ cao cấp (*Đồng Hồ Đếm Ngược*, *Gương Phản Chiếu*, *Bom Axit*) được thiết kế theo cơ chế **số lần nạp tối đa mỗi lượt nghỉ Checkpoint** (tự phục hồi khi ngồi Ghế, hoặc nạp thêm tại Chợ Đen).

| Tên vật phẩm | Khu vực tìm thấy | Lượt dùng / Nạp lại | Hiệu ứng & Thông số chi tiết |
| :--- | :--- | :---: | :--- |
| **Kim Giờ** *(Clock Needle)* | Khu Ổ Chuột | **24 cái** (Mua thêm tại Chợ Đen: `5 mảnh/cái`) | Phi thẳng về phía trước, gây **`12 DMG`** mỗi phát ném. Hữu dụng để kéo quái, kết liễu quái bay hoặc kích nổ *Muỗi Nước Thải* từ xa. |
| **Gương Phản Chiếu** *(Reflect Mirror)* | Nhà Máy | **5 lượt** *(nạp lại tại Checkpoint)* | Tạo màn chắn phản xạ toàn bộ **đòn bắn laser** của kẻ địch (*Nhện Khổng Lồ*, *Robot Laze*, *Đức Ông Quý Tộc*) dội ngược lại gây sát thương cho chúng. |
| **Bom Axit** *(Acid Bomb)* | Cống Ngầm | **3 lượt** *(nạp lại tại Checkpoint)* | Ném ra tạo vùng sương axit tồn tại **`15 giây`**, gây **`10 HP/giây`** liên tục (tối đa `150 DMG`) cho mọi kẻ địch đứng trong vùng. Khắc chế quái giáp dày và Boss đứng trụ. |
| **Đồng Hồ Đếm Ngược** *(Countdown Watch)* | Khu Thượng Lưu | **1 lượt** *(nạp lại tại Checkpoint)* | Kích hoạt trạng thái **Đặt cược Sinh tử (10 giây)**: **×2 sát thương gây ra**, đồng thời **×2 sát thương nhận vào**. Nếu hết 10 giây mà không gây sát thương lên kẻ địch, nhân vật **chết ngay lập tức**. Kết thúc hiệu ứng an toàn khi tiêu diệt được kẻ địch (hoặc hết thời gian sau khi đã gây sát thương). |

### 5.6. Hệ thống Điều khiển Chuẩn hóa (Unified Controls)

> [!IMPORTANT]
> **Đã thống nhất mâu thuẫn điều khiển:** Bản Google Docs gốc có sự lệch nhau giữa Phần 2 và Phần 3 (đảo ngược Chuột Trái/Phải, nhầm phím `D` thay vì `S` cho đánh xuống, lẫn giữa `E` và `F`). Bảng dưới đây là **chuẩn duy nhất** đồng bộ với Unity New Input System (`PlayerController.cs`, `InventoryUIController.cs`) và hỗ trợ đổi phím (Key Rebinding) trong menu Cài đặt.

| Hành động | Phím mặc định (Chính) | Phím phụ (Thay thế) | Ghi chú |
| :--- | :---: | :---: | :--- |
| **Di chuyển Trái / Phải** | `A` / `D` | `←` / `→` | Điều hướng ngang & trên không |
| **Nhìn / Chém Lên & Xuống** | `W` / `S` | `↑` / `↓` | `W + Đánh`: Chém lên · `S + Đánh` (trên không): Đâm xuống (Pogo) · `S + Space`: Tụt bục One-Way |
| **Nhảy / Nhảy đôi / Bật tường** | `Space` | — | Giữ lâu nhảy cao hơn |
| **Tấn công (Chém kiếm)** | `Chuột trái` | `J` | Có bộ đệm phím `0.12s` |
| **Đỡ & Phản đòn (Parry)** | `Chuột phải` | `L` | Tốn 2 mốc năng lượng khi kích hoạt thành công |
| **Lướt (Dash)** | `Left Shift` | `K` *(hiện tại bản build cũng nhận `Chuột phải`)* | Sẽ tách riêng `Chuột phải` cho Parry khi hoàn thiện cơ chế đỡ đòn |
| **Hồi máu (Mend Time)** | Giữ `R` (`1.0s`) | — | Tốn 4 mốc năng lượng → hồi 2 tim (`40 HP`), yêu cầu đứng đất |
| **Kỹ năng Đặc biệt (Overdrive)** | `Q` | — | Yêu cầu đầy 12 mốc năng lượng |
| **Dùng Vật phẩm Chủ động** | `C` | — | Kích hoạt công cụ đang gắn ở ô Active Tool |
| **Tương tác (Ghế / NPC / Cửa)** | `F` | `E` | Hiện gợi ý `[F]` ở cuối màn hình khi lại gần |
| **Hành trang & Cường hóa** | `B` | `I` / `Tab` | Gồm 2 tab (`1`: Hành Trang · `2`: Cường Hóa khi ngồi Checkpoint) |
| **Mở Bản đồ Thành phố** | `M` | `Tab` *(khi tách khỏi Inventory)* | Xem vùng đã khám phá, vị trí Checkpoint và Boss |
| **Tạm dừng / Menu** | `Esc` | — | Đóng cửa sổ UI đang mở hoặc mở Pause Menu |

### 5.7. Điều kiện Thắng & Thua

- **Thất bại (Death / Penalty):** Khi HP về `0` (hoặc kích hoạt tử vong từ *Đồng Hồ Đếm Ngược*), hoạt ảnh gục ngã phát hoàn tất, hiển thị màn hình *"Bạn Đã Gục Ngã"*. Người chơi hồi sinh tại **Ghế Checkpoint gần nhất** với đầy 100% HP; các chìa khóa, kỹ năng và Boss đã hạ được giữ nguyên vĩnh viễn, chỉ có quái thường hồi sinh lại.
- **Chiến thắng (Victory):** Đánh bại **Boss Cuối — Đức Ông Quý Tộc** tại Phòng Ngai Vàng Dinh Thự để kích hoạt Cutscene kết thúc tương ứng (*Standard Ending* hoặc *True Ending*).

---

## 6. Thiết kế Thế giới, Màn chơi & Hệ sinh thái Quái vật

### 6.1. Cấu trúc Liên kết 4 Khu vực & Lộ trình Tiến trình

Toàn bộ thành phố tạo thành một **bản đồ liên thông duy nhất** xoay quanh **Trục Thang Máy Trung Tâm**, cho phép quay lại khám phá (*backtracking*) khi có kỹ năng mới:

```mermaid
flowchart TB
    subgraph T3["TẦNG 3: KHU THƯỢNG LƯU (Act 3 — Max Lv.10)"]
        HighCity["Đại lộ Cẩm thạch & Laser"] --> Mansion["Dinh Thự -> BOSS CUỐI: Đức Ông Quý Tộc"]
    end

    subgraph SHAFT["TRỤC THANG MÁY TRUNG TÂM"]
        E1["Bến Đáy (Ổ Chuột)"] -. "Bật cầu dao sau Boss 1" .-> E2["Bến Giữa (Chợ Đen <-> Nhà Máy)"]
        E2 -. "Thẻ từ sau Boss 2" .-> E3["Bến Đỉnh (Khu Thượng Lưu)"]
    end

    subgraph T2["TẦNG 2: KHU NHÀ MÁY (Act 2 — Max Lv.7 -> 10)"]
        FacMain["Tiền Sảnh & Hố Bánh Răng"] --> FacClimb["Lò Đúc & Tháp Ống Khói (Wall Jump)"]
        FacClimb --> FacBoss["Đỉnh Tháp -> BOSS 2: Quái Vật Cơ Khí"]
    end

    subgraph T1["TẦNG 1: KHU Ổ CHUỘT (Act 1 — Max Lv.4 -> 7)"]
        Home["Nhà (Spawn / Save)"] --> SlumPath["Hẻm Giàn Giáo -> Key 1 & Key 2"]
        Home -. "Phá tường Đường ẩn" .-> Market["Chợ Đen (NPC & Shop)"]
        SlumPath --> SlumBoss["Cổng 2 Khóa -> BOSS 1: Golem Phế Thải"]
    end

    subgraph T0["TẦNG ĐÁY & SƯỜN TRÁI: CỐNG NGẦM (Khu Phụ Metroidvania)"]
        SewGate["Cửa Cống (từ Ổ Chuột)"] --> SewAcid["Hồ Axit -> BOSS PHỤ: Kẻ Nạo Vét"]
        SewAcid -. "Wall Jump mở Nắp cống trái" .-> Home
        SewAcid -. "Nắp cống phải" .-> FacMain
    end

    SlumBoss --> E1
    Market <--> E2
    E2 <--> FacMain
    E3 --> HighCity
    SlumPath -. "Mở van sắt" .-> SewGate
```

> Chi tiết tọa độ tile, kích thước từng phòng (`SLM-01` đến `UPP-03`), quy chuẩn chống softlock và Art Bible xem tại [Tai_Lieu_Thiet_Ke_Map_Chi_Tiet.md](file:///c:/Users/Admin/Time_Knight/Tai_Lieu_Thiet_Ke_Map_Chi_Tiet.md) và [game_map_design_and_art_bible.md](file:///c:/Users/Admin/Time_Knight/game_map_design_and_art_bible.md).

---

### 6.2. Khu vực 1 — Khu Ổ Chuột (The Slums · Act 1)

- **Vai trò thiết kế:** Khu vực khởi đầu giúp người chơi làm quen nhịp chạy, nhảy biến thiên, chém, lướt, tường ẩn và khám phá phi tuyến tính nhẹ (tìm `Key 1` ở bãi rác đáy trái & `Key 2` ở gác lửng để mở cổng Boss). Có **Chợ Đen** (vùng an toàn) chứa NPC bán đồ & gợi ý.
- **Vật phẩm trong khu vực:** *Kim Giờ* (chủ động), *Chuông Bảo Hộ* (bị động), *Khớp Nối Kim Phút* (bị động), *Bánh Răng Bạc* (ẩn trong Đường Ẩn).
- **Mở khóa sau khi hoàn thành:** Kỹ năng **Nhảy Bám Tường (Wall Jump)**, mở **Thang Máy lên Nhà Máy**, nâng **Level Cap lên 7**, nhận **Mảnh Ký Ức #1**.
- **Tài liệu chi tiết:** [chi_tiet_khu_vuc_o_chuot.md](file:///c:/Users/Admin/Time_Knight/chi_tiet_khu_vuc_o_chuot.md).

#### Hệ sinh thái Quái vật Khu Ổ Chuột

| Phân loại | Tên quái vật *(Tên mã Unity)* | Máu (HP) | Sát thương | Hành vi, Đòn đánh & Khắc chế | Phần thưởng |
| :--- | :--- | :---: | :---: | :--- | :--- |
| **Quái thường** | **Chuột Chũi Đống Rác** *(Rubble Lobber)* | `35 HP` | `1 tim` | Đứng trên bệ cao ném gạch theo vòng cung về phía người chơi. *Khắc chế:* Áp sát nhanh hoặc né/phản đòn gạch. | `5 mảnh` |
| **Quái thường** | **Kẻ Thu Nhặt** *(Slum Scavenger)* | `40 HP` | `1 tim` | Tiến chậm lại gần và vung vũ khí chém cận chiến. *Khắc chế:* Lướt né ra sau lưng hoặc đánh ngắt nhịp. | `5 mảnh` |
| **Quái thường** | **Quạ Phế Tích** *(Scrap Crow)* | `25 HP` | `1 tim` | Đậu trên xà cao, sà xéo lao tới người chơi. *Khắc chế:* Chém hất lên (`W + Đánh`) hoặc nhảy đâm xuống. | `3 mảnh` |
| **Quái thường** | **Bọ Lon** *(Tin Can Scuttler)* | `35 HP` | `1 tim` | Bò tuần tra trên địa hình, không chủ động tấn công nhưng gây sát thương chạm. *Khắc chế:* Chém thường để farm năng lượng đồng hồ dễ dàng. | `2 mảnh` |
| **Quái Elite** | **Gã Đồ Tể** *(Slum Butcher)* | `170 HP` | `1 tim` | Canh gác `Key 2`. Giơ khiên chặn đòn chém chính diện rồi phản chém quét về phía trước. *Khắc chế:* Nhảy/Lướt ra sau lưng khi hắn bổ vũ khí kẹt xuống sàn. | `45 mảnh` |
| **BOSS 1** | **Golem Phế Thải** *(Junk Goliath)* | **`400 HP`** | `1 tim` | **3 chiêu thức (tăng nhịp khi <50% HP):**<br>1. *Đập đất:* Tạo sóng xung kích chạy sát sàn 2 hướng + làm rơi 5 tảng đá ngẫu nhiên từ trần (có vạch cảnh báo).<br>2. *Gạt tay:* Lướt nhẹ về trước quét cận chiến tầm rộng.<br>3. *Nhảy dậm:* Nhảy vọt lên cao, khựng ngắn trên không rồi lao thẳng xuống vị trí người chơi.<br>*(Tự nhảy lùi thoát góc để tránh ép người chơi vào tường chết).* | **`150 mảnh`**<br>• Mở Level Cap → **Lv.7**<br>• **Nhảy Bám Tường**<br>• **Mảnh Ký Ức #1** |

---

### 6.3. Khu vực 2 — Khu Cống Ngầm (The Subterranean Sewers · Khu phụ liên kết)

- **Vai trò thiết kế:** Vùng ngầm phi tuyến tính bao bọc đáy thành phố và uốn dọc sườn trái, kết nối cả 3 khu vực trên mặt đất qua **Cửa Cống Ổ Chuột**, **Nắp Cống Phải (Nhà Máy)** và **Nắp Cống Trái (lối tắt về thẳng Nhà)**. Địa hình ngập **hồ nước axit** gây sát thương liên tục, bục thùng phuy chìm dần và rêu trơn trượt.
- **Vật phẩm trong khu vực:** *Chim Cúc Cu* (bị động), *Bom Axit* (chủ động), *Mảnh Ký Ức Phụ* (điều kiện True Ending).
- **Tài liệu chi tiết:** [chi_tiet_khu_vuc_cong_ngam.md](file:///c:/Users/Admin/Time_Knight/chi_tiet_khu_vuc_cong_ngam.md).

#### Hệ sinh thái Quái vật Khu Cống Ngầm

| Phân loại | Tên quái vật *(Tên mã)* | Máu (HP) | Sát thương | Hành vi, Đòn đánh & Khắc chế | Phần thưởng |
| :--- | :--- | :---: | :---: | :--- | :--- |
| **Quái thường** | **Chuột Ống Nước** *(Pipe Rat)* | `60 HP` | `1 tim` | Phát hiện người chơi sẽ chạy tốc lực rồi nhảy vồ lao tới. *Khắc chế:* Nhảy né qua đầu hoặc Parry khi lao vào. | `10 mảnh` |
| **Quái thường** | **Muỗi Nước Thải** *(Muckfly)* | `45 HP` | `1 tim` *(nổ: `2 tim`)* | Bay lơ lửng, áp sát rồi phi nhanh vào người chơi. **Phát nổ khi chết gây 2 tim sát thương.** *Khắc chế:* Hạ từ xa bằng *Kim Giờ* hoặc chém kết liễu rồi Dash lùi ngay lập tức. | `8 mảnh` |
| **Quái thường** | **Bọ Axit** *(Goo Spitter)* | `55 HP` | `1 tim` *(nổ: `2 tim`)* | Bò sát đất, phun cầu axit tầm xa. **Phát nổ khi chết gây 2 tim sát thương.** *Khắc chế:* Giữ khoảng cách với *Khớp Nối Kim Phút* và né ngay sau nhát kết liễu. | `10 mảnh` |
| **Quái thường** | **Sên Bánh Răng** *(Cog Snail)* | `60 HP` | `1 tim` | Bò chắn đường, mai cơ khí cực cứng. **Chỉ nhận sát thương khi đánh trúng phần đầu.** *Khắc chế:* Canh hướng mặt sên để chém trực diện vào đầu. | `10 mảnh` |
| **BOSS PHỤ** | **Kẻ Nạo Vét** *(Sunken Dredger)* | **`900 HP`** | `1 – 2 tim` | Đấu trên đảo đá giữa hồ axit:<br>1. *Chém Mỏ Neo (1 tim):* Quét tầm rộng phía trước.<br>2. *Phóng & Kéo Mỏ Neo (2 tim):* Ném mỏ neo khi người chơi đứng xa rồi giật mạnh kéo ngược lại.<br>3. *Xả Khí Độc (1 tim):* Phun đám mây độc bao quanh khi người chơi áp sát quá lâu.<br>4. *Nhảy Lao Xuống (2 tim):* Nhảy vọt lên phía trên đầu người chơi rồi dậm thẳng xuống sàn. | **`220 mảnh`**<br>• **Mảnh Ký Ức Phụ** *(mở khóa True Ending)*<br>• Mở thông lối tắt về **Nhà** |

---

### 6.4. Khu vực 3 — Khu Nhà Máy (The Foundry · Act 2)

- **Vai trò thiết kế:** Bài kiểm tra thuần thục kỹ năng **Nhảy Bám Tường (Wall Jump)** theo chiều dọc (*Vertical Gauntlet*), được tổ chức thành chuỗi phân khu nối tiếp (`Level101` → `Level105` trên nhánh `NhaMay`). Xuyên suốt tháp là bánh răng xoay (`CogWheelMover`), thanh sắt bám xoay (`IronBar`), thang leo (`Ladder`), piston thủy lực (`HydraulicPistonAnimator`), van xả hơi (`SteamValve`), băng chuyền (`ConveyorSlab`), gai thép và mương kim loại nóng chảy (`LavaHazard`), kèm lối thông xuống Cống Ngầm (`SewerInteract`).
- **Vật phẩm trong khu vực:** *Bánh Răng Gia Tốc* (bị động), *Gương Phản Chiếu* (chủ động), *Mảnh Bánh Răng Ngũ Giác* (`PentagonGear_Level104` — tăng `+10%` tốc độ tích năng lượng kiếm).
- **Mở khóa sau khi hoàn thành:** Kỹ năng **Nhảy Đôi (Double Jump)**, **Thẻ Thang Máy Tầng 3**, nâng **Level Cap lên 10**, nhận **Mảnh Ký Ức #2**.
- **Tài liệu chi tiết:** [chi_tiet_khu_vuc_nha_may.md](file:///c:/Users/Admin/Time_Knight/chi_tiet_khu_vuc_nha_may.md).

#### Hệ sinh thái Quái vật Khu Nhà Máy

| Phân loại | Tên quái vật *(Tên mã)* | Máu (HP) | Sát thương | Hành vi, Đòn đánh & Khắc chế | Phần thưởng |
| :--- | :--- | :---: | :---: | :--- | :--- |
| **Quái thường** | **Nhện Đồng Hồ** *(Cog Scuttler)* | `90 HP` | `1 tim` | Khi người chơi tiến vào tầm phát hiện hoặc đánh trước, nhện lao vồ cắn bằng các chi và nanh. | `15 mảnh` |
| **Quái thường** | **Sên Bánh Răng 2** *(Foundry Snail)* | `95 HP` | `1 tim` | Biến thể công nghiệp nguy hiểm hơn, chủ động vươn dài cổ để cắn tầm trung. | `15 mảnh` |
| **Quái thường** | **Rắn Cơ Khí** *(Mech Viper)* | `110 HP` | `1 tim` | Lao cắn bằng nanh độc dầu nhớt, gây hiệu ứng **Cấm hồi máu trong `5 giây`** (`ApplyHealBlock`). *Khắc chế:* Ưu tiên hạ trước khi giao tranh dài hơi. | `20 mảnh` |
| **Quái thường** | **Slime Dầu Nhớt** *(Oil Slime)* | `110 HP` | `1 tim` | Biến dạng khối cơ thể thành mũi nhọn rồi đâm mạnh về phía trước. | `18 mảnh` |
| **Quái Elite** | **Hồn Ma** *(Foundry Wraith)* | `450 HP` | `1 – 2 tim` | Bay lơ lửng trên cao, ép người chơi phải nhảy/bám tường để tấn công. Cào vuốt liên tiếp, **đòn trúng thứ 3 gây Chí mạng (`2 tim`)**. | `80 mảnh` |
| **Quái Elite** | **Nhện Khổng Lồ** *(Giant Mech-Spider)* | `490 HP` | `2 tim` | Bắn tia laser tầm xa từ mắt; lớp giáp nặng **giảm 40% sát thương nhận vào** từ đòn kiếm. *Khắc chế:* Dùng *Gương Phản Chiếu* dội laser hoặc thả *Bom Axit* bào máu. | `90 mảnh` |
| **Quái Elite** | **Robot Laze** *(Laser Drone)* | `350 HP` | `1 – 2 tim` | Bay cơ động, liên tục bắn tia laser quét địa hình; buộc người chơi kết hợp nhảy tránh và phản xạ. | `80 mảnh` |
| **BOSS 2** | **Quái Vật Cơ Khí** *(Overheated Core Automaton)* | **`1,800 HP`** | `2 tim` | **Phase 1 (100% – 50% HP):**<br>• Đánh thường bằng tay thép.<br>• *Trảm Bán Nguyệt:* Cào cận chiến tạo luồng khí hình bán nguyệt sát thương lớn.<br>• *Khói Đen Áp Suất:* Tụ lực rồi phun luồng khói đen tầm xa quét ngang sàn (leo tường né).<br><br>**Phase 2 (<50% HP — dưới `900 HP`):**<br>• Tăng tốc độ, tầm đánh và áp lực mọi chiêu Phase 1.<br>• *Bán Tàng Hình (CD `10s`):* Boss hòa vào làn khói xám mờ ảo (vẫn quan sát được bóng khói), áp sát chớp nhoáng rồi tung đòn cận chiến cực mạnh — thời điểm vàng để **Time Parry (2 mốc)**! | **`380 mảnh`**<br>• Mở Level Cap → **Lv.10**<br>• **Nhảy Đôi (Double Jump)**<br>• **Thẻ Thang Máy Tầng 3**<br>• **Mảnh Ký Ức #2** |

---

### 6.5. Khu vực 4 — Khu Thượng Lưu & Dinh Thự (High-City & Grand Mansion · Act 3)

- **Vai trò thiết kế:** Chặng cuối đỉnh cao (*Final Gauntlet*). Yêu cầu phối hợp thành thạo toàn bộ bộ kỹ năng (**Wall Jump + Double Jump + Dash + Pogo + Time Parry**) giữa đại lộ cẩm thạch, hàng rào laser và đại sảnh hoàng gia trước khi đối mặt **Boss Cuối**.
- **Vật phẩm trong khu vực:** *Đồng Hồ Đếm Ngược* (chủ động), *Khăn Choàng Bóng Ma* (bị động).
- **Mở khóa sau khi hoàn thành:** **Mảnh Ký Ức Cuối cùng** → Kích hoạt **Ending (A hoặc B)**.

#### Hệ sinh thái Quái vật Khu Thượng Lưu

| Phân loại | Tên quái vật *(Tên mã)* | Máu (HP) | Sát thương | Hành vi, Đòn đánh & Khắc chế | Phần thưởng |
| :--- | :--- | :---: | :---: | :--- | :--- |
| **Quái thường** | **Quý Tộc Cơ Khí 1** *(ClockworkNoble1)* | `160 HP` | `1 tim` | Phát hiện người chơi sẽ tiến nhanh lại gần, bổ kiếm mạnh từ trên xuống. *Khắc chế:* Dễ căn Parry hoặc Dash xuyên lưng. | `25 mảnh` |
| **Quái thường** | **Quý Tộc Cơ Khí 2** *(ClockworkNoble2)* | `180 HP` | `1 tim` | Cầm giáo lao thẳng tốc độ cao về phía người chơi rồi hất tung lên trời. *Khắc chế:* Nhảy đôi vượt đầu và Pogo xuống. | `30 mảnh` |
| **Quái thường** | **Kẻ Hầu Cận Điên Cuồng** *(CrazedServant)* | `160 HP` | `1 tim` | Áp sát thực hiện chuỗi **3 đòn chém liên hoàn**. *Khắc chế:* Giữ khoảng cách đến hết nhịp 3 hoặc Parry đòn đầu để ngắt chuỗi. | `25 mảnh` |
| **Quái Elite** | **Quý Tộc Đồ Tể** *(ButcherNobleElite)* | `700 HP` | `2 tim` | Chém kiếm nặng xuống mặt đất tạo sóng xung kích tầm rộng. **Khi chết sẽ phát nổ văng bánh răng tỏa ra nhiều hướng.** *Khắc chế:* Kết liễu bằng *Khăn Choàng Bóng Ma* Dash thoát vùng nổ. | `120 mảnh` |
| **BOSS CUỐI** | **Đức Ông Quý Tộc** *(Baron Von Tempo)* | **`3,200 HP`** | `2 tim` | **Phase 1 (3,200 → 1,600 HP):**<br>• *Kiếm Khí Làn Sóng (`TemporalProjectile`):* Chém về phía trước phóng làn sóng năng lượng bay dọc sàn.<br>• *Dịch Chuyển Dậm Gậy:* Dậm gậy xuống đất dịch chuyển tức thời sang vị trí mới, tạo sóng xung kích tỏa ra cả 2 phía.<br><br>**Phase 2 (<50% HP — dưới `1,600 HP`):**<br>• *Liên Trảm Song Kiếm:* Lao chớp nhoáng về phía người chơi chém liên tiếp **3 phát** (có thể Parry từng nhịp).<br>• *Vòng Bánh Răng Laze (`BossLaserBeam`):* Xoay cụm bánh răng quanh người bắn tia laser định hướng (khắc chế bằng *Gương Phản Chiếu* hoặc *Khăn Choàng Bóng Ma*).<br>• *Bão Bánh Răng (`BossOrbitingGear`):* Dùng vòng bánh răng xoay tròn áp sát tấn công diện rộng.<br>• *Cột Lửa Thời Gian (`BossFirePillar`):* Cắm kiếm xuống đất, dựng hàng loạt cột lửa trồi lên từ mặt sàn (kết hợp *Double Jump + Wall Jump* để né); kèm vùng làm chậm (`TemporalStasisZone`). | **`1,000 mảnh`**<br>• **Mảnh Ký Ức Thời Gian Cuối (`MemoryFragmentItem`)**<br>• **Chìa Khóa Thời Gian (`TemporalKeyItem`)**<br>• **Kích hoạt Kết cục (Ending)** |

---

## 7. Giao diện Người dùng (UI/UX), Camera & Âm thanh

### 7.1. Hệ thống Menu & Màn hình

1. **Menu Chính (Main Menu):**
   - Các nút chính: **Bắt đầu (Start / Play)** → chọn **3 ô Save File** (hiển thị Khu vực hiện tại, Cấp độ, Thời gian chơi, Số Mảnh Ký Ức), **Cài đặt (Settings)**, **Thoát (Exit)**.
   - Hỗ trợ điều khiển linh hoạt cả **Bàn phím (`W/S` hoặc `↑/↓` di chuyển, `Enter` xác nhận, `Esc` quay lại)** và **Chuột**.
2. **Màn hình Cài đặt (Settings — 4 nhóm):**
   - *Cài đặt Game:* Rung màn hình (Screen Shake), hiển thị gợi ý phím, ngôn ngữ.
   - *Cài đặt Hình ảnh:* Độ phân giải (`1280×720`, `1600×900`, `1920×1080`, `2560×1440`), Toàn màn hình / Cửa sổ, V-Sync.
   - *Cài đặt Âm thanh:* Âm lượng Tổng (Master), Nhạc nền (Music), Hiệu ứng (SFX).
   - *Cài đặt Điều khiển:* Xem sơ đồ phím & tùy chỉnh lại nút (Key Rebinding).
3. **Cửa sổ Hành trang & Cường hóa (Inventory Overlay — `B` / `I`):**
   - **Tab 1 — Hành Trang:** Hiển thị Cấp độ hiện tại, 3 ô công cụ trang bị (1 Chủ động `[C]` + 2 Phụ trợ), lưới vật phẩm có bộ lọc (*Tất cả / Chìa khóa & Ký ức / Khác*) và bảng mô tả chi tiết (Lore + Chỉ số).
   - **Tab 2 — Cường Hóa:** Hiển thị lộ trình 10 cấp (`Lv.1..Lv.10`), so sánh trực quan HP/DMG hiện tại → cấp kế tiếp, trạng thái khóa Boss Cap. **Nút Cường hóa chỉ kích hoạt khi đang ngồi tại Ghế Checkpoint.**
4. **Màn hình Tạm dừng (Pause Menu — `Esc`) & Màn hình Gục ngã (Death Screen):**
   - Pause cho phép Tiếp tục, Cài đặt nhanh, hoặc Về Menu chính.
   - Death Screen phát sau khi hoàn tất hoạt ảnh gục ngã, cho phép xác nhận quay ngược thời gian về Checkpoint gần nhất.

### 7.2. Bố cục HUD Trong Game (In-Game HUD Wireframe)

```text
+---------------------------------------------------------------------------------+
| [ (12) ]  ♥ ♥ ♥ ♥ ♥  (100/100 HP)                 [Key 1] [Key 2]               |
|  Đồng hồ  +--------------------+                  +--------------------------+  |
|  12 mốc   | [C] Kim Giờ   x24  |                  |  + Nhặt được vật phẩm!   |  |
|           +--------------------+                  +--------------------------+  |
|           ◆ 145 Mảnh Thời Gian                                                  |
|                                                                                 |
|                          === KHU Ổ CHUỘT — CHỢ ĐEN ===                          |
|                               (Area Banner 2.4s)                                |
|                                                                                 |
|                                  [ GAMEPLAY ]                                   |
|                                                                                 |
|                                                                                 |
|                              [F] Ngồi nghỉ Checkpoint                           |
|                                                                                 |
| [A/D] Chạy  [Space] Nhảy         ========= GOLEM PHẾ THẢI (400/400) =========   |
| [LMB] Chém  [Shift] Lướt         [████████████████████░░░░░░░░░░░░░░░░░░░░░░]   |
+---------------------------------------------------------------------------------+
```

### 7.3. Hệ thống Camera

- **Thể loại:** Camera cuộn cảnh ngang & dọc mượt mà (**2D Side-Scrolling Orthographic Camera**).
- **Quy chuẩn hiển thị:** Tỉ lệ chuẩn `16:9` (`1920×1080`), **Orthographic Size = `7`** (tầm nhìn rộng `~25 × 14` ô tile kiểu *Hollow Knight*, giúp người chơi quan sát trước địa hình và đòn đánh tầm xa của Boss).
- **Tính năng hỗ trợ:**
  - *Camera Bounds / Room Confiner:* Khóa biên từng phòng (`SlumRoomCameraManager` / `CameraZoneController`) để không lộ khoảng trống ngoài bản đồ.
  - *Micro Screen Shake & Hitstop:* Rung nhẹ khi chém trúng, rung mạnh khi Boss dậm đất hoặc nhân vật nhận sát thương, tăng cảm giác lực (*game feel*).

### 7.4. Thiết kế Âm thanh (Audio & Soundscape Matrix)

| Nhóm âm thanh | Danh sách hiệu ứng / Track cụ thể | Mục tiêu cảm xúc & Phản hồi gameplay |
| :--- | :--- | :--- |
| **Di chuyển nhân vật** | Bước chân theo chất liệu (tôn rỉ, đá ướt, lưới thép, cẩm thạch); âm nhảy & tiếp đất; tiếng gió lướt (`Dash`); tiếng ma sát trượt tường (`Wall Slide`); tiếng phụt hơi (`Double Jump`). | Giúp người chơi cảm nhận trọng lượng và chất liệu địa hình ngay qua thính giác. |
| **Chiến đấu (Combat)** | Tiếng vung kiếm kim đồng hồ; tiếng chém trúng thịt/giáp sắt; tiếng **Đỡ/Phản đòn (`Keng!`)** vang đanh kèm âm đóng băng thời gian; tiếng chịu sát thương; tiếng gục ngã. | Tăng độ sắc bén cho combat; âm `Keng!` là phần thưởng thính giác rõ ràng khi Parry thành công. |
| **Đồng hồ & Hồi máu** | Tiếng tích tắc nhỏ khi nạp mốc; âm **`Ting!`** trong trẻo khi đầy 12 mốc; âm vang tụ hồi máu (`R`) và âm vỡ ngắt nếu bị đánh giữa chừng; tiếng kim quay nhanh khi kích hoạt `Overdrive (Q)`. | Thông báo trạng thái tài nguyên mà không cần rời mắt khỏi nhân vật. |
| **Quái vật & Boss** | Tiếng gầm/rít báo đòn (*audio telegraph*) riêng cho từng loại quái & Boss; tiếng gạch vỡ, tiếng nổ axit, tiếng nạp tia laser, tiếng dậm đất chấn động. | Hỗ trợ người chơi phản xạ né đòn/Parry chính xác ngay cả khi đang di chuyển nhanh. |
| **Môi trường & Tương tác** | Tiếng gió rít mái tôn (Ổ Chuột), nước nhỏ giọt & sủi bọt axit (Cống Ngầm), búa máy `THUMP` & xì hơi nước (Nhà Máy), gió đêm & tĩnh điện laser (Thượng Lưu); tiếng ngồi Ghế Checkpoint; tiếng nhặt Mảnh Thời Gian & phá tường nứt. | Dựng chiều sâu không gian sống động cho từng phân tầng thành phố. |
| **Nhạc nền (Dynamic BGM)** | • **Menu:** Piano & tiếng tích tắc đồng hồ u buồn.<br>• **Khám phá 4 khu vực:** Acoustic lo-fi (Ổ Chuột) · Dark Ambient bass sâu (Cống Ngầm) · Industrial Percussion (Nhà Máy) · Violin/Cello/Harpsichord (Thượng Lưu).<br>• **Boss Fight:** Nhịp dồn dập, cao trào chuyển đổi sang Phase 2.<br>• **Cutscene Ký ức:** Giai điệu hộp nhạc ấm áp, trong trẻo tương phản với thế giới hoang tàn. | Dẫn dắt đường cong cảm xúc từ cô đơn → căng thẳng → hưng phấn → vỡ òa ở cái kết. |

---

## 8. Kiến trúc Kỹ thuật & Hiện trạng Triển khai Unity

### 8.1. Thông số Kỹ thuật Dự án

- **Engine:** Unity 6 (`6000.6.0f1`) — **Universal Render Pipeline (URP 2D)** với hệ thống chiếu sáng động 2D (`Global Light 2D`, `Point Light 2D`, `LightFlicker2D`).
- **Hệ thống Input:** **Unity New Input System** (`InputSystem_Actions.inputactions`).
- **Quy chuẩn Asset & Tilemap:** `64×64 px`, `64 PPU`, `Filter Mode: Point`, `Compression: None` (`1 Tile = 1 Unity Unit`), kết hợp Parallax 4–5 lớp chiều sâu.
- **Kiến trúc Code:** Tách lớp rõ ràng theo trách nhiệm:
  - `Player/`: `PlayerController`, `PlayerHealth`, `PlayerClockEnergy`
  - `Enemies/`: `EnemyStatsSO` (ScriptableObject), `EnemyHealth`, `IDamageable`, các AI tuần tra/bay/tầm xa/Elite/Boss (`JunkGoliathBossAI`, `SlumButcherAI`)
  - `Level/`: `SlumWorldState` (lưu tiến trình xuyên scene), `SitSpot`, `TwoKeyBossDoor`, `DestructibleWall`, `CollapsiblePlatform`, `HazardSpikes`, `SlumRoomCameraManager`
  - `UI/`: `MainMenuController`, `GameplayHUDController`, `InventoryUIController`, `CheckpointUpgradeUIController`, `PauseMenuController`, `DeathScreenUIController`
  - `VFX/`: `OneShotSpriteVFX`, `DashAfterImageGhost`

### 8.2. Hiện trạng Triển khai trên Các Nhánh GitHub & Lộ trình Gộp Nhánh

Kho lưu trữ GitHub (`TheDeathAngels/Time_Knight`) hiện chia phát triển song song theo từng phân khu trên **3 nhánh chính**:

| Nhánh GitHub | Phân khu phụ trách | Hạng mục đã triển khai thực tế |
| :--- | :--- | :--- |
| **`main`** *(Local hiện tại)* | **Hệ thống lõi + Khu Ổ Chuột (Act 1)** | `PlayerController` (Celeste jump, Dash + dư ảnh, UpAttack, Hit Recoil), `PlayerHealth` (5–10 tim, giữ `R` hồi 2 tim, Chuông Bảo Hộ), `PlayerClockEnergy` (12 mốc), `SlumWorldState` (Lv.1–10 + Boss Cap), trọn bộ UI (`MainMenu`, `GameplayHUD`, `Inventory` 2 tab, `CheckpointUpgrade`, `Pause`, `DeathScreen`), `SitSpot`, 5 quái Khu Ổ Chuột + **Boss 1 `JunkGoliathBossAI`**, scenes `MainMenu`, `Slum_Room_01`, `Slums_Combined`. |
| **`origin/NhaMay`** *(`dadac1b`)* | **Khu Nhà Máy (Act 2)** | 5 màn chơi riêng biệt (`Level101` → `Level105` + `MainScene`), cơ chế **Wall Jump + Bám thanh sắt/bánh răng (`IronBar`) + Leo thang (`LadderClimb`)**, cạm bẫy công nghiệp (`ConveyorSlab`, `CogWheelMover`, `HydraulicPistonAnimator`, `SteamValve`, `LavaHazard`, `SpikeHazard`), cổng `FoundryGateController`, lối thông Cống Ngầm (`SewerInteract`), vật phẩm `PentagonGear_Level104`, quái (`CogScuttler`, `Enemy_Snail`, `Enemy_Serpent`, `Enemy_Oil`, `TimedLaserShooter`, `MeleeCharger`, `Elite1/2`) và **Boss 2 (`FinalBossAI` + `BossHealth` + `Level105EncounterManager`)**. |
| **`origin/D1Da`** *(`7573491`)* | **Khu Thượng Lưu & Dinh Thự (Act 3)** | Scene `RichDistrictMap.unity`, tileset 64×64 & Parallax 5 lớp (`UpperDistrict_ManorInterior`, `UpperDistrict_BossArena`), 4 quái chuẩn GDD (`ClockworkNoble1`, `ClockworkNoble2`, `CrazedServant`, `ButcherNobleElite`) + các nguyên mẫu mở rộng, **Boss Cuối `BaronVonTempoBossAI`** đủ 2 Phase (`TemporalProjectile`, `BossOrbitingGear`, `BossLaserBeam`, `BossFirePillar`, `TemporalStasisZone`), phần thưởng `MemoryFragmentItem` & `TemporalKeyItem`. |

> [!TIP]
> **Trạng thái Gộp nhánh & Chuẩn hóa (ĐÃ HOÀN TẤT — 0 Compile Errors, 0 Runtime Errors qua PlayMode test):**
> 1. **Thống nhất 1 `Player.prefab` & Hệ thống lõi:** Toàn bộ **11 scene** trong `EditorBuildSettings` (`MainMenu`, `Slum_Room_01`, `Slums_Combined`, `ElevatorShaft`, `Sewers_Combined`, `Level101`→`Level105`, `RichDistrictMap`) đều dùng chung `Player.prefab` (`PlayerController` + `PlayerHealth` + `PlayerClockEnergy` + `PlayerRelicSystem` + cầu nối `HealthSystem`) và `GameplayUI.prefab`. Giữ nguyên toàn bộ thông số di chuyển chuẩn của `main` (`moveSpeed=18`, `jumpForce=32`, `baseGravityScale=6.4`, `dashSpeed=38`, `dashCooldown=2.0s`).
> 2. **Đồng bộ chỉ số Boss, Quái & Vật phẩm chuẩn GDD:**
>    - `NhaMay`: `BossHealth.cs` & `FinalBossAI.cs` đã chuẩn hóa về **`1,800 HP`**, bổ sung **Phase 2 (<50% HP) lao chém bán tàng hình (CD 10s)**, sát thương `2 tim`, thưởng `380 mảnh` + Double Jump + Thẻ Tầng 3 + Mảnh Ký Ức #2; `EnemyHealth` của Nhà Máy được bọc `namespace TimeKnight.Factory` và cài `IDamageable`.
>    - `D1Da`: `EnemyData_BaronVonTempoBoss.asset` & `BaronVonTempoBossAI.cs` đã đồng bộ chuẩn **`3,200 HP`** (Phase 2 tại `1,600 HP`), thưởng `1,000 mảnh` + kích hoạt `EndingController` (Standard / True Ending); `HealthSystem` & `TimeFragmentSystem` nối thẳng vào `PlayerHealth` & `SlumWorldState`.
>    - `Sewers` & `Elevator`: Đã dựng mới `ElevatorShaft.unity` (thang máy 3 tầng, ống khói Wall-Jump tới công tắc nguồn) và `Sewers_Combined.unity` (bằng asset Cống Ngầm người dùng cung cấp: 4 loại quái + Boss phụ `Kẻ Nạo Vét` `900 HP` + hồ axit + 4 thùng nổi chìm + nắp cống mở 1 chiều về `Slum_Room_01`).
> 3. **Pixel Art Aseprite & New Input System 100%:** Đã tự vẽ & tích hợp **14 sprite pixel art Dark Clockpunk** trên Aseprite (`Assets/Sprites/Relics/`, `Elevator/`, `Sewers/`, chuẩn `64 PPU`, `Point`, `Uncompressed`); toàn bộ script Legacy `Input.` từ `NhaMay` (`Items.cs`, `NextLevelDoor.cs`, `SewerInteract.cs`, `GameManager.cs`, `BossAnimTester.cs`) đã chuyển sang Unity **New Input System**.

### 8.3. Lộ trình Hoàn thiện (Production Roadmap)

| Giai đoạn | Hạng mục chính | Trạng thái |
| :--- | :--- | :---: |
| **Giai đoạn 1 — Core & Khu Ổ Chuột (`main`)** | Hoàn thiện Player lõi, HUD, Inventory & Cường hóa Lv.1–10, Checkpoint, Quái & Boss 1 (*Golem Phế Thải*), Thương nhân Chợ Đen & 3 Cổ vật. | **Đã hoàn thành** |
| **Giai đoạn 2 — Khu Nhà Máy (`NhaMay`) & Khu Thượng Lưu (`D1Da`)** | Hợp nhất toàn bộ 5 màn `Level101–Level105` + `RichDistrictMap`, chuẩn hóa Layer `6–19`, Camera, `Player.prefab`, Boss 2 (`1,800 HP`) & Boss Cuối (`3,200 HP`). | **Đã hoàn thành** |
| **Giai đoạn 3 — Trục Thang Máy, Khu Cống Ngầm & Chiến đấu Đầy đủ** | Dựng mới `ElevatorShaft` & `Sewers_Combined` (+ Boss phụ *Kẻ Nạo Vét* `900 HP`), vẽ 14 sprite Aseprite, hoàn thiện *Wall Jump*, *IronBar*, *Double Jump*, *Pogo*, *Time Parry (2 mốc)*, *Time Overdrive (`Q`)*, 9 vật phẩm (5 Bị động + 4 Chủ động), Save JSON (3 slots) & 2 Ending (`EndingController`). | **Đã hoàn thành & Test 0 lỗi** |
| **Giai đoạn 4 — Cutscene, Âm thanh & Polish** | Tích hợp Cutscene mở đầu, 4 Cutscene Mảnh Ký Ức, trộn âm thanh BGM/SFX đầy đủ, cân bằng độ khó & đóng gói bản build phát hành. | **Sẵn sàng bước tiếp** |

---

## 9. Tài liệu Liên kết & Hình ảnh Minh họa

Toàn bộ tài liệu thiết kế chuyên sâu và bản vẽ bản đồ của dự án **TIME KNIGHT** được tổ chức đồng bộ trong kho lưu trữ dự án:

- 🗺️ **Bản đồ Phác thảo Tổng thể:** [map.png](file:///c:/Users/Admin/Time_Knight/map.png)
- 📐 **Tài liệu Thiết kế Map Chi tiết (Master Level Design):** [Tai_Lieu_Thiet_Ke_Map_Chi_Tiet.md](file:///c:/Users/Admin/Time_Knight/Tai_Lieu_Thiet_Ke_Map_Chi_Tiet.md)
- 🎨 **Art Bible & Bản đồ Concept:** [game_map_design_and_art_bible.md](file:///c:/Users/Admin/Time_Knight/game_map_design_and_art_bible.md)
- 🏚️ **Chi tiết Khu Ổ Chuột (The Slums):** [chi_tiet_khu_vuc_o_chuot.md](file:///c:/Users/Admin/Time_Knight/chi_tiet_khu_vuc_o_chuot.md)
- 🧪 **Chi tiết Khu Cống Ngầm (The Sewers):** [chi_tiet_khu_vuc_cong_ngam.md](file:///c:/Users/Admin/Time_Knight/chi_tiet_khu_vuc_cong_ngam.md)
- 🏭 **Chi tiết Khu Nhà Máy (The Foundry):** [chi_tiet_khu_vuc_nha_may.md](file:///c:/Users/Admin/Time_Knight/chi_tiet_khu_vuc_nha_may.md)
- ⚙️ **Hướng dẫn Thiết lập & Quy chuẩn Unity:** [PROJECT_SETUP_GUIDE.md](file:///c:/Users/Admin/Time_Knight/PROJECT_SETUP_GUIDE.md)
- ⚔️ **Thông số Kỹ thuật Nhân vật:** [thong_so_nhan_vat.md](file:///c:/Users/Admin/Time_Knight/thong_so_nhan_vat.md)
- 📄 **Bản Google Docs Gốc (Chỉ đọc / Đối chiếu):** [Vua2D_game — Google Tài liệu](https://docs.google.com/document/d/1t98-QOdWi6DhRTQvaM3o_RXdL_T_bYuwr8p1p-sRtCI/edit)
