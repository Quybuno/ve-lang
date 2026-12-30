using VeLang.Data;

namespace VeLang.Core;

/// <summary>Mỗi trục là -1, 0 hoặc 1.</summary>
public readonly record struct MoveInput(int Dx, int Dy, bool Khe = false)
{
    /// <summary>Không bấm hướng nào, dù có giữ phím đi khẽ.</summary>
    public bool IsStill => Dx == 0 && Dy == 0;
}

/// <summary>Việc phím E sẽ làm và ô nó tác động.</summary>
/// <param name="ItemId">Món trong túi sẽ dùng cho việc này, null nếu không dùng gì.</param>
/// <param name="VillagerId">Người sẽ bắt chuyện, null nếu là việc khác.</param>
/// <param name="Animal">Con vật sẽ vuốt ve, null nếu là việc khác.</param>
public readonly record struct Hint(string ActionId, Tile Tile, string? ItemId = null, string? VillagerId = null, TrangThaiVatNuoi? Animal = null);

public interface ICommand;

/// <summary>Phím E: bắt đầu việc mà <see cref="ISimulation.PeekInteract"/> đang báo. Việc <c>ngu</c> xảy ra ngay.</summary>
public sealed record Interact : ICommand;

/// <summary>Ngủ tới 06:00 hôm sau. Lúc nào cũng được, trừ khi đang làm dở việc khác.</summary>
public sealed record Sleep : ICommand;

/// <summary>Đang đứng ở cửa kho với tay trống: lấy một món cho đầy tay.</summary>
public sealed record TakeGoods(string ItemId) : ICommand;

/// <summary>Đang đứng ở cửa kho với tay trống: cả làng để dành chừng này đơn vị của một món, không bán cho thuyền.</summary>
public sealed record SetKeep(string ItemId, int Amount) : ICommand;

/// <summary>Chọn một món trong túi để dùng trước.</summary>
public sealed record SelectItem(string ItemId) : ICommand;

/// <summary>Đang ở bến có thuyền: bán hàng trong kho của làng.</summary>
public sealed record SellGoods(string ItemId, int Amount) : ICommand;

/// <summary>Đang ở bến có thuyền: mua đồ nhẹ, vào thẳng túi.</summary>
public sealed record BuyItem(string ItemId, int Amount) : ICommand;

/// <summary>Mua cần câu của người bán, phải đứng cạnh họ.</summary>
public sealed record BuyRod(string ToolId) : ICommand;

/// <summary>Sửa cần cho hết mòn: bằng hàng trong kho thì ở đâu cũng được, bằng xu thì phải đứng cạnh người bán.</summary>
public sealed record RepairRod(string ToolId, bool WithGoods) : ICommand;

/// <summary>Đang ở bến có thuyền: mua một con giống, về thẳng chuồng còn chỗ.</summary>
public sealed record BuyAnimal(string AnimalId) : ICommand;

/// <summary>Bán một con cho lái buôn ở phố ngày phiên.</summary>
/// <param name="Confirmed">Đã hỏi lại. Con đã đặt tên thì phải hỏi.</param>
public sealed record SellAnimal(int Id, bool Meat, bool Confirmed = false) : ICommand;

/// <summary>Bỏ trứng vào ổ ở chuồng đang đứng trước cửa.</summary>
public sealed record SetBrood(string AnimalId) : ICommand;

/// <summary>Trả xu nới chuồng đang đứng trước cửa.</summary>
public sealed record WidenCoop : ICommand;

/// <summary>Đang đứng trước một người: đưa món đồ cũ mà người đó muốn xem. Có người đáp lễ bằng một ít đồ nhẹ.</summary>
public sealed record GiveRelic(string ItemId) : ICommand;

/// <summary>Đang đứng trước một người: tặng một đơn vị của món đang cầm trên tay. Mỗi người mỗi ngày nhận một lần.</summary>
public sealed record GiveGift(string ItemId) : ICommand;

/// <summary>Đang đứng trước người lo ngày hội: góp một thứ cho hội hôm nay hoặc hội ngày mai.</summary>
/// <param name="GiftId">Id trong <c>gop</c> của hội đó.</param>
public sealed record GiveToFestival(string GiftId) : ICommand;

