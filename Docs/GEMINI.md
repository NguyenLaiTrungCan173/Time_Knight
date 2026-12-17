# Time_Knight — Project Rules & Tool Routing

Dự án **Time_Knight** là game 2D Pixel Art (phong cách Metroidvania / Hollow Knight) xây dựng trên **Unity 6 (`6000.6.0f1`)** và **URP 2D (`17.6.0`)**. Tham khảo chi tiết quy chuẩn tại `PROJECT_SETUP_GUIDE.md` và các tài liệu thiết kế map/nhân vật ở thư mục gốc.

## 1. Quy chuẩn kỹ thuật cốt lõi

- **Input**: Bắt buộc dùng **New Input System** (`UnityEngine.InputSystem` + `Assets/Settings/InputSystem_Actions.inputactions`). Không dùng `UnityEngine.Input` (`Input.GetKey`, `Input.GetAxis`) cũ.
- **Pixel Art & Tilemap**: Chuẩn `64×64` (`PPU = 64`, `Filter Mode = Point`, `Compression = None`), `1 tile = 1 Unity unit`, Pivot nhân vật `Bottom` / `Bottom Center`.
- **An toàn `.meta`**: Luôn di chuyển hoặc đổi tên asset qua Unity Editor hoặc MCP `Unity_ManageAsset` — không move/rename file trong `Assets/` trực tiếp bằng shell làm hỏng `.meta`.
- **Lưu ý Physics Layers**: Các layer `6–10` trong `ProjectSettings/TagManager.asset` hiện có khoảng trắng thừa ở cuối tên (`"Ground "`, `"Player "`, ...). Tránh hardcode `LayerMask.NameToLayer("Ground")` trước khi dọn khoảng trắng thừa; ưu tiên serialize `LayerMask` trong Inspector.

## 2. Thư viện & Unity Packages đã cài sẵn (Ưu tiên dùng trước)

Luôn kiểm tra `Packages/manifest.json` và tái sử dụng trước khi tự code từ đầu hoặc đề xuất cài mới:

| Nhu cầu | Package / Thư viện sẵn có |
| :--- | :--- |
| Camera follow, damping, confiner 2D | `com.unity.cinemachine` (`6.6.0`) |
| Điều khiển nhân vật / rebinding | `com.unity.inputsystem` (`1.20.0`) |
| Vẽ map, RuleTile, AnimatedTile | `com.unity.2d.tilemap` + `com.unity.2d.tilemap.extras` (`9.0.0`) |
| Import `.aseprite`, xương 2D, địa hình cong | `com.unity.2d.aseprite` (`6.0.0`), `2D Animation`, `2D SpriteShape` |
| Lighting 2D, shader, Pixel Perfect Camera | `com.unity.render-pipelines.universal` (`17.6.0`) |
| Cutscene / sequence | `com.unity.timeline` (`6.6.0`) |
| Giao diện HUD / Menu | `com.unity.ugui` (`2.6.0`) & `UIElements` |
| Kiểm thử tự động | `com.unity.test-framework` (`1.8.0`) |

## 3. Định tuyến Skills & MCP theo loại tác vụ

Ưu tiên kích hoạt đúng skill (đọc `SKILL.md`) và dùng MCP tool tương ứng trước khi làm thủ công:

- **Gameplay, Scene, Prefab, C# Script, UPM, Debug Unity**:
  - Skill: `using-unity` (luôn đọc trước cho tác vụ Unity)
  - MCP: `unity-mcp` (`Unity_ManageScene`, `Unity_ManageGameObject`, `Unity_ManageScript`, `Unity_ValidateScript`, `Unity_GetConsoleLogs`, `Unity_PackageManager_GetData` / `ExecuteAction`)
- **Pixel Perfect 2D Camera (mờ, giật, lệch pixel)**:
  - Skill: `configure-2d-pixel-perfect`
- **Vẽ / Chỉnh sửa Pixel Art, Sprite Sheet, Animation, Tileset**:
  - Skills: `pixel-art`, `pixel-art-sprites`, `layer-pixel-art`, `layer-sprite-animation`, `spritecook-*`
  - MCP: `aseprite-ai-artist`, `pixelengine`
- **Hiệu ứng Pixel VFX (lửa, chém, nổ, phép thuật, pickup)**:
  - Skill: `pixelfx`
- **Thiết kế / Chỉnh sửa Map Tiled**:
  - MCP: `tiled-mcp-pro`
- **Thiết kế UI/UX, HUD, Menu**:
  - Skill: `ui-ux-pro-max`
- **Thiếu Skill, Plugin hoặc Thư viện/Package Unity**:
  - Skill: `resource-discovery` (trong `.agents/skills/resource-discovery/SKILL.md`) kết hợp `find-skills` và `search_marketplace`.
  - Luôn kiểm tra độ uy tín & tương thích Unity 6 / URP 17, sau đó **hỏi xác nhận người dùng trước khi cài đặt**.
