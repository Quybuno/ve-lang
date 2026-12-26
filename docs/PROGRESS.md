# Về Làng: PROGRESS

Trạng thái các đầu việc ở mục 5 của `MILESTONE_1_PLAN.md`, mục 6 của `MILESTONE_2_PLAN.md` và mục 5 của `MILESTONE_3_PLAN.md`. Cập nhật sau mỗi đầu việc.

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
| M2-T8. Hình thật | Đang làm: chỗ cắm hình và lô thử nét xong 26/12/2026; cả hai vùng đã có hình, đã sửa tay hết các hình yếu và xem trong game chạy thật, xem mục "Hình tạm"; chờ người chơi thử góp ý | `Pictures` tìm hình trong `res://art`, `StandingView` vẽ nhà, cây, người theo thứ tự chân để mái che người đứng sau, `WorldView` ghép mép nền, `Landmark` gom cụm ô thành một cây đa, `Icons` cho các bảng dùng chung hình món hàng (`ArtTests`). Đã chạy game thật trên Windows với đủ hình |
| M2-T9. Tiếng | Đã vào `dev` 26/12/2026, chờ người chơi thử nghe | `SoundPlayer` phát theo `data/tieng.json`, tệp ở `game/audio`, nguồn và giấy phép từng tệp ở `game/audio/NGUON.md`; Esc mở bảng âm lượng (`SoundTests`). Tiếng động CC0, nhạc tự soạn bằng `tools/tieng`. Đã chạy game thật trên Linux và Windows, đo được tiếng khi mua bán, lên cấp, tìm được đồ cũ; âm lượng chỉnh bằng Esc và giữ sau khi mở lại |
| M2-T10. Cân số và bản chơi thử | Máy đã xong 26/12/2026, chờ người chơi thử | `AutoPlayer` chơi trọn 14 ngày trên dữ liệu thật trong vài giây, `PlaythroughTests` giữ nhịp: ngày nào cũng có điều mới, Cô Mây về ngày 6, hết ngày 14 dư khoảng 515 xu. Thêm 20 kiểu máy chơi khác nhau (`PersonaTests`), số đo trước và sau khi sửa ở mục 3 của kế hoạch. Nhờ đó sửa được: kho nhỏ 300, phím Q đặt hàng xuống, nền hoang sâu dần, bà Tơ đáp lễ, giá đậu. Bản có hình và tiếng đã xuất, giải nén và mở thử trên Windows từ ván mới; sửa được lỗi dân làng nháy mặt mỗi khi qua một ô |
| Bản cùng chơi thử | Đã vào `dev` 26/12/2026. Bản đầu đã chạy trên Windows, bản mới chưa | 20 người chơi máy tự cuốc, gieo, tưới, gặt, chặt cây, dọn nền, dựng nhà và mua bán. `CompanionPlans` chọn việc, `CompanionSystem` làm việc đó qua lớp `Hands` dùng chung với người chơi (`CompanionTests`); `CompanionLook`, `CompanionTags`, `CompanionLog` lo màu áo, tên, nhật ký. Chia năm nhóm, mỗi nhóm một nhà và một thửa ruộng ở xóm phía nam |
| M3-T0. Nhà tranh một đêm | Xong 26/12/2026 | `nha_tranh` còn hai hình `nen`, `xong`; bản lưu cũ có số đêm nhiều hơn thì kéo về. Bà Tơ ra tận cửa đón hộ mới, hai người nói một câu (`don_nguoi_moi`, `giay_don_nguoi`, chữ ở khóa `don.*`, `dap.*`, bản lưu 7), nhà có người thì lên khói bếp. Đống ngoài tầm kho báo "Xa kho, dân không gánh tới"; đặt kho thì tô sáng đống trong tầm (`WelcomeTests`, `HaulTests`). Sửa lỗi người chơi máy báo kẹt khi đống hàng cùng món bị người khác lấy trước mà ô đó còn món khác (`CompanionTests`) |
| M3-T1. Bản lưu 3 và công cụ | Xong 26/12/2026 | Công cụ ở `cong_cu.json`, việc nào cần gì ghi ở `can_cong_cu`; `ToolBox` trả lời ai có gì. Chú Kha tặng cần câu, Cô Mây tặng giỏ, đều hai ngày sau khi về (`tang`, lệnh `TakeTool`). Khác kế hoạch một điểm: bản lưu 3 chỉ thêm `cong_cu`, `cau_ca`, `so_lan_cau`, `ngay_ve`; khóa của các việc chưa làm sẽ vào bậc nâng sau, cùng lúc với mã dùng tới chúng (`FishingTests`, `SaveTests`) |
| M3-T2. Câu cá | Xong 26/12/2026, chưa có hình thật | `FishingSystem`, bốn loài trong `ca.json`; con nào cắn và chờ bao lâu suy từ ngày, vùng, ô, số lần thả qua `Dice`. Cần, dây, phao vẽ bằng nét ở `StandingView` (`FishingTests`). Đã xem trong game thật trên Linux |
| M3-T3. Cua, ốc | Xong 26/12/2026, chưa có hình thật | Tài nguyên có `moc_lai.phan`: mỗi sáng chỉ 4 trên 10 chỗ có con, `ResourceSystem.EmptySpots` chọn chỗ. 20 người chơi máy cũng câu cá, bắt cua ốc. Đã xem trong game thật trên Linux. Đo bằng `AutoPlayer` kiểu người mới, mỗi ngày câu tối đa 10 con: 14 ngày từ 93 lên 138 phút; ngày 11 tới 14 từ 1 tới 3 phút lên khoảng 8 phút. Còn ngắn: ngày 6 (4,4 phút), ngày 7 (6,0 phút). Hết ngày 14 dư 575 xu, trước là 515 |
| M3-T4. Việc vặt và tối tụ họp | Xong 26/12/2026 | `ChoreSystem`: việc vặt (`viec_vat`) đổi lượt mỗi 20 giây, có việc thật thì bỏ ngay ở tâm ô kế tiếp; không lưu gì thêm vì chỗ đứng suy từ ngày và giờ. Tối 17:00 tới 20:00 cả làng ra quanh `diem_nghi` (`tu_hop`), bong bóng ở `VillagerTalk`, câu nói ở khóa `tan_gau.*`; ngày mưa theo `lich_mua`. Khác kế hoạch một điểm: chưa có công trình nào mang `tu_hop` nên chưa đọc khóa đó, làm cùng quán nước. `ChoreTests` giữ ba điều: rảnh không đứng yên quá 30 giây, chở hàng không chậm quá 10 phần trăm, tổng hàng không đổi. Đã xem trong game thật trên Linux. Máy chơi 14 ngày mất 143 phút, còn dư 605 xu |
| M3-T5. Gánh hàng | Xong 26/12/2026 | Một chuyến ghé tối đa ba đống cùng món, cách nhau trong 6 ô đường đi, giữ chỗ hết từ lúc nhận việc (`ViecCho.GheThem`, bản lưu 4). Lúa tươi có đích là ô ít hàng nhất trên sân phơi, mỗi ô vừa một gánh. Trên ván máy chơi 14 ngày, chuyến gánh trung bình 8.0 trên 10, không tính trứng (`PlaythroughTests`). |
| M3-T6. Biển gỗ, mức giữ lại, bảng số thu gọn | Xong 26/12/2026 | Mức để dành ở `giu_lai` trong `can_bang.json` (ngô 10), chỉnh bằng nút trừ, cộng hoặc phím trái, phải trong bảng lấy hàng, lệnh `SetKeep`, bản lưu 5; thuyền chỉ mua phần dư (`VillageStock.Spare`). Biển gỗ trên mái kho đầu tiên treo tối đa ba món thiếu nhiều nhất (`WantedGoods`), đủ hàng thì cất. Công trình vừa xem không ghi vào bản lưu. Đứng cách kho quá 4 ô thì bảng kho chỉ còn tên và chỗ đã dùng. Đã xem trong game thật trên Linux; biển còn vẽ bằng ô màu |
| M3-T7. Thân thiết mức đầu, gà | Xong 26/12/2026 | `FriendshipSystem`, lệnh `GiveGift`: ôm món gì trên tay thì tặng được món đó, mỗi người mỗi ngày một món. Số ở `than_thiet` trong `can_bang.json`: món thích 3 điểm, món khác 1, mức 1 cần 3 điểm, mức 2 cần 9. Mức 1 mở một chuyện và người đó cất tiếng chào khi người chơi lại gần; mức 2 thêm một chuyện và hai chậu hoa trước nhà. Cô Mây ở gần chuồng gà thì có thêm một chuyện (`thich_gan`). Gà ăn rồi thì kiếm ăn quanh sân tới 17:00, mưa thì vào chuồng (`AnimalSystem.PlaceOf`, không lưu); bấm E để vuốt ve, lần đầu thì chọn một trong bảy tên gợi ý, chưa gõ tên riêng được. Bản lưu 6. Khác tài liệu ba điểm: ghi `ngay_tang` trong `than_thiet` thay cho khóa `da_tang`; bà Tơ tạm thích ốc và cua, vì hoa sen, nước chè, bánh chưng chưa có trong game; chú Kha mới chỉ có gỗ (`FriendshipTests`). Đã xem trong game thật trên Linux |
| M3-T8. Hình và tiếng đợt một | Xong 26/12/2026, đã xem trong game chạy thật trên Linux; tiếng mới chỉ đo, chưa ai nghe | Vẽ bằng mã trong `tools/hinh/moc3.js`, không dùng lượt PixelLab: bốn loài cá, cua, ốc, chỗ cua, chỗ ốc, cần câu, phao, biển gỗ, chậu hoa, ghế đẩu, và công cụ trên tay cho từng việc (`dang.<việc>.png`, hai hình giơ lên và bổ xuống, bốn hướng). `WorkMotion.SwingOf` và `StandingView.DrawTool` đặt công cụ vào tay người chơi, dân làng và người chơi máy; giờ nghỉ và tối dân ngồi ghế (`Pose.Seated`). Tiếng quăng câu, cá cắn, kéo cá, bắt cua ốc có tệp riêng; đẽo gỗ, quét sân, rải thóc, dựng nhà thì đứng gần mới nghe thấy (khóa `dang.` trong `tieng.json`) (`ArtTests`, `SoundTests`, `ChoreTests`) |
| M3-T9. Đo lại đợt một | Xong 26/12/2026, đã đo lại sau khi gộp M3-T0 | Có M3-T0: chú Kha về sáng ngày 2, cô Mây và làng cấp 2 ngày 6, cổng làng xong ngày 11, 14 ngày khoảng 169 phút, ngày ngắn nhất 8,8 phút, còn dư 240 xu (cây bưởi giống lên 55 xu để giữ dưới mức 250). Số đo trước đó: `AutoPlayer` câu cá, bắt cua ốc, tặng quà, mua đồ làm đẹp. 14 ngày khoảng 166 phút, ngày nào cũng có điều mới, còn dư 245 xu (trước là 605). Ngày 6 được 7,9 phút, các ngày 7 tới 14 đều trên 10 phút; `PlaythroughTests` giữ mức 250 xu và 7,5 phút. Chỗ tiêu xu mới, giá đều là `[tạm]`: thuyền bán cây bưởi giống 50 xu, tre 20 xu một đoạn rào, chum 30 xu, gói chè 12 xu (`thuyen.json`, mua theo `lo_rieng`). Trồng, đặt là có ngay: `cay_buoi` gần nhà thì bà Tơ có chuyện mới, `hang_rao_tre` gần nhà thì chú Kha có chuyện mới, `chum_nuoc` tưới được như giếng nhưng tầm 3 ô, chè là quà bà Tơ thích. Cô Mây tặng giỏ sau một ngày thay vì hai, để ngày 7 có việc. Bảng mua bán đưa hàng thuyền bán lên trước. Thanh công trình có mười ô, phím 0 chọn ô thứ mười |
| M3-T10. Mùa hạ | Xong 26/12/2026, đã xem trong game thật trên Linux; tiếng ve chưa ai nghe | `cac_mua` trong `thoi_tiet.json` quyết định có những mùa nào, `CalendarSystem.Season` suy từ ngày nên bản lưu không thêm gì. Sang mùa thì cây non trái mùa trả hạt vào túi, cây chín nằm chờ gặt (`FieldSystem.ChangeSeason`). Rau muống cắt xong mọc lại (`moc_lai_sau`), dưa hấu sáu đêm; lúa ghi hai vụ, vụ thu chờ có mùa thu. Thuyền chỉ bán hạt còn kịp chín, chuyến cuối mùa bán sẵn hạt mùa sau (`IsSeedOnSale`), có bán ngô cho gà. Cá mè, tôm sông, cá quả. Lời thoại và tiếng có điều kiện `trong_mua`. Màu cỏ, tán lá đổi theo bảng 4.1 bằng `SeasonColors`, đã ghi sẵn cả bốn mùa; tre giữ màu vì bảng 4.2 ghi dùng chung. Hình cây và cá mới vẽ bằng `tools/hinh/moc3.js`, tiếng ve dựng bằng `tools/tieng/ve.js`. Máy chơi 28 ngày: ngày hạ nào cũng từ 9,7 phút, không có hai ngày liền thiếu điều mới (`SeasonTests`, `SummerPlaythroughTests`) |
| M3-T11. Hộ làm ruộng | Xong 26/12/2026, đã xem trong game thật trên Linux | Bác Điền (`bac_dien`, tên và lịch là `[đề xuất]`) về khi có kho thóc và một căn nhà trống. Buổi `lam_ruong` do `FarmhandSystem` lo: tưới từng ô cây cạn, gặt cây chín, không gieo, bỏ qua ô người chơi đang làm; hết việc ruộng thì gánh hàng. Hai giây một ô (`giay_lam_ruong`), không được thêm ô nhờ giếng. Không lưu thêm gì nên bản lưu cũ vẫn mở được. Nhiều người cùng chờ một căn nhà thì `ve_khi.thu_tu` nhỏ hơn về trước, để cô Mây vẫn về đúng nhịp. Hình bác ghép bằng mã trong `tools/hinh/moc3.js`. Máy chơi 28 ngày: chú Kha ngày 2, cô Mây ngày 6, bác Điền ngày 12; ngày hạ ngắn nhất 9,8 phút (`FarmhandTests`, `SummerPlaythroughTests`) |
| M3-T12. Tạo nhân vật | Xong 26/12/2026, đã xem trong game thật trên Linux | Mở ván mới là hiện màn chọn (`LookPanel`), sau này mở lại từ bảng cài đặt (Esc). Các lựa chọn nằm trong `dang_nguoi.json`; tên và dáng lưu ở `nhan_vat`, bản lưu lên số 8, bản cũ giữ dáng cũ. Luật chỉ có lệnh `ChangeLook`, không đổi gì trong cách chơi. 16 hình `nguoi_choi.<kiểu tóc>.<gương mặt>[.non].png` ghép bằng mã trong `tools/hinh/moc3.js`, màu tóc và màu áo game tự đổi (`PlayerLook`). Khung trái chưa có chân dung riêng, đang phóng to hình đi lại `[đề xuất]`. |
| M3-T13. Sang thăm làng nhau | Xong 26/12/2026, đã đi trọn một vòng trong game thật trên Linux (sang chơi, để quà, về, mở quà); hộp chọn tệp của Windows chưa ai bấm | Esc có hai nút: gửi làng mình, mở tệp bạn gửi; kéo tệp thả vào cửa sổ cũng được. Tệp `.velang` (`VillageFile`) chứa cả làng hoặc một gói quà. Khách tới bến đò lúc 08:00 (`sang_tham` trong `can_bang.json`, `[đề xuất]`), chỉ đi lại, trò chuyện, để quà ở cửa nhà bạn và lên đò về: `Simulation.VisitTo` từ chối mọi lệnh khác, làng bạn là bản sao không lưu lại. Quà lấy từ kho làng mình, nhiều nhất 5 đơn vị một gói `[đề xuất]`, thành một tệp gửi lại cho bạn; mỗi gói mở được một lần, đúng làng mới mở được. Bản lưu lên số 9 (`ma_lang`, `qua_da_mo`). Tệp hỏng được thử hơn 300 kiểu, đều báo rõ và không đụng tới làng mình. Bản cùng chơi thử không có phần này. |
| M3-T14. Bản demo | Đã đóng gói 26/12/2026 từ `14f569e`, chờ chủ dự án mở thử trên Windows | Một bản Windows, chưa đăng ở đâu. Theo lời chủ dự án, tờ hướng dẫn là `README.md` ở nhánh `main`: cách mở, phím, sang chơi làng bạn, gửi góp ý. Bản xuất cùng mã cho Linux chạy được cả ván mới lẫn bản lưu cũ; máy chơi thử đi trọn 28 ngày xuân và hạ không kẹt (`SummerPlaythroughTests`). Trước khi xuất phải có sẵn thư mục `xuat/VeLang`. |

