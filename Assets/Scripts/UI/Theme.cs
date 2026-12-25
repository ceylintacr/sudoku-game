using UnityEngine;

/// <summary>Bir ekranın pudralı renk takımı. Her seviyenin ve dal modunun kendi takımı vardır.</summary>
public class Theme
{
    public readonly Color Page, Soft, Strong, Accent;

    public static readonly Color Ink = Hex("#453A45"), Quiet = Hex("#7A6A76"), Paper = Hex("#FFFDFB"), Wrong = Hex("#C2415C");

    public static readonly Theme Branch = new Theme("#EEE8F6", "#E6DDF2", "#C9B8E2", "#6F5199");

    private static readonly Theme[] Levels =
    {
        new Theme("#E6EEF5", "#E3ECF4", "#B9CFE5", "#46698F"), // toz mavi
        new Theme("#E8F0E6", "#E4EEE2", "#BAD4B6", "#48734C"), // adaçayı
        new Theme("#F7F0DC", "#F6EED6", "#E8D399", "#7C5F14"), // tereyağı
        new Theme("#FAEBE1", "#F8E7DB", "#EFC3A7", "#99522B"), // şeftali
        new Theme("#F9E8EC", "#F6E1E6", "#E8B6C3", "#9C3F5A"), // gül kurusu
    };

    public static Theme For(Difficulty level) => Levels[(int)level];

    private Theme(string page, string soft, string strong, string accent)
    {
        Page = Hex(page);
        Soft = Hex(soft);
        Strong = Hex(strong);
        Accent = Hex(accent);
    }

    private static Color Hex(string code)
    {
        ColorUtility.TryParseHtmlString(code, out Color color);
        return color;
    }
}
