# Về Làng: MILESTONE_1_PLAN

Bản 26/12/2026. Mốc 1 trả lời một câu hỏi: **dựng nhà rồi thấy người dọn về có vui không**. Mọi hình là ô vuông màu. Nhãn trạng thái: xem đầu `GDD.md`. Con số trong file này là `[tạm]`, lấy từ JSON, không viết thẳng vào mã.

## 1. Phạm vi

**Làm đúng bảy việc:**

1. Nhân vật đi lại trên bản đồ ô vuông, có va chạm.
2. Đồng hồ trong ngày, đi ngủ để sang ngày mới.
3. Trồng, tưới, gặt một loại cây (ngô) và nuôi một con gà.
4. Một kho, đống hàng cao thấp theo lượng tồn.
5. Đặt, dựng qua đêm và dời một căn nhà.
6. Một dân làng dọn về, đi theo lịch và chở hàng về kho.
7. Lưu và mở lại game.

**Không làm trong Mốc 1:** hình vẽ thật, tạo nhân vật, tiền, thể lực, đổi mùa (luôn là Xuân), thời tiết, câu cá, nước và giếng, thân thiết, lời nhờ, lễ hội, cấp làng, cây mọc lại, thu hồi, xoay, chọn mái tường, vùng khác và làng khác.

**Riêng Mốc 1:** một kho nhận cả ba loại hàng, chứa 500 vì chưa có cách lấy hàng ra; Chú Kha kiêm chở hàng; ngô thay cho lúa vì lúa cần ruộng ngập nước, nên ngô cho cả rơm như lúa.

**Số đã đổi về sau:** file này giữ số lúc xong Mốc 1. Từ Mốc 3, nhà tranh dựng 1 đêm thay vì 2, xem `MILESTONE_3_PLAN.md` mục 3. Số đang chạy nằm trong `game/data`.

**Cổng sang Mốc 2:** người chơi thử muốn chơi tiếp sau 20 phút mà không cần nhắc. Chưa qua thì sửa cảm giác đi lại, làm ruộng, chở hàng; không thêm nội dung. Vì chỉ có một căn nhà, người chơi thử có thể hết việc mới trước 20 phút; ghi rõ họ dừng vì chán hay vì hết việc `[đề xuất]`.

## 2. Kiến trúc

Nền tảng: Godot 4.8 bản .NET, C# 14, .NET 10, chạy trên PC. Godot 4 với C# chưa xuất được ra web, nên không có demo trên trình duyệt.

### 2.1 Bốn lớp

| Lớp | Nằm ở | Chứa | Được dùng | Cấm |
|---|---|---|---|---|
| data | `src/VeLang.Data`, `game/data/*.json` | Record định nghĩa, đổi JSON thành record, kiểm dữ liệu | không lớp nào | Mở tệp, Godot, trạng thái ván chơi |
| core | `src/VeLang.Core` | Trạng thái, luật, lệnh, sự kiện | data | Godot, đọc ghi tệp, giờ máy, luồng, số ngẫu nhiên (Mốc 1 không dùng), màu, hình, chữ hiển thị |
| persistence | `src/VeLang.Persistence` | Ghi, đọc, nâng phiên bản bản lưu | core | Godot, luật chơi |
| presentation | `game/` | Cảnh Godot, phím, camera, vẽ ô màu, chữ | data, core, persistence | Sửa trạng thái, tự tính luật |

### 2.2 Thư mục

```text
ve-lang/
  AGENTS.md                 luật chung; CLAUDE.md trỏ tới đây
  VeLang.sln
  docs/                     GDD.md, ART_UI_SPEC.md, MILESTONE_1_PLAN.md, PROGRESS.md, STARDEW_RESEARCH.md
  src/VeLang.Data/
  src/VeLang.Core/          TimeSystem, MovementSystem, ActionSystem, StorageSystem, FieldSystem, BuildingSystem, VillagerSystem
  src/VeLang.Persistence/
  game/                     project.godot, VeLang.csproj, scenes/, scripts/
  game/data/                mọi JSON ở mục 6, đọc qua res://data
  tests/VeLang.Tests/       đọc thẳng game/data, không cần Godot
```

Godot bắt `VeLang.csproj` nằm cạnh `project.godot`, còn `.sln` được đặt ở thư mục cha:

```ini
[dotnet]

project/assembly_name="VeLang"
project/solution_directory=".."
```

```xml
<Project Sdk="Godot.NET.Sdk/4.8.0">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <EnableDynamicLoading>true</EnableDynamicLoading>
    <Nullable>enable</Nullable>
    <RootNamespace>VeLang.Game</RootNamespace>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="../src/VeLang.Core/VeLang.Core.csproj" />
    <ProjectReference Include="../src/VeLang.Persistence/VeLang.Persistence.csproj" />
  </ItemGroup>
</Project>
```

### 2.3 Luật bắt buộc

