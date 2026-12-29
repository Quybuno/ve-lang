@AGENTS.md

## Điều phối model (chỉ dành cho Claude Code)
Áp dụng cho phiên chính, chạy bằng Sonnet. Subagent thì tự làm phần việc của mình, không ủy quyền tiếp.

- Việc cần suy nghĩ sâu (thiết kế kiến trúc, thay đổi luật chơi cốt lõi, tối ưu thuật toán, debug lỗi phức tạp không rõ nguyên nhân): bắt buộc giao subagent `architect` (Opus) phân tích và chốt phương án trước khi viết mã.
- Triển khai code theo kế hoạch đã chốt, refactor nhỏ, sửa UI hoặc text lặp lại: tự làm bằng Sonnet.
- Chạy test game, chạy bot thử nghiệm, kiểm tra log dài: bắt buộc giao subagent `game-tester` (Sonnet), để không làm bẩn context chính.
