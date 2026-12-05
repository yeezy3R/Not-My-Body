using UnityEngine;

// Créditos: logótipo a flutuar, passantes ao fundo (como no menu) e um painel com secções.
public class CreditsScreen : ScreenBase
{
    private static readonly string[] Team = { "Diogo Ferreira", "Daniel Ribeiro", "Simão Barreto" };
    private static readonly Color Muted = new(0.45f, 0.38f, 0.44f);
    private static readonly Color Rose = new(0.85f, 0.3f, 0.42f);

    private void Start()
    {
        Setup("menu", new Color(0.1f, 0.08f, 0.2f));
        AudioManager.Music("music_soon");
        StartCoroutine(Walkers());
        var root = canvas.transform;

        if (GameAssets.Has("logo"))
        {
            var logo = UIKit.Image(root, "Logo", GameAssets.Sprite("logo", 200, 60, false), Color.white);
            logo.rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -46), logo.sprite.rect.size * 1.3f);
            logo.gameObject.AddComponent<Bob>();
        }

        var panel = UIKit.Panel(root, "Panel").rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0, -18), new Vector2(400, 188));
        float y = -20;
        Line(panel, "credits.title", 22, UIKit.Ink, ref y, 20);
        Line(panel, "credits.jam", 12, Muted, ref y, 16);
        Divider(panel, ref y);
        Line(panel, "credits.team", 12, Rose, ref y, 18);
        foreach (var name in Team)
        {
            UIKit.Text(panel, name, 17, UIKit.Ink).rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, y), new Vector2(360, 22));
            y -= 19;
        }
        y += 4;
        Divider(panel, ref y);
        Line(panel, "credits.made", 11, Muted, ref y, 18);
        Line(panel, "credits.thanks", 14, Rose, ref y, 0);

        Column(root, new Vector2(0.5f, 0f), new Vector2(0, 26), 0, ("ui.back", () => GameFlow.Load(GameFlow.Menu)));
    }

    private static void Line(RectTransform panel, string key, int size, Color color, ref float y, float step)
    {
        UIKit.LocText(panel, key, size, color).rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, y), new Vector2(380, size + 8));
        y -= step;
    }

    private static void Divider(RectTransform panel, ref float y)
    {
        y += 4;
        UIKit.Image(panel, "Divider", null, new Color(Muted.r, Muted.g, Muted.b, 0.35f))
            .rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, y), new Vector2(300, 2));
        y -= 14;
    }

    private void Update()
    {
        if (Controls.PausePressed()) GameFlow.Load(GameFlow.Menu);
    }
}
