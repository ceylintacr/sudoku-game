using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Arayüzdeki bütün şekilleri kodla çizer; projede resim dosyası yoktur.</summary>
public static class Shapes
{
    private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

    public static Sprite Rounded(int radius)
    {
        int size = radius * 2 + 4;
        return Get("rounded" + radius, size, radius + 1, (x, y) =>
        {
            float dx = Mathf.Max(radius - x, x - (size - radius), 0), dy = Mathf.Max(radius - y, y - (size - radius), 0);
            return dx * dx + dy * dy <= radius * radius;
        });
    }

    public static Sprite Heart => Get("heart", 96, 0, (x, y) =>
    {
        float u = x / 96f * 2.5f - 1.25f, v = y / 96f * 2.5f - 1.15f, a = u * u + v * v - 1f;
        return a * a * a - u * u * v * v * v <= 0f;
    });

    /// <summary>Sapı solda, ucu sağda bir yaprak: iki dairenin kesişimi.</summary>
    public static Sprite Leaf => Get("leaf", 96, 0, (x, y) =>
    {
        float dx = x - 48f, up = y - 48f + 34f, down = y - 48f - 34f;
        return dx * dx + up * up < 58f * 58f && dx * dx + down * down < 58f * 58f;
    });

    // Kenarları yumuşatmak için her piksel 16 noktadan örneklenir. border > 0 ise köşeleri bozulmadan uzar.
    private static Sprite Get(string name, int size, int border, Func<float, float, bool> inside)
    {
        if (Cache.TryGetValue(name, out Sprite sprite) && sprite != null) return sprite;

        var pixels = new Color32[size * size];
        for (int i = 0; i < pixels.Length; i++)
        {
            int hits = 0;
            for (int s = 0; s < 16; s++)
                if (inside(i % size + (s % 4 + 0.5f) / 4f, i / size + (s / 4 + 0.5f) / 4f)) hits++;
            pixels[i] = new Color32(255, 255, 255, (byte)(hits * 255 / 16));
        }
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        texture.SetPixels32(pixels);
        texture.Apply();
        sprite = Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.one / 2f, 100f, 0,
                               SpriteMeshType.FullRect, Vector4.one * border);
        Cache[name] = sprite;
        return sprite;
    }
}
