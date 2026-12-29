using System.Collections.Generic;
using System.Linq;
using Godot;
using VeLang.Core;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>
/// Phát tiếng theo <c>data/tieng.json</c>: tiếng động khi có sự kiện, tiếng nền theo giờ và trời, nhạc thưa có khoảng lặng.
/// Tệp nằm ở <c>res://audio</c>; chưa có tệp thì chỗ đó im lặng, nên tiếng thêm dần được từng cái mà không phải sửa mã.
/// </summary>
public partial class SoundPlayer : Node
{
    /// <summary>Mới có tiếng gà, nên vuốt ve con khác thì im.</summary>
    private const string PoultryWithVoice = "ga";

    private const float FadeSeconds = 3, SilentDb = -60, PitchSpread = 0.06f;

    /// <summary>Đi chừng này ô thì đặt chân một lần. Một vòng dáng đi có hai bước chân.</summary>
    private const float StepTiles = StandingView.StrideTiles / 2;

    /// <summary>Vào game một lúc rồi mới có nhạc.</summary>
    private const double FirstMusicSeconds = 6;

    private readonly Dictionary<string, AudioStream?> _found = [];
    private readonly Dictionary<IReadOnlyList<string>, string> _last = [];
    private readonly List<(double Left, string Key)> _waiting = [];
    private readonly List<(TiengNen Sound, AudioStreamPlayer Player)> _beds = [];
    private GameData _data = null!;
    private SoundData? _sounds;
    private ISimulation _sim = null!;
    private AudioStreamPlayer _effects = null!, _calls = null!, _music = null!;
    private double[] _callsLeft = [];
    private double _musicLeft = FirstMusicSeconds;
    private float _walked;
    private Vector2 _feet;

    public void Setup(GameData data, SoundData sounds, ISimulation sim)
    {
        (_data, _sounds, _sim) = (data, sounds, sim);
        _effects = AddMixer(Volumes.Effects);
        _calls = AddMixer(Volumes.Ambience);
        _music = new AudioStreamPlayer { Bus = Volumes.Music };
        AddChild(_music);
        foreach (TiengNen bed in sounds.Nen)
        {
            if (Find(bed.Tep) is not { } stream) continue;
            if (stream is AudioStreamOggVorbis ogg) ogg.Loop = true;
            AudioStreamPlayer player = new() { Stream = stream, Bus = Volumes.Ambience, VolumeDb = SilentDb };
            AddChild(player);
            _beds.Add((bed, player));
        }
        _callsLeft = [.. sounds.Diem.Select(call => Pick(call.Cach))];
        _feet = Feet();
        foreach (Node button in GetTree().Root.FindChildren("*", nameof(Button), recursive: true, owned: false)) OnNodeAdded(button);
        GetTree().NodeAdded += OnNodeAdded;
        if (sim.State.BuocTrongNgay == 0) Play(SoundData.Sang);
    }

    public override void _ExitTree()
    {
        // Bản lưu bị từ chối thì game đóng trước khi Setup chạy, lúc đó chưa có gì để gỡ.
        if (_sim != null) GetTree().NodeAdded -= OnNodeAdded;
    }

    /// <summary>Nút nào cũng kêu khi bấm, kể cả nút của bảng mở sau này.</summary>
    private void OnNodeAdded(Node node)
    {
        if (node is Button button) button.Pressed += () => Play(SoundData.Nut);
    }

    /// <summary>Phát tiếng của một khóa trong <c>tieng.json</c>. Khóa chưa khai thì im lặng.</summary>
    public void Play(string key)
    {
        if (_sounds?.Tieng.GetValueOrDefault(key) is not { } sound) return;
        if (sound.Cho > 0) _waiting.Add((sound.Cho, key));
        else PlayNow(sound);
    }

    /// <summary>Tiếng việc của người khác, càng xa càng nhỏ.</summary>
    /// <param name="place">Chỗ người đó đứng, tính bằng ô.</param>
    public void PlayWork(string pose, Vector2 place)
    {
        if (_sounds?.Tieng.GetValueOrDefault(SoundData.Dang + pose) is not { } sound) return;
        float near = 1 - Feet().DistanceTo(place) / (float)sound.Tam;
        if (near > 0) PlayOne(_effects, sound.Tep, (float)sound.Am + Mathf.LinearToDb(near));
    }

    private void PlayNow(Tieng sound) => PlayOne(_effects, sound.Tep, (float)sound.Am);

