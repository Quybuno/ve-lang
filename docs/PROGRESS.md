# Về Làng: PROGRESS

Trạng thái các đầu việc ở mục 5 của `MILESTONE_1_PLAN.md` và mục 6 của `MILESTONE_2_PLAN.md`. Cập nhật sau mỗi đầu việc.

| Đầu việc | Trạng thái | Ghi chú |
|---|---|---|
| T0. Khung dự án | Xong 25/12/2026 | Có kiểm thử giữ ranh giới bốn lớp (`LayerTests`); đã chạy cảnh trống bằng Godot 4.8 trên Linux, chế độ không màn hình |
| T1. Dữ liệu | Xong 25/12/2026 | `GameData.Load`, `DisplayData.Load`; kiểm thử sửa sai từng id trong các tệp luật (`DataTests`) |
| T2. Bản đồ và đi lại | Xong 25/12/2026 | `VillageMap`, `MovementSystem`; đã chạy game thật trên Linux và bấm phím thử (`MovementTests`) |
| T3. Đồng hồ và ngủ | Xong 26/12/2026 | `TimeSystem`, `Execute`, `Check`, `PeekInteract`, `DrainEvents`; HUD giờ, ngày, viền ô phím E, câu hỏi trước khi ngủ; đã chạy game thật trên Windows và bấm phím thử (`TimeTests`) |
| T4. Hàng và kho | Xong 26/12/2026 | `ActionSystem` cho phím E, `StorageSystem` cho mọi chỗ cộng trừ hàng, `GameStateJson`; đống hàng, cột hàng trên nền kho, bảng kho, hàng trên tay; kiểm thử kho, bấm bừa 20 ngày, lưu rồi nạp (`StorageTests`, `RandomPlayTests`, `SaveTests`); đã chạy game thật trên Windows, cả bấm chuột vào nút Ngủ và nút Thôi |
| T5. Ngô và gà | Xong 26/12/2026 | `FieldSystem`, `AnimalSystem`; ô ruộng ướt, cây lớn dần, gà đói đứng chờ trước chuồng, giữ E để làm tiếp (`FarmTests`); đã chạy game thật trên Windows |
| T6. Dựng và dời nhà | Xong 26/12/2026 | `BuildingSystem`, `Paths`; màn dựng nhà có bóng, nhãn, thanh công trình, vòng tầm kho, dời nhà bằng chuột hoặc phím (`BuildingTests`); đã chạy game thật trên Windows |
| T7. Dân làng về | Xong 26/12/2026 | `VillagerSystem`; hộ mới vào từ lối vào làng cùng xe trâu, đi theo lịch, ở trong nhà thì ẩn (`VillagerTests`); đã chạy game thật trên Windows |
| T8. Chở hàng | Xong 26/12/2026 | `HaulSystem` giữ chỗ hàng và chỗ trong kho; người chơi luôn được ưu tiên hơn việc chưa lấy hàng (`HaulTests`); đã chạy game thật trên Windows |
| T9. Lưu và nạp | Xong 26/12/2026 | `SaveFile` ghi an toàn và giữ bản trước đó, `StateCheck` kiểm bản lưu khớp dữ liệu game, `SaveSlot` lưu mỗi sáng và khi đóng cửa sổ, F10 chơi lại từ đầu (`SaveFileTests`); đã chạy game thật trên Windows, cả tệp hỏng và bản lưu mới hơn |
| T10. Bản chơi thử | Máy đã xong 26/12/2026, chờ người chơi thử | Tin dân về, cửa sổ sáng từ `gio_len_den`, dòng việc trước mắt, bản Windows không cần cài .NET. Kịch bản bấm phím đi trọn từ ván mới tới lúc Chú Kha về ở sáng ngày 5; đã chạy chính tệp `VeLang.exe`. Còn thiếu ý "người chưa biết game tự chơi được" |
| M2-T1. Nhiều vùng | Xong 26/12/2026 | `Region` giữ các hệ thống của một vùng, `TrangThaiVung` giữ trạng thái, `VillageStock` gộp kho cả làng; lối đi `loi_di`, bản lưu phiên bản 2 (`RegionTests`). Chạy cùng chuỗi lệnh thì trùng từng số với mã Mốc 1. Dữ liệu game chưa đổi: bản đồ bãi sông thật là việc của M2-T3; đã chạy game thật trên Windows với một vùng thử |
| M2-T2. Tay, túi, kho | Xong 26/12/2026 | `BagSystem`, lệnh `TakeGoods`, `SelectItem`; gieo tốn hạt; `ChoicePanel` là bảng chọn dùng chung, `BagBar` là thanh túi (`BagTests`). Kiểm thử luật giờ chạy trên bộ dữ liệu riêng `tests/VeLang.Tests/TestWorld`, để cân số trong `game/data` không làm sai kiểm thử; đã chạy game thật trên Windows |
| M2-T3. Trời, đất, cây | Xong 26/12/2026 | `CalendarSystem`, `ResourceSystem`, `AccessSystem` (xét còn đường đi, dùng chung với đặt nhà); hai bản đồ thật `lang_cu`, `bai_song`; lúa, đậu nành, đất sét; mưa trên màn hình ở `WeatherView` (`WeatherTests`, `GameContentTests`); đã chạy game thật trên Windows |
| M2-T4. Nền nhà hoang | Xong 26/12/2026 | `RuinSystem`, `Ruin`, tiến độ ở khóa `nen_hoang` của vùng; ba nền trong `lang_cu` (`RuinTests`). Đã chạy game thật trên Windows |
| M2-T5. Thuyền buôn | Xong 26/12/2026 | `TradeSystem`, ngày ghé trong `CalendarSystem`, giá trong `thuyen.json`; tiền ở khóa `xu` của ván chơi; bảng mua bán ở `TradeMenu` (`TradeTests`); đã chạy game thật trên Windows |
| M2-T6. Công trình cấp 1 và cấp làng | Xong 26/12/2026 | `DryingSystem`, `LevelSystem`, điều kiện trong `cap_lang.json`; giếng tưới ba ô một lần; bảng kho hiện mọi kho, màn dựng nhà ghi công dụng và điều kiện mở (`DryingTests`, `WellTests`, `LevelTests`); đã chạy game thật trên Windows |
| M2-T7. Người làng | Xong 26/12/2026 | `HelpSystem`, `TalkSystem`, khung trò chuyện `TalkMenu`; bà Tơ ở sẵn, Chú Kha dựng nhà buổi sáng, Cô Mây trông gà; đồ cũ đã đưa ở khóa `do_cu_da_trao` (`PeopleTests`); đã chạy game thật trên Windows |
| M2-T8. Hình thật | Đang làm: chỗ cắm hình và lô thử nét xong 26/12/2026; cả hai vùng đã có hình, trong đó 58 hình là hình tạm, xem mục "Hình tạm" | `Pictures` tìm hình trong `res://art`, `StandingView` vẽ nhà, cây, người theo thứ tự chân để mái che người đứng sau, `WorldView` ghép mép nền, `Landmark` gom cụm ô thành một cây đa, `Icons` cho các bảng dùng chung hình món hàng (`ArtTests`). Đã chạy game thật trên Windows với đủ hình |
| M2-T9. Tiếng | Đã vào `dev` 26/12/2026, chờ người chơi thử nghe | `SoundPlayer` phát theo `data/tieng.json`, tệp ở `game/audio`, nguồn và giấy phép từng tệp ở `game/audio/NGUON.md`; Esc mở bảng âm lượng (`SoundTests`). Tiếng động CC0, nhạc tự soạn bằng `tools/tieng`. Đã chạy game thật trên Linux và Windows, đo được tiếng khi mua bán, lên cấp, tìm được đồ cũ; âm lượng chỉnh bằng Esc và giữ sau khi mở lại |
| M2-T10. Cân số và bản chơi thử | Máy đã xong 26/12/2026, chờ người chơi thử | `AutoPlayer` chơi trọn 14 ngày trên dữ liệu thật trong vài giây, `PlaythroughTests` giữ nhịp. Nhờ đó sửa được: kho nhỏ 300, phím Q đặt hàng xuống, nền hoang sâu dần, bà Tơ đáp lễ, giá đậu. Bản có hình và tiếng đã xuất, giải nén và mở thử trên Windows từ ván mới; sửa được lỗi dân làng nháy mặt mỗi khi qua một ô |

