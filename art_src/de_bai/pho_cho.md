# Đề bài: Phố chợ

Cho bước 6 (`docs/MILESTONE_6_PLAN.md` mục 7). Theo `docs/ART_UI_SPEC.md`: bảng màu mục 4, viền ngoài 1 px `#2A1A12`, sáng từ trên bên trái, nhìn chếch 3/4, không khử răng cưa, không điểm ảnh nửa trong suốt, không rắc chấm nhiễu, nền trong suốt. Làm đẹp nhất, ít đại trà nhất: phố huyện Bắc Bộ xưa, phải nhận ra ngay là Việt Nam.

**Cấm:** bạt sọc, sạp gỗ kiểu Tây, nhà châu Âu, đường đá cuội, mái xanh, đèn lồng kiểu Trung Quốc, chữ Hán, chữ viết đọc được, đồ nhựa, đồ điện. Không lấy hình của game khác làm mẫu.

Đáy ảnh luôn là mép dưới của nền vật. Mẫu nét đặt cạnh khi soát: `nha_ngoi_ba_gian.xong.png`, `quan_nuoc.xong.png`, `cho_lang.xong.png`, `anh_doan.png`.

## Lô 1: nhà và lều (làm trước)

| Tệp trong `game/art/` | Cỡ (px) | Vẽ gì |
|---|---|---|
| `nha_pho_xen.xong.png` | 80 × 64 | Nhà bà Xuyến, hàng xén: nhà ngói thấp, tường vôi vàng loang, cửa ván lùa mở rộng, bên trong treo dây kim chỉ, quạt nan, gương, túi hạt giống. Nền 64 × 48, mái đua 8 px mỗi bên, 16 px phía trên. Cửa ở cột ô thứ hai từ trái |
| `lo_ren.xong.png` | 80 × 64 | Lò rèn ông Bễ: mái ngói ám khói, một mặt bỏ trống, bễ thổi bằng gỗ hai ống đứng, lò than đỏ, đe trên khúc gỗ, dao cuốc treo thành hàng. Cùng khuôn |
| `nha_may_ao.xong.png` | 80 × 64 | Nhà may cô Thoa: nhà ngói, vải nhuộm chàm, nâu, nghệ phơi trên sào tre trước cửa, chum nhuộm. Cùng khuôn |
| `quan_rieu.xong.png` | 80 × 64 | Quán bún riêu: mái tranh trên cột tre, nồi đồng bốc khói, chõng tre bày bát, ghế thấp. Cùng khuôn |
| `nha_pho.xong.png`, `nha_pho_2.xong.png` | 80 × 64 | Hai nhà phố ở, cửa khép: một nhà giàn trầu trước cửa, một nhà gác xép có chấn song gỗ |
| `cong_cho.xong.png` | 64 × 48 | Cổng chợ: hai trụ gạch trát vôi, mái ngói nhỏ. Nền 48 × 16, ô giữa để trống cho người đi lọt |
| `leu_cho_trong.xong.png` | 64 × 48 | Lều chợ mái tranh thấp trên bốn cột tre, bỏ trống, chõng tre không. Nền 48 × 32 |
| `leu_cho_rau.xong.png`, `leu_cho_gom.xong.png`, `leu_cho_vai.xong.png`, `leu_cho_tre.xong.png` | 64 × 48 | Cùng cái lều, bày thúng mẹt rau quả; chum vại bát đĩa; vải xếp chồng, yếm khăn; nón lá, rổ rá, lồng tre |
| `sap_vang.png`, `sap_vang_rong.png` | 32 × 24 | Sạp không người bán: mẹt lá chuối trên hòn đá, hũ mật ong nút lá, nấm, bó lá thuốc, một ống tre bỏ tiền. Bản kia hết hàng, chỉ còn mẹt và ống tre |
| `gach_pho.png` | 64 × 16 | Bốn ô nền gạch phố 16 × 16 xếp ngang, dải Gạch sân, ít chi tiết, nối liền nhau được |

## Lô 2: năm người

Mỗi người hai tệp, khuôn y như `anh_doan.png` (96 × 128: 4 cột × 4 hàng khung 24 × 32; hàng: xuống, lên, trái, phải; cột 0 là đứng yên) và `anh_doan.di.png` (192 × 128: 8 cột một vòng bước). Công cụ sẵn có: `tools/hinh/dang_di.js`, `dang_di_doc.js`, `soat_dang_di.js`.

| Tệp | Là ai |
|---|---|
| `ba_xuyen.png`, `ba_xuyen.di.png` | Hàng xén, ngoài năm mươi, vấn khăn nhung đen, áo tứ thân nâu non, thắt lưng hoa lý, túi trầu bên hông |
| `ong_be.png`, `ong_be.di.png` | Thợ rèn, vai rộng, râu quai nón, khăn đỏ buộc trán, áo chàm cộc tay, tạp dề da |
| `co_thoa.png`, `co_thoa.di.png` | Thợ may, trẻ, tóc bỏ đuôi gà, yếm nghệ, áo cánh xanh lá non, thước vải vắt cổ |
| `ba_rieu.png`, `ba_rieu.di.png` | Hàng quà, tròn người, khăn mỏ quạ, áo nâu xắn tay, vai vắt khăn trắng |
| `ong_nhi.png`, `ong_nhi.di.png` | Người hát xẩm, gầy, râu bạc thưa, nón mê rách vành, áo the bạc màu, đeo đàn nhị sau lưng. Dáng đàng hoàng, không vẽ thảm thương |