/// <summary>Đang đứng trước một người: hỏi thăm. Khung trò chuyện mở ra là đã hỏi thăm.</summary>
public sealed record GreetVillager : ICommand;

/// <summary>Góp một thứ cho việc chung, đứng ở đâu cũng góp được. Góp hết phần dư mà việc còn cần, riêng xu thì góp từng lô.</summary>
/// <param name="ItemId">Món hàng, hoặc <see cref="RuleIds.Xu"/>.</param>
public sealed record Contribute(string ProjectId, string ItemId) : ICommand;

/// <summary>Dựng thêm một gian, hoặc đưa nhà mình lên bậc kế, bằng hàng trong kho làng.</summary>
public sealed record ExtendHome(string Id) : ICommand;

/// <summary>Đặt tên cho một con vật ở vùng này.</summary>
public sealed record NameAnimal(int AnimalId, string Name) : ICommand;

/// <summary>Đang đứng trước một người: nhận công cụ người đó tặng.</summary>
public sealed record TakeTool(string ToolId) : ICommand;

/// <summary>Đặt hết hàng trên tay xuống ô đang đứng, để tay không bao giờ kẹt khi kho đầy.</summary>
public sealed record PutDown : ICommand;

/// <summary>Đang đứng trước bếp lửa: nấu một món trong <c>mon_an.json</c> bằng đồ trong kho làng rồi ăn luôn.</summary>
public sealed record Cook(string DishId) : ICommand;

/// <summary>Ăn ngay một miếng món đang ôm trên tay, đứng ở đâu cũng được.</summary>
public sealed record EatHeld : ICommand;

/// <summary>Đang đứng trước bàn làm đồ: làm một món trong <c>do_nghe.json</c> bằng hàng trong kho làng, xong liền.</summary>
public sealed record Craft(string Id) : ICommand;

/// <summary>Đang đứng trước một người đang mời ăn: nhận bát của họ.</summary>
public sealed record AcceptMeal : ICommand;

/// <summary>Nhờ người chơi máy ở lại giúp làng làm một loại việc trước mọi việc khác, tới khi nhờ việc khác hoặc thôi.</summary>

/// <param name="Wish">Một khóa của <c>nho</c> trong <c>ban_choi.json</c>. Null là để họ tự chọn việc.</param>
public sealed record AskHelpers(string CompanionId, string? Wish) : ICommand;

/// <summary>Chào và hỏi chuyện một người chơi máy đứng gần.</summary>
public sealed record GreetCompanion(string CompanionId) : ICommand;

/// <summary>Tặng họ một phần hàng đang ôm.</summary>
public sealed record GiftCompanion(string CompanionId) : ICommand;

/// <summary>Đưa món họ đang xin.</summary>
public sealed record GiveToCompanion(string CompanionId) : ICommand;

/// <summary>Đổi tên và dáng vẻ của người chơi, lúc nào cũng được.</summary>
public sealed record ChangeLook(NhanVat Look) : ICommand;

/// <summary>Đặt mã cho làng trước khi đưa cho bạn lần đầu. Mỗi làng một mã, đặt rồi không đổi.</summary>
public sealed record SetVillageCode(string Code) : ICommand;

/// <summary>Lấy hàng trong kho làng mình gói làm quà.</summary>
public sealed record PackGift(string ItemId, int Amount) : ICommand;

/// <summary>Mở gói quà bạn gửi, đồ nằm trước cửa nhà mình.</summary>
public sealed record OpenGift(QuaTham Gift) : ICommand;

/// <param name="Origin">Ô trên trái của nền.</param>
public sealed record PlaceBuilding(string DefId, Tile Origin) : ICommand;

/// <summary>Chỉ dời được công trình có trong <c>dung_duoc</c> và món đồ của việc chung.</summary>
/// <param name="Turned">Đặt xuống theo hướng kia, chỉ với công trình có <c>xoay</c>.</param>
public sealed record MoveBuilding(int BuildingId, Tile Origin, bool Turned = false) : ICommand;

