# Về Làng: phát hành bản mới

Bạn bè cài game một lần bằng ứng dụng itch, từ đó có bản mới là ứng dụng tự tải phần thay đổi. Không gửi tệp `.zip` nữa.

## Bản mới ra như thế nào

`dev` được gộp vào `main` là GitHub tự làm hết, khoảng mười phút, theo `.github/workflows/phat-hanh.yml`:

1. Chạy mọi kiểm thử.
2. Xuất bản Windows.
3. Mở thử game trên máy Windows thật của GitHub.
4. Đẩy lên itch.io, kênh `windows`.

Hỏng ở bước nào thì dừng ở đó, người chơi vẫn dùng bản cũ. Chỉ sửa tài liệu thì không ra bản mới. Muốn ra bản ngay thì vào [trang Phát hành](https://github.com/Quybuno/ve-lang/actions/workflows/phat-hanh.yml), bấm **Run workflow**, chọn `main`.

Chưa cài itch.io thì vẫn đóng gói, tệp nằm trong mục Artifacts của mỗi lần chạy, giữ 14 ngày.

## Cài một lần, chủ dự án tự làm

1. Tạo tài khoản ở [itch.io/register](https://itch.io/register), rồi tạo trang game ở [itch.io/game/new](https://itch.io/game/new):
   - **Kind of project**: Downloadable.
   - **Pricing**: No payments.
   - **Uploads**: để trống, GitHub sẽ đẩy tệp lên.
   - **Visibility**: tự chọn, xem mục dưới. Để Draft lúc này cũng được.
2. Lấy khóa ở [itch.io/user/settings/api-keys](https://itch.io/user/settings/api-keys), bấm **Generate new API key**.
3. Đặt khóa vào repo ở [trang thêm secret](https://github.com/Quybuno/ve-lang/settings/secrets/actions/new): tên `BUTLER_API_KEY`, giá trị là khóa vừa lấy. Không dán khóa vào chat hay vào tệp nào trong repo.
4. Đặt tên trang ở [trang thêm biến](https://github.com/Quybuno/ve-lang/settings/variables/actions/new): tên `ITCH_GAME`, giá trị lấy từ địa chỉ trang game, viết thường. Ví dụ trang `https://cuong.itch.io/ve-lang` thì ghi `cuong/ve-lang`.
5. Vào [trang Phát hành](https://github.com/Quybuno/ve-lang/actions/workflows/phat-hanh.yml) bấm **Run workflow** để đẩy bản đầu tiên.

Lộ khóa thì vào lại trang ở bước 2 thu hồi, tạo khóa mới rồi thay ở bước 3.

## Ai xem được trang game

| Visibility | Ai vào được | Hợp khi |
|---|---|---|
| Draft | Chỉ mình bạn | Đang cài, chưa cho ai chơi |
| Restricted | Người có mã tải (Download key) bạn gửi | Chỉ cho bạn bè chơi thử |
| Public | Mọi người | Đã sẵn sàng khoe |

Chơi thử với bạn bè thì dùng Restricted. Mã tải phải là loại nhận vào tài khoản được, vì ứng dụng itch chỉ tải game thuộc về tài khoản của người chơi.

## Gửi cho bạn bè

> 1. Cài ứng dụng itch: https://itch.io/app, đăng nhập (chưa có tài khoản thì tạo).
> 2. Mở đường dẫn mình gửi, nhận game vào tài khoản.
> 3. Trong ứng dụng itch, tìm Về Làng rồi bấm Install. Từ lần sau cứ mở game từ ứng dụng.

- Tải thẳng từ trang web cũng chơi được, nhưng bản đó không tự cập nhật.
- Bản lưu nằm ở `%APPDATA%\Godot\app_userdata\Về Làng`, ngoài thư mục game, nên cập nhật không mất làng.

## Chơi trên trình duyệt

Chưa được. Tài liệu Godot 4.8 ghi [dự án C# chưa xuất ra web được](https://docs.godotengine.org/en/4.8/tutorials/export/exporting_for_web.html).

## Nâng bản Godot

Sửa `GODOT`, hai mã SHA512 (lấy từ `SHA512-SUMS.txt` ở trang tải của bản đó) trong `phat-hanh.yml`, cùng `game/VeLang.csproj`.
