using Godot;

namespace VeLang.Game;

/// <summary>Ba mức âm lượng người chơi chỉnh được, từ 0 tới 10, giữ trong <c>user://cai_dat.cfg</c>. Tách khỏi bản lưu nên chơi lại từ đầu vẫn còn.</summary>
public static class Volumes
{
    public const int Max = 10;

    /// <summary>Tên bus trong <c>default_bus_layout.tres</c>, cũng là khóa trong tệp cài đặt.</summary>
    public const string Music = "Nhac", Ambience = "TiengNen", Effects = "TiengDong";

    private const string Path = "user://cai_dat.cfg", Section = "am_luong";
    private const int Default = 8;

    private static readonly string[] Buses = [Music, Ambience, Effects];

    /// <summary>Chưa có tệp, hoặc tệp hỏng, thì dùng mức mặc định.</summary>
    public static void Load()
    {
        ConfigFile file = new();
        file.Load(Path);
        foreach (string bus in Buses)
        {
            Variant saved = file.GetValue(Section, bus, Default);
            Apply(bus, saved.VariantType == Variant.Type.Int ? Mathf.Clamp(saved.AsInt32(), 0, Max) : Default);
        }
    }

    public static int Of(string bus) => Mathf.RoundToInt(Mathf.DbToLinear(AudioServer.GetBusVolumeDb(AudioServer.GetBusIndex(bus))) * Max);

    public static void Set(string bus, int level)
    {
        Apply(bus, level);
        ConfigFile file = new();
        file.Load(Path);   // giữ nguyên các cài đặt khác trong cùng tệp
        foreach (string each in Buses) file.SetValue(Section, each, Of(each));
        if (file.Save(Path) is var problem and not Error.Ok) GD.PrintErr($"Không ghi được {Path}: {problem}");
    }

    private static void Apply(string bus, int level) =>
        AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex(bus), Mathf.LinearToDb((float)level / Max));
}
