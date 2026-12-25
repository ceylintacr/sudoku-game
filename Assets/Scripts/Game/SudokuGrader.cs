using System.Collections.Generic;

/// <summary>
/// Bulmacayı bir insan gibi, kolaydan zora sıralı tekniklerle çözer ve en son hangi zorlukta
/// tekniğe ihtiyaç duyduğunu söyler. Bulmacanın seviyesini boş hücre sayısı değil bu belirler.
/// </summary>
public class SudokuGrader
{
    public const int Unsolvable = 6;

    // Hücreler 0-80. 27 birim: 9 satır, 9 sütun, 9 kutu.
    private static readonly int[][] Units = BuildUnits();
    private static readonly int[][] Peers = BuildPeers();

    private readonly int[] value = new int[81];
    private readonly int[] marks = new int[81]; // aday rakamlar, bit 0 = 1 rakamı

    /// <summary>
    /// 1: kutuda tek yer, 2: satır/sütunda tek yer ya da tek aday, 3: çiftler ve kilitli adaylar,
    /// 4: üçlüler, X-Wing, Swordfish, XY-Wing, 5: "ya şu olursa?" denemesi (Dal modu), 6: çözülemedi.
    /// </summary>
    public int Grade(int[,] puzzle)
    {
        Load(puzzle);
        int hardest = 1;
        while (!Solved())
        {
            int level = Step();
            if (level == 0) level = TryBranches() ? 5 : Unsolvable;
            if (level == Unsolvable) return Unsolvable;
            if (level > hardest) hardest = level;
        }
        return hardest;
    }

    /// <summary>Şu an en kolay bulunabilecek hücre (0-80); tahta doluysa ya da çözülemiyorsa -1.</summary>
    public int EasiestCell(int[,] puzzle)
    {
        Load(puzzle);
        var before = (int[])value.Clone();
        while (!Solved())
        {
            if (Step() == 0 && !TryBranches()) return -1;
            for (int i = 0; i < 81; i++) if (value[i] != before[i]) return i;
        }
        return -1;
    }

    // ─── Durum ────────────────────────────────────────────────────────────────

    private void Load(int[,] puzzle)
    {
        for (int i = 0; i < 81; i++) { value[i] = 0; marks[i] = 0x1FF; }
        for (int i = 0; i < 81; i++)
            if (puzzle[i / 9, i % 9] != 0) Place(i, puzzle[i / 9, i % 9] - 1);
    }

    private void Place(int cell, int digit)
    {
        value[cell] = digit + 1;
        marks[cell] = 0;
        foreach (int peer in Peers[cell]) marks[peer] &= ~(1 << digit);
    }

    private bool Solved()
    {
        for (int i = 0; i < 81; i++) if (value[i] == 0) return false;
        return true;
    }

    private bool Broken()
    {
        for (int i = 0; i < 81; i++) if (value[i] == 0 && marks[i] == 0) return true;
        foreach (int[] unit in Units)
        {
            int seen = 0;
            foreach (int cell in unit) seen |= value[cell] != 0 ? 1 << (value[cell] - 1) : marks[cell];
            if (seen != 0x1FF) return true;
        }
        return false;
    }

    private bool Remove(int cell, int digits)
    {
        if ((marks[cell] & digits) == 0) return false;
        marks[cell] &= ~digits;
        return true;
    }

    /// <summary>İşe yarayan en kolay tekniği bir kez uygular; düzeyini, hiçbiri yaramazsa 0 döndürür.</summary>
    private int Step()
    {
        if (HiddenSingle(18, 27)) return 1;
        if (HiddenSingle(0, 18) || NakedSingle()) return 2;
        if (LockedCandidates() || Subset(2)) return 3;
        if (Subset(3) || Fish(2) || Fish(3) || XYWing()) return 4;
        return 0;
    }

    // ─── Teknikler ────────────────────────────────────────────────────────────

    private bool HiddenSingle(int from, int to)
    {
        for (int u = from; u < to; u++)
            for (int d = 0; d < 9; d++)
            {
                int places = Places(Units[u], d);
                if (Count(places) != 1) continue;
                Place(Units[u][Lowest(places)], d);
                return true;
            }
        return false;
    }

    private bool NakedSingle()
    {
        for (int i = 0; i < 81; i++)
            if (Count(marks[i]) == 1) { Place(i, Lowest(marks[i])); return true; }
        return false;
    }

    // Bir rakamın bir birimdeki bütün yerleri ikinci bir birimin de içindeyse, ikincinin geri kalanından silinir.
    private bool LockedCandidates()
    {
        for (int a = 0; a < 27; a++)
            for (int d = 0; d < 9; d++)
            {
                int places = Places(Units[a], d);
                if (Count(places) < 2 || Count(places) > 3) continue;
                for (int b = 0; b < 27; b++)
                {
                    if (a == b || !AllInside(Units[a], places, b)) continue;
                    bool changed = false;
                    foreach (int cell in Units[b])
                        if (!Contains(a, cell)) changed |= Remove(cell, 1 << d);
                    if (changed) return true;
                }
            }
        return false;
    }

