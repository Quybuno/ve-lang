# Dự án: Về Làng (Godot 4)

Luật chung cho mọi công cụ viết mã trong dự án, gồm Claude Code và Antigravity. Chỉ sửa luật ở file này; `CLAUDE.md` chỉ trỏ tới đây.

## Tài liệu gốc bắt buộc đọc trước khi code
- Thiết kế game: @docs/GDD.md
- Quy chuẩn đồ họa & UI: @docs/ART_UI_SPEC.md
- Kế hoạch Mốc 1: @docs/MILESTONE_1_PLAN.md

Nếu chưa thấy nội dung ba file trên trong ngữ cảnh thì phải tự mở ra đọc. Đang làm tới đâu: `docs/PROGRESS.md`. Vì sao có định hướng này: `docs/STARDEW_RESEARCH.md`.

## Phân vai
- Claude Code: engine, gồm mọi mã, JSON, kiểm thử và chỗ cắm hình. Không vẽ hình mới.
- Gemini, Antigravity và Claude: đồ họa, bố cục, nhân vật. Gemini phác mẫu, Antigravity vẽ hình cuối và xếp bố cục, Claude viết đề bài, chỉnh và soát hình.
- Phiên nào làm đồ họa thì phải đọc `docs/ART_WORKFLOW.md` trước, và chỉ sửa `game/art/` và `art_src/`.

## Nguyên tắc kỹ thuật (Luật sắt)
- Engine: Godot 4.8 bản .NET (ngôn ngữ: C# 14, .NET 10).
- Mốc hiện tại: Mốc 6, thế giới mở (`docs/MILESTONE_6_PLAN.md`). Chủ dự án chọn làm bước 1 tới 5 ngày 29/12/2026 và bảo làm tiếp ngày 30/12/2026, hiểu là bước 6; mỗi bước một bản chơi thử; bước 7 và 8 chưa chọn thì không làm. Mốc 4 và ba đợt đã làm của Mốc 5 vẫn chờ chủ dự án nghiệm thu.
- Kiến trúc bắt buộc: Tách cứng lõi mô phỏng thuần dữ liệu `src/VeLang.Core` (không gọi Godot) khỏi phần hiển thị `game/`. Bốn lớp data, core, persistence, presentation: xem mục 2 của `docs/MILESTONE_1_PLAN.md`.
- Đa làng / Thế giới mở: Đóng gói dữ liệu từng làng vào cấu trúc `VillageData` thay vì biến toàn cục.
- Data-driven: Mọi thông số công trình, cây trồng, vật nuôi đọc từ `game/data/**/*.json`.

## Quy ước làm việc
- Luôn đề xuất kế hoạch và cấu trúc file trước khi tạo hoặc sửa nhiều file.
- Sau mỗi tính năng hoàn thành, cập nhật trạng thái vào `docs/PROGRESS.md`.
- Tài liệu nghiên cứu, định hướng và luật (`AGENTS.md`, `CLAUDE.md`, `.gitignore`, `docs/`) chỉ sửa ở nhánh `main`, rồi gộp `main` vào `dev`. Nhánh `dev` và `feature/<tên>` chỉ để làm tính năng, nhánh `art/<tên>` chỉ để làm hình.
- Không commit `.mcp.json` và `.agents/mcp_config.json`, vì cả hai chứa khóa truy cập.

## Dựng hình và cảnh 2D pixel
- Cần dựng nhân vật, bản đồ, bố cục màn hình thì dùng ba MCP đã cài: PixelLab và SpriteAI để vẽ, Godot để dựng cảnh và chạy game. Hình phải theo `docs/ART_UI_SPEC.md`.
- PixelLab và SpriteAI trừ lượt vẽ của chủ dự án, nên báo giá trước khi vẽ.
- Thiếu hình nào thì game tự vẽ ô màu ở chỗ đó, nên hình được thêm dần từng cái.
