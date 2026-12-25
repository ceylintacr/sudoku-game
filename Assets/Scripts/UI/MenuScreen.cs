using System;
using TMPro;
using UnityEngine;

/// <summary>Seviye seçimi. Her seviyenin zorluğu, dalındaki dolu yaprak sayısıyla da görünür.</summary>
public class MenuScreen
{
    private const float Width = 960f;

    public readonly GameObject Root;

    public MenuScreen(Transform canvas, Action<Difficulty> onPick, Action onLanguage)
    {
        var page = Ui.Fill(canvas, "Menu");
        Ui.Paint(page, new Color(0.984f, 0.957f, 0.953f)).raycastTarget = true;
        Root = page.gameObject;

        var column = Ui.Column(page, 1730f);
        var language = Ui.Box(column, "Language", Width / 2f - 110f, 60f, 220f, 88f);
        Ui.Button(language, Theme.Paper, 30, onLanguage);
        Ui.Text(language, Texts.OtherLanguage, 34f, Theme.Ink);

        Ui.Text(Ui.Box(column, "Title", 0f, 230f, Width, 170f), "Sudoku", 150f, Theme.Ink, bold: true);
        Ui.Text(Ui.Box(column, "Pick", 0f, 405f, Width, 60f), Texts.Pick, 40f, Theme.Quiet);

        float y = 530f;
        foreach (Difficulty level in Enum.GetValues(typeof(Difficulty)))
        {
            AddLevel(column, level, y, onPick);
            y += 228f;
        }
    }

    private static void AddLevel(Transform column, Difficulty level, float y, Action<Difficulty> onPick)
    {
        Theme theme = Theme.For(level);
        var card = Ui.Box(column, level.ToString(), 0f, y, Width, 204f);
        Ui.Button(card, theme.Strong, 44, () => onPick(level));

        var name = Ui.Text(card, Texts.Name(level), 54f, Theme.Ink, TextAlignmentOptions.TopLeft, bold: true);
        name.margin = new Vector4(48f, 40f, 0f, 0f);
        var about = Ui.Text(card, Texts.About(level), 34f, Theme.Ink, TextAlignmentOptions.BottomLeft);
        about.margin = new Vector4(48f, 0f, 0f, 42f);

        float best = PlayerPrefs.GetFloat(BestKey(level), 0f);
        if (best > 0f)
        {
            var time = Ui.Text(card, Texts.Best(Ui.Time(best)), 32f, Theme.Ink, TextAlignmentOptions.BottomRight);
            time.margin = new Vector4(0f, 0f, 48f, 42f);
        }

        // sap ve beş yaprak; dolu yaprak sayısı zorluk
        var stem = Ui.Box(card, "Stem", 320f, 66f, 230f, 6f);
        Ui.Paint(stem, theme.Accent, Shapes.Rounded(3));
        for (int i = 0; i < 5; i++)
        {
            bool up = i % 2 == 0;
            var leaf = Ui.Box(card, "Leaf", 232f + i * 46f, up ? 24f : 58f, 62f, 56f);
            leaf.localRotation = Quaternion.Euler(0f, 0f, up ? 42f : -42f);
            Color color = i <= (int)level ? theme.Accent : theme.Page;
            Ui.Paint(leaf, color, Shapes.Leaf);
        }
        stem.SetAsLastSibling();
    }

    public static string BestKey(Difficulty level) => "best-" + (int)level;
}
