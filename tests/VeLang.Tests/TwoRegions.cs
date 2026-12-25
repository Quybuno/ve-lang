using VeLang.Data;

namespace VeLang.Tests;

/// <summary>Dữ liệu thật thêm một vùng thứ hai, nối với làng cũ bằng một lối đi ở mép dưới.</summary>
internal static class TwoRegions
{
    public const string Village = "data/ban_do/lang_cu_m1.json", Riverside = "data/ban_do/bai_song_thu.json";

    /// <summary>Lối đi ở làng cũ và ô đứng khi từ bãi sông về.</summary>
    public static readonly Tile VillageExit = new(20, 23), VillageArrival = new(20, 22);

    /// <summary>Lối đi ở bãi sông và ô đứng khi từ làng cũ sang.</summary>
    public static readonly Tile RiversideExit = new(5, 0), RiversideArrival = new(9, 4);

    public static Dictionary<string, string> Files()
    {
        Dictionary<string, string> files = TestWorld.Files();
        files[Village] = files[Village].Replace("\"diem_nghi\"",
            """
            "loi_di": [{"o": [20, 23], "vung": "bai_song", "toi": [9, 4]}],
              "diem_nghi"
            """);
        files[Riverside] =
            """
            {
              "id": "bai_song_thu",
              "lang_id": "lang_chinh",
              "vung_id": "bai_song",
              "kich_thuoc": [14, 12],
              "loi_vao": [0, 1],
              "loi_di": [{"o": [5, 0], "vung": "lang_cu", "toi": [20, 22]}],
              "diem_nghi": [13, 8],
              "cong_trinh": [],
              "nen": [
                "..............",
                "..............",
                "..............",
                "..............",
                "..............",
                "..............",
                "T.T.T.........",
                "..............",
                "r.r.r.r.......",
                "..............",
                "~~~~~~~~~~~~~~",
                "~~~~~~~~~~~~~~"
              ]
            }
            """;
        return files;
    }
}
