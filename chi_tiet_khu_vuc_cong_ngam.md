# THIẾT KẾ CHI TIẾT & BỐI CẢNH NGHỆ THUẬT: KHU CỐNG NGẦM (THE SUBTERRANEAN SEWERS)

> **Thể loại:** 2D Action-Platformer / Metroidvania Sidescroll  
> **Khu vực:** Khu vực ngầm phụ (Chạy viền quanh đáy toàn bộ bản đồ và bọc ngược lên mép trái thế giới)  
> **Chủ đề chính:** Nước thải hóa chất, sinh vật biến dị phát quang sinh học, đường ống gang rỉ sét & lối tắt ngầm phi tuyến tính  
> **Kết nối hình học (Theo bản phác thảo):**  
> - **Mạn trái:** Trục ống đứng leo lên **Nắp cống trái** sát hiên Nhà khởi đầu  
> - **Cửa cống Slum:** Cửa van kim loại nối từ góc dưới phải Khu Ổ Chuột  
> - **Khoang trung tâm:** Hồ axít mênh mông chứa bục thùng phuy chìm dần và đảo đá của Mini-Boss  
> - **Mạn phải:** Mương xả bùn nóng dẫn tới **Nắp cống ngầm mạn phải** dưới chân Nhà Máy  

---

## 1. BỐI CẢNH & KHÔNG KHÍ MÔI TRƯỜNG (ENVIRONMENTAL SETTING & MOOD)

### 1.1. Bối cảnh thế giới (World Lore)
Nằm sâu dưới hàng ngàn tấn phế liệu và gạch đá của Khu Ổ Chuột là **Hệ thống Cống Ngầm Cổ (The Ancient Under-Drainage)**. 
* Đây vốn là công trình thoát nước vĩ đại được xây dựng từ thời kỳ hoàng kim trước khi thành phố bị phân tầng giai cấp.
* Trải qua hàng thập kỷ hứng chịu nước thải hóa chất đậm đặc từ Nhà Máy luyện kim và rác thải sinh hoạt từ Khu Ổ Chuột xả xuống, nơi đây đã biến thành một hệ sinh thái đầm lầy công nghiệp độc hại.
* Nước cống chuyển sang màu xanh lục huỳnh quang bốc mùi lưu huỳnh và axit nồng nặc. Các loài sinh vật (chuột cống, muỗi độc, bọ hung, ốc sên) khi thích nghi với môi trường khắc nghiệt này đã hấp thụ phế liệu cơ khí (bánh răng, ống sắt) và chất độc để trở thành những sinh vật đột biến nguy hiểm.

### 1.2. Không khí nghệ thuật (Atmospheric Mood)
* **Cảm xúc mang lại:** Tù túng, ngột ngạt, ẩm thấp rùng rợn nhưng lại sở hữu vẻ đẹp ma mị của ánh sáng huỳnh quang xanh lục rực rỡ trong bóng đêm đặc quánh.
* **Sự tương phản với các vùng khác:**
  - Nếu *Khu Ổ Chuột* mang màu cam gỉ sắt khô ráp, *Nhà Máy* rực lửa đỏ thiêu đốt, thì *Cống Ngầm* là **màu xanh lục bảo huỳnh quang lạnh lẽo** (`Toxic Emerald`), nhơ nhớp và ẩm ướt tuyệt đối.

---

## 2. CHẤT LIỆU & ĐẶC TÍNH BỀ MẶT PLATFORMING SIDESCROLL (SURFACES & MATERIALS)

Trong một tựa game 2D side-scrolling platformer, mỗi chất liệu không chỉ đóng vai trò thẩm mỹ mà phải có **đặc tính vật lý rõ ràng** tác động trực tiếp đến khả năng di chuyển của nhân vật:

| Chất liệu bề mặt | Hình ảnh mô tả | Đặc tính cơ chế trong Game Platformer | Âm thanh va chạm (SFX) |
| :--- | :--- | :--- | :--- |
| **Gạch Đá Vòm Cổ Ẩm Ướt (Wet Ancient Masonry)** | Gạch khối xám xanh xếp so le, nứt nẻ, có nước rỉ từ các khe vữa. | **Mặt sàn chính (Solid Ground):** Độ ma sát tiêu chuẩn (`Friction = 1.0`). Tạo độ bám vững chắc cho các pha chạy đà và nhảy chuẩn xác. | Tiếng giày sắt nện xuống sàn ướt nhẹp: `Bộp... bộp...` kèm tiếng nước bắn nhẹ. |
| **Ống Gang Rỉ Sét (Rusted Cast-Iron Pipes)** | Ống gang nâu đen loang lổ vết rỉ màu cam cháy, có các vòng đai siết đinh tán lồi. | **Bề mặt Nhảy Bám Tường (Wall Jump / Slide):** Bề mặt dựng đứng phục vụ trượt tường. Do ẩm ướt, tốc độ trượt tường (`Wall Slide`) ở đây nhanh hơn 15% so với Nhà Máy, ma sát phát ra tia lửa yếu xen lẫn bọt nước. | Tiếng kim loại cọ xát rít lên đanh gọn: `Krrrk... xẹt...`. |
| **Rêu Độc Trơn Nhẫy (Toxic Algae Slime)** | Mảng rêu nhầy màu xanh thẫm phủ trên các mỏm đá vát nghiêng. | **Bề mặt trơn trượt (Low Friction):** Ma sát giảm mạnh (`Friction = 0.25`). Nhân vật khi tiếp đất sẽ bị trượt đà một đoạn ngắn, buộc người chơi phải canh cự ly dừng chuẩn. | Tiếng nhớt lép nhép trơn tuột: `Slurrrp...`. |
| **Thùng Phuy & Ván Gỗ Mục (Sinking Platforms)** | Thùng phuy rỉ sét móp méo và bè gỗ ghép trôi dập dềnh trên mặt nước axít. | **Bục nhảy chìm tạm thời (Temporary Sinking Platforms):** Khi nhân vật chạm chân lên, bục sẽ bắt đầu lún dần xuống trong 1.5 - 2 giây trước khi chìm hẳn vào axít, ép người chơi phải nhảy chuyền liên tục. | Tiếng gỗ ọp ẹp kẽo kẹt và tiếng nước ọc ọc: `Cót két... glub...`. |
| **Dây Xích & Ống Dây Leo (Chains & Hanging Roots)** | Dây xích sắt bọc rêu hoặc rễ cây đại thụ xuyên trần rủ xuống. | **Điểm đu bám & leo trèo (Climbable):** Cho phép người chơi leo dọc hoặc chuyền ngang qua các hố axít quá rộng không có bục đỡ. | Tiếng mắt xích kim loại lách cách va đập: `Clink... clank...`. |
| **Hồ Nước Axít Huỳnh Quang (Acid Hazard Volume)** | Vùng chất lỏng xanh lục neon gợn sóng, bọt khí nổ lách tách. | **Vùng nguy hiểm chết người (Hazard Volume):** Không bơi được! Tiếp xúc sẽ bị rút máu liên tục theo chu kỳ 0.5s và kích hoạt hiệu ứng nảy lùi (Knockback) về mỏm đá gần nhất. | Tiếng xèo xèo sôi sục và bỏng rát: `Tssss... sizzle...`. |

---

## 3. MÀU SẮC CHỦ ĐẠO & PHÂN CẤP THỊ GIÁC (COLOR PALETTE & READABILITY)

```
+-----------------------------------------------------------------------------------------------+
|                               BẢNG MÀU CHỦ ĐẠO KHU CỐNG NGẦM                                  |
|                                                                                               |
|   [ #06120D ]      [ #1A2E22 ]       [ #4A3B2C ]       [ #10B981 ]      [ #00FF66 ]           |
|  Đen bùn sâu     Đá ngầm ẩm rêu    Gang đúc rỉ sét    Lục bảo độc     Huỳnh quang rực sáng    |
| (Deep Sludge)    (Wet Moss Stone)   (Rusted Metal)    (Toxic Emerald)   (Neon Glow / Emissive) |
+-----------------------------------------------------------------------------------------------+
```