1. Trạng thái chỉ đổi qua `Step` và `Execute`. Presentation chỉ đọc `State`.
2. Lõi báo ra ngoài bằng sự kiện, không gọi presentation.
3. Mã không so sánh với id cụ thể như `"nha_tranh"`. Hành vi suy từ khóa trong JSON: có `kho` là kho, có `nguoi` là nhà đón hộ, có `cho_ngu` là chỗ ngủ, có `nuoi` là chuồng.
4. Thêm một công trình là thêm một tệp JSON, không sửa mã.
5. Cùng dữ liệu và cùng chuỗi lệnh thì cùng kết quả, từng số một.
6. Record đọc JSON và bản lưu đặt tên trùng khóa, đổi sang PascalCase (`so_dem` thành `SoDem`), đọc bằng `JsonNamingPolicy.SnakeCaseLower`. Lớp hành vi, hàm, biến đặt tên tiếng Anh.
7. Mọi trạng thái có `lang_id`, `vung_id`.
8. `TILE_PX = 16` chỉ có trong presentation.

### 2.4 API của lõi

```csharp
using System.Collections.Generic;

namespace VeLang.Core;

public interface ISimulation
{
    GameState State { get; }                       // presentation chỉ đọc
    VillageMap Map { get; }                        // nền, tài nguyên còn lại, ô đi được; chỉ đọc
    void Step(MoveInput move);                     // gọi đúng 60 lần mỗi giây thật
    Result Execute(ICommand command);              // gọi giữa hai bước
    Result Check(ICommand command);                // như Execute nhưng không đổi gì; dùng để tô bóng nhà
    Hint? PeekInteract();                          // phím E sẽ làm gì, ở ô nào; null nếu không có gì
    bool IsHome(TrangThaiDanLang villager);        // đang ở trong nhà mình nên không vẽ ra
    IReadOnlyDictionary<string, int> Missing(string defId);   // vật liệu còn thiếu để dựng, rỗng nếu đủ
    IReadOnlyList<IGameEvent> DrainEvents();       // lấy sự kiện từ lần gọi trước
    GameState Snapshot();                          // bản sao sâu để lưu
}

// Tile(int X, int Y) nằm ở VeLang.Data, vì dữ liệu bản đồ cũng cần nó
public readonly record struct MoveInput(int Dx, int Dy);   // mỗi trục: -1, 0, 1
public readonly record struct Hint(string ActionId, Tile Tile);

public interface ICommand;
public sealed record Interact : ICommand;                                  // phím E
public sealed record PlaceBuilding(string DefId, Tile Origin) : ICommand;
public sealed record MoveBuilding(int BuildingId, Tile Origin) : ICommand;
public sealed record Sleep : ICommand;

public enum Result
{
    OK, KHONG_CO_GI, DANG_BAN, KHO_DAY, THIEU_THUC_AN,
    NGOAI_BAN_DO, O_KHONG_XAY_DUOC, VUONG, CHAN_DUONG, THIEU_VAT_LIEU
}

public interface IGameEvent;
public sealed record DayStarted(int Day) : IGameEvent;
public sealed record ActionDone(string ActionId, Tile Tile) : IGameEvent;
public sealed record PileChanged(int PileId) : IGameEvent;
public sealed record StorageChanged(int BuildingId, string ItemId, int Amount) : IGameEvent;
public sealed record BuildingChanged(int BuildingId, string Stage) : IGameEvent;   // đặt, cao thêm, xong, dời
public sealed record VillagerArrived(string VillagerId, int HouseId) : IGameEvent;
public sealed record HaulPicked(string VillagerId, string ItemId, int Amount) : IGameEvent;
public sealed record HaulDelivered(string VillagerId, string ItemId, int Amount) : IGameEvent;
```

`GameState` có đúng cấu trúc của bản lưu ở mục 7.

Lớp data: `GameData.Load(IReadOnlyDictionary<string, string> files)`, khóa là đường dẫn như `data/cay/ngo.json`, giá trị là nội dung tệp. Chữ và màu nạp riêng bằng `DisplayData.Load(files, data)` để lõi không thấy chúng. Dữ liệu sai thì ném `DataException`, gom mọi lỗi kèm tên tệp và khóa. Presentation đọc bằng `FileAccess`, bộ kiểm thử đọc bằng `System.IO`.

Lớp persistence: `void Save(string path, GameState state)` và `GameState? Load(string path)`, null khi chưa từng lưu. Đường dẫn thật do presentation đưa vào.

### 2.5 Thứ tự chạy

**Một bước (`Step`):** 1. đồng hồ; 2. người chơi làm nốt việc đang dở hoặc đi lại; 3. từng dân làng theo thứ tự trong danh sách.

**Một đêm (`Sleep`):**

1. Chạy nốt các bước còn lại của ngày, người chơi đứng yên. Nhờ vậy ngủ sớm vẫn không mất việc chở hàng. Sự kiện phát trong đoạn này chỉ dùng để cập nhật hình.
2. Hàng còn trên vai dân làng vào kho, xóa mọi việc chở.
3. Công trình đang dựng: `dem_da_qua` + 1.
4. Ô ruộng đã tưới: `lon` + 1 nếu chưa chín. Xóa `da_tuoi`.
5. Con vật đã ăn: rơi sản phẩm ở ô cửa chuồng. Xóa `da_an`.
6. `ngay` + 1, `buoc_trong_ngay` = 0, người chơi đứng ở ô cửa nhà mình.
7. Dân làng đứng ở ô cửa nhà họ. Hộ mới đứng ở `loi_vao`.
8. Phát `DayStarted`. Presentation gọi `Save` khi nhận sự kiện này.

## 3. Luật chơi Mốc 1

