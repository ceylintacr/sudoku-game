using System;
using UnityEngine;

/// <summary>Oyun bitince tahtanın üstünde açılan kart; kazanınca yapraklar düşer.</summary>
public static class ResultScreen
{
    public static void Open(MonoBehaviour runner, Transform game, SudokuGame result, float time, bool newBest,
                            Action onAgain, Action onMenu)
    {
        Theme theme = Theme.For(result.Level);
        var shade = Ui.Fill(game, "Result");
        var dim = Ui.Paint(shade, Color.clear);
        dim.raycastTarget = true;
        if (result.Won) DropLeaves(runner, shade);

        var card = Ui.Box(shade, "Card", 0f, 470f, 840f, 620f);
        Ui.Paint(card, Theme.Paper, Shapes.Rounded(48));
        Ui.Text(Ui.Box(card, "Title", 0f, 64f, 760f, 110f), result.Won ? Texts.WonTitle : Texts.LostTitle, 84f, Theme.Ink, bold: true);
        Ui.Text(Ui.Box(card, "Info", 0f, 184f, 720f, 100f),
                result.Won ? Texts.Won(Texts.Name(result.Level), Ui.Time(time)) : Texts.LostInfo, 36f, Theme.Quiet);
        if (newBest) Ui.Text(Ui.Box(card, "Best", 0f, 278f, 720f, 50f), Texts.NewBest, 36f, theme.Accent, bold: true);

        AddButton(card, 346f, theme.Strong, Texts.Again, onAgain);
        AddButton(card, 470f, theme.Page, Texts.BackToMenu, onMenu);

        runner.StartCoroutine(Ui.Animate(card, 0.25f, t =>
        {
            float eased = 1f - (1f - t) * (1f - t);
            card.localScale = Vector3.one * Mathf.Lerp(0.92f, 1f, eased);
            dim.color = new Color(Theme.Ink.r, Theme.Ink.g, Theme.Ink.b, 0.35f * eased);
        }));
    }

    private static void AddButton(Transform card, float y, Color color, string label, Action onClick)
    {
        var rect = Ui.Box(card, label, 0f, y, 680f, 106f);
        Ui.Button(rect, color, 34, onClick);
        Ui.Text(rect, label, 42f, Theme.Ink, bold: true);
    }

    private static void DropLeaves(MonoBehaviour runner, RectTransform parent)
    {
        float height = parent.rect.height;
        for (int i = 0; i < 40; i++)
        {
            var leaf = Ui.Box(parent, "Leaf", UnityEngine.Random.Range(-560f, 560f), -80f, 64f, 58f);
            Ui.Paint(leaf, Theme.For((Difficulty)(i % 5)).Strong, Shapes.Leaf);
            float x = leaf.anchoredPosition.x, sway = UnityEngine.Random.Range(30f, 90f), spin = UnityEngine.Random.Range(-220f, 220f);
            float start = UnityEngine.Random.Range(0f, 0.45f);
            runner.StartCoroutine(Ui.Animate(leaf, 4f, t =>
            {
                float fall = Mathf.Clamp01((t - start) / 0.55f);
                leaf.anchoredPosition = new Vector2(x + Mathf.Sin(fall * 9f) * sway, 60f - fall * (height + 160f));
                leaf.localRotation = Quaternion.Euler(0f, 0f, fall * spin);
            }));
        }
    }
}
