# Hình cho phần kinh tế: lúa nếp và vật nuôi con

Tất cả trong `game/art/`. Mẫu nét: đặt cạnh hình cũ cùng loại, phải cùng một tay vẽ mà vẫn phân biệt được ngay.

| Tệp | Cỡ | Vẽ gì |
|---|---|---|
| `lua_nep.png` | 112×24 | Đúng khuôn `lua.png` (mở ra xem: bảy hình 16×24 từ mới gieo tới chín). Lúa nếp: thân cao mập hơn, lá rộng bản hơn, khi chín bông trĩu nặng, hạt tròn mẩy, màu vàng ngả mật (dải Thóc bậc tối hơn) |
| `mon.ma_nep.png` | 16×16 | Như `mon.ma_lua.png`: bó mạ, buộc lạt, khác lạt hoặc dáng để phân biệt |
| `mon.lua_nep_tuoi.png` | 64×16 | Đúng khuôn `mon.lua_tuoi.png` (bốn mức đống, 16×16 mỗi mức) |
| `mon.thoc_nep.png` | 64×16 | Đúng khuôn `mon.thoc.png` |
| `ga_con.png` | 16×16 | Gà con lông tơ vàng, đầu to, chân ngắn; mẫu `ga.png` |
| `vit_con.png` | 16×16 | Vịt con lông tơ vàng nâu, mỏ dẹt; mẫu `vit.png` |
| `heo_con.png` | 24×16 | Lợn ỉ con, bụng xệ, mõm ngắn; phần vẽ nhỏ hơn hẳn `heo.png`, đáy ảnh là chân |
| `trau_con.png` | 32×24 | Nghé: chân dài lóng ngóng, đầu to, chưa có sừng (chỉ hai u nhỏ); phần vẽ nhỏ hơn hẳn `trau.png`, đáy ảnh là chân |

Con vật chỉ một hình đứng, cùng hướng nhìn với hình con lớn. Chạy `dotnet test tests/VeLang.Tests --filter ArtTests` (dotnet.exe trong `C:\Program Files\dotnet`).