public enum Result
{
    OK, KHONG_CO_GI, DANG_BAN, KHO_DAY, THIEU_THUC_AN,

    /// <summary>Kho không nhận loại hàng đang cầm, ví dụ thóc còn tươi.</summary>
    KHO_KHONG_NHAN,

    /// <summary>Phải hỏi người chơi chọn món trước, rồi gửi lệnh riêng của việc đó.</summary>
    CHON_MON,
    HET_HAT, SAI_MUA, TUI_DAY,

    /// <summary>Việc này cần một công cụ chưa có, xem <see cref="ISimulation.MissingTool"/>.</summary>
    THIEU_CONG_CU,

    /// <summary>Đứng ở cửa xưởng mà kho không đủ nguyên liệu cho mẻ nào.</summary>
    THIEU_NGUYEN_LIEU,

    /// <summary>Muốn mời cả làng ăn cơm mới mà kho chưa đủ để nấu.</summary>
    THIEU_COM,

    /// <summary>Mệt quá, việc nặng này phải nghỉ hoặc ăn đã.</summary>
    HET_SUC,

    /// <summary>Còn no, ăn bây giờ thì phí.</summary>
    CHUA_DOI,

    /// <summary>Tay đang ôm hàng nên chưa câu được.</summary>
    TAY_BAN,

    /// <summary>Lớp dưới của nền hoang phải chờ tới mai.</summary>
    DE_QUA_DEM,

    /// <summary>Cầu chỉ bắc được ở đúng chỗ nối sang vùng bên kia.</summary>
    SAI_CHO_CAU,

    /// <summary>Đang ở làng bạn, chỉ dạo chơi chứ không làm gì được.</summary>
    LANG_BAN,

    /// <summary>Gói quà này gửi cho làng khác, hoặc đã mở rồi.</summary>
    QUA_LANG_KHAC, QUA_DA_MO,
    THIEU_XU, HET_CHO_NUOI, HET_CHO_KHO,
    CHUA_DU_CAP, VUNG_KHONG_DUNG_NHA,

    /// <summary>Lái buôn đã mua đủ con loại này trong phiên.</summary>
    HET_HAN,

    /// <summary>Con này đã đặt tên, phải hỏi lại trước khi bán.</summary>
    CON_CO_TEN,

    /// <summary>Cung nào cũng hỏng, sửa đã.</summary>
    CUNG_HONG,
    NGOAI_BAN_DO, O_KHONG_XAY_DUOC, VUONG, CHAN_DUONG, THIEU_VAT_LIEU, DA_CO_NHA, CHUA_CO_LEU, NHA_NHO, DANG_DUNG_DO, CHUA_DU_GIAN, SAI_GIAN, CHUA_CO_GIAN, DA_GIUP, CHUA_CO_NHA, CHUA_QUEN, CHUA_RANH, KHONG_THICH, NO_CONG,
}

public interface IGameEvent;

public sealed record DayStarted(int Day) : IGameEvent;

/// <summary>Sáng nay sang mùa mới.</summary>
public sealed record SeasonStarted(string Season) : IGameEvent;

/// <summary>Người chơi vừa bước sang vùng khác.</summary>
public sealed record RegionEntered(string VillageId, string RegionId) : IGameEvent;

/// <summary>Một việc của phím E vừa làm xong và có kết quả.</summary>
public sealed record ActionDone(string ActionId, Tile Tile) : IGameEvent;

/// <summary>Người chơi vừa ăn.</summary>
/// <param name="FoodId">Id món trong <c>mon_an.json</c>, id món hàng ăn ngay, hoặc id người vừa mời.</param>
public sealed record MealEaten(string FoodId) : IGameEvent;

/// <summary>Bụng vừa bắt đầu đói.</summary>
public sealed record BecameHungry : IGameEvent;

/// <summary>Vừa thả câu xuống ô này, kể cả khi thả lại.</summary>
public sealed record LineCast(Tile Tile) : IGameEvent;

/// <summary>Phao vừa chìm.</summary>
public sealed record FishBit(Tile Tile) : IGameEvent;