    /// <summary>Gọi sau mỗi bước của lõi: tiếng chân và tiếng của việc đang làm.</summary>
    public void OnStepped()
    {
        if (_sim.State.NguoiChoi.DangLam is { } work && _sounds!.Tieng.GetValueOrDefault(SoundData.Lam + work.Viec) is { } sound)
        {
            int every = _sounds.StepsBetween(work.Viec, _data.CanBang.BuocMoiGiay) ?? int.MaxValue;
            // Bước đầu của việc đã tính là một bước làm, nên nhát đầu rơi vào số 1.
            if ((work.BuocLam - 1) % every == 0) PlayNow(sound);
        }

        Vector2 now = Feet();
        float moved = now.DistanceTo(_feet);
        _feet = now;
        // Đứng lại thì bước kế tiếp kêu ngay khi vừa nhấc chân. Đi xa hơn một ô trong một bước là vừa được đưa sang chỗ khác.
        if (moved is 0 or > 1) _walked = StepTiles;
        else if ((_walked += moved) >= StepTiles)
        {
            _walked = 0;
            Play(SoundData.Buoc + _sim.Map.GroundAt(new Tile(Mathf.FloorToInt(now.X), Mathf.FloorToInt(now.Y))).Id);
        }
    }

    public void OnEvents(IReadOnlyList<IGameEvent> events)
    {
        if (events.Any(e => e is DayStarted))
        {
            // Cả đêm dồn vào một lần, nên chỉ báo sáng và tin vui lớn nhất.
            Play(SoundData.Sang);
            if (events.Any(e => e is VillageLevelUp)) Play(SoundData.LenCap);
            else if (events.Any(e => e is VillagerArrived)) Play(SoundData.DanVe);
            else if (events.OfType<BuildingChanged>().Any(IsFinished)) Play(SoundData.NhaXong);
            return;
        }
        foreach (ActionDone done in events.OfType<ActionDone>()) Play(SoundData.Xong + done.ActionId);
        if (events.Any(e => e is MealEaten)) Play(SoundData.An);
        if (events.Any(e => e is FishCaught)) Play(SoundData.CauDuoc);
        if (events.Any(e => e is BowDrawn)) Play(SoundData.Xong + RuleIds.GiuongCung);
        foreach (ArrowShot shot in events.OfType<ArrowShot>()) Play(shot.Hit ? SoundData.CauDuoc : SoundData.ThaCau);
        if (events.Any(e => e is GearMade)) Play(SoundData.DatNha);
        if (events.Any(e => e is LineCast)) Play(SoundData.ThaCau);
        if (events.Any(e => e is FishBit)) Play(SoundData.CaCan);
        if (events.OfType<AnimalPetted>().Any(e => _sim.Region.VatNuoi.Any(a => a.Id == e.Id && a.Loai == PoultryWithVoice))) Play(SoundData.VuotVe);
        if (events.Any(e => e is FriendshipRaised or RequestDone or QuestDone or DailyTaskDone or ProjectFunded)) Play(SoundData.ThanHon);
        if (events.Any(e => e is ToolGiven)) Play(SoundData.DuocTang);
        if (events.Any(e => e is RuinLayerCleared { Relic: not null })) Play(SoundData.DoCu);
        if (events.Any(e => e is BuildingChanged)) Play(SoundData.DatNha);
        if (events.Any(e => e is MoneyChanged)) Play(SoundData.Xu);
    }

    private bool IsFinished(BuildingChanged change) =>
        _sim.State.Vung.SelectMany(v => v.CongTrinh).FirstOrDefault(c => c.Id == change.BuildingId) is { } building && _data.CongTrinh[building.Loai].IsFinished(building.DemDaQua);

    public override void _Process(double delta)
    {
        if (_sounds == null) return;
        for (int i = _waiting.Count - 1; i >= 0; i--)
        {
            (double left, string key) = _waiting[i];
            if (left > delta) _waiting[i] = (left - delta, key);
            else
            {
                _waiting.RemoveAt(i);
                PlayNow(_sounds.Tieng[key]);
            }
        }
        foreach ((TiengNen bed, AudioStreamPlayer player) in _beds) FadeBed(player, Fits(bed.Khi) ? (float)bed.Am : SilentDb, (float)delta);
        for (int i = 0; i < _callsLeft.Length; i++)
        {
            if ((_callsLeft[i] -= delta) > 0) continue;
            TiengDiem call = _sounds.Diem[i];
            _callsLeft[i] = Pick(call.Cach);
            if (Fits(call.Khi) && Nearness(call.Gan) is > 0 and var near) PlayOne(_calls, call.Tep, (float)call.Am + Mathf.LinearToDb(near));
        }
        PlayMusic(delta);
    }