**Tọa độ.** `[x, y]` tính bằng ô, gốc trên trái, x sang phải, y xuống dưới. `o` của công trình là ô trên trái của nền. Ô cửa là `[o.x + cua, o.y + số hàng]`, nằm ngay dưới nền.

**Thời gian.** 60 bước là 1 giây thật, 50 bước là 1 phút trong game. Ngày từ 06:00 tới 24:00 gồm 54000 bước, tức 15 phút thật. Tới 24:00 đồng hồ dừng, người chơi vẫn làm việc được, không ngất, không phạt. Khi màn dựng nhà mở, presentation không gọi `Step`.

**Đi lại.** 8 hướng, đi chéo không nhanh hơn. `x`, `y` là tâm hộp va chạm ở chân, rộng 0.6, cao 0.4 ô. Xét va chạm trục x trước, trục y sau, để trượt được dọc tường. Người chơi và dân làng đi xuyên qua nhau.

**Phím E.** Xét ô ngay trước mặt; không có gì để làm thì xét ô đang đứng. Trên một ô, lấy việc đầu tiên hợp lệ:

| Thứ tự | Việc | Điều kiện | Kết quả |
|---|---|---|---|
| 1 | `nhat` | Có đống hàng; tay trống, hoặc cùng món và chưa đầy | Lấy tối đa cho đủ 10 đơn vị |
| 2 | `cat_kho` | Ô cửa kho, tay có hàng, kho còn chỗ | Cất vừa đủ chỗ, phần dư ở lại trên tay |
| 3 | `cho_an` | Ô cửa chuồng, có con chưa ăn, kho còn thức ăn | Mọi con chưa ăn trong chuồng ăn một lượt, trừ thẳng trong kho, hết thức ăn thì dừng |
| 4 | `ngu` | Ô cửa công trình có `cho_ngu` | Gọi `Sleep` |
| 5 | `chat_cay`, `cat_co` | Có cây gỗ hoặc cỏ tranh | Ô thành cỏ, hàng rơi thành đống |
| 6 | `gieo` | Ô ruộng trống, không có đống hàng | Gieo `cay_gieo`, chưa tưới |
| 7 | `gat` | Cây đã chín | Ô trống lại, hàng rơi thành đống |
| 8 | `tuoi` | Cây chưa chín, hôm nay chưa tưới | `da_tuoi` = true |

Mỗi việc mất số giây thật ghi ở `giay_lam`, đổi ra bước rồi làm tròn, trong lúc đó không đi được. Riêng `ngu` xảy ra ngay, không có trong `giay_lam`. Làm xong mới kiểm lại điều kiện và tính kết quả. Không có việc nào hợp lệ thì trả `KHONG_CO_GI`; tay có hàng ở ô cửa kho đã đầy thì trả `KHO_DAY`; ở ô cửa chuồng mà kho hết thức ăn thì trả `THIEU_THUC_AN`.

**Đống hàng.** Mọi thứ chặt, cắt, gặt, trứng đẻ đều rơi thành đống trên đất. Có đống cùng món cách không quá 2 ô, đo bằng max(|dx|, |dy|), thì cộng vào đống gần nhất, bằng nhau thì lấy `id` nhỏ hơn; không có thì tạo đống mới. Đống hàng không chặn đường. Một ô có nhiều đống thì `nhat` lấy đống hợp lệ có `id` nhỏ nhất.

**Tay.** Một món một lúc, tối đa 10 đơn vị, giữ nguyên qua đêm. Không có túi đồ.

**Kho.** Sức chứa 500 là tổng mọi món. Trên nền kho vẽ mỗi món một cột, theo thứ tự trong `mon.json`; số ô chồng lên nhau của cột là số ngưỡng trong `bac_dong` mà lượng tồn đã đạt.

**Ngô.** Đêm nào đã tưới thì lớn thêm 1, đủ 2 thì chín. Không tưới thì đứng yên, không chết. Mỗi cây cho 3 ngô và 2 rơm. Cỏ tranh cả bản đồ chỉ cho 24 rơm mà nhà tranh cần 40, nên phải gặt ít nhất 8 cây ngô mới dựng được nhà.

**Gà.** Cho ăn 1 ngô mỗi ngày thì sáng sau có 1 trứng ở ô cửa chuồng. Quên thì không có trứng, không hại gì.

**Đặt nhà.** Xét lần lượt, dừng ở lỗi đầu tiên:

| Mã | Khi |
|---|---|
| `NGOAI_BAN_DO` | Có ô nền nằm ngoài bản đồ |
| `O_KHONG_XAY_DUOC` | Có ô nền mà `xay` là false |
| `VUONG` | Chồng lên công trình, cây, cỏ tranh, đống hàng, ô mà hộp va chạm của người chơi đang chạm, hoặc ô dân làng đang đứng hay sắp bước tới |
| `CHAN_DUONG` | Ô cửa của nhà mới nằm ngoài bản đồ, hoặc đặt xong thì từ `loi_vao` không còn đường tới một trong các nơi: mọi ô cửa kể cả của nhà mới, `diem_nghi`, người chơi, dân làng |
| `THIEU_VAT_LIEU` | Kho không đủ `chi_phi` |

Hợp lệ thì trừ vật liệu trong kho ngay, nhà ở hình `hinh[0]`. Hình đang hiện là `hinh[dem_da_qua]`.