### 3.1. Phân bổ tỉ lệ màu sắc chiến lược (Quy tắc 60 - 25 - 15)
1. **Màu nền tảng (Base & Ambient) — 60% diện tích:**
   * Các tone lạnh và tối sẫm: Đen bùn sâu (`#06120D`), xanh rêu đá ẩm (`#1A2E22`), xám tro lòng cống (`#0E1C15`).
   * *Mục đích:* Làm chìm hậu cảnh, tạo cảm giác hun hút và tĩnh mịch.
2. **Màu kết cấu cơ khí & Rỉ sét (Structure & Contrast) — 25% diện tích:**
   * Nâu sắt gỉ hoen ố (`#4A3B2C`), đồng thau xỉn màu (`#6E5034`), vàng đất nung ngâm nước (`#80593D`).
   * *Mục đích:* Đánh dấu các vật thể nhân tạo (ống cống, van nước, thang leo, nắp cống) tương phản rõ rệt trên nền đá tự nhiên.
3. **Màu phát quang & Cảnh báo (Emissive & Hazards) — 15% diện tích:**
   * *Nước axít & bọt khí độc:* Xanh lục neon chói lòa (`#00FF66`), xanh lục bảo rực sáng (`#10B981`).
   * *Màu tương phản của kẻ địch:* 
     * Tím dị biến (`#6E44FF` trên bọ Goo Spitter).
     * Đỏ ngầu hung tợn (`#FF1E27` của mắt chuột Pipe Rat).
     * Vàng chanh thợ lặn (`#FACC15` của kính lặn Mini-Boss Sunken Dredger).

### 3.2. Thủ thuật nhận diện mép địa hình (Platform Edge Readability)
Trong game platformer nền tối, để người chơi không bị nhảy trượt do nhìn nhầm mép bục:
* Dọc theo toàn bộ mép trên của các khối đá và mặt trên của ống gang có thể đứng được, luôn vẽ một **đường viền sáng mỏng (Edge Highlight) màu xanh ngọc nhạt (`#A7F3D0` / `#6EE7B7`)** mô phỏng lớp rêu phát quang sinh học.
* Nhờ đường viền này, người chơi dù di chuyển với tốc độ cao trong bóng tối vẫn định vị chính xác 100% vị trí đặt chân.

---

## 4. CHI TIẾT BỐI CẢNH & PROPS MÔI TRƯỜNG (ENVIRONMENTAL PROPS & HAZARDS)

```
[ HỆ THỐNG PROPS & CHI TIẾT MÔI TRƯỜNG CỐNG NGẦM ]
├── 1. CHI TIẾT CƠ KHÍ & ĐƯỜNG ỐNG
│     ├── Ống cống vỡ phun cột nước thải xối xả (chướng ngại vật cản cú nhảy).
│     ├── Bánh đà van khóa nước bằng đồng thau có tay quay (cơ chế rút cạn nước hồ).
│     ├── Cửa van mắt cáo bằng xích sắt đan dày (cửa cơ học chặn đường).
│     └── Nắp cống tròn bằng gang đúc có then cài bên trong (các lối tắt shortcut).
│
├── 2. CHI TIẾT SINH HỌC & ĐỘT BIẾN
│     ├── Đám rêu phát quang sinh học thở phập phồng nhẹ nhàng trong đêm.
│     ├── Rễ cây đại thụ từ mặt đất đâm toác trần vòm đá rủ xuống tạo điểm leo.
│     ├── Các bọc trứng nhớt nhầy của muỗi Muckfly bám trên vòm cống.
│     └── Nấm mốc phát sáng nhỏ lấm tấm mọc dọc các bậc đá ẩm.
│
└── 3. BẪY & CẠM BẪY MÔI TRƯỜNG (ENVIRONMENTAL HAZARDS)
      ├── Giọt nước axít nhỏ theo nhịp 2 giây/lần từ thạch nhũ đá trên trần.
      ├── Ống xả áp suất khí ngầm xì luồng khí độc ngắt quãng màu xanh nhạt.
      └── Dòng chảy ngầm cuốn trôi: Các đoạn mương nước chảy xiết đẩy nhân vật trôi về phía bẫy chông sắt.
```

