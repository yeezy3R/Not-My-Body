using System;
using UnityEngine;

// "Controlos" (na pausa): todas as teclas do jogo, por fase, em duas colunas.
public static class ControlsPanel
{
    // Cada secção: título e linhas (tecla, ação), tudo chaves do Loc.
    private static readonly (string title, (string keys, string action)[] rows)[] Left =
    {
        ("ctl.general", new[] { ("ctl.k.pause", "ctl.a.pause"), ("ctl.k.next", "ctl.a.next") }),
        ("bus.name", new[] { ("ctl.k.move", "ctl.a.move"), ("ctl.k.jump", "ctl.a.jump") }),
        ("bakery.name", new[] { ("ctl.k.move", "ctl.a.move"), ("ctl.k.jump", "ctl.a.jump"), ("ctl.k.click", "ctl.a.tap"), ("ctl.k.hold", "ctl.a.spray") }),
    };

    private static readonly (string title, (string keys, string action)[] rows)[] Right =
    {
        ("salon.name", new[] { ("ctl.k.move", "ctl.a.move"), ("ctl.k.jump", "ctl.a.jump"), ("ctl.k.click", "ctl.a.throw"), ("ctl.k.e", "ctl.a.grab") }),
        ("park.name", new[] { ("ctl.k.auto", "ctl.a.auto"), ("ctl.k.jump", "ctl.a.jump"), ("ctl.k.slide", "ctl.a.slide"), ("ctl.k.sprint", "ctl.a.sprint") }),
        ("ctl.pad", new[] { ("ctl.k.pad1", "ctl.a.pad1"), ("ctl.k.pad2", "ctl.a.pad2") }),
    };

    public static GameObject Create(Transform parent, Action onBack)
    {
        var panel = UIKit.Panel(parent, "Controls");
        panel.raycastTarget = true;
        var rt = panel.rectTransform.Place(new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(600, 330));

        UIKit.LocText(rt, "ctl.title", 24, UIKit.Ink).rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -24), new Vector2(400, 34));
        Column(rt, Left, -146);
        Column(rt, Right, 146);

        var back = UIKit.Button(rt, "ui.back", onBack, new Vector2(160, 30));
        back.GetComponent<RectTransform>().Place(new Vector2(0.5f, 0f), new Vector2(0, 24), new Vector2(160, 30));
        UIKit.Select(back);
        return panel.gameObject;
    }

    private static void Column(RectTransform rt, (string title, (string keys, string action)[] rows)[] sections, float x)
    {
        float y = -54;
        foreach (var (title, rows) in sections)
        {
            UIKit.LocText(rt, title, 15, UIKit.Accent, TextAnchor.MiddleLeft).rectTransform
                .Place(new Vector2(0.5f, 1f), new Vector2(x + 4, y), new Vector2(276, 18));
            y -= 18;
            foreach (var (keys, action) in rows)
            {
                Row(rt, keys, new Vector2(x - 70, y), 128);
                Row(rt, action, new Vector2(x + 72, y), 140);
                y -= 15;
            }
            y -= 6;
        }
    }

    // Uma célula de uma linha: se o texto não couber, encolhe em vez de passar para a linha de baixo.
    private static void Row(RectTransform rt, string key, Vector2 pos, float width)
    {
        var t = UIKit.LocText(rt, key, 12, UIKit.Ink, TextAnchor.MiddleLeft);
        t.verticalOverflow = VerticalWrapMode.Truncate;
        t.resizeTextForBestFit = true;
        t.resizeTextMinSize = 8;
        t.resizeTextMaxSize = 12;
        t.rectTransform.Place(new Vector2(0.5f, 1f), pos, new Vector2(width, 15));
    }
}