**Dời nhà.** Chỉ dời công trình có trong `dung_duoc`. Miễn phí, giữ `dem_da_qua`. Dùng cùng bộ xét, bỏ qua chính nó và bỏ `THIEU_VAT_LIEU`. Ngô, đống hàng, cây không bị ảnh hưởng. Người đang ở trong nhà thì đi theo nhà, và không tính là vướng.

**Dân về.** Lúc sang ngày, mỗi nhà có `nguoi`, đã xong, chưa có chủ sẽ đón người đầu tiên, theo thứ tự `id`, có `ve_khi.cong_trinh` trùng loại nhà và chưa về. Người đó xuất hiện ở `loi_vao` lúc 06:00 cùng một xe trâu, đi thẳng về nhà (`moi_ve` = true), tới cửa nhà rồi mới theo lịch.

**Lịch.** `lam_viec`: chở hàng, rảnh thì đứng ở ô cửa kho. `nghi`: ra `diem_nghi`. `o_nha`: về ô cửa nhà mình, tới nơi thì ẩn đi.

**Đường đi của dân.** Bốn hướng, theo tâm ô, 24 bước một ô. Mỗi lần tới tâm một ô thì tìm lại đường ngắn nhất tới đích và chỉ lấy ô kế tiếp; nhiều ô bằng nhau thì theo thứ tự lên, phải, xuống, trái. Không lưu đường đi.

**Chở hàng.**

1. Người đang `lam_viec`, chưa có việc, đứng đúng tâm ô thì tìm việc khi `buoc_trong_ngay` chia hết cho 30: chọn đống gần nhất tính theo đường đi, trong tầm kho, còn hàng chưa ai giữ; bằng nhau thì `id` nhỏ hơn.
2. Nhận việc với số lượng nhỏ nhất trong ba số: 10, hàng chưa ai giữ của đống, chỗ còn trống của kho sau khi trừ hàng đang trên đường.
3. `di_lay`: tới đống, lấy hàng. Hết giờ làm khi chưa lấy thì bỏ việc.
4. `dang_ganh`: mang về ô cửa kho, cất xong mới nghỉ dù đã hết giờ.
5. Người chơi được nhặt cả phần đã giữ chỗ. Đống thiếu hàng thì việc giảm số lượng, về 0 thì hủy.
6. Tầm kho: khoảng cách từ tâm nền kho tới điểm gần nhất của ô hàng, tối đa `tam` ô.

**Lưu.** Ghi khi nhận `DayStarted` và khi đóng cửa sổ, vào `user://luu/o_1.json`. Ghi ra `.tmp`, đổi bản cũ thành `.bak`, rồi đổi `.tmp` thành bản chính. Bản chính hỏng hoặc không có thì đọc `.bak`. Mở game mà có bản lưu thì nạp luôn, không có thì vào ván mới. `phien_ban` cũ thì nâng từng bậc; mới hơn bản game thì từ chối, không ghi đè.

## 4. Hiển thị và điều khiển

- Mỗi ô là một hình vuông một màu theo `data/mau_tam.json`. Công trình là khối chữ nhật đúng kích thước nền, kèm một ô nhỏ màu `cua` ở cột cửa. Người, vật, đống hàng là hình vuông nhỏ hơn ô.
- Camera phóng ×3, bám người chơi, không ra ngoài bản đồ.
- Ô mà phím E sẽ tác động có viền sáng, kèm tên việc, lấy từ `PeekInteract()` và bảng chữ.
- Việc `ngu` phải hỏi lại một câu trước khi gọi `Execute`.
- Từ `gio_len_den`, nhà mình và nhà đã có hộ ở hiện một ô `cua_so_sang`.
- Một dòng cạnh ngày nhắc việc lớn trước mắt để đón hộ đầu tiên: gom hàng, đặt nhà, chờ nhà cao. Nhà xong thì thôi nhắc.
- HUD dùng vị trí của màn Dựng nhà trong `ART_UI_SPEC.md` mục 6.5: giờ, ngày, bảng kho, thanh công trình.

| Phím | Việc |
|---|---|
| WASD hoặc mũi tên | Đi; trong màn dựng nhà thì dời bóng |
| E | Làm việc, nhặt, cất, ngủ. Giữ thì làm tiếp việc kế, trừ ngủ |
| B | Mở, đóng màn dựng nhà |
| Chuột trái hoặc Enter | Đặt nhà; bấm vào nhà đã đặt để nhấc lên dời |
| Esc | Bỏ nhà đang cầm, đóng màn dựng nhà |
| F10 | Xóa bản lưu, chơi lại từ đầu; chỉ có trong Mốc 1 |

## 5. Đầu việc

Làm theo thứ tự. Mỗi ý "Xong khi" của T1 tới T9 phải có kiểm thử tự động, chạy bằng `dotnet test`, không mở Godot. Xong một đầu việc thì mọi kiểm thử trước đó vẫn phải qua. Từ T4 có thêm ba kiểm thử chung:

