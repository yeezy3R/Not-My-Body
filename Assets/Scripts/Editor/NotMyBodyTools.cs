using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;

// Importa a arte gerada (pixel art a 16 PPU, sem filtro), corta as tiras de animação,
// preenche o catálogo Resources/GameAssets e cria as cenas do jogo.
public class ArtImporter : AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Art/")) return;
        var ti = (TextureImporter)assetImporter;
        ti.textureType = TextureImporterType.Sprite;
        ti.spritePixelsPerUnit = assetPath.EndsWith("/fountain.png") ? 26 : 16; // chafariz: mais detalhe, 39 px = 1.5 de altura
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.wrapMode = TextureWrapMode.Clamp;

        var name = Path.GetFileNameWithoutExtension(assetPath);
        if (NotMyBodyTools.FrameSize(assetPath).HasValue) return; // tiras: cortadas no Refresh

        ti.spriteImportMode = SpriteImportMode.Single;
        var s = new TextureImporterSettings();
        ti.ReadTextureSettings(s);
        s.spriteMeshType = SpriteMeshType.FullRect;
        var pivot = NotMyBodyTools.Pivot(assetPath);
        s.spriteAlignment = (int)SpriteAlignment.Custom;
        s.spritePivot = pivot;
        ti.SetTextureSettings(s);
        ti.spriteBorder = name switch
        {
            "panel" => new Vector4(8, 8, 8, 8),
            "button" or "button_pressed" or "button_hover" => new Vector4(6, 6, 6, 6),
            "bubble" => new Vector4(16, 16, 16, 16),
            _ => Vector4.zero,
        };
    }
}

public static class NotMyBodyTools
{
    private static readonly Dictionary<string, Vector2Int> Strips = new()
    {
        ["roller"] = new Vector2Int(64, 48),
        ["bread_monster"] = new Vector2Int(48, 48),
        ["croissant_monster"] = new Vector2Int(48, 48),
        ["baguette_monster"] = new Vector2Int(48, 48),
        ["faucet"] = new Vector2Int(32, 32),
        ["bird"] = new Vector2Int(16, 12),
        ["fight_cloud"] = new Vector2Int(72, 60),
    };

    private static readonly HashSet<string> CenterPivot = new()
    {
        "bread_monster", "croissant_monster", "baguette_monster", "faucet", "water_drop", "crumb", "confetti", "star", "dust", "sweat",
        "zzz", "fight_cloud", "bubble", "bubble_dots", "hands_bus", "hands_bakery", "hands_salon", "hands_park", "hands_wait", "seat_arrow", "cough_ring", "cough_needle",
    };

    public static Vector2Int? FrameSize(string path)
    {
        var name = Path.GetFileNameWithoutExtension(path);
        if (path.Contains("/Characters/")) return new Vector2Int(24, 32);
        return Strips.TryGetValue(name, out var v) ? v : null;
    }

    public static Vector2 Pivot(string path)
    {
        var name = Path.GetFileNameWithoutExtension(path);
        if (path.Contains("/Backgrounds/")) return Vector2.zero;
        if (path.Contains("/UI/")) return new Vector2(0.5f, 0.5f);
        if (name == "hose_nozzle") return new Vector2(0f, 0.5f);
        if (CenterPivot.Contains(name)) return new Vector2(0.5f, 0.5f);
        return new Vector2(0.5f, 0f);
    }

