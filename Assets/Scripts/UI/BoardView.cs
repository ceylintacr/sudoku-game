using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>9x9 tahtayı çizer ve hücre animasyonlarını oynatır.</summary>
public class BoardView
{
    public const float Size = 1020f;
    private const float Padding = 14f, Gap = 4f, BoxGap = 14f;
    private const float CellSize = (Size - Padding * 2f - Gap * 6f - BoxGap * 2f) / 9f;

    private readonly MonoBehaviour runner;
    private readonly RectTransform[,] cells = new RectTransform[9, 9];
    private readonly Image[,] images = new Image[9, 9];
    private readonly TextMeshProUGUI[,] values = new TextMeshProUGUI[9, 9];
    private readonly TextMeshProUGUI[,] notes = new TextMeshProUGUI[9, 9];

    public BoardView(MonoBehaviour runner, Transform parent, float y, Action<int, int> onSelect)
    {
        this.runner = runner;
        var frame = Ui.Box(parent, "Board", 0f, y, Size, Size);
        Ui.Paint(frame, Theme.Paper, Shapes.Rounded(36));

        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++)
            {
                int row = r, col = c;
                var cell = Ui.Box(frame, $"Cell {r} {c}", Offset(c) - Size / 2f + CellSize / 2f, Offset(r), CellSize, CellSize);
                Ui.Button(cell, Color.white, 16, () => onSelect(row, col));
                cells[r, c] = cell;
                images[r, c] = cell.GetComponent<Image>();
                notes[r, c] = Ui.Text(cell, "", 29f, Theme.Quiet);
                notes[r, c].lineSpacing = -14f;
                values[r, c] = Ui.Text(cell, "", 64f, Theme.Ink);
            }
    }

    private static float Offset(int index) => Padding + index * (CellSize + Gap) + index / 3 * (BoxGap - Gap);

    public void Refresh(SudokuGame game, Theme theme, int selectedRow, int selectedCol)
    {
        int chosen = selectedRow < 0 ? 0 : game.Value(selectedRow, selectedCol);
        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++)
            {
                int value = game.Value(r, c);
                bool selected = r == selectedRow && c == selectedCol;
                bool wrong = game.ShowAsWrong(r, c);

                images[r, c].color =
                    selected || (value != 0 && value == chosen) ? theme.Strong :
                    selectedRow >= 0 && SudokuGame.Sees(r, c, selectedRow, selectedCol) ? theme.Page :
                    Color.Lerp(theme.Soft, Theme.Paper, 0.72f);

                values[r, c].text = value == 0 ? "" : value.ToString();
                values[r, c].fontStyle = game.IsGiven(r, c) ? FontStyles.Bold : FontStyles.Normal;
                values[r, c].color = wrong ? Theme.Wrong : game.IsGiven(r, c) ? Theme.Ink : theme.Accent;
                if (game.IsInBranch(r, c) && !wrong) values[r, c].color = Theme.Branch.Accent;
                notes[r, c].text = NoteText(game.Notes(r, c));
            }
    }

    // Rakamlar 3x3 düzeninde hep aynı yerde durur, yazılmayanların yeri boş kalır.
    private static string NoteText(int bits)
    {
        if (bits == 0) return "";
        var text = new StringBuilder("<mspace=30>");
        for (int digit = 1; digit <= 9; digit++)
        {
            text.Append((bits >> digit & 1) != 0 ? digit.ToString() : "\u00A0");
            if (digit % 3 == 0 && digit < 9) text.Append('\n');
        }
        return text.ToString();
    }

    public void Pop(int r, int c) => runner.StartCoroutine(Ui.Animate(cells[r, c], 0.18f, t =>
        values[r, c].rectTransform.localScale = Vector3.one * (1f + 0.25f * Mathf.Sin(t * Mathf.PI))));

    public void Shake(int r, int c)
    {
        Vector2 home = new Vector2(Offset(c) - Size / 2f + CellSize / 2f, -Offset(r) - CellSize / 2f);
        runner.StartCoroutine(Ui.Animate(cells[r, c], 0.35f, t =>
            cells[r, c].anchoredPosition = home + Vector2.right * (Mathf.Sin(t * Mathf.PI * 6f) * 10f * (1f - t))));
    }

    /// <summary>Hücreleri verilen sırayla, birbirinin ardından parlatır.</summary>
    public void Wave(List<int> order, Color color, float delay)
    {
        for (int i = 0; i < order.Count; i++)
        {
            int r = order[i] / 9, c = order[i] % 9;
            var flash = Ui.Paint(Ui.Fill(cells[r, c], "Flash"), Color.clear, Shapes.Rounded(16));
            flash.transform.SetAsFirstSibling();
            float wait = i * delay, total = wait + 0.5f;
            runner.StartCoroutine(Ui.Animate(flash, total, t =>
            {
                float progress = Mathf.Clamp01((t * total - wait) / 0.5f);
                float strength = Mathf.Sin(progress * Mathf.PI);
                flash.color = new Color(color.r, color.g, color.b, strength);
                cells[r, c].localScale = Vector3.one * (1f + 0.08f * strength);
                if (t >= 1f) UnityEngine.Object.Destroy(flash.gameObject);
            }));
        }
    }
}