- **Bảo toàn hàng**, xét sau mỗi bước: với từng món, tổng trong kho, trên đất, trên tay, trên vai bằng số ban đầu cộng sinh ra trừ tiêu thụ; tồn kho không âm; tồn cộng hàng đang trên đường về không quá sức chứa; hàng đã giữ chỗ không quá số hàng của đống.
- **Bấm bừa**: chạy 20 ngày với lệnh ngẫu nhiên có hạt giống cố định, không lỗi, bảo toàn hàng vẫn đúng.
- **Lưu rồi nạp**: đổi trạng thái sang JSON rồi đọc ngược ở giữa chừng, chạy tiếp cùng chuỗi lệnh thì giống hệt bản không lưu. Đầu việc nào thêm trạng thái mới cũng phải qua; ghi ra tệp vẫn là việc của T9.

- [ ] **T0. Khung dự án.** Cài .NET SDK 10 và Godot 4.8 bản .NET. Tạo cây thư mục 2.2, các tham chiếu theo 2.1, dự án kiểm thử.
  - Xong khi: `dotnet build` sạch; thêm `using Godot;` vào `VeLang.Core` thì lỗi biên dịch; Godot mở `game/` và chạy được một cảnh trống.
- [ ] **T1. Dữ liệu.** Chép các khối JSON mục 6 vào `game/data/`, viết record, nạp và kiểm theo 6.1.
  - Xong khi: nạp đủ mọi tệp; sửa sai một id thì báo lỗi nêu đúng tên tệp và khóa.
- [ ] **T2. Bản đồ và đi lại** (việc 1). Vẽ ô màu, camera, va chạm.
  - Xong khi: không vào được lũy tre, sông, cây gỗ, cây đa, công trình; đi sát tường thì trượt, không kẹt; đi lọt khe rộng 1 ô.
- [ ] **T3. Đồng hồ và ngủ** (việc 2).
  - Xong khi: 06:00 tới 24:00 đúng 54000 bước; tới 24:00 đồng hồ dừng; ngủ lúc nào cũng sang 06:00 hôm sau.
- [ ] **T4. Hàng và kho** (việc 4). Chặt cây, cắt cỏ, đống hàng, tay, cất kho, cột hàng trên nền kho.
  - Xong khi: hàng không tự sinh, không tự mất; kho đầy thì phần dư ở lại trên tay; cột hàng đổi chiều cao ở đúng các ngưỡng 1, 20, 50, 100.
- [ ] **T5. Ngô và gà** (việc 3).
  - Xong khi: ngô tưới đủ 2 đêm thì chín và cho 3 ngô, 2 rơm; bỏ tưới một ngày thì chín chậm một ngày; gà được ăn thì sáng sau có 1 trứng. Người chơi phải biết được ngô cho cả rơm trước khi gặt, ví dụ ghi ngay ở tên việc gieo `[đề xuất]`.
- [ ] **T6. Dựng và dời nhà** (việc 5). Màn dựng nhà, bóng, năm mã lỗi, ba hình qua hai đêm.
  - Xong khi: mỗi mã lỗi có một kiểm thử; đặt ngày 1 thì sáng ngày 2 là `khung`, sáng ngày 3 là `xong`; dời giữa chừng không mất tiến độ; thêm một tệp công trình mới, id của nó vào `dung_duoc`, tên và màu vào hai tệp ở 6.6 là dựng được, không sửa mã.
- [ ] **T7. Dân làng về** (việc 6).
  - Xong khi: sáng ngày nhà xong, Chú Kha vào từ `loi_vao` lúc 06:00, về tới nhà rồi mới làm việc; đúng lịch cả ngày; dời nhà thì tối về đúng nhà mới.
- [ ] **T8. Chở hàng** (việc 6).
  - Xong khi: đống hàng trong tầm được chở hết trong ngày nếu kho còn chỗ; ngoài tầm thì nằm yên; kho đầy thì dừng, không lỗi; người chơi nhặt mất hàng thì không kẹt.
- [ ] **T9. Lưu và nạp** (việc 7).
  - Xong khi: lưu giữa ngày, nạp lại, chạy tiếp cùng chuỗi lệnh thì trạng thái giống hệt bản không lưu; tắt máy giữa lúc ghi vẫn mở được bản trước đó; bản lưu mẫu ở mục 7 nạp được.
- [ ] **T10. Bản chơi thử.** Dòng báo "Chú Kha đã dọn về làng", cửa sổ sáng, xuất bản Windows. Godot 4.8 đóng gói sẵn mọi tệp `.json` trong `res://data`, không cần bộ lọc xuất.
  - Xong khi: người chưa biết game tự chơi được từ đầu tới lúc Chú Kha về.
  - Khi chơi thử, ghi lại giờ đi ngủ từng ngày và lý do dừng chơi; cho chơi cả ngày 15 phút lẫn ngày 6 phút (`buoc_moi_phut_game` 50 và 20) để biết ngày có bị trống không `[đề xuất]`.

Mốc so sánh cho T10, ước tính từ `game/data`: người chơi hoàn hảo, luôn đi đường ngắn nhất và ngủ ngay khi hết việc, mất khoảng 90 giây thật là đủ hàng để đặt nhà vào ngày 3, rồi đón Chú Kha sáng ngày 5. Người thật sẽ lâu hơn nhiều. Muốn chỉnh nhịp thì sửa `chi_phi`, `suc_ganh`, `giay_lam`, `so_dem_chin` trong JSON.

## 6. JSON mẫu

Chép nguyên vào `game/data/`. Mười bốn tệp này là đủ để chơi trọn Mốc 1.

### 6.1 Quy ước và kiểm khi nạp

