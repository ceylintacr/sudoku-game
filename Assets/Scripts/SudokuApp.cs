using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// Giriş noktası. Sahne boştur: oyun başlayınca bu sınıf kendini kurar ve ekranlar arasında geçişi yönetir.
/// </summary>
public class SudokuApp : MonoBehaviour
{
    private Transform canvas;
    private GameObject current;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Launch() => new GameObject("Sudoku").AddComponent<SudokuApp>();

    private void Awake()
    {
        var root = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1800f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand; // geniş ekranda da tamamı görünür
        canvas = root.transform;

        if (EventSystem.current == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        OpenMenu();
    }

    public void OpenMenu()
    {
        Clear();
        current = new MenuScreen(canvas, StartGame, () => { Texts.Switch(); OpenMenu(); }).Root;
    }

    public void StartGame(Difficulty level)
    {
        Clear();
        current = GameScreen.Open(canvas, new SudokuGame(level), OpenMenu, Finish).gameObject;
    }

    private void Finish(SudokuGame game, float time)
    {
        string key = MenuScreen.BestKey(game.Level);
        float best = PlayerPrefs.GetFloat(key, 0f);
        bool newBest = game.Won && (best == 0f || time < best);
        if (newBest) PlayerPrefs.SetFloat(key, time);
        ResultScreen.Open(this, current.transform, game, time, newBest, () => StartGame(game.Level), OpenMenu);
    }

    private void Clear()
    {
        StopAllCoroutines();
        if (current != null) Destroy(current);
    }
}
