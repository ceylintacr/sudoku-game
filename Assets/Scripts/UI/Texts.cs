using UnityEngine;

/// <summary>Arayüz metinleri, Türkçe ve İngilizce.</summary>
public static class Texts
{
    public static bool Turkish { get; private set; } =
        PlayerPrefs.GetInt("turkish", Application.systemLanguage == SystemLanguage.Turkish ? 1 : 0) == 1;

    public static void Switch()
    {
        Turkish = !Turkish;
        PlayerPrefs.SetInt("turkish", Turkish ? 1 : 0);
    }

    private static string T(string turkish, string english) => Turkish ? turkish : english;

    public static string OtherLanguage => T("English", "Türkçe");
    public static string Pick => T("Bir seviye seç", "Pick a level");
    public static string Best(string time) => T("En iyi ", "Best ") + time;

    public static string Name(Difficulty level) => level switch
    {
        Difficulty.Baslangic => T("Başlangıç", "Beginner"),
        Difficulty.Acemi     => T("Acemi", "Novice"),
        Difficulty.Tecrubeli => T("Tecrübeli", "Experienced"),
        Difficulty.Uzman     => T("Uzman", "Expert"),
        _                    => T("Profesyonel", "Professional"),
    };

    public static string About(Difficulty level) => level switch
    {
        Difficulty.Baslangic => T("Kutulara bakmak yeter", "Looking at the boxes is enough"),
        Difficulty.Acemi     => T("Satır ve sütunları da izle", "Watch the rows and columns too"),
        Difficulty.Tecrubeli => T("Not al, çiftleri bul", "Take notes, find pairs"),
        Difficulty.Uzman     => T("Üçlüler ve X-Wing", "Triples and X-Wings"),
        _                    => T("Dal açmadan zor çözülür", "Hard to solve without a branch"),
    };

    public static string Menu => T("Menü", "Menu");
    public static string Undo => T("Geri al", "Undo");
    public static string Erase => T("Sil", "Erase");
    public static string Notes => T("Not", "Notes");
    public static string Hint(int left) => T("İpucu ", "Hint ") + left;

    public static string StartBranch => T("Dal aç", "Start a branch");
    public static string KeepBranch => T("Dalı ekle", "Keep branch");
    public static string DiscardBranch => T("Vazgeç", "Discard");
    public static string BranchInfo => T("Daldasın: dene, beğenmezsen vazgeç", "On a branch: try it, discard it if it fails");
    public static string BranchWrong => T("Dalda yanlış vardı, bir can gitti", "The branch had a mistake, you lost a life");

    public static string WonTitle => T("Tebrikler!", "Well done!");
    public static string Won(string level, string time) => T($"{level} seviyesini {time} sürede çözdün",
                                                             $"You solved {level} in {time}");
    public static string NewBest => T("Yeni en iyi süren!", "Your new best time!");
    public static string LostTitle => T("Canların bitti", "Out of lives");
    public static string LostInfo => T("Üç yanlış yaptın, yeni bir bulmacayla tekrar dene", "Three mistakes. Try again with a new puzzle");
    public static string Again => T("Yeni bulmaca", "New puzzle");
    public static string BackToMenu => T("Menüye dön", "Back to menu");
}
