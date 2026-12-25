using System;
using System.Collections.Generic;

public enum Difficulty { Baslangic, Acemi, Tecrubeli, Uzman, Profesyonel }

/// <summary>
/// Generates puzzles, checks that they have a single solution and solves them. Pure C#, no Unity.
/// </summary>
public class SudokuEngine
{
    private static readonly Random Rng = new Random();

    // ─── Public API ────────────────────────────────────────────────────────────

    /// <summary>Generates a fully solved, valid 9x9 board.</summary>
    public int[,] GenerateSolution()
    {
        int[,] grid = new int[9, 9];
        FillGrid(grid);
        return grid;
    }

    // Seviye başına: bulmacanın gerektirdiği en zor teknik (bkz. SudokuGrader) ve kalacak en az ipucu.
    private static readonly (int grade, int clues)[] Targets =
    {
        (1, 40), // Başlangıç: her kutuya bakmak yeter
        (2, 32), // Acemi: satır ve sütunları da izlemek gerekir
        (3, 0),  // Tecrübeli: çiftler, kilitli adaylar
        (4, 0),  // Uzman: üçlüler, X-Wing, XY-Wing
        (5, 0),  // Profesyonel: tekniklerin bittiği yer, "ya şu olursa?" denemesi ister
    };

    private const int MaxAttempts = 400;

    private readonly SudokuGrader grader = new SudokuGrader();