## Hình tạm

Bản 26/12/2026, tối. `game/art` có 104 hình. Không còn hình tạm nào chờ sửa; hình nào trông lạc trong game thì sửa theo góp ý của người chơi.

| Hình | Số hình | Trạng thái |
|---|---|---|
| `nha_tranh.xong`, `cay_go`, `co`, `duong_dat`, `nguoi_choi` | 5 | Nét chuẩn. `nguoi_choi` đã sửa dáng đi ngang |
| `ba_to`, `chu_kha`, `co_may` | 3 | Đã sửa tay: nón lá, khăn vắt vai, dáng đi ngang |
| `kho_nho.xong`, `kho_thoc.xong`, `kho_chung.xong`, `chuong_ga.xong` | 4 | Đã sửa tay: mỗi nơi một kiểu mái |
| `ga`, `xe_trau`, `thuyen`, `ngo`, `dau_nanh`, `co_tranh` | 6 | Đã sửa tay |
| `lop.*` | 7 | Đã sửa tay: mép lởm chởm, cỏ mọc len vào |
| `cong_lang.*`, `mon.gach`, `mon.ngoi` | 5 | Vẽ tay |
| `lua`, `mon.*` khác | 16 | Giữ, đọc rõ ở cỡ thật |
| `nha_nguoi_choi.xong`, `nha_ba_to.xong`, `gieng.xong`, `cay_da`, `luy_tre`, `ruong`, `song` | 7 | Đã soát theo đề bài, giữ. Chỗ khác kích thước hoặc bo góc không gây lỗi khi ghép vào game |
| `nha_tranh.nen`, `.khung`; `kho_thoc.nen`, `.khung`; `kho_chung.nen`, `.khung`, `.mai`; `chuong_ga.nen`; `san_phoi.nen`; `gieng.nen` | 10 | Đã sửa tay: mỗi nơi có vật liệu, cột kê, rui mè riêng |
| `ruong_nuoc`, `ruong_uot`, `bo_dat_set`, `san_phoi.xong` | 4 | Đã sửa tay |
| `bai_cat` | 1 | Đã xem trong game, giữ |
| Hình của Mốc 3: cá, cua, ốc, đồ câu, biển gỗ, công cụ trên tay, đồ mua của thuyền | 36 | Vẽ bằng mã, xong |