/// <summary>Được cá.</summary>
public sealed record FishCaught(string ItemId, Tile Tile) : IGameEvent
{
    /// <summary>Xăng-ti-mét, 0 nếu người câu không ghi sổ.</summary>
    public int Length { get; init; }
    public bool Leader { get; init; }

    /// <summary>Lần đầu câu được loài này.</summary>
    public bool NewSpecies { get; init; }

    /// <summary>Dài hơn mọi con cùng loài đã câu.</summary>
    public bool Record { get; init; }
}

/// <summary>Giật trúng con vừa hoặc to, bắt đầu kéo.</summary>
public sealed record FishHooked(Tile Tile, int Size) : IGameEvent;

/// <summary>Cá bí mật ngó mồi rồi bỏ đi vì cần chưa đủ khỏe.</summary>
public sealed record FishTooStrong(Tile Tile, bool Broken = false) : IGameEvent;

/// <summary>Cần còn dưới một phần năm độ bền.</summary>
public sealed record RodWorn(string ToolId) : IGameEvent;
public sealed record RodBroke(string ToolId) : IGameEvent;
public sealed record RodBought(string ToolId) : IGameEvent;
public sealed record RodRepaired(string ToolId) : IGameEvent;

/// <summary>Cá sổng lúc đang kéo.</summary>
public sealed record FishEscaped(Tile Tile, int Size) : IGameEvent;

/// <summary>Vừa tặng quà cho một người.</summary>
/// <param name="Liked">Đúng món người đó thích.</param>
public sealed record GiftGiven(string VillagerId, string ItemId, bool Liked) : IGameEvent;

/// <summary>Đang đứng trước người đã dán lời nhờ này: đưa đủ hàng, lấy từ kho của làng.</summary>
public sealed record HelpRequest(string RequestId) : ICommand;

/// <summary>Dân làng vừa tưới, gặt hay chăm xong một ô ruộng.</summary>
public sealed record FieldTended(string VillagerId, Tile Tile) : IGameEvent;

/// <summary>Sáng nay lúa chín rộ, cả làng gọi nhau ra gặt chung.</summary>
/// <param name="People">Bao nhiêu người ra ruộng.</param>
public sealed record SharedHarvestCalled(int People) : IGameEvent;

/// <summary>Ô lúa cuối của buổi gặt chung vừa xong.</summary>
public sealed record SharedHarvestDone : IGameEvent;

/// <summary>Người chơi vừa mời cả làng ăn cơm mới.</summary>
/// <param name="Tonight">Ăn ngay tối nay; không thì là tối tạnh ráo gần nhất.</param>
public sealed record MealPlanned(bool Tonight) : IGameEvent;

/// <summary>Người chơi vừa nghe trọn một kỳ chuyện.</summary>
/// <param name="Last">Hết mạch chuyện này.</param>
public sealed record StoryHeard(string ThreadId, int Part, bool Last) : IGameEvent;

/// <summary>Sáng nay quán có thêm một lời nhờ.</summary>
public sealed record RequestPosted(string RequestId) : IGameEvent;

/// <summary>Người chơi vừa giúp xong một lời nhờ.</summary>
public sealed record RequestDone(string RequestId) : IGameEvent;

/// <summary>Người chơi vừa góp một thứ cho ngày hội.</summary>
public sealed record FestivalGiftGiven(string GiftId) : IGameEvent;

/// <summary>Sáng nay một người đã thân để quà trước cửa nhà người chơi.</summary>
public sealed record NeighborGiftLeft(string VillagerId, IReadOnlyDictionary<string, int> Goods) : IGameEvent;

/// <summary>Tối nay một người đã thân sẽ sang nhà người chơi ngồi chơi.</summary>
public sealed record NeighborWillCall(string VillagerId) : IGameEvent;

/// <summary>Một người vừa thân với người chơi hơn một mức.</summary>
/// <param name="Level">Mức mới, đếm từ 1.</param>
public sealed record FriendshipRaised(string VillagerId, int Level) : IGameEvent;

/// <summary>Vừa hỏi thăm một người, lần đầu trong ngày.</summary>
public sealed record VillagerGreeted(string VillagerId) : IGameEvent;