---

## 5. PHÂN TẦNG CHIỀU SÂU ĐỒ HỌA SIDESCROLL (PARALLAX 2D SYSTEM)

```
[ LỚP TIỀN CẢNH / FOREGROUND ] (Sorting Layer: Foreground, Order: +20)
  ├── Đường ống gang đen khổng lồ cắt xéo qua mép trên/dưới camera.
  ├── Rèm rêu ướt rủ lòng thòng và những vệt nước cống nhỏ giọt ngay sát ống kính.
  └── Tạo cảm giác camera đang lén lút nhìn trộm qua một góc hẹp trong lòng cống.
        │
[ LỚP GAMEPLAY / MAIN ACTION ] (Sorting Layer: Default, Order: 0)
  ├── 100% bục đá, ống trèo, bục thùng phuy, nước axít có Collider.
  ├── Đường viền rêu phát quang sắc nét, không bị che khuất.
  └── Nhân vật Time Knight, Quái vật (Pipe Rat, Muckfly, Dredger) và các hiệu ứng chém/tia lửa.
        │
[ LỚP HẬU CẢNH GẦN / BACKGROUND NEAR ] (Sorting Layer: BG_Near, Order: -10) - Parallax: 0.7
  ├── Các vòm cuốn đá cổ kính nứt nẻ, miệng ống cống nhánh xả nước chảy tràn vách.
  ├── Các van xích rỉ sét và rương kho báu ẩn sâu trong các hốc đá.
        │
[ LỚP HẬU CẢNH GIỮA / BACKGROUND MID ] (Sorting Layer: BG_Mid, Order: -20) - Parallax: 0.4
  ├── Mạng lưới đường ống đan xen chằng chịt trong bóng tối mờ ảo.
  ├── Đàn muỗi Muckfly bay phát sáng lơ lửng ở khoảng cách xa.
        │
[ LỚP HẬU CẢNH XA / BACKGROUND FAR ] (Sorting Layer: BG_Far, Order: -30) - Parallax: 0.15
  ├── Chiều sâu thăm thẳm tối đen của các đường hầm thoát nước ngầm vô tận.
  └── Màn sương khí độc xanh bảng lảng bao phủ toàn bộ đáy vực.
```

---

## 6. CÁC PHÂN KHU HÌNH HỌC THEO BẢN PHÁC THẢO (GEOMETRIC LAYOUT)

Bố cục không gian bám sát **100% bản vẽ tay phác thảo**:

1. **Trục Ống Đứng Mạn Trái (Western Vertical Climb):**
   * **Đặc điểm sidescroll:** Thiết kế hẹp ngang, cao vút thẳng đứng. Hai vách kim loại song song đo đạc chuẩn cự ly cho kỹ năng **Nhảy bám tường (Wall Jump)**.
   * **Cơ chế:** Dưới đáy leo lên, chém gãy chốt sắt để mở bung **Nắp cống trái** thông ra ngoài hiên Nhà khởi đầu (Tạo đường tắt lưu game vô giá).
2. **Cửa Cống Khu Ổ Chuột (Slum Gateway):**
   * Nằm ở góc dưới phải Slum. Cổng van sắt nặng kéo bằng ròng rọc xích, dòng thác nước thải xối ầm ầm từ trên đổ xuống cống ngầm.
3. **Khoang Trung Tâm Hồ Axít (Central Acid Cistern):**
   * Căn phòng lớn nhất trải dài dưới đáy. Đòi hỏi kỹ năng **Nhảy đôi (Double Jump)** để nhảy chuyền qua các bục thùng phuy chìm dần trên mặt hồ axít mênh mông.
   * Đảo đá ngầm ở trung tâm là đấu trường chạm trán **Mini-Boss Sunken Dredger** (Thợ lặn cổ cầm mỏ neo khổng lồ) để giành lấy **Mảnh Kim Đồng Hồ Cổ**.
