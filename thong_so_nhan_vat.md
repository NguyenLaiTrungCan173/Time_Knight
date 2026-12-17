# Thông Số Nhân Vật (`Player`) — Time_Knight

Tài liệu tổng hợp toàn bộ thông số **hiện tại** của nhân vật **Player** được trích xuất trực tiếp từ prefab, script, vật liệu vật lý và Animator Controller trong dự án.

**Nguồn tham chiếu trực tiếp:**
- [Player.prefab](file:///c:/Users/Admin/Time_Knight/Assets/Prefabs/Player.prefab)
- [PlayerController.cs](file:///c:/Users/Admin/Time_Knight/Assets/Scripts/Player/PlayerController.cs)
- [PlayerHealth.cs](file:///c:/Users/Admin/Time_Knight/Assets/Scripts/Player/PlayerHealth.cs)
- [PlayerClockEnergy.cs](file:///c:/Users/Admin/Time_Knight/Assets/Scripts/Player/PlayerClockEnergy.cs)
- [SlumPlayerHelper.cs](file:///c:/Users/Admin/Time_Knight/Assets/Scripts/Level/SlumPlayerHelper.cs)
- [SlumWorldState.cs](file:///c:/Users/Admin/Time_Knight/Assets/Scripts/Level/SlumWorldState.cs)
- [SitSpot.cs](file:///c:/Users/Admin/Time_Knight/Assets/Scripts/Level/SitSpot.cs)
- [InventoryUIController.cs](file:///c:/Users/Admin/Time_Knight/Assets/Scripts/UI/InventoryUIController.cs)
- [Player_NoFriction.physicsMaterial2D](file:///c:/Users/Admin/Time_Knight/Assets/Settings/Player_NoFriction.physicsMaterial2D)
- [PlayerAnimator.controller](file:///c:/Users/Admin/Time_Knight/Assets/Animations/Player/PlayerAnimator.controller)

---

## 1. Di chuyển & Nhảy (`PlayerController.cs` + `Player.prefab`)

| Nhóm | Thông số | Giá trị hiện tại | Mô tả |
| :--- | :--- | :---: | :--- |
| **Di chuyển ngang** | `moveSpeed` | `18` | Tốc độ di chuyển tối đa theo trục X (units/giây) |
| | `groundAcceleration` | `140` | Gia tốc tăng/giảm tốc khi đứng trên mặt đất |
| | `airAcceleration` | `90` | Gia tốc điều hướng khi đang ở trên không |
| **Nhảy (kiểu Celeste)** | `jumpForce` | `32` | Vận tốc dọc ban đầu khi nhảy (độ cao tối đa ~`8.28` units) |
| | `jumpCutMultiplier` | `0.5` | Nhân vào `velocity.y` khi nhả `Space` sớm lúc đang bay lên |
| | `jumpCooldownCounter` | `0.1` s | Thời gian khóa nội bộ trong `HandleJump()` tránh kích hoạt đúp |
| **Trọng lực & Trên không** | `baseGravityScale` | `6.4` | Trọng lực cơ bản của `Rigidbody2D` ($g \approx 62.78\text{ u/s}^2$) |
| | `fallGravityMultiplier` | `1.8` | Hệ số nhân trọng lực khi rơi (`velocity.y < 0`) → `gravityScale = 11.52` |
| | `apexGravityMultiplier` | `0.5` | Hệ số nhân trọng lực tại đỉnh nhảy → `gravityScale = 3.2` |
| | `apexVelocityThreshold` | `4` | Ngưỡng `|velocity.y| < 4` khi trên không để tính đỉnh nhảy |
| | `maxFallSpeed` | `40` | Vận tốc rơi tối đa (`velocity.y` kẹp ở `-40`) |
| **Hỗ trợ điều khiển** | `coyoteTime` | `0.12` s | Thời gian vẫn có thể nhảy sau khi vừa rời mép đất |
| | `jumpBufferTime` | `0.12` s | Thời gian nhớ thao tác bấm nhảy trước khi chạm đất |
| **Ground Check** | Phương thức chính | `BoxCollider2D` Contacts & `OverlapBox` | Kiểm tra tiếp xúc bề mặt góc `45°..135°` + hộp quét dưới chân cao `0.12` |
| | `groundCheck` (fallback) | `(0, 0.25, 0)` · `checkRadius = 0.4` | Điểm dự phòng nếu không có `BoxCollider2D` |
| | `groundLayer` | Layer `8` (`Ground `, bitmask `256`) | Layer mặt đất hợp lệ |

---

## 2. Lướt — Dash (`PlayerController.cs` + `Player.prefab`)

| Thông số | Giá trị hiện tại | Mô tả |
| :--- | :---: | :--- |
| `dashSpeed` | `38` | Vận tốc lướt ngang (trọng lực tạm đặt `0`, `vy = 0`) |
| `dashDuration` | `0.20` s | Thời lượng lướt (~`7.6` units); kết thúc giữ `45%` vận tốc ngang nếu không bị ngắt |
| `dashCooldown` | `2.0` s | Thời gian hồi giữa 2 lần lướt |
| `allowAirDash` | `true` | Cho phép lướt 1 lần trên không (`hasAirDash`), hồi lại khi chạm đất |
| `dashGrantsInvulnerability` | `false` | Mặc định tắt; bật để cấp `i-frame` suốt `dashDuration` (*Khăn Choàng Bóng Ma*) |
| Ngắt đòn đánh | Có | Cho phép hủy recovery của đòn tấn công để lướt ngay lập tức |
| **Dash VFX** | Burst + Afterimage Ghost | `dashGhostInterval = 0.038s`, `dashGhostLifetime = 0.22s`, chuyển sắc lam ngọc `(0.32, 0.92, 0.90, 0.72)` → `(0.10, 0.35, 0.65, 0)` |

---

## 3. Tấn công & Va chạm Cận chiến (`PlayerController.cs` + `Player.prefab`)

| Nhóm | Thông số | Giá trị hiện tại | Mô tả |
| :--- | :--- | :---: | :--- |
| **Nhịp đánh** | `attackDuration` | `0.32` s | Thời gian giữ `IsAttacking = true` (đứng đất sẽ khóa `vx = 0`) |
| | `attackCooldown` | `0.35` s | Thời gian hồi giữa 2 nhát chém |
| | `attackHitActiveDuration` | `0.18` s | Thời gian hitbox duy trì quét mục tiêu trong mỗi nhát chém |
| | `attackBufferTime` | `0.12` s | Bộ đệm nhớ phím đánh bấm sớm trước khi hết cooldown |
| **Đánh ngang** | `attackRange` | `3.2` | Tâm hộp đặt tại `pos + (facing × attackRange × 0.52, 2.1)` |
| | `attackBoxSize` | `(3.7, 3.8)` | Kích thước `OverlapBoxAll` phủ sát thân (xóa điểm mù) |
| | `attackHitRecoilSpeed` / `Duration` | `12` / `0.10` s | Lực đẩy lùi nhẹ về sau tối đa 1 lần/nhát chém ngang trúng mục tiêu |
| **Đánh lên (`UpAttack`)** | `upAttackOffset` | `(±0.8, 5.2)` | Vị trí tâm vùng chém lên tính từ chân Player (X lật theo hướng mặt) |
| | `upAttackBoxSize` | `(4.4, 4.6)` | Kích thước vùng quét chém lên khi giữ `W` hoặc `↑` |
| **Sát thương & Mục tiêu** | Sát thương quái (`IDamageable`) | `15` → `50 DMG` | Lấy động từ `SlumWorldState.GetBaseDamageForLevel(PlayerLevel)` |
| | Sát thương tường phá được | `1` hit / nhát chém | Gọi `DestructibleWall.TakeHit(1, transform.position)` |
| **VFX kiếm** | `swordSlashOffset` / `upSlashOffset` | `(0.25, 0.25)` / `(0.35, 3.0)` | Gắn `swordSlashVfxPrefab` & `hitSparkVfxPrefab` (`OneShotSpriteVFX`) |

---

## 4. Máu, Hồi máu & Sinh tồn (`PlayerHealth.cs` + `Player.prefab`)

| Nhóm | Thông số | Giá trị hiện tại | Mô tả |
| :--- | :--- | :---: | :--- |
| **Máu & Cấp độ** | `syncMaxHealthWithLevel` | `true` | Tự đồng bộ theo `SlumWorldState.PlayerLevel` (`100 HP` / 5 tim ở Lv.1 → `200 HP` / 10 tim ở Lv.10; `HpPerHeart = 20`) |
| | `fallbackMaxHealth` | `100` | Giá trị dự phòng nếu tắt đồng bộ cấp độ |
| **Bất tử & Knockback** | `invulnerabilityDuration` | `0.6` s | Giá trị serialized trên `Player.prefab` *(mặc định trường trong script là `1.0s`)* |
| | `knockbackHorizontal` / `Up` | `22` / `19` | Vận tốc bật lùi khỏi nguồn sát thương |
| | `knockbackLockDuration` | `0.30` s | Khóa ghi đè vận tốc ngang từ `PlayerController` khi đang bị đẩy lùi |
| **Hồi máu (Giữ `R`)** | `healKey` | `Key.R` | Giữ phím để tụ hồi máu |
| | `healHoldDuration` | `1.0` s | Thời gian cần giữ liên tục |
| | `healEnergyCost` | `4` mốc | Trừ từ `PlayerClockEnergy`; bị đánh giữa chừng sẽ **hủy hồi máu và vẫn mất 4 mốc** |
| | `healHeartsAmount` | `2` tim (`40 HP`) | Lượng máu hồi khi tụ xong |
| | `requireGroundedToHeal` | `true` | Chỉ tụ được khi đứng yên trên mặt đất, không ngồi ghế, không bị `HealBlock` |
| **Chuông Bảo Hộ** | `hasGuardianBell` | `false` | Khi bật: miễn 1 đòn chí mạng (reset tại Checkpoint), đẩy lùi quái bán kính `5.5`, tốc độ `16`, cấp `0.6s` i-frames |
| **Chết & Hồi sinh** | `postDeathAnimHold` / `fallback` | `0.25` s / `1.15` s | Chờ chạy hết clip `Death`, hiện `DeathScreenUIController`, hồi sinh đầy máu tại Checkpoint và gọi `NotifyCheckpointRested()` |
| | `respawnFadeDuration` | `0.4` s | Thời gian chuyển cảnh nếu Checkpoint nằm ở scene khác |
| **Hỗ trợ Debuff / Buff** | `ApplyHealBlock(t)` | Sẵn sàng | Khóa hồi máu `t` giây (VD: *Rắn cơ khí* `5s`) |
| | `SetDamageTakenMultiplier(m)` | Mặc định `1.0` | Nhân sát thương nhận vào (VD: *Đồng hồ đếm ngược* `×2`) |

---

## 5. Đồng Hồ Năng Lượng 12 Mốc (`PlayerClockEnergy.cs` + `Player.prefab`)

| Thông số | Giá trị hiện tại | Mô tả |
| :--- | :---: | :--- |
| `maxTicks` | `12` | Tổng số mốc trên mặt đồng hồ năng lượng |
| `baseGainPerHit` | `1` mốc | Hồi 1 mốc mỗi nhát chém trúng `EnemyHealth` (tối đa 1 lần/nhát chém) |
| `acceleratedGainPerHit` | `1.5` mốc | Hồi 1.5 mốc/đòn khi bật `hasAccelerationGear` (*Bánh Răng Gia Tốc*) |
| `hasAccelerationGear` | `false` | Trạng thái sở hữu vật phẩm bị động *Bánh Răng Gia Tốc* |
| `restoreFromWorldState` | `true` | Lưu và khôi phục xuyên scene qua `SlumWorldState.SavedClockTicks` |
| `startingTicks` | `0` | Năng lượng khởi đầu khi không khôi phục từ `SlumWorldState` |

---

## 6. Cường hóa 10 Cấp & Tiến trình (`SlumWorldState.cs`)

- **Giới hạn cấp độ:** Khởi đầu **`Lv.4`** → Hạ *Golem Phế Thải* mở **`Lv.7`** (và bật `HasWallJump = true`) → Hạ *Quái Vật Cơ Khí* mở **`Lv.10`** (và bật `HasDoubleJump = true`).
- **Điều kiện nâng cấp:** Bắt buộc đang ngồi tại Ghế Checkpoint (`SitSpot.IsPlayerAtCheckpoint == true`).

| Level | Chi phí (Mảnh) | Max HP (Tim) | Base DMG | Boss mở khóa |
| :---: | :---: | :---: | :---: | :--- |
| Lv.1 | `0` | `100 HP` (5 tim) | `15` | Khởi đầu |
| Lv.2 | `40` | `100 HP` (5 tim) | `18` | Khởi đầu |
| Lv.3 | `90` | `120 HP` (6 tim) | `21` | Khởi đầu |
| Lv.4 | `150` | `120 HP` (6 tim) | `25` | Khởi đầu |
| Lv.5 | `230` | `140 HP` (7 tim) | `29` | Hạ Boss 1 (*Golem Phế Thải*) |
| Lv.6 | `430` | `140 HP` (7 tim) | `33` | Hạ Boss 1 |
| Lv.7 | `550` | `160 HP` (8 tim) | `37` | Hạ Boss 1 |
| Lv.8 | `700` | `160 HP` (8 tim) | `41` | Hạ Boss 2 (*Quái Vật Cơ Khí*) |
| Lv.9 | `850` | `180 HP` (9 tim) | `45` | Hạ Boss 2 |
| Lv.10 | `1,000` | `200 HP` (10 tim) | `50` | Hạ Boss 2 |

---

## 7. Vật lý, Collider, Safe Point & Hiển thị (`Player.prefab` + `SlumPlayerHelper.cs`)

| Thành phần | Thuộc tính | Giá trị hiện tại |
| :--- | :--- | :--- |
| **GameObject** | `Layer` / `Tag` | Layer `9` (`Player `) · Tag `Untagged` |
| **Transform** | `LocalScale` | `(0.64, 0.64, 1)` (lật hướng bằng `±0.64` theo trục X) |
| **SpriteRenderer** | `Sorting Layer` / `Order` | `Player` (Layer index `6`) · `Order in Layer = 0` |
| | Kích thước sprite chuẩn | `1.71 × 2.35` |
| **Rigidbody2D** | `Body Type` / `Mass` | `Dynamic` · `Mass = 1` · `Linear Damping = 0` · `Angular Damping = 0.05` |
| | `Gravity Scale` / `Interpolate` / `Constraints` | `6.4` · `Interpolate (1)` · `Freeze Rotation Z (4)` |
| **BoxCollider2D** | `Offset` (Local / World) | Local `(-0.0625, 4.0625)` → World `~(-0.04, 2.60)` |
| | `Size` (Local / World) | Local `(2.96875, 7.3125)` → World `~(1.90, 4.68)` units |
| **PhysicsMaterial2D** | `Player_NoFriction` | `Friction = 0`, `Bounciness = 0` |
| **Safe Point (`SlumPlayerHelper`)** | Chu kỳ lưu `LastSafePosition` | `0.25` s khi `IsGrounded` và `|vy| <= 0.30`, không đứng trên `CollapsiblePlatform`, không có `HazardSpikes` trong bán kính `2.6` |

---

## 8. Animator (`PlayerAnimator.controller`)

- **12 Parameters hiện có:**
  - `Speed` (`Float`), `IsGrounded` (`Bool`), `Attack` (`Trigger`), `IsAttacking` (`Bool`), `UpAttack` (`Trigger`), `Dash` (`Trigger`), `IsDashing` (`Bool`), `IsSitting` (`Bool`), `IsHealing` (`Bool`), `Hurt` (`Trigger`), `Die` (`Trigger`), `IsDead` (`Bool`).
- **Các State chính & tốc độ clip:**
  - `Idle` (`1`), `Run` (`1`), `player_jump_Clip` (`1`), `Player_attack_new_Clip` (`Speed = 2`), `UpAttack` (`Speed = 2`), `Dash` (`Speed = 1.43`), `Heal` (`1`), `Hurt` (`1`), `Death` (`1`), `SitDown` (`1`), `SitIdle` (`1`).

---

## 9. Điều khiển Hiện tại (New Input System)

| Hành động | Phím / Chuột đang bắt trong code | Script xử lý |
| :--- | :--- | :--- |
| **Di chuyển trái / phải** | `A` / `D` hoặc `←` / `→` | `PlayerController.cs` |
| **Nhảy** | `Space` | `PlayerController.cs` |
| **Lướt (Dash)** | `Left Shift`, `K`, hoặc `Chuột phải` | `PlayerController.cs` |
| **Tấn công ngang** | `Chuột trái` hoặc `J` | `PlayerController.cs` |
| **Chém lên (`UpAttack`)** | Giữ `W` hoặc `↑` + phím tấn công | `PlayerController.cs` |
| **Chém xuống Pogo (`Down-Slash`)** | Giữ `S` hoặc `↓` + tấn công khi trên không | `PlayerController.cs` |
| **Rơi xuyên sàn One-Way** | Giữ `S` hoặc `↓` + `Space` | `PlayerController.cs` |
| **Trượt / Nhảy Tường & Bám Thanh Sắt** | Tự động khi áp tường (`HasWallJump`) / chạm `IronBar` | `PlayerController.cs` |
| **Nhảy Đôi (Double Jump)** | Nhấn `Space` trên không (`HasDoubleJump`) | `PlayerController.cs` |
| **Đỡ Đòn Thời Gian (Time Parry)** | `Chuột phải` hoặc `L` (tốn 2 mốc → đóng băng `0.4s`, đòn kế `200% DMG`) | `PlayerController.cs` / `PlayerHealth.cs` |
| **Quá Tải Thời Gian (Time Overdrive)** | `Q` (tốn 12 mốc → `12s`, `+60% DMG`, `-35% CD`) | `PlayerController.cs` |
| **Kích hoạt / Đổi Công cụ Chủ động** | `C` kích hoạt · `V` đổi công cụ (*Kim Giờ / Gương / Bom Axit / Đồng Hồ*) | `PlayerRelicSystem.cs` |
| **Hồi máu (tốn 4 mốc → 2 tim)** | Giữ `R` (`1.0s`) | `PlayerHealth.cs` |
| **Ngồi / Tương tác (Shop, Thang máy, Cửa)** | `F` hoặc `E` *(đứng dậy được bằng `A` / `D` / `Space`)* | `SitSpot.cs` / `BlackMarketShopNPC.cs` / `ElevatorController.cs` |
| **Mở Hành trang & Cường hóa** | `B`, `I`, hoặc `Tab` (`1` / `2` đổi tab, `Enter` nâng cấp) | `InventoryUIController.cs` / `CheckpointUpgradeUIController.cs` |
| **Tạm dừng / Đóng UI** | `Esc` | `PauseMenuController.cs` / `InventoryUIController.cs` |

---

## 10. Trạng thái Triển khai Các Cơ chế Mở rộng (Đã Hoàn thiện)

- **Di chuyển mở rộng (`PlayerController.cs`):** Đã tích hợp **Wall Slide / Wall Jump** (mở khóa sau Boss 1), **Double Jump** (mở khóa sau Boss 2), **Bám thanh sắt (`IronBar`)**, **Rơi xuyên sàn One-Way (`S+Space`)**, **Đẩy hơi nước (`ApplySteamPush`)** và giữ nguyên 100% thông số di chuyển chuẩn của `Player.prefab`.
- **Chiến đấu & Cổ vật (`PlayerController.cs` + `PlayerHealth.cs` + `PlayerRelicSystem.cs`):** Đã hoàn thiện **Down-Slash Pogo**, **Time Parry (2 mốc)**, **Time Overdrive (`Q` — 12 mốc)**, đủ **5 Cổ vật Bị động** (*Khớp Nối Kim Phút*, *Chuông Bảo Hộ*, *Bánh Răng Gia Tốc*, *Chim Cúc Cu*, *Khăn Choàng Bóng Ma*), **4 Công cụ Chủ động `[C]/[V]`** (*Kim Giờ*, *Gương Phản Chiếu*, *Bom Axit*, *Đồng Hồ Đếm Ngược*), cùng cầu nối `HealthSystem` tương thích chéo toàn bộ 11 scene.