    // n hücrede toplam n aday (açık) ya da n rakam için toplam n yer (gizli).
    private bool Subset(int n)
    {
        foreach (int[] unit in Units)
            for (int pick = 0; pick < 512; pick++)
            {
                if (Count(pick) != n) continue;

                int digits = 0;
                bool empty = true;
                for (int k = 0; k < 9; k++)
                    if ((pick >> k & 1) != 0) { digits |= marks[unit[k]]; empty &= value[unit[k]] == 0; }
                if (empty && Count(digits) == n)
                {
                    bool changed = false;
                    for (int k = 0; k < 9; k++)
                        if ((pick >> k & 1) == 0) changed |= Remove(unit[k], digits);
                    if (changed) return true;
                }

                int places = 0;
                bool open = true;
                for (int d = 0; d < 9; d++)
                    if ((pick >> d & 1) != 0) { int p = Places(unit, d); places |= p; open &= p != 0; }
                if (open && Count(places) == n)
                {
                    bool changed = false;
                    for (int k = 0; k < 9; k++)
                        if ((places >> k & 1) != 0) changed |= Remove(unit[k], ~pick);
                    if (changed) return true;
                }
            }
        return false;
    }

    // X-Wing (n = 2) ve Swordfish (n = 3), önce satırlarda sonra sütunlarda.
    private bool Fish(int n)
    {
        for (int across = 0; across < 2; across++)
            for (int d = 0; d < 9; d++)
                for (int pick = 0; pick < 512; pick++)
                {
                    if (Count(pick) != n) continue;
                    int cover = 0;
                    bool open = true;
                    for (int line = 0; line < 9; line++)
                        if ((pick >> line & 1) != 0) { int p = Places(Units[across * 9 + line], d); cover |= p; open &= p != 0; }
                    if (!open || Count(cover) != n) continue;

                    bool changed = false;
                    for (int line = 0; line < 9; line++)
                        for (int k = 0; k < 9; k++)
                            if ((pick >> line & 1) == 0 && (cover >> k & 1) != 0)
                                changed |= Remove(Units[across * 9 + line][k], 1 << d);
                    if (changed) return true;
                }
        return false;
    }

    // Ortada {x,y}, komşularında {x,z} ve {y,z}: ikisini de gören hücre z olamaz.
    private bool XYWing()
    {
        for (int middle = 0; middle < 81; middle++)
        {
            if (Count(marks[middle]) != 2) continue;
            foreach (int a in Peers[middle])
            {
                if (Count(marks[a]) != 2 || Count(marks[a] & marks[middle]) != 1) continue;
                int z = marks[a] & ~marks[middle];
                foreach (int b in Peers[middle])
                {
                    if (marks[b] != ((marks[middle] & ~marks[a]) | z)) continue;
                    bool changed = false;
                    foreach (int cell in Peers[a])
                        if (cell != b && System.Array.IndexOf(Peers[b], cell) >= 0) changed |= Remove(cell, z);
                    if (changed) return true;
                }
            }
        }
        return false;
    }

    // Bir adayı doğru sayıp basit tekniklerle ilerler; çelişki çıkarsa o adayı eler.
    private bool TryBranches()
    {
        var savedValue = (int[])value.Clone();
        var savedMarks = (int[])marks.Clone();
        for (int size = 2; size <= 9; size++)
            for (int cell = 0; cell < 81; cell++)
            {
                if (Count(savedMarks[cell]) != size) continue;
                for (int d = 0; d < 9; d++)
                {
                    if ((savedMarks[cell] >> d & 1) == 0) continue;
                    Place(cell, d);
                    bool broken = Broken();
                    while (!broken && (HiddenSingle(18, 27) || HiddenSingle(0, 18) || NakedSingle())) broken = Broken();
                    savedValue.CopyTo(value, 0);
                    savedMarks.CopyTo(marks, 0);
                    if (broken) return Remove(cell, 1 << d);
                }
            }
        return false;
    }

    // ─── Yardımcılar ──────────────────────────────────────────────────────────

    private int Places(int[] unit, int digit)
    {
        int places = 0;
        for (int k = 0; k < 9; k++) places |= (marks[unit[k]] >> digit & 1) << k;
        return places;
    }

    private static bool AllInside(int[] unit, int places, int other)
    {
        for (int k = 0; k < 9; k++)
            if ((places >> k & 1) != 0 && !Contains(other, unit[k])) return false;
        return true;
    }

    private static bool Contains(int unit, int cell)
    {
        if (unit < 9) return cell / 9 == unit;
        if (unit < 18) return cell % 9 == unit - 9;
        return Box(cell) == unit - 18;
    }

    private static int Box(int cell) => cell / 27 * 3 + cell % 9 / 3;

    private static int Count(int bits)
    {
        int count = 0;
        for (; bits != 0; bits &= bits - 1) count++;
        return count;
    }

    private static int Lowest(int bits)
    {
        int index = 0;
        while ((bits >> index & 1) == 0) index++;
        return index;
    }

    private static int[][] BuildUnits()
    {
        var units = new int[27][];
        for (int u = 0; u < 27; u++)
        {
            var cells = new List<int>();
            for (int i = 0; i < 81; i++) if (Contains(u, i)) cells.Add(i);
            units[u] = cells.ToArray();
        }
        return units;
    }

    private static int[][] BuildPeers()
    {
        var peers = new int[81][];
        for (int i = 0; i < 81; i++)
        {
            var cells = new List<int>();
            for (int j = 0; j < 81; j++)
                if (i != j && (i / 9 == j / 9 || i % 9 == j % 9 || Box(i) == Box(j))) cells.Add(j);
            peers[i] = cells.ToArray();
        }
        return peers;
    }
}