    // Ao abrir o projeto ou recompilar: se houver arte ou som que o catálogo ainda não conhece
    // (ex.: depois de correr os scripts Python), faz o Refresh Assets sozinho.
    [InitializeOnLoadMethod]
    private static void AutoRefresh()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            var cat = AssetDatabase.LoadAssetAtPath<GameAssets>("Assets/Resources/GameAssets.asset");
            var known = new HashSet<string>();
            if (cat != null)
            {
                foreach (var s in cat.sprites) known.Add(s.name);
                foreach (var c in cat.clips) known.Add(c.name);
            }
            bool missing = Directory.GetFiles("Assets/Art", "*.png", SearchOption.AllDirectories)
                .Concat(Directory.GetFiles("Assets/Audio", "*.wav", SearchOption.AllDirectories))
                .Any(f => !known.Contains(Path.GetFileNameWithoutExtension(f)));
            // Fonte nova em Assets/Art (ex.: Fonts/PixelifySans-Regular.ttf) que o catálogo ainda não usa.
            if (cat != null && cat.font == null && Directory.GetFiles("Assets/Art", "*.ttf", SearchOption.AllDirectories).Length > 0)
                missing = true;
            // Tira de personagem com frames novos (ex.: caras de reação): a imagem cresceu, o catálogo não sabe.
            if (cat != null && !missing)
            {
                var counts = new Dictionary<string, int>();
                foreach (var s in cat.sprites) counts[s.name] = s.frames != null ? s.frames.Length : 0;
                missing = Directory.GetFiles("Assets/Art/Characters", "*.png").Any(f =>
                    counts.TryGetValue(Path.GetFileNameWithoutExtension(f), out var n) && PngWidth(f) / 24 != n);
            }
            if (missing) RefreshAssets();
        };
    }

    // Largura de um PNG, lida do cabeçalho (bytes 16-19, big-endian), sem importar a imagem.
    private static int PngWidth(string path)
    {
        using var fs = File.OpenRead(path);
        var b = new byte[24];
        if (fs.Read(b, 0, 24) < 24) return 0;
        return (b[16] << 24) | (b[17] << 16) | (b[18] << 8) | b[19];
    }

    [MenuItem("Tools/Not My Body/Refresh Assets")]
    public static void RefreshAssets()
    {
        AssetDatabase.Refresh();
        SliceStrips();
        BuildCatalog();
    }

    private static void SliceStrips()
    {
        var factory = new SpriteDataProviderFactories();
        factory.Init();
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art" }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var size = FrameSize(path);
            if (!size.HasValue) continue;
            var ti = (TextureImporter)AssetImporter.GetAtPath(path);
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            int count = Mathf.Max(1, tex.width / size.Value.x);
            var name = Path.GetFileNameWithoutExtension(path);

            // Já cortada na grelha certa? Não mexe (evita reimportar sempre). O Unity às vezes
            // corta sozinho pela transparência, com pivôs errados: isso não conta.
            var existing = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();
            var want = Pivot(path);
            bool good = ti.spriteImportMode == SpriteImportMode.Multiple && existing.Length == count
                && existing.All(s => (int)s.rect.width == size.Value.x && (int)s.rect.height == size.Value.y
                    && Vector2.Distance(s.pivot, new Vector2(want.x * size.Value.x, want.y * size.Value.y)) < 0.1f);
            if (good) continue;

            ti.spriteImportMode = SpriteImportMode.Multiple;
            ti.SaveAndReimport();
            var dp = factory.GetSpriteEditorDataProviderFromObject(ti);
            dp.InitSpriteEditorDataProvider();
            var pivot = Pivot(path);
            var rects = new List<SpriteRect>();
            for (int i = 0; i < count; i++)
            {
                rects.Add(new SpriteRect
                {
                    name = $"{name}_{i}",
                    rect = new Rect(i * size.Value.x, tex.height - size.Value.y, size.Value.x, size.Value.y),
                    alignment = SpriteAlignment.Custom,
                    pivot = pivot,
                    spriteID = GUID.Generate(),
                });
            }
            dp.SetSpriteRects(rects.ToArray());
            var names = dp.GetDataProvider<ISpriteNameFileIdDataProvider>();
            names?.SetNameFileIdPairs(rects.Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)));
            dp.Apply();
            ti.SaveAndReimport();
        }
    }

    private static void BuildCatalog()
    {
        const string path = "Assets/Resources/GameAssets.asset";
        var cat = AssetDatabase.LoadAssetAtPath<GameAssets>(path);
        if (cat == null)
        {
            cat = ScriptableObject.CreateInstance<GameAssets>();
            AssetDatabase.CreateAsset(cat, path);
        }
        cat.sprites.Clear();
        cat.clips.Clear();
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art" }))
        {
            var p = AssetDatabase.GUIDToAssetPath(guid);
            var sprites = AssetDatabase.LoadAllAssetsAtPath(p).OfType<Sprite>()
                .OrderBy(s => s.rect.x).ToArray();
            if (sprites.Length == 0) continue;
            cat.sprites.Add(new GameAssets.SpriteEntry { name = Path.GetFileNameWithoutExtension(p), frames = sprites });
        }
        foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Audio" }))
        {
            var p = AssetDatabase.GUIDToAssetPath(guid);
            cat.clips.Add(new GameAssets.ClipEntry { name = Path.GetFileNameWithoutExtension(p), clip = AssetDatabase.LoadAssetAtPath<AudioClip>(p) });
        }
        var font = AssetDatabase.FindAssets("t:Font", new[] { "Assets/Art" }).Select(g => AssetDatabase.LoadAssetAtPath<Font>(AssetDatabase.GUIDToAssetPath(g))).FirstOrDefault();
        cat.font = font;
        EditorUtility.SetDirty(cat);
        AssetDatabase.SaveAssets();
        Debug.Log($"[Not My Body] Catálogo: {cat.sprites.Count} imagens, {cat.clips.Count} sons.");
    }

    [MenuItem("Tools/Not My Body/Build Scenes")]
    public static void BuildScenes()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        RefreshAssets();
        var scenes = new (string name, System.Type type)[]
        {
            (GameFlow.Menu, typeof(MainMenu)),
            (GameFlow.Intro, typeof(IntroScreen)),
            (GameFlow.Bus, typeof(BusPhase)),
            (GameFlow.Bakery, typeof(BakeryPhase)),
            (GameFlow.Salon, typeof(SalonPhase)),
            (GameFlow.Park, typeof(ParkPhase)),
            (GameFlow.WaitingRoom, typeof(WaitingRoomPhase)),
            (GameFlow.ComingSoon, typeof(ComingSoonScreen)),
            (GameFlow.Credits, typeof(CreditsScreen)),
        };
        var build = new List<EditorBuildSettingsScene>();
        foreach (var (name, type) in scenes)
        {
            var path = $"Assets/Scenes/{name}.unity";
            build.Add(new EditorBuildSettingsScene(path, true));
            if (File.Exists(path)) continue; // não apaga afinações feitas no Inspector
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject(name, type);
            EditorSceneManager.SaveScene(scene, path);
        }
        EditorBuildSettings.scenes = build.ToArray();
        EditorSceneManager.OpenScene($"Assets/Scenes/{GameFlow.Menu}.unity");
        Debug.Log("[Not My Body] Cenas criadas e adicionadas ao Build Profile.");
    }
}
