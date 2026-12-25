# Sudoku

[![Play](https://img.shields.io/badge/play-in%20the%20browser-A8455F)](https://ceylintacr.github.io/sudoku-game/)
![Unity 6.3](https://img.shields.io/badge/Unity-6.3-222222?logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-9B4F72)
![English and Turkish](https://img.shields.io/badge/language-English%20%7C%20T%C3%BCrk%C3%A7e-6F8F72)

**English** · [Türkçe](README.tr.md)

A sudoku game where you can try an idea on a separate branch, then keep it or throw it away. The difficulty of a puzzle is set by the solving techniques it needs, not by how many cells are empty.

**[Play it in the browser](https://ceylintacr.github.io/sudoku-game/)**: the first load is about 17 MB.

<p align="center"><img src="docs/demo.gif" alt="Taking notes, trying a digit on a branch, discarding it and finishing the puzzle" width="360"></p>
<p align="center"><sub>The board turns lilac on a branch. The digit does not fit, so the branch is discarded and the board is back as it was.</sub></p>

## How to play

- **Notes:** write small candidate digits in a cell. Entering a digit clears that note from its row, column and box.
- **Branch:** try digits without risking a life. A branch does not tell you whether a digit is right, but it does show clashes in a row, column or box.
- **Keep or discard:** discarding puts the board back. Keeping a branch that contains a mistake removes it and costs one life.
- **Lives and hints:** three of each.

| Key | Action |
|---|---|
| Arrows, `1`–`9` | Move, enter a digit |
| `N` | Notes on or off |
| `Z` | Undo |
| `Backspace` | Erase |

## What makes a puzzle hard

Counting empty cells is a poor measure: when I tested the first version, 65 of 146 puzzles at the hardest level could be solved with the simplest techniques. Now a grader solves each puzzle the way a person would, from the easiest technique to the hardest, and a puzzle is only used if it needs exactly the level you picked.

| Level | Hardest technique needed |
|---|---|
| Beginner | The only place for a digit in a box |
| Novice | The only place in a row or column, or the only digit left for a cell |
| Experienced | Pairs and locked candidates |
| Expert | Triples, X-Wing, Swordfish, XY-Wing |
| Professional | None of these is enough: you have to try a digit and see where it leads |

I checked this on 1,442 generated puzzles. All of them matched their level and had a single solution, and the slowest took 129 ms to make.

## Open the project

Open the folder with Unity 6.3 (`6000.3.25f1`), open `Assets/Scenes/SampleScene.unity` and press Play. The scene looks empty because the interface is built in code. The tests are in **Window > General > Test Runner > EditMode**.

## Project layout

```
Assets/
├── Editor/          menu command that makes the web build
├── Scenes/          the single scene
├── Scripts/
│   ├── Game/        rules, puzzle generator and grader, no Unity code
│   ├── UI/          screens, board, colours, texts
│   └── SudokuApp.cs starts the game and switches screens
├── Tests/           tests for Game/
└── WebGLTemplates/  page used by web builds
```