4. **Mương Nước Đáy Chân Nhà Máy & Nắp Cống Phải (Eastern Outflow):**
   * Vùng tiếp giáp mạn phải dưới chân Nhà Máy. Nước ở đây nóng hơn, lẫn váng dầu máy cháy đen. Có đường leo lên **Nắp cống phải** thông vào tiền sảnh Nhà Máy.

---

## 7. HỆ SINH THÁI QUÁI VẬT CỐNG NGẦM (BESTIARY INTEGRATION)

Tất cả các loài quái vật đều đã có sprite tạo hình hoàn chỉnh trong thư mục dự án:

| Quái vật | Kích thước Sprite | Hành vi trong Màn chơi Sidescroll | Chiến thuật đối phó |
| :--- | :--- | :--- | :--- |
| **Pipe Rat (Chuột Ống Gang)** | 48x32 px | Nấp trong các ống cống hở, lao vụt ra cắn xé. Đầu bọc ống gang **miễn nhiễm sát thương trực diện từ phía trước**. | Nhảy qua đầu chém sau lưng hoặc dụ hắn đâm đầu vào tường rồi phản đòn. |
| **Muckfly (Ruồi Độc Huỳnh Quang)** | 32x32 px | Bay lượn zic-zac trên mặt nước axít. Bụng phát quang `#00FF66`. Khi bị chém chết, **phát nổ văng axit diện rộng**. | Bổ củi từ trên cao hoặc đánh tầm xa rồi lập tức Dash lướt né vụ nổ. |
| **Goo Spitter (Bọ Cánh Cứng Bắn Dịch)** | 48x48 px | Đứng trên các mỏm đá cao, bắn chùm cầu axit màu tím/xanh theo hình parabol rơi xuống sàn, tạo vũng độc tồn tại 4 giây. | Dùng Wall Jump tiếp cận thần tốc để triệt hạ trước khi hắn sạc đạn thứ 2. |
| **Cog Snail (Ốc Sên Bánh Răng)** | 40x32 px | Bò chậm dọc sàn và trần đá. Rút vào vỏ bánh răng khi bị đánh (giảm 80% sát thương). Tiết ra vệt nhớt làm chậm 50% tốc độ chạy. | Dùng đòn hất tung (Up-slash) lật ngửa vỏ ốc để chém vào phần bụng mềm. |
| **MINI-BOSS: Sunken Dredger** | 96x96 px | Thợ lặn cổ khổng lồ bọc đồng rêu phong. Quét mỏ neo 180 độ, quăng xích mỏ neo kéo thân mình bay theo, xả khói độc hình cầu. | Nhảy đôi né quét mỏ neo, chém dồn sát thương khi mỏ neo bị kẹt vào vách đá. |

---

## 8. HIỆU ỨNG VFX & SHADER ĐẶC TRƯNG TRONG UNITY

1. **Shader Nước Axít Sủi Bọt (Toxic Acid Water 2D Shader):**
   * Mặt nước có sóng dao động tự nhiên theo hàm sin.
   * Kênh Emission phát quang màu xanh lục huỳnh quang (`#00FF66`) kết hợp Post-Processing Bloom tạo viền sáng rực rỡ trong bóng tối.
2. **Particle System Giọt Nước Rơi (Water Dripping VFX):**
   * Các hạt nước rơi ngẫu nhiên từ vòm trần đá nện xuống sàn vỡ tan thành những tia nước li ti phát ra âm thanh tí tách.
3. **Particle System Màn Sương Độc Là Đà (Toxic Mist VFX):**
   * Các đám mây sương khói xanh nhạt trôi bồng bềnh cách mặt nước axít 0.5m, tạo cảm giác không khí nặng nề, ngột ngạt.
