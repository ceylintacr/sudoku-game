using System;
using System.Collections.Generic;

/// <summary>
/// Tek bir oyunun durumu ve kuralları: girişler, notlar, canlar, ipuçları, geri alma ve dallar.
/// Unity'den bağımsızdır; arayüz yalnızca bu sınıfı okur ve çağırır.
/// </summary>
public class SudokuGame
{
    public const int MaxLives = 3, MaxHints = 3;

    private class Board
    {
        public int[,] Values;
        public int[,] Notes;      // bit 1-9: hücreye yazılan aday rakamlar
        public bool[,] InBranch;  // dal açıkken girilenler

        public Board Copy() => new Board
        {
            Values = SudokuEngine.DeepCopy(Values),
            Notes = SudokuEngine.DeepCopy(Notes),
            InBranch = SudokuEngine.DeepCopy(InBranch),
        };
    }

    private readonly SudokuGrader grader = new SudokuGrader();
    private readonly int[,] solution;
    private readonly bool[,] given;
    private readonly Stack<Board> undo = new Stack<Board>();
    private Board board;
    private Board beforeBranch; // dal kapalıyken null

    public Difficulty Level { get; }
    public int Lives { get; private set; } = MaxLives;
    public int Hints { get; private set; } = MaxHints;
    public bool Branching => beforeBranch != null;
    public bool Lost => Lives == 0;
    public bool Won { get; private set; }
    public bool Over => Won || Lost;
    public bool CanUndo => undo.Count > 0 && !Over;

    /// <summary>Tahta, can, ipucu ya da dal değişince çağrılır.</summary>
    public event Action Changed;

    /// <summary>Yanlış girişte, hücreyle birlikte çağrılır.</summary>
    public event Action<int, int> Mistake;

    public SudokuGame(Difficulty level)
        : this(level, new SudokuEngine().GeneratePuzzle(level, out int[,] answer, out _), answer) { }

    public SudokuGame(Difficulty level, int[,] puzzle, int[,] answer)
    {
        Level = level;
        solution = answer;
        given = new bool[9, 9];
        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++) given[r, c] = puzzle[r, c] != 0;
        board = new Board { Values = SudokuEngine.DeepCopy(puzzle), Notes = new int[9, 9], InBranch = new bool[9, 9] };
    }

    public int Value(int r, int c) => board.Values[r, c];
    public int Notes(int r, int c) => board.Notes[r, c];
    public bool IsGiven(int r, int c) => given[r, c];
    public bool IsInBranch(int r, int c) => board.InBranch[r, c];
    public bool IsCorrect(int r, int c) => board.Values[r, c] == solution[r, c];

    /// <summary>Dal açıkken yanlışlar söylenmez; yalnızca tahtada görünen çakışmalar işaretlenir.</summary>
    public bool ShowAsWrong(int r, int c)
    {
        int value = board.Values[r, c];
        if (value == 0 || given[r, c]) return false;
        if (!board.InBranch[r, c]) return value != solution[r, c];
        for (int i = 0; i < 81; i++)
            if ((i / 9 != r || i % 9 != c) && Sees(r, c, i / 9, i % 9) && board.Values[i / 9, i % 9] == value) return true;
        return false;
    }

    public static bool Sees(int r1, int c1, int r2, int c2) =>
        r1 == r2 || c1 == c2 || (r1 / 3 == r2 / 3 && c1 / 3 == c2 / 3);

    /// <summary>Rakamın tahtada kalan yer sayısı.</summary>
    public int Remaining(int digit)
    {
        int left = 9;
        foreach (int value in board.Values) if (value == digit) left--;
        return Math.Max(0, left);
    }

    // ─── Hamleler ─────────────────────────────────────────────────────────────

    public void Enter(int r, int c, int digit)
    {
        if (Over || given[r, c] || board.Values[r, c] == digit) return;
        undo.Push(board.Copy());
        Write(r, c, digit);

        if (!Branching && digit != solution[r, c])
        {
            Lives--;
            Mistake?.Invoke(r, c);
        }
        CheckWin();
        Changed?.Invoke();
    }

    public void ToggleNote(int r, int c, int digit)
    {
        if (Over || board.Values[r, c] != 0) return;
        undo.Push(board.Copy());
        board.Notes[r, c] ^= 1 << digit;
        Changed?.Invoke();
    }

    public void Erase(int r, int c)
    {
        if (Over || given[r, c] || (board.Values[r, c] == 0 && board.Notes[r, c] == 0)) return;
        undo.Push(board.Copy());
        board.Values[r, c] = 0;
        board.Notes[r, c] = 0;
        board.InBranch[r, c] = false;
        Changed?.Invoke();
    }

    public void Undo()
    {
        if (!CanUndo) return;
        board = undo.Pop();
        Changed?.Invoke();
    }

    /// <summary>Seçili hücreyi, o doluysa sıradaki en kolay hücreyi doldurur. Doldurulan hücreyi döndürür.</summary>
    public (int row, int col)? UseHint(int r, int c)
    {
        if (Over || Hints == 0 || Branching) return null;
        if (r < 0 || IsCorrect(r, c))
        {
            var known = new int[9, 9];
            for (int i = 0; i < 81; i++) if (IsCorrect(i / 9, i % 9)) known[i / 9, i % 9] = solution[i / 9, i % 9];
            int cell = grader.EasiestCell(known);
            if (cell < 0) return null;
            (r, c) = (cell / 9, cell % 9);
        }
        Hints--;
        undo.Clear(); // ipucu geri alınamaz
        Write(r, c, solution[r, c]);
        CheckWin();
        Changed?.Invoke();
        return (r, c);
    }

    // ─── Dal ──────────────────────────────────────────────────────────────────

    public void StartBranch()
    {
        if (Over || Branching) return;
        beforeBranch = board.Copy();
        undo.Clear();
        Changed?.Invoke();
    }

    /// <summary>Dalda yazılan her şeyi siler ve tahtayı dal açılmadan önceki haline döndürür.</summary>
    public void DiscardBranch()
    {
        if (Over || !Branching) return;
        board = beforeBranch;
        EndBranch();
        Changed?.Invoke();
    }

    /// <summary>Dalı tahtaya ekler. İçinde yanlış varsa bir can gider ve dal silinir; false döner.</summary>
    public bool KeepBranch()
    {
        if (Over || !Branching) return false;
        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++)
            {
                if (!board.InBranch[r, c] || IsCorrect(r, c)) continue;
                board = beforeBranch;
                EndBranch();
                Lives--;
                Mistake?.Invoke(r, c);
                Changed?.Invoke();
                return false;
            }
        board.InBranch = new bool[9, 9];
        EndBranch();
        Changed?.Invoke();
        return true;
    }

    private void EndBranch()
    {
        beforeBranch = null;
        undo.Clear();
    }

    // ─── Yardımcılar ──────────────────────────────────────────────────────────

    private void Write(int r, int c, int digit)
    {
        board.Values[r, c] = digit;
        board.Notes[r, c] = 0;
        board.InBranch[r, c] = Branching;
        for (int i = 0; i < 81; i++) // aynı rakamın çevredeki notları artık geçersiz
            if (Sees(r, c, i / 9, i % 9)) board.Notes[i / 9, i % 9] &= ~(1 << digit);
    }

    private void CheckWin()
    {
        for (int i = 0; i < 81; i++) if (!IsCorrect(i / 9, i % 9)) return;
        Won = !Lost;
        board.InBranch = new bool[9, 9];
        beforeBranch = null;
    }
}