- UTF-8, không chú thích trong JSON. Id viết `snake_case` không dấu, không đổi sau khi đã có bản lưu.
- Khóa hay gặp: `o` ô `[x, y]`; `mon` món hàng; `so` số lượng; `ra` sinh ra; `an` ăn; `cua` cột cửa, đếm từ 0; `di`, `xay`, `gieo` là đi được, dựng được, gieo được.
- Id không trùng; mọi id được nhắc tới đều tồn tại; hai tệp ở 6.6 có đủ khóa cho mọi id hiện ra màn hình.
  - `chu/vi.json`: mọi công trình (`cong_trinh.`), món (`mon.`), dân làng (`dan_lang.`), việc phím E (`viec.`) và mã lỗi (`loi.`), trừ `OK`, `KHONG_CO_GI`, `DANG_BAN` vì ba mã này không hiện chữ. Ô đất, tài nguyên, cây, vật nuôi chưa cần tên.
  - `mau_tam.json`: mọi ô đất, tài nguyên, món (`mon.`), vật nuôi, dân làng, công trình (theo `id`, hoặc đủ mọi `id.hinh`). Cây trồng dùng chung `cay_non`, `cay_chin`.
- `hinh` có đúng `so_dem` + 1 phần tử. `cua` nhỏ hơn số cột.
- Bản đồ đúng số hàng, số cột; mọi ký hiệu có trong `o_dat.json` hoặc `tai_nguyen.json`. Ô có tài nguyên thì nền là `co`.
- Công trình có sẵn không chồng nhau, nằm trên ô `xay`, và coi như đã dựng xong: ván mới ghi `dem_da_qua` bằng `so_dem`. `loi_vao`, `diem_nghi`, mọi ô cửa đi tới được từ nhau. Ván mới bắt đầu ở bản đồ đầu tiên có công trình `cho_ngu` đặt sẵn; phải có ít nhất một bản đồ như vậy.
- `lich` xếp theo giờ tăng dần, dòng đầu đúng `gio_day`.

### 6.2 Luật và danh mục

`data/can_bang.json`

```json
{
  "buoc_moi_giay": 60,
  "buoc_moi_phut_game": 50,
  "gio_day": "06:00",
  "gio_dung": "24:00",
  "gio_len_den": "17:00",
  "nguoi_choi": {"toc_do": 4.0, "suc_ganh": 10, "hop_chan": [0.6, 0.4]},
  "dan_lang": {"toc_do": 2.5, "suc_ganh": 10, "buoc_tim_viec": 30},
  "ban_kinh_gop_dong": 2,
  "bac_dong": [1, 20, 50, 100],
  "giay_lam": {"chat_cay": 1.5, "cat_co": 0.6, "gieo": 0.4, "tuoi": 0.4, "gat": 0.5, "nhat": 0.3, "cat_kho": 0.3, "cho_an": 0.4},
  "cay_gieo": "ngo",
  "dung_duoc": ["nha_tranh"]
}
```

`data/mon.json`

```json
[
  {"id": "go", "loai": "vat_lieu"},
  {"id": "rom", "loai": "do_kho"},
  {"id": "ngo", "loai": "do_kho"},
  {"id": "trung", "loai": "do_tuoi"}
]
```

`data/o_dat.json`

```json
[
  {"ky_hieu": ".", "id": "co", "di": true, "xay": true, "gieo": false},
  {"ky_hieu": ",", "id": "duong_dat", "di": true, "xay": false, "gieo": false},
  {"ky_hieu": "#", "id": "ruong", "di": true, "xay": false, "gieo": true},
  {"ky_hieu": "B", "id": "luy_tre", "di": false, "xay": false, "gieo": false},
  {"ky_hieu": "~", "id": "song", "di": false, "xay": false, "gieo": false},
  {"ky_hieu": "D", "id": "cay_da", "di": false, "xay": false, "gieo": false}
]
```

`data/tai_nguyen.json`

```json
[
  {"ky_hieu": "T", "id": "cay_go", "di": false, "viec": "chat_cay", "ra": {"go": 10}},
  {"ky_hieu": "r", "id": "co_tranh", "di": true, "viec": "cat_co", "ra": {"rom": 2}}
]
```

### 6.3 Công trình

`data/cong_trinh/nha_tranh.json`

```json
{
  "id": "nha_tranh",
  "nhom": "nha_o",
  "kich_thuoc": [4, 3],
  "cua": 1,
  "chi_phi": {"go": 60, "rom": 40},
  "so_dem": 2,
  "cap_lang": 1,
  "nguoi": 2,
  "hinh": ["nen", "khung", "xong"]
}
```

`data/cong_trinh/chuong_ga.json`

```json
{
  "id": "chuong_ga",
  "nhom": "chan_nuoi",
  "kich_thuoc": [3, 2],
  "cua": 1,
  "chi_phi": {"go": 50, "rom": 20},
  "so_dem": 1,
  "cap_lang": 1,
  "nuoi": {"ga": 6},
  "hinh": ["nen", "xong"]
}
```

`data/cong_trinh/kho_moc1.json`

```json
{
  "id": "kho_moc1",
  "nhom": "kho_bai",
  "kich_thuoc": [4, 3],
  "cua": 1,
  "chi_phi": {},
  "so_dem": 0,
  "cap_lang": 1,
  "kho": {"loai": ["do_kho", "do_tuoi", "vat_lieu"], "suc_chua": 500, "tam": 12},
  "hinh": ["xong"]
}
```