/// <summary>Người chơi vừa bán một lô hàng.</summary>
public sealed record GoodsSold(string ItemId, int Amount, int Earned) : IGameEvent;

/// <summary>Vừa xong một việc trong sổ, việc đầu tiên hoặc việc của làng.</summary>
public sealed record QuestDone(string QuestId) : IGameEvent;

/// <summary>Xong hết các việc đầu tiên, từ đây sổ có đủ mọi phần.</summary>
public sealed record FirstStepsDone : IGameEvent;

/// <summary>Vừa xong một việc hôm nay.</summary>
public sealed record DailyTaskDone(string TaskId) : IGameEvent;

/// <summary>Nghe trọn mạch chuyện, làng có thêm một việc chung.</summary>
public sealed record ProjectOpened(string ProjectId) : IGameEvent;

/// <summary>Người chơi vừa góp một thứ cho việc chung.</summary>
public sealed record ProjectHelped(string ProjectId, string ItemId, int Amount) : IGameEvent;

/// <summary>Việc chung vừa góp đủ, sáng mai món đồ có mặt trong làng.</summary>
public sealed record ProjectFunded(string ProjectId) : IGameEvent;

/// <summary>Sáng nay món đồ của việc chung đã đứng trong làng.</summary>
public sealed record ProjectBuilt(string ProjectId, int BuildingId) : IGameEvent;

/// <summary>Vừa vuốt ve một con vật.</summary>
public sealed record AnimalPetted(int Id) : IGameEvent;

/// <summary>Dân làng vừa tặng một công cụ.</summary>
public sealed record ToolGiven(string VillagerId, string ToolId) : IGameEvent;

/// <summary>Vừa dọn xong một lớp của nền nhà hoang.</summary>
/// <param name="Origin">Ô trên trái của nền.</param>
/// <param name="Layer">Chỉ số của lớp vừa dọn.</param>
/// <param name="Relic">Món đồ cũ vừa lộ ra, null nếu chưa tới lớp cuối.</param>
public sealed record RuinLayerCleared(Tile Origin, int Layer, string? Relic) : IGameEvent;

/// <summary>Một người chơi máy vừa làm thay đổi làng. Tách khỏi việc của người chơi, để không phát tiếng và không báo tin thay cho họ.</summary>
/// <param name="What">Sự kiện mà việc đó sinh ra.</param>
public sealed record CompanionDid(string CompanionId, string RegionId, IGameEvent What) : IGameEvent;

/// <summary>Một người chơi máy vừa đặt móng một công trình trên đất của mình.</summary>
public sealed record CompanionBuilt(string CompanionId, string DefId) : IGameEvent;

/// <summary>Người chơi máy vừa đóng xong một công trình, của mình hoặc của làng.</summary>
/// <param name="CompanionId">Người gõ nhát cuối.</param>
/// <param name="Helpers">Mọi người đang cùng đóng, kể cả người gõ nhát cuối.</param>
public sealed record CompanionFinished(string CompanionId, int BuildingId, string DefId, string? Owner, IReadOnlyList<string> Helpers) : IGameEvent;

/// <summary>Người chơi máy vừa cất hàng.</summary>
/// <param name="ForVillage">Vào kho làng, không phải kho riêng.</param>
public sealed record CompanionStored(string CompanionId, string ItemId, int Amount, bool ForVillage) : IGameEvent;

/// <summary>Người chơi máy vừa buôn bán xong một chuyến ở bến.</summary>
/// <param name="Earned">Bán được mấy xu.</param>
/// <param name="Spent">Mua hết mấy xu.</param>
/// <param name="ForVillage">Tiền vào ví chung của làng, không phải tiền riêng.</param>
public sealed record CompanionTraded(string CompanionId, int Earned, int Spent, bool ForVillage) : IGameEvent;

/// <summary>Một thứ bị lấy đi vừa mọc lại giữa ngày.</summary>
public sealed record ResourceGrown(string RegionId, Tile Tile) : IGameEvent;

/// <summary>Người chơi vừa làm xong một món ở bàn.</summary>
public sealed record GearMade(string Id) : IGameEvent;

