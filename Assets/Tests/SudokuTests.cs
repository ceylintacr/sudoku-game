using NUnit.Framework;

public class SudokuTests
{
    private const string Easy   = "53..7....6..195....98....6.8...6...34..8.3..17...2...6.6....28....419..5....8..79";
    private const string Answer = "534678912672195348198342567859761423426853791713924856961537284287419635345286179";

    private static int[,] Parse(string text)
    {
        var grid = new int[9, 9];
        for (int i = 0; i < 81; i++) grid[i / 9, i % 9] = text[i] == '.' ? 0 : text[i] - '0';
        return grid;
    }

    private static SudokuGame NewGame() => new SudokuGame(Difficulty.Baslangic, Parse(Easy), Parse(Answer));

    // ─── Bulmaca üretimi ──────────────────────────────────────────────────────

    [Test]
    public void EveryLevelNeedsItsOwnTechniqueAndHasOneSolution([Values] Difficulty level)
    {
        var engine = new SudokuEngine();
        var grader = new SudokuGrader();
        for (int i = 0; i < 20; i++)
        {
            int[,] puzzle = engine.GeneratePuzzle(level, out int[,] solution, out bool[,] given);
            Assert.AreEqual((int)level + 1, grader.Grade(puzzle));
            Assert.AreEqual(1, engine.CountSolutions(puzzle));
            for (int c = 0; c < 81; c++)
            {
                int value = puzzle[c / 9, c % 9];
                Assert.AreEqual(value != 0, given[c / 9, c % 9]);
                if (value != 0) Assert.AreEqual(solution[c / 9, c % 9], value);
            }
            Assert.IsTrue(engine.Solve(puzzle));
            Assert.AreEqual(solution, puzzle);
        }
    }

    [Test]
    public void CountsSolutions()
    {
        var engine = new SudokuEngine();
        Assert.AreEqual(1, engine.CountSolutions(Parse(Easy)));
        Assert.AreEqual(2, engine.CountSolutions(new int[9, 9])); // 2: birden fazla
        Assert.AreEqual(0, engine.CountSolutions(Parse("55" + new string('.', 79))));
    }

    // ─── Oyun kuralları ───────────────────────────────────────────────────────

    [Test]
    public void WrongEntryCostsALifeAndThreeEndTheGame()
    {
        var game = NewGame();
        game.Enter(0, 2, 1);
        Assert.AreEqual(2, game.Lives);
        Assert.IsTrue(game.ShowAsWrong(0, 2));
        game.Enter(0, 2, 4);
        Assert.AreEqual(2, game.Lives);
        game.Enter(0, 3, 1);
        game.Enter(0, 3, 2);
        Assert.IsTrue(game.Lost);
        game.Enter(0, 3, 6);
        Assert.AreEqual(2, game.Value(0, 3), "oyun bitince tahta değişmemeli");
    }

    [Test]
    public void GivenCellsCannotChange()
    {
        var game = NewGame();
        game.Enter(0, 0, 9);
        game.Erase(0, 0);
        Assert.AreEqual(5, game.Value(0, 0));
        Assert.AreEqual(3, game.Lives);
    }

    [Test]
    public void EnteringADigitClearsThatNoteAroundItAndUndoBringsItBack()
    {
        var game = NewGame();
        game.ToggleNote(0, 3, 4);
        game.ToggleNote(8, 8 - 7, 4);
        game.Enter(0, 2, 4);
        Assert.AreEqual(0, game.Notes(0, 3));
        Assert.AreEqual(1 << 4, game.Notes(8, 1));
        game.Undo();
        Assert.AreEqual(0, game.Value(0, 2));
        Assert.AreEqual(1 << 4, game.Notes(0, 3));
    }

    [Test]
    public void FillingEveryCellWins()
    {
        var game = NewGame();
        int[,] answer = Parse(Answer);
        for (int i = 0; i < 81; i++) game.Enter(i / 9, i % 9, answer[i / 9, i % 9]);
        Assert.IsTrue(game.Won);
        Assert.AreEqual(3, game.Lives);
    }

    [Test]
    public void HintFillsTheSelectedCellOrFindsAnEasyOne()
    {
        var game = NewGame();
        Assert.AreEqual((0, 2), game.UseHint(0, 2));
        var found = game.UseHint(-1, -1);
        Assert.IsTrue(found.HasValue && game.IsCorrect(found.Value.row, found.Value.col));
        game.UseHint(-1, -1);
        Assert.IsNull(game.UseHint(-1, -1));
        Assert.IsFalse(game.CanUndo);
    }

    // ─── Dal ──────────────────────────────────────────────────────────────────

    [Test]
    public void DiscardedBranchLeavesNoTrace()
    {
        var game = NewGame();
        game.Enter(0, 2, 4);
        game.StartBranch();
        game.Enter(0, 2, 1);
        game.Enter(0, 3, 2);
        Assert.AreEqual(3, game.Lives, "dalda yanlış yapmak can götürmez");
        Assert.IsFalse(game.ShowAsWrong(0, 3), "dal, yanlışı ele vermemeli");
        game.DiscardBranch();
        Assert.AreEqual(4, game.Value(0, 2));
        Assert.AreEqual(0, game.Value(0, 3));
        Assert.IsFalse(game.Branching);
    }

    [Test]
    public void KeepingACorrectBranchAddsIt()
    {
        var game = NewGame();
        game.StartBranch();
        game.Enter(0, 2, 4);
        Assert.IsTrue(game.IsInBranch(0, 2));
        Assert.IsTrue(game.KeepBranch());
        Assert.AreEqual(4, game.Value(0, 2));
        Assert.IsFalse(game.IsInBranch(0, 2));
        Assert.AreEqual(3, game.Lives);
    }

    [Test]
    public void KeepingAWrongBranchCostsOneLifeAndRemovesIt()
    {
        var game = NewGame();
        game.StartBranch();
        game.Enter(0, 2, 4);
        game.Enter(0, 3, 2);
        Assert.IsFalse(game.KeepBranch());
        Assert.AreEqual(0, game.Value(0, 2));
        Assert.AreEqual(2, game.Lives);
        Assert.IsFalse(game.Branching);
    }
}
