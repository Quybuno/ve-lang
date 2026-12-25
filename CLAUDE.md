# Dự án: Về Làng (Godot 4)

## Tài liệu gốc bắt buộc đọc trước khi code
- Thiết kế game: @docs/GDD.md
- Quy chuẩn đồ họa & UI: @docs/ART_UI_SPEC.md
- Kế hoạch Mốc 1: @docs/MILESTONE_1_PLAN.md

## Nguyên tắc kỹ thuật (Luật sắt)
- Engine: Godot 4.8 bản .NET (ngôn ngữ: C# 14, .NET 10).
- Mốc hiện tại: Mốc 1 (Prototype dùng hình khối tạm, KHÔNG vẽ pixel art phức tạp).
- Kiến trúc bắt buộc: Tách cứng lõi mô phỏng thuần dữ liệu `src/VeLang.Core` (không gọi Godot) khỏi phần hiển thị `game/`. Bốn lớp data, core, persistence, presentation: xem mục 2 của `docs/MILESTONE_1_PLAN.md`.
- Đa làng / Thế giới mở: Đóng gói dữ liệu từng làng vào cấu trúc `VillageData` thay vì biến toàn cục.
- Data-driven: Mọi thông số công trình, cây trồng, vật nuôi đọc từ `game/data/**/*.json`.

## Quy ước làm việc
- Luôn đề xuất kế hoạch và cấu trúc file trước khi tạo hoặc sửa nhiều file.
- Sau mỗi tính năng hoàn thành, cập nhật trạng thái vào `docs/PROGRESS.md`.
- Tài liệu nghiên cứu, định hướng và luật (`CLAUDE.md`, `.gitignore`, `docs/`) chỉ sửa ở nhánh `main`, rồi gộp `main` vào `dev`. Nhánh `dev` và `feature/<tên>` chỉ để làm tính năng.