    /// <summary>
    /// Produces a puzzle with a unique solution whose hardest required technique matches the difficulty.
    /// </summary>
    public int[,] GeneratePuzzle(Difficulty difficulty, out int[,] solution, out bool[,] isGiven)
    {
        var (target, clues) = Targets[(int)difficulty];
        int[,] best = null, bestSolution = null;
        int bestDistance = int.MaxValue;

        for (int attempt = 0; attempt < MaxAttempts && bestDistance > 0; attempt++)
        {
            int[,] candidateSolution = GenerateSolution();
            int[,] candidate = RemoveCells(candidateSolution, clues);
            int distance = Math.Abs(grader.Grade(candidate) - target);
            if (distance >= bestDistance) continue;
            best = candidate;
            bestSolution = candidateSolution;
            bestDistance = distance;
        }

        solution = bestSolution;
        isGiven = new bool[9, 9];
        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++)
                isGiven[r, c] = best[r, c] != 0;
        return best;
    }

    // Çözüm tek kaldığı sürece rastgele hücreleri boşaltır.
    private int[,] RemoveCells(int[,] solution, int minClues)
    {
        int[,] puzzle = DeepCopy(solution);
        List<int> positions = new List<int>(81);
        for (int i = 0; i < 81; i++) positions.Add(i);
        Shuffle(positions);

        int clues = 81;
        foreach (int pos in positions)
        {
            if (clues <= minClues) break;
            int backup = puzzle[pos / 9, pos % 9];
            puzzle[pos / 9, pos % 9] = 0;
            if (CountSolutions(puzzle) == 1) clues--;
            else puzzle[pos / 9, pos % 9] = backup;
        }
        return puzzle;
    }

    /// <summary>Solves the grid in-place via backtracking. Returns true if solvable.</summary>
    public bool Solve(int[,] grid)
    {
        for (int row = 0; row < 9; row++)
        {
            for (int col = 0; col < 9; col++)
            {
                if (grid[row, col] != 0) continue;

                for (int num = 1; num <= 9; num++)
                {
                    if (!IsValid(grid, row, col, num)) continue;
                    grid[row, col] = num;
                    if (Solve(grid)) return true;
                    grid[row, col] = 0;
                }
                return false; // No valid number — backtrack
            }
        }
        return true; // No empty cell found — solved
    }

    /// <summary>Returns true when placing 'num' at (row,col) violates no Sudoku rule.</summary>
    public bool IsValid(int[,] grid, int row, int col, int num)
    {
        for (int i = 0; i < 9; i++)
        {
            if (grid[row, i] == num) return false; // Row check
            if (grid[i, col] == num) return false; // Column check
        }

        int boxRow = (row / 3) * 3;
        int boxCol = (col / 3) * 3;
        for (int r = boxRow; r < boxRow + 3; r++)
            for (int c = boxCol; c < boxCol + 3; c++)
                if (grid[r, c] == num) return false;

        return true;
    }

    // ─── Copies ────────────────────────────────────────────────────────────────

    public static int[,] DeepCopy(int[,] source)
    {
        if (source == null) throw new ArgumentNullException(nameof(source));
        int[,] copy = new int[9, 9];
        // Array.Copy handles multidimensional arrays in row-major order
        Array.Copy(source, copy, source.Length);
        return copy;
    }

    public static bool[,] DeepCopy(bool[,] source)
    {
        if (source == null) throw new ArgumentNullException(nameof(source));
        bool[,] copy = new bool[9, 9];
        Array.Copy(source, copy, source.Length);
        return copy;
    }

    // ─── Private Helpers ───────────────────────────────────────────────────────

    private bool FillGrid(int[,] grid)
    {
        for (int row = 0; row < 9; row++)
        {
            for (int col = 0; col < 9; col++)
            {
                if (grid[row, col] != 0) continue;

                foreach (int num in ShuffledNumbers())
                {
                    if (!IsValid(grid, row, col, num)) continue;
                    grid[row, col] = num;
                    if (FillGrid(grid)) return true;
                    grid[row, col] = 0;
                }
                return false;
            }
        }
        return true;
    }

    /// <summary>Counts solutions, stopping at 2: anything above 1 means the puzzle is not unique.</summary>
    public int CountSolutions(int[,] grid)
    {
        int[] rows = new int[9], cols = new int[9], boxes = new int[9];
        List<int> empty = new List<int>(81);
        for (int i = 0; i < 81; i++)
        {
            int r = i / 9, c = i % 9, digit = grid[r, c];
            if (digit == 0) { empty.Add(i); continue; }
            int bit = 1 << digit;
            if (((rows[r] | cols[c] | boxes[r / 3 * 3 + c / 3]) & bit) != 0) return 0;
            rows[r] |= bit; cols[c] |= bit; boxes[r / 3 * 3 + c / 3] |= bit;
        }
        return CountSolutions(empty, empty.Count, rows, cols, boxes);
    }

    // Her adımda en az seçeneği olan hücreyi dener; arama böylece çok kısalır.
    private static int CountSolutions(List<int> empty, int left, int[] rows, int[] cols, int[] boxes)
    {
        if (left == 0) return 1;

        int bestIndex = 0, bestFree = 0, bestCount = 10;
        for (int i = 0; i < left && bestCount > 1; i++)
        {
            int r = empty[i] / 9, c = empty[i] % 9;
            int free = 0x3FE & ~(rows[r] | cols[c] | boxes[r / 3 * 3 + c / 3]);
            int count = 0;
            for (int bits = free; bits != 0; bits &= bits - 1) count++;
            if (count < bestCount) { bestIndex = i; bestFree = free; bestCount = count; }
        }
        if (bestCount == 0) return 0;

        int cell = empty[bestIndex];
        empty[bestIndex] = empty[left - 1];
        empty[left - 1] = cell;

        int row = cell / 9, col = cell % 9, box = row / 3 * 3 + col / 3, total = 0;
        for (int bits = bestFree; bits != 0 && total < 2; bits &= bits - 1)
        {
            int bit = bits & -bits;
            rows[row] |= bit; cols[col] |= bit; boxes[box] |= bit;
            total += CountSolutions(empty, left - 1, rows, cols, boxes);
            rows[row] &= ~bit; cols[col] &= ~bit; boxes[box] &= ~bit;
        }

        empty[left - 1] = empty[bestIndex];
        empty[bestIndex] = cell;
        return Math.Min(total, 2);
    }

    private List<int> ShuffledNumbers()
    {
        List<int> nums = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        Shuffle(nums);
        return nums;
    }

    private static void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Rng.Next(i + 1);
            T temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }
    }
}
