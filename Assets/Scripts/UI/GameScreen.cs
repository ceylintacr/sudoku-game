using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Oyun ekranı: üst bilgi, tahta, dal düğmeleri, araçlar ve rakamlar.</summary>
public class GameScreen : MonoBehaviour
{
    private const float Width = BoardView.Size;

    private SudokuGame game;
    private Theme theme;
    private BoardView board;
    private Action<SudokuGame, float> onFinished;
    private int row = -1, col = -1;
    private bool noteMode, finished;
    private float elapsed;
    private string message;
    private float messageUntil;
    private readonly bool[] unitDone = new bool[27];

    private Image page;
    private RectTransform column;
    private TextMeshProUGUI info, clock, hintLabel;
    private readonly Image[] hearts = new Image[SudokuGame.MaxLives];
    private readonly Button[] digits = new Button[10];
    private readonly TextMeshProUGUI[] digitLabels = new TextMeshProUGUI[10], counts = new TextMeshProUGUI[10];
    private Button undo, erase, notes, hint, startBranch, keepBranch, discardBranch;

    public static GameScreen Open(Transform canvas, SudokuGame game, Action onMenu, Action<SudokuGame, float> onFinished)
    {
        var screen = Ui.Fill(canvas, "Game").gameObject.AddComponent<GameScreen>();
        screen.game = game;
        screen.onFinished = onFinished;
        screen.Build(onMenu);
        game.Changed += screen.Refresh;
        game.Mistake += (r, c) => screen.board.Shake(r, c);
        for (int unit = 0; unit < 27; unit++) screen.unitDone[unit] = screen.IsDone(unit);
        screen.Refresh();
        return screen;
    }

    private void Build(Action onMenu)
    {
        page = Ui.Paint((RectTransform)transform, Color.white);
        page.raycastTarget = true;
        column = Ui.Column(transform, 1730f);

        var menu = Ui.Box(column, "Menu", -Width / 2f + 95f, 50f, 190f, 92f);
        Ui.Button(menu, Theme.Paper, 30, onMenu);
        Ui.Text(menu, Texts.Menu, 36f, Theme.Ink);
        Ui.Text(Ui.Box(column, "Level", 0f, 44f, 520f, 60f), Texts.Name(game.Level), 46f, Theme.Ink, bold: true);
        clock = Ui.Text(Ui.Box(column, "Clock", 0f, 100f, 300f, 50f), "", 36f, Theme.Quiet);
        for (int i = 0; i < hearts.Length; i++)
            hearts[i] = Ui.Paint(Ui.Box(column, "Life", Width / 2f - 158f + i * 66f, 66f, 58f, 58f), Color.white, Shapes.Heart);

        info = Ui.Text(Ui.Box(column, "Info", 0f, 160f, Width, 56f), "", 34f, Theme.Ink);
        board = new BoardView(this, column, 226f, Select);

        float y = 226f + BoardView.Size + 26f;
        startBranch = Wide("Start branch", 0f, y, Width, () => game.StartBranch(), Texts.StartBranch);
        discardBranch = Wide("Discard branch", -Width / 4f - 5f, y, Width / 2f - 10f, () => game.DiscardBranch(), Texts.DiscardBranch);
        keepBranch = Wide("Keep branch", Width / 4f + 5f, y, Width / 2f - 10f, KeepBranch, Texts.KeepBranch);

        y += 126f;
        undo = Tool(0, y, Texts.Undo, () => game.Undo());
        erase = Tool(1, y, Texts.Erase, () => { if (row >= 0) game.Erase(row, col); });
        notes = Tool(2, y, Texts.Notes, () => { noteMode = !noteMode; Refresh(); });
        hint = Tool(3, y, "", UseHint);
        hintLabel = hint.GetComponentInChildren<TextMeshProUGUI>();

        y += 122f;
        const float gap = 10f, width = (Width - gap * 8f) / 9f;
        for (int digit = 1; digit <= 9; digit++)
        {
            int number = digit;
            var key = Ui.Box(column, "Digit " + digit, (digit - 5) * (width + gap), y, width, 166f);
            digits[digit] = Ui.Button(key, Theme.Paper, 28, () => Press(number));
            digitLabels[digit] = Ui.Text(key, digit.ToString(), 68f, Theme.Ink);
            digitLabels[digit].margin = new Vector4(0f, 0f, 0f, 34f);
            counts[digit] = Ui.Text(key, "", 28f, Theme.Quiet, TextAlignmentOptions.Bottom);
            counts[digit].margin = new Vector4(0f, 0f, 0f, 16f);
        }
    }

    private Button Wide(string name, float x, float y, float width, Action onClick, string label)
    {
        var rect = Ui.Box(column, name, x, y, width, 104f);
        var button = Ui.Button(rect, Color.white, 34, onClick);
        Ui.Text(rect, label, 42f, Theme.Ink, bold: true);
        return button;
    }

    private Button Tool(int index, float y, string label, Action onClick)
    {
        const float gap = 10f, width = (Width - gap * 3f) / 4f;
        var rect = Ui.Box(column, label, (index - 1.5f) * (width + gap), y, width, 100f);
        var button = Ui.Button(rect, Theme.Paper, 30, onClick);
        Ui.Text(rect, label, 38f, Theme.Ink);
        return button;
    }

    // ─── Oyuncu girişi ────────────────────────────────────────────────────────

