using System;
using System.Collections.Generic;
using UnityEngine;

// Catálogo de sprites e sons por nome de ficheiro, preenchido no editor por
// Tools > Not My Body > Refresh Assets. Assim o código pede "roller" e não precisa de referências.
// Se um recurso ainda não existir, devolve um retângulo de cor para o jogo correr na mesma.
[CreateAssetMenu(menuName = "Not My Body/Game Assets")]
public class GameAssets : ScriptableObject
{
    [Serializable] public class SpriteEntry { public string name; public Sprite[] frames; }
    [Serializable] public class ClipEntry { public string name; public AudioClip clip; }

    public List<SpriteEntry> sprites = new();
    public List<ClipEntry> clips = new();
    public Font font;

    private static GameAssets instance;
    private Dictionary<string, Sprite[]> spriteMap;
    private Dictionary<string, AudioClip> clipMap;
    private static readonly Dictionary<string, Sprite[]> placeholders = new();

    public static GameAssets I
    {
        get
        {
            if (instance == null)
            {
                instance = Resources.Load<GameAssets>("GameAssets");
                if (instance == null) instance = CreateInstance<GameAssets>();
                instance.BuildMaps();
            }
            return instance;
        }
    }

    private void BuildMaps()
    {
        spriteMap = new Dictionary<string, Sprite[]>();
        foreach (var e in sprites) if (e.frames != null && e.frames.Length > 0) spriteMap[e.name] = e.frames;
        clipMap = new Dictionary<string, AudioClip>();
        foreach (var e in clips) if (e.clip != null) clipMap[e.name] = e.clip;
    }

    public static Font UIFont => I.font != null ? I.font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

    public static bool Has(string name) => I.spriteMap.ContainsKey(name);

    // Todos os frames de uma imagem (tira de animação) ou um placeholder com o tamanho em píxeis dado.
    public static Sprite[] Frames(string name, int w = 16, int h = 16, int count = 1, bool bottomPivot = true)
    {
        if (I.spriteMap.TryGetValue(name, out var f)) return f;
        if (placeholders.TryGetValue(name, out f)) return f;
        f = new Sprite[count];
        var color = Color.HSVToRGB((Mathf.Abs(name.GetHashCode()) % 360) / 360f, 0.5f, 0.9f);
        var tex = new Texture2D(w, h) { filterMode = FilterMode.Point };
        var px = new Color[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                px[y * w + x] = (x == 0 || y == 0 || x == w - 1 || y == h - 1) ? Color.black : color;
        tex.SetPixels(px);
        tex.Apply();
        var pivot = bottomPivot ? new Vector2(0.5f, 0f) : new Vector2(0.5f, 0.5f);
        for (int i = 0; i < count; i++) f[i] = UnityEngine.Sprite.Create(tex, new Rect(0, 0, w, h), pivot, 16);
        placeholders[name] = f;
        return f;
    }

    public static Sprite Sprite(string name, int w = 16, int h = 16, bool bottomPivot = true) => Frames(name, w, h, 1, bottomPivot)[0];

    // Personagens: tira de 10 frames de 24x32.
    public static Sprite[] Character(string name) => Frames(name, 24, 32, 10);

    public static AudioClip Clip(string name) => !string.IsNullOrEmpty(name) && I.clipMap.TryGetValue(name, out var c) ? c : null;
}
