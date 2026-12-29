using System.Globalization;
using VeLang.Data;

namespace VeLang.Game;

/// <summary>Chữ về chiều dài, cân nặng của cá, dùng chung cho tấm khoe và sổ cá.</summary>
public static class FishText
{
    public static string Size(DisplayData display, GameData data, string itemId, int length)
    {
        int grams = 0;
        foreach (Ca fish in data.Ca)
            if (fish.Mon == itemId) grams = fish.Grams(length);
        string weight = grams < 1000 ? $"{grams} g" : (grams / 1000.0).ToString("0.#", CultureInfo.InvariantCulture).Replace('.', ',') + " kg";
        return $"{length} cm · {weight}";
    }
}