    /// <summary>To dần, nhỏ dần đều theo độ to nghe được. Nhỏ hẳn rồi thì dừng, để không tốn máy.</summary>
    private static void FadeBed(AudioStreamPlayer player, float target, float delta)
    {
        if (target > SilentDb && !player.Playing) player.Play(GD.Randf() * (float)player.Stream.GetLength());
        if (!player.Playing) return;
        float full = Mathf.DbToLinear(Mathf.Max(target, player.VolumeDb));
        float now = Mathf.MoveToward(Mathf.DbToLinear(player.VolumeDb), target > SilentDb ? Mathf.DbToLinear(target) : 0, full * delta / FadeSeconds);
        player.VolumeDb = Mathf.Max(Mathf.LinearToDb(now), SilentDb);
        if (player.VolumeDb <= SilentDb && target <= SilentDb) player.Stop();
    }

    private void PlayMusic(double delta)
    {
        if (_music.Playing || (_musicLeft -= delta) > 0) return;
        _musicLeft = Pick(_sounds!.Nhac.Nghi);
        TiengNen[] songs = [.. _sounds.Nhac.Bai.Where(song => Fits(song.Khi))];
        if (songs.Length == 0) return;
        TiengNen next = songs[GD.RandRange(0, songs.Length - 1)];
        if (Find(next.Tep) is not { } stream) return;
        (_music.Stream, _music.VolumeDb) = (stream, (float)next.Am);
        _music.Play();
    }

    private bool Fits(KhiPhat? when) => when == null || when.Fits(_data.CanBang.TimeAt(_sim.State.BuocTrongNgay), _sim.IsRaining, _sim.Region.VungId, _sim.Season);

    /// <summary>1 là ngay bên cạnh, 0 là quá xa hoặc lúc này ở vùng này không có thứ phát ra tiếng.</summary>
    private float Nearness(GanCho? near)
    {
        if (near == null) return 1;
        Vector2 feet = Feet();
        return SourcesOf(near).Select(source => 1 - feet.DistanceTo(source) / (float)near.Tam).Append(0).Max();
    }

    private IEnumerable<Vector2> SourcesOf(GanCho near) =>
        near.Dau is { } sign ? _sim.Signs.Where(s => s.ThreadId == sign && s.Active).Select(s => MiddleOf(s.Tile))
        : near.LoiDi is { } way ? _data.BanDo[_sim.Region.BanDo].LoiDi.Where(exit => exit.Vung == way).Select(exit => MiddleOf(exit.O))
        : _sim.Region.VatNuoi.Where(a => a.Loai == near.VatNuoi).Select(a => _sim.Region.CongTrinh.First(c => c.Id == a.Chuong)).Distinct().Select(coop =>
        {
            TileSize size = _data.CongTrinh[coop.Loai].KichThuoc;
            return new Vector2(coop.O.X + size.Cols / 2f, coop.O.Y + size.Rows);
        });

    private static Vector2 MiddleOf(Tile t) => new(t.X + 0.5f, t.Y + 0.5f);

    private Vector2 Feet() => new((float)_sim.State.NguoiChoi.X, (float)_sim.State.NguoiChoi.Y);

    private static double Pick(IReadOnlyList<double> range) => GD.RandRange(range[0], range[1]);

    /// <summary>Lấy một tệp khác lần trước, cao thấp hơi khác nhau, để nghe nhiều không thấy lặp.</summary>
    private void PlayOne(AudioStreamPlayer mixer, IReadOnlyList<string> names, float volumeDb)
    {
        string[] others = [.. names.Where(name => names.Count == 1 || name != _last.GetValueOrDefault(names))];
        string next = _last[names] = others[GD.RandRange(0, others.Length - 1)];
        if (Find(next) is not { } stream) return;
        ((AudioStreamPlaybackPolyphonic)mixer.GetStreamPlayback()).PlayStream(stream, 0, volumeDb, 1 + (float)GD.RandRange(-PitchSpread, PitchSpread));
    }

    private AudioStream? Find(string name)
    {
        if (_found.TryGetValue(name, out AudioStream? stream)) return stream;
        string path = $"res://audio/{name}.ogg";
        return _found[name] = ResourceLoader.Exists(path) ? GD.Load<AudioStream>(path) : null;
    }

    /// <summary>Một loa phát được nhiều tiếng chồng nhau.</summary>
    private AudioStreamPlayer AddMixer(string bus)
    {
        AudioStreamPlayer player = new() { Stream = new AudioStreamPolyphonic { Polyphony = 24 }, Bus = bus };
        AddChild(player);
        player.Play();
        return player;
    }
}