`data/cong_trinh/nha_nguoi_choi.json`

```json
{
  "id": "nha_nguoi_choi",
  "nhom": "nha_o",
  "kich_thuoc": [4, 3],
  "cua": 1,
  "chi_phi": {},
  "so_dem": 0,
  "cap_lang": 1,
  "cho_ngu": true,
  "hinh": ["xong"]
}
```

### 6.4 Cây, vật nuôi, dân làng

`data/cay/ngo.json`

```json
{
  "id": "ngo",
  "mua": ["xuan"],
  "so_dem_chin": 2,
  "ra": {"ngo": 3, "rom": 2}
}
```

`data/vat_nuoi/ga.json`

```json
{
  "id": "ga",
  "chuong": "chuong_ga",
  "an": {"ngo": 1},
  "ra": {"trung": 1}
}
```

`data/dan_lang/chu_kha.json`

```json
{
  "id": "chu_kha",
  "ve_khi": {"cong_trinh": "nha_tranh"},
  "lich": [
    {"tu": "06:00", "lam": "lam_viec"},
    {"tu": "11:00", "lam": "nghi"},
    {"tu": "13:00", "lam": "lam_viec"},
    {"tu": "17:00", "lam": "nghi"},
    {"tu": "20:00", "lam": "o_nha"}
  ]
}
```

### 6.5 Bản đồ 40 × 24 ô

`ton` là hàng có sẵn lúc bắt đầu, `vat_nuoi` là con vật có sẵn trong chuồng.

`data/ban_do/lang_cu_m1.json`

```json
{
  "id": "lang_cu_m1",
  "lang_id": "lang_chinh",
  "vung_id": "lang_cu",
  "kich_thuoc": [40, 24],
  "loi_vao": [0, 11],
  "diem_nghi": [30, 9],
  "cong_trinh": [
    {"loai": "nha_nguoi_choi", "o": [9, 7]},
    {"loai": "kho_moc1", "o": [17, 7], "ton": {"ngo": 5}},
    {"loai": "chuong_ga", "o": [24, 8], "vat_nuoi": ["ga"]}
  ],
  "nen": [
    "BBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBB~~~~",
    "BBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBB~~~~",
    "....................................~~~~",
    ".............T.T.T.T.T.T............~~~~",
    "....................................~~~~",
    "..............T.T.....T.T...........~~~~",
    "....................................~~~~",
    "..............................DD....~~~~",
    "..............................DD....~~~~",
    "....................................~~~~",
    "....................................~~~~",
    ",,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,~~~~",
    "....................................~~~~",
    "....................................~~~~",
    ".............######..r.r.r.r........~~~~",
    ".............######...r.r.r.r.......~~~~",
    ".............######..r.r.r.r........~~~~",
    ".............######.................~~~~",
    "....................................~~~~",
    "....................................~~~~",
    "....................................~~~~",
    "....................................~~~~",
    "....................................~~~~",
    "....................................~~~~"
  ]
}
```

### 6.6 Chữ và màu tạm

Hai tệp này chỉ presentation đọc. Màu công trình tìm theo `id.hinh` trước, không có thì theo `id`. Thay ô màu bằng hình thật ở Mốc 2 thì bỏ `mau_tam.json`, không đụng tới lõi.

`data/chu/vi.json`

```json
{
  "cong_trinh.nha_tranh": "Nhà tranh", "cong_trinh.kho_moc1": "Kho", "cong_trinh.chuong_ga": "Chuồng gà",
  "cong_trinh.nha_nguoi_choi": "Nhà mình", "mon.go": "Gỗ", "mon.rom": "Rơm", "mon.ngo": "Ngô", "mon.trung": "Trứng",
  "dan_lang.chu_kha": "Chú Kha", "viec.nhat": "Nhặt", "viec.cat_kho": "Cất vào kho", "viec.cho_an": "Cho gà ăn",
  "viec.ngu": "Đi ngủ", "viec.chat_cay": "Chặt cây", "viec.cat_co": "Cắt cỏ", "viec.gieo": "Gieo ngô (cho cả rơm)", "viec.tuoi": "Tưới",
  "viec.gat": "Gặt", "loi.NGOAI_BAN_DO": "Ra ngoài bản đồ", "loi.O_KHONG_XAY_DUOC": "Không dựng được trên ô này",
  "loi.VUONG": "Vướng thứ khác", "loi.CHAN_DUONG": "Chặn mất lối đi", "loi.THIEU_VAT_LIEU": "Kho thiếu {mon}",
  "loi.KHO_DAY": "Kho đầy", "loi.THIEU_THUC_AN": "Kho hết ngô", "tin.dan_ve": "{ten} đã dọn về làng",
  "hud.ngay": "Xuân, ngày {ngay}", "hoi.ngu": "Đi ngủ tới sáng mai?", "nut.ngu": "Ngủ", "nut.thoi": "Thôi",
  "hud.phim": "WASD: Đi    E: Làm, giữ để làm tiếp    B: Dựng nhà",
  "hud.phim_dung": "Chuột hoặc mũi tên: Dời    Bấm chuột hoặc Enter: Đặt    Esc: Thôi",
  "dung.kich_thuoc": "Kích thước: {cot} × {hang} ô", "dung.so_dem": "Dựng trong {dem} đêm",
  "dung.doi": "Dời miễn phí, giữ nguyên tiến độ",
  "muc_tieu.gom_hang": "Gom hàng về kho để dựng {ten}, còn thiếu {mon}", "muc_tieu.dat_nha": "Đủ hàng rồi, bấm B để đặt {ten}",
  "muc_tieu.cho_nha": "{ten} đang dựng, ngủ qua đêm để nhà cao thêm",
  "hoi.choi_lai": "Xóa bản lưu, chơi lại từ đầu?", "nut.choi_lai": "Chơi lại",
  "tin.luu_hong": "Bản lưu bị hỏng, đã cất riêng và mở ván mới",
  "tin.luu_moi_hon": "Bản lưu thuộc bản game mới hơn, hãy cập nhật game",
  "tin.luu_loi": "Không đọc hoặc ghi được bản lưu, hãy xem lại ổ đĩa"
}
```