Nét mặt khi mặc cả, `mat.<tên>.<nét>.png`, 64 × 64, vẽ từ ngực trở lên, nhìn hơi nghiêng, nền trong suốt. Chỉ `ba_xuyen`, `ong_be`, `co_thoa`; ba nét: `vui` (cười, còn dư), `nghi` (nhăn trán, tính nhẩm, gần sát), `doi` (dỗi, quay mặt). Ba nét phải khác nhau rõ khi nhìn nhanh, cả dáng vai và tay, không chỉ cái miệng.

Động tác, 48 × 96, khuôn như `dang.hat.png` (công cụ 24 × 24, hai cột, bốn hàng): `dang.ren.png` (búa đập đe, tia lửa), `dang.may.png` (kim và vải), `dang.keo_nhi.png` (kéo đàn nhị).

## Lô 3: mười hai món hàng lạ, bày trong nhà

`<tên>.xong.png`. Nền 16 × 16 một ô, ảnh rộng 16 cao tới 32; riêng `chieu_hoa` rộng 32 cao 16. Món nào cũng phải nhận ra được khi tô đen cả hình.

| Tên | Vẽ gì |
|---|---|
| `roi_nuoc` | Con rối nước sơn son, đứng trên bệ sóng nước |
| `tranh_ga` | Tranh in ván gỗ đàn gà, treo sào, giấy điệp |
| `tranh_ca` | Tranh in ván gỗ cá chép ngắm trăng |
| `den_keo_quan` | Đèn kéo quân sáu mặt, bóng người ngựa |
| `long_chim` | Lồng chim tre vòm tròn, treo cọc, có con chim nhỏ |
| `binh_men` | Bình gốm men lam vẽ cúc dây |
| `quat_giay` | Quạt giấy lớn xòe trên giá |
| `chuong_gio` | Chuông gió ống tre treo trên cọc nhỏ |
| `khay_tra` | Khay sơn mài, ấm đất và chén hạt mít trên đôn thấp |
| `chieu_hoa` | Chiếu cói in hoa đỏ |
| `trong_com` | Trống cơm trên giá |
| `trau_dat` | Con trâu đất nung có trẻ thổi sáo trên lưng |

Thêm: `mon.mat_ong.png` 16 × 16, hũ sành nhỏ nút lá, mật vàng chảy; `mon_an.bun_rieu.png` 16 × 16, bát bún riêu có gạch cua và hành; `dau.sap_vang.png` 16 × 16, hai vết chân ướt và một lá gói.

## Lô 4: bản đồ giấy và biển tên

- `bien_ten.pho_cho.png` 208 × 72: theo đề bài `bien_ten.md`, cùng khuôn với `bien_ten.doi_tre.png`. Mặt chữ để trống; hai bên là cổng chợ, nón lá, mẹt hàng.
- `ban_do_giay.png` 640 × 400: tờ giấy dó cũ, mép sờn, gấp tư, vẽ bằng mực nho loãng. La bàn hình cánh sen ở góc dưới trái, sông bên phải chảy từ trên xuống, đường cái nối các chỗ trống. Góc trên trái, trong khung (48, 28) 168 × 104, là Rừng già: mảng mực mờ, cây chồng lên nhau, không thấy lối. Màu giấy lấy dải Tre khô và Vữa, mực lấy dải Gỗ tối. Chừa trống năm khung dưới đây, vì hình từng vùng chồng lên đó.
- Năm hình vùng, 144 × 96, nền trong suốt, mực và màu nhạt, nhìn là biết vùng nào, không chữ:

| Tệp | Đặt ở (x, y) | Vẽ gì |
|---|---|---|
| `ban_do_giay.pho_cho.png` | (40, 160) | Phố nhà ngói, cổng chợ, cây gạo |
| `ban_do_giay.lang_cu.png` | (248, 160) | Cây đa, nhà tranh, đầm nước, ruộng |
| `ban_do_giay.doi_tre.png` | (248, 36) | Đồi, tre, suối |
| `ban_do_giay.bai_song.png` | (328, 280) | Bãi cát, con đò, bến |
| `ban_do_giay.dong_ben_song.png` | (472, 160) | Bờ bên kia, cánh đồng lớn |

## Nộp

- PNG trong `game/art/`, tập lệnh vẽ trong `art_src/nguon/pho_cho*.js`. Chỉ sửa hai thư mục đó. Commit riêng từng lô, xong lô nào đẩy lên lô đó.
- Tự soát từng hình: phóng to 6 lần đặt cạnh hình mẫu, đủ cỡ, đúng bảng màu, tô đen vẫn nhận ra. Chưa đẹp thì vẽ lại trước khi nộp.