PixelLab còn 20 lượt. Đề bài trong `art_src/de_bai/` vẫn dùng được khi muốn Antigravity vẽ bản đẹp hơn. Hình kho mới vẽ theo đề bài thì hàng tự chuyển vào khung ghi trong đó, không phải sửa mã.

**Không chạy `node tools/hinh/ve.js --ghi-de` nữa:** lệnh này ghi đè mọi hình đã sửa tay bằng bản cũ.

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

Bản cùng chơi thử có 20 người chơi máy, lưu ở tệp riêng `cung_choi.json`. Chạy thẳng từ Godot thì thêm `-- --cung-choi`, xuất ra Windows thì dùng khuôn riêng:

```bash
godot --headless --path game --export-release "Windows cung choi"
```

## Làm tiếp từ đâu

- Người chơi máy chỉ có trong bản cùng chơi thử, không phải dân làng và không thuộc nội dung game trong `GDD.md`. Bản này dùng bản đồ riêng ở `game/data_cung_choi`, đè lên `game/data`, nên sửa bản đồ `lang_cu` thì xem lại cả hai. Chỉnh họ ở `data/ban_choi.json`: `chua_lai` là phần để lại cho người chơi, `giay_lam` là mỗi việc mất mấy giây, `du_dinh` là thứ tự công trình họ dựng, `nhom` là chỗ ở và ruộng, `thich` là việc mỗi người hay chọn. Nhật ký nằm ở `user://nhat_ky`, F8 mở thư mục, F9 chụp chỗ lỗi.
- Muốn xem một ván của máy chơi thử: đặt biến môi trường `GHI_VAN` là một thư mục rồi chạy `PersonaTests`, sau đó mở game với `-- --chieu-lai=<tệp> --nhanh=20`. Chiếu lại không đụng tới bản lưu.
- Phím E ở chỗ không có việc gì thì game nói một câu, chữ ở khóa `xem.*`. Thêm loại vật mới thì thêm câu cho nó. Bảng dựng nhà ghi món thiếu kiếm ở đâu, chữ ở khóa `nguon.*`.
- Mốc 1 và Mốc 2 đã vào `main` ngày 26/12/2026, chờ chủ dự án nghiệm thu. Bản Windows xuất từ `2f060f9` trên Linux; đã chạy bản xuất trên Linux, chưa mở `VeLang.exe` của lần này trên Windows. Cổng sang Mốc 2 còn chờ người chơi thử 20 phút, cách ghi lại ở T10 của kế hoạch.
- Kế hoạch Mốc 2: `MILESTONE_2_PLAN.md`. Việc kế tiếp là người thật chơi thử rồi sửa theo góp ý.
- Kế hoạch Mốc 3: `MILESTONE_3_PLAN.md`, viết ngày 26/12/2026 theo năm câu chủ dự án đã chốt, đã xong cả hai đợt, M3-T0 tới M3-T14. Luật chi tiết của đợt hai ở mục 7 của kế hoạch. Qua cổng khi phần lớn người chơi demo đi hết nội dung và hỏi khi nào có bản đầy đủ. Vẽ bằng PixelLab vẫn chờ chủ dự án duyệt lượt vẽ.
- Dư xu: hết ngày 14 máy chơi còn 240 xu, vừa dưới mức 250 của kế hoạch. Phần lớn xu đến ở chuyến thuyền ngày 13. Đừng tăng giá công trình, đã thử và không có ích.
- Nhánh: `main` giữ tài liệu, định hướng và luật (quy ước ghi ở `AGENTS.md`), và nhận mã đã soát luật từ `dev` qua PR; `dev` gom các đầu việc đã xong; mỗi đầu việc một nhánh `feature/<tên>`; `deploy` để phát hành, chưa tạo.
- Bố cục làng cũ xếp lại theo phương án A ngày 26/12/2026, đã vào `dev`; tọa độ ở mục 3 của `ART_UI_SPEC.md`. Xếp lại nữa thì chạy `PlaythroughTests`, vì quãng đường đi bộ làm lệch nhịp. Bản lưu không còn hợp bản đồ thì game cất riêng thành `.hong` và mở ván mới. Đã chạy game thật trên Linux, chưa mở trên Windows.
- Định hướng rút từ Stardew Valley đã được duyệt ngày 26/12/2026 và ghi vào `GDD.md`. Cùng ngày, Mốc 1 đổi bốn số: kho 200 lên 500, mỗi bụi cỏ tranh 5 rơm còn 2, ngô cho thêm 2 rơm, ngô chín sau 2 đêm thay vì 4.
- Đã chạy game trên Linux (T2) và Windows 11 (T3, T4). Trên Windows, nếu `dotnet` báo không có SDK dù đã cài thì bản x86 đang đứng trước trong PATH; đưa `C:\Program Files\dotnet\` lên trước `C:\Program Files (x86)\dotnet\`.
- Đổi cấu trúc bản lưu thì tăng `phien_ban` và thêm một bậc nâng vào `Upgrades` của `GameStateJson`. Thêm trạng thái mới thì thêm phần kiểm vào `StateCheck`.
- Trạng thái của một vùng nằm ở `TrangThaiVung`, của cả ván nằm ở `GameState`. Hệ thống nào chỉ lo một vùng thì tạo trong `Region`.
- Thêm khóa mới vào JSON thì sửa cả `game/data` lẫn `TestWorld/data`. Khối JSON trong `MILESTONE_1_PLAN.md` là dữ liệu lúc xong Mốc 1, không sửa theo nữa.
- Việc phải hỏi người chơi trước (ngủ, lấy hàng) khai trong `RuleIds.AskingActions`: phần hình mở bảng, rồi gửi lệnh riêng.
- Lời của dân làng: id và điều kiện nằm trong `dan_lang/*.json`, chữ nằm trong `chu/vi.json` ở khóa `noi.<người>.<câu>`; chuyện của đồ cũ ở `chuyen.<món>`. Thiếu chữ thì game báo lỗi ngay khi nạp.
- Chỉnh số trong `game/data` xong thì chạy `PlaythroughTests` trước. Báo sai thì trong lời báo có luôn nhật ký 14 ngày, đọc là biết lệch ở ngày nào.
- M2-T8: tên tệp và kích thước hình ghi ở mục 7 của kế hoạch; trạng thái từng hình xem mục "Hình tạm" ở trên.
- Chỉnh tiếng: to nhỏ (`am`, tính bằng dB), giờ phát và khoảng lặng nằm trong `data/tieng.json`. Thay một tiếng thì thả tệp `.ogg` cùng tên vào `game/audio` và sửa dòng của nó trong `NGUON.md`. Thiếu tệp thì chỗ đó im lặng.
- `GameContentTests` giữ ý đồ của số liệu thật, ví dụ rơm của căn nhà đầu phải có đủ từ cỏ tranh. Cân số mà kiểm thử này báo sai thì xem lại mục 3 của kế hoạch trước khi sửa kiểm thử.
- Thêm việc cho phím E: một dòng trong `ActionsAt` và một nhánh trong `Finish` của `ActionSystem`. Hàng sinh ra, chuyển chỗ hay tiêu thụ đều phải qua `StorageSystem`. Mỗi đầu việc thêm hàng mới thì khai vào `Expect` của `RandomPlayTests`.
- Công trình có lối xuyên qua như cổng làng: `cot_di_qua` là cột đi được, `tren_duong` là đặt được lên đường. Hỏi `CongTrinh.BlockedAt` và `FitsOn`, đừng tự suy từ `di_qua` hay `xay`.
- Bảng chọn dài quá 750 px thì tự cuộn, xem `ChoicePanel`.
- Câu cá phải bấm từng lần: `RuleIds.FishingActions` là những việc giữ phím E không làm thay. Việc này không qua `DangLam`, nên không có `ActionDone`; nghe `LineCast`, `FishBit`, `FishCaught`.
- Công trình đang dựng chưa làm kho, chuồng hay chỗ ngủ được: hỏi `CongTrinh.IsFinished`, hoặc tìm qua `VillageMap.BuildingAtDoor`.
- Khi người chơi cất hàng, kho chừa chỗ cho hàng đang trên vai dân làng, không chừa cho chuyến mới đang đi lấy.
- Bản lưu hỏng được cất thành tệp đuôi `.hong` cạnh bản lưu, không bị xóa.
- Ba MCP đã cài: PixelLab, SpriteAI để vẽ, Godot để dựng cảnh và chạy game. Hai MCP vẽ để dành cho Mốc 2, vì Mốc 1 chỉ dùng ô màu.