/// <summary>Vừa giương cung.</summary>
public sealed record BowDrawn(Tile Tile) : IGameEvent;

/// <summary>Vừa thả tên.</summary>
public sealed record ArrowShot(string Animal, Tile Tile, bool Hit) : IGameEvent;

/// <summary>Một con thú vừa bỏ chạy.</summary>
public sealed record AnimalFled(string Animal, Tile Tile) : IGameEvent;

/// <summary>Một người chơi máy gặp chỗ không ổn, để người làm game xem lại.</summary>
/// <param name="Activity">Việc đang định làm.</param>
/// <param name="Standing">Ô đang đứng.</param>
/// <param name="Goal">Ô muốn tới.</param>
public sealed record CompanionStuck(string CompanionId, CompanionProblem Problem, string Activity, string RegionId, Tile Standing, Tile Goal) : IGameEvent;

public sealed record CompanionGreeted(string CompanionId, KyNiem? Told) : IGameEvent;
public sealed record CompanionGifted(string CompanionId, string ItemId, bool Liked) : IGameEvent;
public sealed record CompanionGiven(string CompanionId, string ItemId, int Amount) : IGameEvent;
public sealed record CompanionRequested(string CompanionId, string ItemId, int Amount) : IGameEvent;

public enum CompanionProblem
{
    /// <summary>Không có đường tới.</summary>
    KHONG_CO_DUONG,

    /// <summary>Có đường mà đi mãi không tới.</summary>
    DI_MAI_KHONG_TOI,

    /// <summary>Tới nơi, đích vẫn còn đó mà phím E không cho làm.</summary>
    TOI_NOI_KHONG_LAM_DUOC,

    /// <summary>Hàng đã cầm trên tay mà không kho nào cất được, phải đặt xuống đất.</summary>
    KHONG_CO_CHO_CAT,
}

/// <summary>Đống hàng mới có, thay đổi số lượng, hoặc vừa hết và không còn trong trạng thái.</summary>
public sealed record PileChanged(int PileId) : IGameEvent;

/// <param name="Amount">Lượng tồn sau khi thay đổi.</param>
public sealed record StorageChanged(int BuildingId, string ItemId, int Amount) : IGameEvent;

/// <param name="Amount">Số còn lại trong túi, 0 là hết.</param>
public sealed record BagChanged(string ItemId, int Amount) : IGameEvent;

/// <param name="Amount">Số xu sau khi thay đổi.</param>
public sealed record MoneyChanged(int Amount) : IGameEvent;

/// <summary>Một con vật vừa được ăn, dù ai cho.</summary>
public sealed record AnimalFed(int Id) : IGameEvent;
public sealed record AnimalSold(int Id, string AnimalId, bool Meat, int Xu) : IGameEvent;
/// <summary>Lái buôn đã dắt con vật đi.</summary>
public sealed record AnimalLeft(int Id) : IGameEvent;
public sealed record AnimalsBorn(string AnimalId, int CoopId, int Count) : IGameEvent;
public sealed record NestFilled(string AnimalId, int CoopId) : IGameEvent;
public sealed record CoopWidened(int CoopId) : IGameEvent;

/// <summary>Xưởng này vừa bắt đầu làm, dù ai làm.</summary>
/// <param name="ItemId">Món chính sáng mai sẽ có.</param>
public sealed record WorkshopStarted(int BuildingId, string ItemId, int Batches) : IGameEvent;

/// <summary>Con vật mới về chuồng.</summary>
public sealed record AnimalArrived(string AnimalId, int CoopId) : IGameEvent;

/// <summary>Công trình vừa đặt, cao thêm, xong hoặc dời chỗ.</summary>
/// <param name="Stage">Tên hình đang hiện, một phần tử của <c>hinh</c>.</param>
public sealed record BuildingChanged(int BuildingId, string Stage) : IGameEvent;

public sealed record HomeStarted(string Id) : IGameEvent;
public sealed record HomeExtended(string Id) : IGameEvent;