## Hình tạm

Bản 26/12/2026. Trong `game/art` có 63 hình: 5 hình nét chuẩn đã duyệt và **58 hình tạm**, để game chơi được trong lúc chờ hình cuối. 48 hình vẽ bằng mã, 10 hình từ PixelLab rồi chỉnh màu. Hình cuối làm theo `ART_WORKFLOW.md`, thay từng tệp một, không phải chờ đủ bộ.

**PixelLab còn 20 lượt** trong 40 lượt dùng thử. Riêng lô 1 trong `art_src/de_bai/` đã ước tính 17 lượt, nên gần như không còn lượt để vẽ lại.

| Hình | Số hình | Vẽ bằng | Vẽ lại? | Đề bài | Vì sao |
|---|---|---|---|---|---|
| `kho_nho.xong`, `kho_thoc.xong`, `chuong_ga.xong` | 3 | mã | Cần | Có | Dùng chung một mái với nhà tranh |
| `cay_da`, `luy_tre`, `gieng.xong` | 3 | PixelLab | Cần | Có | Khác kích thước đề bài |
| `ruong`, `song` | 2 | PixelLab | Cần | Có | Góc bo tròn, đề bài cần kín góc. `song` đã sửa riêng hai góc ở cầu bến |
| `ba_to`, `chu_kha`, `co_may` | 3 | PixelLab | Cần | Có | Mặt Chú Kha và dáng đi ngang còn vụng |
| `ga` | 1 | mã | Cần | Có | Quá đơn giản |
| `kho_chung.xong` | 1 | mã | Cần | Chưa | Dùng chung một mái với nhà tranh |
| `xe_trau`, `thuyen` | 2 | mã | Cần | Chưa | Hai thứ mang khách tới làng mà vẽ sơ sài |
| `ngo`, `lua`, `dau_nanh`, `co_tranh` | 4 | mã | Cần | Chưa | Nhìn cả ngày, phải phân biệt được từng loại |
| `lop.*` | 7 | mã | Cần | Chưa | Nền hoang hiện thành ô vuông cứng cạnh |
| `nha_nguoi_choi.xong`, `nha_ba_to.xong` | 2 | PixelLab | Soát trước | Có | Đúng kích thước, chưa so màu với đề bài. Đạt thì giữ |
| `nha_tranh.nen`, `.khung`; `kho_thoc.nen`, `.khung`; `kho_chung.nen`, `.khung`, `.mai`; `chuong_ga.nen`; `san_phoi.nen`; `gieng.nen` | 10 | mã | Để sau | Chưa | Mỗi hình chỉ hiện một đêm |
| `bai_cat`, `ruong_nuoc`, `ruong_uot`, `bo_dat_set`, `san_phoi.xong` | 5 | mã | Để sau | Chưa | Tạm được |
| `mon.*` | 15 | mã | Giữ | - | Đọc rõ ở cỡ 16 × 16 |

