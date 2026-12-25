using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Ekranların kullandığı küçük yapı taşları. Konumlar üst ortadan aşağı doğru verilir.</summary>
public static class Ui
{
    public static RectTransform Box(Transform parent, string name, float x, float y, float width, float height)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
        rect.sizeDelta = new Vector2(width, height);
        rect.anchoredPosition = new Vector2(x, -y - height / 2f);
        return rect;
    }

    /// <summary>Ekranın ortasında duran, içeriğin yerleştiği sabit boyutlu alan.</summary>
    public static RectTransform Column(Transform page, float height)
    {
        var rect = Box(page, "Column", 0f, 0f, 1080f, height);
        rect.anchorMin = rect.anchorMax = Vector2.one / 2f;
        rect.anchoredPosition = Vector2.zero;
        return rect;
    }

    public static RectTransform Fill(Transform parent, string name)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return rect;
    }

    public static Image Paint(RectTransform rect, Color color, Sprite sprite = null)
    {
        var image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.type = sprite != null && sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
        image.raycastTarget = false;
        return image;
    }

    public static TextMeshProUGUI Text(Transform parent, string content, float size, Color color,
                                       TextAlignmentOptions align = TextAlignmentOptions.Center, bool bold = false)
    {
        var text = Fill(parent, "Text").gameObject.AddComponent<TextMeshProUGUI>();
        text.text = content;
        text.fontSize = size;
        text.color = color;
        text.alignment = align;
        text.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        text.raycastTarget = false;
        return text;
    }

    public static Button Button(RectTransform rect, Color color, int radius, Action onClick)
    {
        var image = Paint(rect, color, Shapes.Rounded(radius));
        image.raycastTarget = true;
        var button = rect.gameObject.AddComponent<Button>();
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        var colors = button.colors;
        colors.highlightedColor = new Color(0.97f, 0.97f, 0.97f);
        colors.pressedColor = new Color(0.88f, 0.88f, 0.88f);
        colors.selectedColor = Color.white;
        colors.disabledColor = new Color(1f, 1f, 1f, 0.45f);
        colors.fadeDuration = 0.06f;
        button.colors = colors;
        button.onClick.AddListener(() => onClick());
        return button;
    }

    public static string Time(float seconds) => $"{(int)seconds / 60:00}:{(int)seconds % 60:00}";

    /// <summary>step'e 0'dan 1'e giden ilerlemeyi verir; hedef nesne yok olursa sessizce durur.</summary>
    public static IEnumerator Animate(Component target, float duration, Action<float> step)
    {
        for (float time = 0f; time < duration; time += UnityEngine.Time.unscaledDeltaTime)
        {
            if (target == null) yield break;
            step(time / duration);
            yield return null;
        }
        if (target != null) step(1f);
    }
}