/// <summary>Sáng nay làng vừa lên cấp.</summary>
/// <param name="Level">Cấp mới, đếm từ 1.</param>
public sealed record VillageLevelUp(string VillageId, int Level) : IGameEvent;

/// <summary>Đêm qua dựng xong công trình khép lại cốt truyện chính. Mỗi công trình như vậy chỉ báo một lần.</summary>
public sealed record StoryCompleted(string DefId) : IGameEvent;

/// <summary>Một hộ vừa dọn về, đang đứng ở lối vào làng.</summary>
public sealed record VillagerArrived(string VillagerId, int HouseId) : IGameEvent;

/// <summary>Dân làng vừa lấy hàng từ một đống lên vai.</summary>
public sealed record HaulPicked(string VillagerId, string ItemId, int Amount) : IGameEvent;

/// <summary>Dân làng vừa cất hàng trên vai vào kho.</summary>
public sealed record HaulDelivered(string VillagerId, string ItemId, int Amount) : IGameEvent;

/// <summary>Nhận giúp một buổi cho người đang đứng trước mặt.</summary>
public sealed record AcceptShift : ICommand;

/// <summary>Thôi buổi đang giúp dở, không mất gì.</summary>
public sealed record DropShift : ICommand;

/// <summary>Đưa lại một thẻ công cho người đang đứng trước mặt để nhờ giúp.</summary>
public sealed record SpendTag : ICommand;

/// <summary>Sáng ra giỏ của người này có thêm hàng.</summary>
public sealed record BasketStocked(string VillagerId, string ItemId, int Amount) : IGameEvent;

/// <summary>Người khác sang lấy món trong giỏ về dùng.</summary>
public sealed record BasketTaken(string VillagerId, string TakerId, string ItemId, int Amount) : IGameEvent;

/// <summary>Người chơi mua trong giỏ.</summary>
public sealed record BasketBought(string VillagerId, string ItemId, int Amount) : IGameEvent;

/// <summary>Người chơi bán cho họ món đang cần.</summary>
public sealed record BasketSold(string VillagerId, string ItemId, int Amount) : IGameEvent;

/// <summary>Người này gánh hàng tới kho vì đã nhận lại thẻ công.</summary>
public sealed record GoodsCarried(string VillagerId, IReadOnlyDictionary<string, int> Goods) : IGameEvent;

public sealed record ShiftDone(string VillagerId) : IGameEvent;
public sealed record TagUsed(string VillagerId) : IGameEvent;
public sealed record SkillRaised(string SkillId, int Level) : IGameEvent;

/// <summary>Người chơi có mặt lúc đang có chuyện.</summary>
public sealed record HappeningSeen(string Id) : IGameEvent;

/// <summary>Được nghe kể lại chuyện hôm nay ở chỗ tụ họp.</summary>
public sealed record HappeningTold(string Id, bool Present) : IGameEvent;

/// <summary>Mua một dòng ở quầy trước mặt, giá đang nói.</summary>
public sealed record BuyWare(string Ware) : ICommand;

/// <summary>Xin bớt.</summary>
public sealed record Haggle(string Ware) : ICommand;

/// <summary>Làm bộ bỏ đi.</summary>
public sealed record WalkAway(string Ware) : ICommand;

/// <summary>Bán cho người ở phố món họ đang mua.</summary>
public sealed record SellWare(string ItemId, int Amount) : ICommand;

/// <summary>Tặng người ở phố món đang cầm trên tay.</summary>
public sealed record GiftStall : ICommand;

/// <summary>Chào người ở quầy, lần đầu trong ngày thì thân thêm.</summary>
public sealed record GreetStall : ICommand;

public sealed record WareBought(string Person, string Kind, string Key, int Price) : IGameEvent;
public sealed record Bargained(string Person, string Mood, int Price) : IGameEvent;
public sealed record CalledBack(string Person, bool Called) : IGameEvent;
public sealed record NewsHeard(string News) : IGameEvent;
public sealed record ScarceRumoured(IReadOnlyList<string> Items) : IGameEvent;
public sealed record RecipeLearned(string DishId) : IGameEvent;
public sealed record WareDelivered(string Id) : IGameEvent;