Cộng: 26 hình cần vẽ lại (12 đã có đề bài), 2 hình soát trước, 15 để sau, 15 giữ. Thay hình nào thì xóa hình đó khỏi bảng. Hình kho mới về thì hàng tự chuyển vào khung ghi trong đề bài, không phải sửa mã.

Các hình tạm dựng lại được bằng `node tools/hinh/ve.js --ghi-de`. Lệnh này **ghi đè cả hình đã vẽ lại**, nên có hình cuối đầu tiên rồi thì không chạy nữa.

## Lệnh

Cần .NET SDK 10 và Godot 4.8 bản .NET. Chạy từ thư mục gốc của repo:

```bash
dotnet build VeLang.sln
```

```bash
dotnet test tests/VeLang.Tests
```

Xuất bản Windows vào `xuat/VeLang` (thư mục không đưa lên GitHub). Cần cài khuôn xuất bản: trong Godot chọn Editor, Manage Export Templates. Muốn gửi cho người khác thì nén cả thư mục, không gửi riêng tệp `.exe`:

```bash
godot --headless --path game --export-release Windows
```

## Làm tiếp từ đâu

- T0 tới T10 đã vào `main`. Cổng sang Mốc 2 còn chờ người chơi thử 20 phút, cách ghi lại ở T10 của kế hoạch.
- Kế hoạch Mốc 2: `MILESTONE_2_PLAN.md`. Làm liên tục trên `dev`, song song với việc chờ chơi thử. Các đầu việc vẽ hình chờ chủ dự án duyệt lượt vẽ.
- Nhánh: `main` giữ tài liệu, định hướng và luật (quy ước ghi ở `AGENTS.md`), và nhận mã đã soát luật từ `dev` qua PR; `dev` gom các đầu việc đã xong; mỗi đầu việc một nhánh `feature/<tên>`; `deploy` để phát hành, chưa tạo.
- Bố cục làng cũ xếp lại theo phương án A ngày 26/12/2026, đã vào `dev`; tọa độ ở mục 3 của `ART_UI_SPEC.md`. Xếp lại nữa thì chạy `PlaythroughTests`, vì quãng đường đi bộ làm lệch nhịp. Bản lưu không còn hợp bản đồ thì game cất riêng thành `.hong` và mở ván mới. Đã chạy game thật trên Linux, chưa mở trên Windows.
- Định hướng rút từ Stardew Valley đã được duyệt ngày 26/12/2026 và ghi vào `GDD.md`. Cùng ngày, Mốc 1 đổi bốn số: kho 200 lên 500, mỗi bụi cỏ tranh 5 rơm còn 2, ngô cho thêm 2 rơm, ngô chín sau 2 đêm thay vì 4.
- Đã chạy game trên Linux (T2) và Windows 11 (T3, T4). Trên Windows, nếu `dotnet` báo không có SDK dù đã cài thì bản x86 đang đứng trước trong PATH; đưa `C:\Program Files\dotnet\` lên trước `C:\Program Files (x86)\dotnet\`.
- Đổi cấu trúc bản lưu thì tăng `phien_ban` và thêm một bậc nâng vào `Upgrades` của `GameStateJson`. Thêm trạng thái mới thì thêm phần kiểm vào `StateCheck`.
- Trạng thái của một vùng nằm ở `TrangThaiVung`, của cả ván nằm ở `GameState`. Hệ thống nào chỉ lo một vùng thì tạo trong `Region`.
- Thêm khóa mới vào JSON thì sửa cả `game/data` lẫn `TestWorld/data`. Khối JSON trong `MILESTONE_1_PLAN.md` là dữ liệu lúc xong Mốc 1, không sửa theo nữa.
- Bản lưu phiên bản 2 còn thêm khóa cho tới khi Mốc 2 phát hành; mỗi khóa mới phải có giá trị mặc định trong bậc nâng `MoveIntoRegions`.
- Việc phải hỏi người chơi trước (ngủ, lấy hàng) khai trong `RuleIds.AskingActions`: phần hình mở bảng, rồi gửi lệnh riêng.
- Lời của dân làng: id và điều kiện nằm trong `dan_lang/*.json`, chữ nằm trong `chu/vi.json` ở khóa `noi.<người>.<câu>`; chuyện của đồ cũ ở `chuyen.<món>`. Thiếu chữ thì game báo lỗi ngay khi nạp.
- Chỉnh số trong `game/data` xong thì chạy `PlaythroughTests` trước. Báo sai thì trong lời báo có luôn nhật ký 14 ngày, đọc là biết lệch ở ngày nào.
- M2-T8: tên tệp và kích thước hình ghi ở mục 7 của kế hoạch; hình nào cần vẽ lại xem mục "Hình tạm" ở trên.
- Chỉnh tiếng: to nhỏ (`am`, tính bằng dB), giờ phát và khoảng lặng nằm trong `data/tieng.json`. Thay một tiếng thì thả tệp `.ogg` cùng tên vào `game/audio` và sửa dòng của nó trong `NGUON.md`. Thiếu tệp thì chỗ đó im lặng.
- `GameContentTests` giữ ý đồ của số liệu thật, ví dụ rơm của căn nhà đầu phải có đủ từ cỏ tranh. Cân số mà kiểm thử này báo sai thì xem lại mục 3 của kế hoạch trước khi sửa kiểm thử.
- Thêm việc cho phím E: một dòng trong `ActionsAt` và một nhánh trong `Finish` của `ActionSystem`. Hàng sinh ra, chuyển chỗ hay tiêu thụ đều phải qua `StorageSystem`. Mỗi đầu việc thêm hàng mới thì khai vào `Expect` của `RandomPlayTests`.
- Công trình đang dựng chưa làm kho, chuồng hay chỗ ngủ được: hỏi `CongTrinh.IsFinished`, hoặc tìm qua `VillageMap.BuildingAtDoor`.
- Khi người chơi cất hàng, kho chừa chỗ cho hàng đang trên vai dân làng, không chừa cho chuyến mới đang đi lấy.
- Bản lưu hỏng được cất thành tệp đuôi `.hong` cạnh bản lưu, không bị xóa.
- Ba MCP đã cài: PixelLab, SpriteAI để vẽ, Godot để dựng cảnh và chạy game. Hai MCP vẽ để dành cho Mốc 2, vì Mốc 1 chỉ dùng ô màu.