    public void Select(int r, int c)
    {
        (row, col) = (r, c);
        Refresh();
    }

    public void Press(int digit)
    {
        if (row < 0 || game.Over || game.IsGiven(row, col)) return;
        if (noteMode)
        {
            game.ToggleNote(row, col, digit);
        }
        else if (game.Value(row, col) != digit)
        {
            game.Enter(row, col, digit);
            board.Pop(row, col);
        }
    }

    private void KeepBranch()
    {
        if (!game.KeepBranch() && !game.Over) Say(Texts.BranchWrong);
    }

    private void UseHint()
    {
        if (!(game.UseHint(row, col) is (int r, int c))) return;
        Select(r, c);
        board.Pop(r, c);
    }

    private void Say(string text)
    {
        message = text;
        messageUntil = Time.unscaledTime + 4f;
        Refresh();
    }

    private void Update()
    {
        if (finished) return;
        elapsed += Time.unscaledDeltaTime;
        clock.text = Ui.Time(elapsed);
        if (message != null && Time.unscaledTime > messageUntil)
        {
            message = null;
            Refresh();
        }
        if (Keyboard.current != null) ReadKeyboard(Keyboard.current);
    }

    private void ReadKeyboard(Keyboard keys)
    {
        for (int digit = 1; digit <= 9; digit++)
            if (keys[Key.Digit1 + digit - 1].wasPressedThisFrame || keys[Key.Numpad1 + digit - 1].wasPressedThisFrame) Press(digit);

        int down = (keys.downArrowKey.wasPressedThisFrame ? 1 : 0) - (keys.upArrowKey.wasPressedThisFrame ? 1 : 0);
        int right = (keys.rightArrowKey.wasPressedThisFrame ? 1 : 0) - (keys.leftArrowKey.wasPressedThisFrame ? 1 : 0);
        if (down != 0 || right != 0)
            Select(row < 0 ? 4 : (row + down + 9) % 9, row < 0 ? 4 : (col + right + 9) % 9);

        if (keys.nKey.wasPressedThisFrame) notes.onClick.Invoke();
        if (keys.zKey.wasPressedThisFrame) undo.onClick.Invoke();
        if (keys.backspaceKey.wasPressedThisFrame || keys.deleteKey.wasPressedThisFrame) erase.onClick.Invoke();
    }

    // ─── Görünüm ──────────────────────────────────────────────────────────────

    private void Refresh()
    {
        theme = game.Branching ? Theme.Branch : Theme.For(game.Level);
        page.color = theme.Page;
        board.Refresh(game, theme, row, col);

        info.text = message ?? (game.Branching ? Texts.BranchInfo : "");
        info.color = message != null ? Theme.Wrong : theme.Accent;
        for (int i = 0; i < hearts.Length; i++) hearts[i].color = i < game.Lives ? Theme.For(Difficulty.Profesyonel).Accent : theme.Strong;

        startBranch.gameObject.SetActive(!game.Branching);
        keepBranch.gameObject.SetActive(game.Branching);
        discardBranch.gameObject.SetActive(game.Branching);
        startBranch.image.color = keepBranch.image.color = theme.Strong;
        discardBranch.image.color = Theme.Paper;

        undo.interactable = game.CanUndo;
        hint.interactable = game.Hints > 0 && !game.Branching;
        hintLabel.text = Texts.Hint(game.Hints);
        notes.image.color = noteMode ? theme.Strong : Theme.Paper;
        for (int digit = 1; digit <= 9; digit++)
        {
            int left = game.Remaining(digit);
            digits[digit].interactable = left > 0;
            digitLabels[digit].color = left > 0 ? theme.Accent : Theme.Quiet;
            counts[digit].text = left > 0 ? left.ToString() : "";
        }

        CelebrateUnits();
        if (game.Over && !finished) Finish();
    }

    private void CelebrateUnits()
    {
        for (int unit = 0; unit < 27; unit++)
        {
            bool done = IsDone(unit);
            // dal içindeyken doğru olduğunu ele vermemek için kutlama yapılmaz
            if (done && !unitDone[unit] && !game.Branching && !game.Won) board.Wave(Cells(unit), theme.Strong, 0.04f);
            if (!game.Branching) unitDone[unit] = done;
        }
    }

    private bool IsDone(int unit) => Cells(unit).TrueForAll(cell => game.IsCorrect(cell / 9, cell % 9));

    private static List<int> Cells(int unit)
    {
        var cells = new List<int>();
        for (int i = 0; i < 9; i++)
            cells.Add(unit < 9 ? unit * 9 + i :
                      unit < 18 ? i * 9 + unit - 9 :
                      (unit - 18) / 3 * 27 + (unit - 18) % 3 * 3 + i / 3 * 9 + i % 3);
        return cells;
    }

    private void Finish()
    {
        finished = true;
        if (game.Won)
        {
            var all = new List<int>();
            for (int i = 0; i < 81; i++) all.Add(i);
            int Distance(int cell) => Mathf.Abs(cell / 9 - 4) + Mathf.Abs(cell % 9 - 4);
            all.Sort((a, b) => Distance(a) != Distance(b) ? Distance(a) - Distance(b) : a - b);
            board.Wave(all, theme.Strong, 0.012f);
        }
        StartCoroutine(Ui.Animate(this, game.Won ? 1.5f : 0.7f, t => { if (t >= 1f) onFinished(game, elapsed); }));
    }
}
