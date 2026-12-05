using System;
using UnityEngine;
using UnityEngine.UI;

// "Sobre nós": um cartão por criador (inclinado, como fotos pousadas), com ligações ao GitHub e ao portefólio.
public static class AboutPanel
{
    private struct Link { public string icon, label, url; }
    private struct Creator { public string name, initials; public Color color; public Link[] links; }

    private static readonly Creator[] Creators =
    {
        new() { name = "Daniel Ribeiro", initials = "DR", color = new Color(1f, 0.45f, 0.55f), links = new[]
        {
            new Link { icon = "github_icon", label = "about.github", url = "https://github.com/Ribeiro-MD" },
            new Link { icon = "book_icon", label = "about.portfolio", url = "https://portefolio-interativo.vercel.app" },
        } },
        new() { name = "Diogo Ferreira", initials = "DF", color = new Color(1f, 0.75f, 0.25f), links = new[]
        {
            new Link { icon = "github_icon", label = "about.github", url = "https://github.com/yeezy3R" },
            new Link { icon = "book_icon", label = "about.portfolio", url = "https://yeezy3r.github.io/" },
        } },
        new() { name = "Simão Barreto", initials = "SB", color = new Color(0.35f, 0.8f, 0.9f), links = new[]
        {
            new Link { icon = "github_icon", label = "about.github", url = "https://github.com/S2K-lodes" },
        } },
    };

    private static readonly float[] Tilt = { 3f, -2f, 2.5f };
    private static readonly Color Muted = new(0.45f, 0.38f, 0.44f);

    public static GameObject Create(Transform parent, Action onBack)
    {
        var root = UIKit.Rect(parent, "About").Stretch();

        var title = UIKit.LocText(root, "about.title", 26, UIKit.Cream).Outlined(UIKit.Ink);
        title.rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -38), new Vector2(500, 40));
        title.gameObject.AddComponent<Bob>();

        for (int i = 0; i < Creators.Length; i++)
            Card(root, Creators[i], new Vector2((i - 1) * 190f, -6f), Tilt[i]);

        var back = UIKit.Button(root, "ui.back", onBack, new Vector2(190, 32));
        back.GetComponent<RectTransform>().Place(new Vector2(0.5f, 0f), new Vector2(0, 26), new Vector2(190, 32));
        UIKit.Select(back);
        return root.gameObject;
    }

    private static void Card(RectTransform root, Creator c, Vector2 pos, float tilt)
    {
        var card = UIKit.Panel(root, "Card " + c.initials).rectTransform.Place(new Vector2(0.5f, 0.5f), pos, new Vector2(176, 186));
        card.localEulerAngles = new Vector3(0, 0, tilt);

        // Fita de cor no topo e selo redondo com as iniciais.
        UIKit.Image(card, "Ribbon", null, c.color).rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -9), new Vector2(150, 6));
        var badge = UIKit.Panel(card, "Badge");
        badge.color = c.color;
        badge.rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -42), new Vector2(46, 46));
        UIKit.Text(badge.transform, c.initials, 20, UIKit.Cream).Outlined(UIKit.Ink).rectTransform.Stretch();

        UIKit.Text(card, c.name, 16, UIKit.Ink).rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -84), new Vector2(170, 22));
        UIKit.Image(card, "Divider", null, new Color(Muted.r, Muted.g, Muted.b, 0.35f))
            .rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -102), new Vector2(120, 2));

        for (int i = 0; i < c.links.Length; i++)
        {
            float x = (i - (c.links.Length - 1) / 2f) * 72f;
            Icon(card, c.links[i], new Vector2(x, -134));
        }
    }

    // Ícone clicável com o nome por baixo (GitHub / Portefólio).
    private static void Icon(RectTransform card, Link l, Vector2 pos)
    {
        var img = UIKit.Image(card, l.label, GameAssets.Has(l.icon) ? GameAssets.Sprite(l.icon, 24, 24, false) : null, Color.white);
        img.rectTransform.Place(new Vector2(0.5f, 1f), pos, new Vector2(44, 44));
        img.raycastTarget = true;
        var b = img.gameObject.AddComponent<Button>();
        var col = b.colors;
        col.highlightedColor = col.selectedColor = new Color(1f, 0.9f, 0.75f);
        col.pressedColor = new Color(0.8f, 0.7f, 0.65f);
        b.colors = col;
        b.onClick.AddListener(() => { AudioManager.Sfx("click"); Application.OpenURL(l.url); });
        img.gameObject.AddComponent<ButtonHoverSound>();
        UIKit.LocText(card, l.label, 11, Muted).rectTransform.Place(new Vector2(0.5f, 1f), pos + new Vector2(0, -32), new Vector2(80, 16));
    }
}
