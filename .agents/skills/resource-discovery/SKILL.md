---
name: resource-discovery
description: >-
  Use when a task in Time_Knight (or Unity 2D development) requires a skill,
  MCP plugin, Unity UPM package, or C# library that is not currently installed.
  Guides inventory checks, searching Agent Marketplace, skills.sh, Unity Package
  Manager, and OpenUPM, vetting trust and Unity 6 compatibility, and requesting
  user confirmation before installing.
---

# Resource Discovery — Skills, Plugins & Unity Libraries

Quy trình chuẩn để tận dụng tối đa tài nguyên có sẵn và tìm kiếm mở rộng an toàn khi thiếu.

## Step 1: Kiểm tra tài nguyên đang có (Reuse-First)

Trước khi tìm mới, luôn rà soát nhanh:
1. **Skills hiện có**: kiểm tra danh sách Available Skills (bao gồm `using-unity`, `configure-2d-pixel-perfect`, `pixel-art`, `pixelfx`, `pixel-art-sprites`, `layer-*`, `spritecook-*`, `ui-ux-pro-max`, `context7-mcp`, `find-skills`).
2. **MCP Servers hiện có**: `unity-mcp`, `context7_context7`, `aseprite-ai-artist`, `pixelengine`, `tiled-mcp-pro`, `gemini-api_gemini-api-docs`.
3. **Packages & Code trong dự án**:
   - Đọc `Packages/manifest.json` để xem các package Unity đã cài.
   - Nếu `unity-mcp` đang kết nối, có thể kiểm tra danh sách package thực tế qua `Unity_PackageManager_GetData`.
   - Kiểm tra `Assets/Scripts/` và `Assets/Plugins/` xem đã có helper hoặc thư viện cục bộ chưa.

Nếu tài nguyên sẵn có đã đáp ứng tốt -> dùng ngay, không cài thêm.

## Step 2: Tìm kiếm khi thiếu Skill hoặc Plugin

1. **Tìm Plugin / Skill trên Agent Marketplace**:
   - Gọi tool `search_marketplace` với 1–3 từ khóa ngắn (tên công cụ, viết tắt, chức năng).
   - Nếu có kết quả phù hợp và chưa cài, gợi ý cho người dùng kèm `<plugin-card catalog-id="..."></plugin-card>` (không tự cài).
2. **Tìm Skill trên Open Skills Ecosystem (`skills.sh`)**:
   - Đọc skill `find-skills` để bám quy chuẩn.
   - Chạy lệnh tìm kiếm:
     ```powershell
     npx skills find <keyword>
     ```
   - Hoặc tìm kiếm web trên `skills.sh` / GitHub để xem chi tiết repo nguồn.

## Step 3: Tìm kiếm khi thiếu Thư viện / Unity Package

1. **Unity Registry (Ưu tiên số 1)**:
   - Dùng `Unity_PackageManager_GetData` (nếu `unity-mcp` kết nối) hoặc `search_web` trên `docs.unity3d.com` để kiểm tra package chính chủ từ Unity.
2. **OpenUPM & GitHub UPM (Ưu tiên số 2)**:
   - Tìm kiếm qua `search_web` trên `openupm.com` hoặc GitHub với từ khóa `"unity" "<feature>" UPM Unity 6` (ví dụ: PrimeTween, UniTask, Feel, LDtk-to-Unity, v.v.).
3. **NuGet / C# thuần (Chỉ khi cần cho logic không phụ thuộc Unity)**:
   - Kiểm tra tương thích `.NET Standard 2.1` của Unity và xem có package UPM bọc sẵn (như NuGetForUnity) hay không.

## Step 4: Kiểm duyệt chất lượng & tương thích (Bắt buộc)

Trước khi đề xuất bất kỳ skill hay thư viện nào, phải xác minh:
- **Nguồn gốc & uy tín**: Official publisher (`unity-technologies`, `vercel-labs`, `anthropics`, Cysharp, v.v.) hoặc cộng đồng lớn.
- **Lượt dùng & bảo trì**:
  - Skill: ưu tiên `>= 1K installs`, repo `>= 100 stars`.
  - Unity Package / Library: cập nhật gần đây, ít issue nghiêm trọng, license rõ ràng (MIT / Apache-2.0 / Unity Companion).
- **Tương thích dự án `Time_Knight`**:
  - Hỗ trợ **Unity 6 (`6000.x`)** và **URP 2D (`17.x`)**.
  - Không xung đột với New Input System (`1.20.0`), Cinemachine (`6.6.0`), hoặc 2D Tilemap hiện tại.
- Nếu nguồn có độ phổ biến thấp (`< 100 installs` / `< 100 stars`) hoặc chưa xác nhận chạy tốt trên Unity 6 -> **cảnh báo rõ ràng**.

## Step 5: Trình bày & Chờ xác nhận trước khi cài

Tóm tắt tối đa 1–3 lựa chọn tốt nhất theo cấu trúc:
- **Tên & tác dụng**: Giải quyết đúng vấn đề gì.
- **Độ uy tín & tương thích**: Nguồn, số sao/installs, tương thích Unity 6 / URP 17.
- **Cách cài đặt**:
  - Skill global: `npx skills add <owner/repo@skill> -g -y`
  - Skill riêng dự án: `npx skills add <owner/repo@skill> -y`
  - Unity Package: qua `Unity_PackageManager_ExecuteAction` hoặc thêm vào `Packages/manifest.json`
  - Marketplace Plugin: hiển thị `<plugin-card>`

**Chỉ tiến hành cài đặt sau khi người dùng xác nhận.**

## Step 6: Hậu cài đặt (Nếu là thư viện cốt lõi mới)

Sau khi cài thành công một package/skill dùng lâu dài cho `Time_Knight`:
1. Kiểm tra compile sạch (dùng `Unity_GetConsoleLogs` nếu là Unity package).
2. Cập nhật bảng thư viện hoặc bản đồ định tuyến trong `GEMINI.md` của workspace để các phiên sau tự động biết và tái sử dụng.