`data/mau_tam.json`

```json
{
  "co": "#9CBC50", "duong_dat": "#EDBB7E", "ruong": "#CC8B50", "ruong_uot": "#8A5836", "luy_tre": "#2B5E28",
  "song": "#4C8BB0", "cay_da": "#1C331C", "cay_go": "#3F6B28", "co_tranh": "#77782E", "nha_nguoi_choi": "#A7472B",
  "kho_moc1": "#5D3922", "chuong_ga": "#BC955E", "nha_tranh.nen": "#AFABAC", "nha_tranh.khung": "#885733",
  "nha_tranh.xong": "#D7A346", "cua": "#2A1A12", "cua_so_sang": "#FFDC82", "nguoi_choi": "#2D4480", "chu_kha": "#7A2A4A",
  "xe_trau": "#46424A", "ga": "#C24B28", "cay_non": "#74B43A", "cay_chin": "#E8963A", "mon.go": "#AB733F",
  "mon.rom": "#FBE49C", "mon.ngo": "#F5C645", "mon.trung": "#FFFBEA", "bong_duoc": "#5FD98A", "bong_hong": "#E2452E",
  "tam_kho": "#FFDF66"
}
```

## 7. Bản lưu mẫu

Ngày 5, Chú Kha vừa về làng sáng nay và đang gánh chuyến gỗ đầu tiên về kho. `id_ke` là số `id` sẽ cấp tiếp theo; `da_lay` là các ô tài nguyên đã chặt, cắt; `buoc_di` là số bước đã đi từ `o` sang `o_toi`; `viec.dong` chỉ có nghĩa khi `di_lay`. Tay đang cầm hàng thì `tay` là `{"mon": "go", "so": 10}`; đang làm dở thì `dang_lam` là `{"viec": "chat_cay", "o": [15, 3], "buoc_lam": 42}`, với `buoc_lam` là số bước đã làm.

Số hàng khớp luật bảo toàn. Gỗ: 8 cây cho 80, gồm 60 dựng nhà, 10 trên đất, 10 trên vai. Rơm: 12 bụi cỏ cho 24, 24 cây ngô gặt ngày 3 cho 48, trừ 40 dựng nhà còn 32. Ngô: có sẵn 5, gặt 72, gà ăn 1, còn 76.

`user://luu/o_1.json`

```json
{
  "phien_ban": 1,
  "lang_id": "lang_chinh",
  "vung_id": "lang_cu",
  "ban_do": "lang_cu_m1",
  "ngay": 5,
  "buoc_trong_ngay": 1482,
  "id_ke": 22,
  "nguoi_choi": {"x": 23.5, "y": 4.5, "huong": "len", "tay": null, "dang_lam": null},
  "cong_trinh": [
    {"id": 1, "loai": "nha_nguoi_choi", "o": [9, 7], "dem_da_qua": 0},
    {"id": 2, "loai": "kho_moc1", "o": [17, 7], "dem_da_qua": 0, "ton": {"go": 0, "rom": 32, "ngo": 76, "trung": 1}},
    {"id": 3, "loai": "chuong_ga", "o": [24, 8], "dem_da_qua": 1},
    {"id": 20, "loai": "nha_tranh", "o": [3, 6], "dem_da_qua": 2}
  ],
  "dong": [
    {"id": 21, "o": [21, 3], "mon": "go", "so": 10}
  ],
  "ruong": [
    {"o": [13, 14], "cay": "ngo", "lon": 1, "da_tuoi": false},
    {"o": [14, 14], "cay": "ngo", "lon": 1, "da_tuoi": false}
  ],
  "da_lay": [
    [16, 5], [15, 3], [17, 3], [14, 5], [19, 3], [22, 5],
    [21, 14], [23, 14], [25, 14], [27, 14], [22, 15], [24, 15], [26, 15], [28, 15],
    [21, 16], [23, 16], [25, 16], [27, 16], [21, 3], [23, 3]
  ],
  "vat_nuoi": [
    {"id": 4, "loai": "ga", "chuong": 3, "da_an": false}
  ],
  "dan_lang": [
    {"loai": "chu_kha", "nha": 20, "o": [21, 3], "o_toi": [21, 4], "buoc_di": 12, "moi_ve": false, "viec": {"dong": 21, "mon": "go", "so": 10, "kho": 2, "trang_thai": "dang_ganh"}}
  ]
}
```
