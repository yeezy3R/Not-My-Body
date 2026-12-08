using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// "Controlos" (nas Opções): só as teclas da fase que se está a jogar, em três colunas
// (teclado, comando, ação). Fora de uma fase (menu), mostra só as teclas gerais.
public static class ControlsPanel
{
    // Cada linha: teclado, comando, ação (chaves do Loc). "ctl.p.none" = sem botão no comando.
    private static readonly (string keys, string pad, string action) Pause = ("ctl.k.pause", "ctl.p.pause", "ctl.a.pause");
    private static readonly (string keys, string pad, string action) Next = ("ctl.k.next", "ctl.p.jump", "ctl.a.next");
    private static readonly (string keys, string pad, string action) Move = ("ctl.k.move", "ctl.p.move", "ctl.a.move");
    private static readonly (string keys, string pad, string action) Jump = ("ctl.k.jump", "ctl.p.jump", "ctl.a.jump");

    private static (string title, (string keys, string pad, string action)[] rows) ForScene(string scene) => scene switch
    {
        GameFlow.Bus => ("bus.name", new[] { Move, Jump, Pause }),
        GameFlow.Bakery => ("bakery.name", new[] { Move, Jump, ("ctl.k.click", "ctl.p.none", "ctl.a.tap"), ("ctl.k.hold", "ctl.p.spray", "ctl.a.spray"), Pause }),
        GameFlow.Salon => ("salon.name", new[] { Move, Jump, ("ctl.k.click", "ctl.p.none", "ctl.a.throw"), ("ctl.k.e", "ctl.p.grab", "ctl.a.grab"), Pause }),
        GameFlow.Park => ("park.name", new[] { ("ctl.k.auto", "ctl.k.auto", "ctl.a.auto"), Jump, ("ctl.k.slide", "ctl.p.slide", "ctl.a.slide"), ("ctl.k.sprint", "ctl.p.sprint", "ctl.a.sprint"), Pause }),
        GameFlow.WaitingRoom => ("wait.name", new[] { ("ctl.k.cough", "ctl.p.jump", "ctl.a.cough"), Pause }),
        _ => ("ctl.general", new[] { Next, Pause }),
    };

    public static GameObject Create(Transform parent, Action onBack)
    {
        var (title, rows) = ForScene(SceneManager.GetActiveScene().name);
        bool inPhase = title != "ctl.general";

        var panel = UIKit.Panel(parent, "Controls");
        panel.raycastTarget = true;
        float h = 160 + rows.Length * 24 + (inPhase ? 0 : 26);
        var rt = panel.rectTransform.Place(new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(540, h));

        UIKit.LocText(rt, "ctl.title", 26, UIKit.Ink).rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -30), new Vector2(400, 40));
        UIKit.LocText(rt, title, 16, UIKit.Accent).rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -60), new Vector2(480, 22));

        // Cabeçalho das colunas.
        float y = -88;
        Cell(rt, "ctl.h.keys", new Vector2(-150, y), 190, UIKit.Accent);
        Cell(rt, "ctl.h.pad", new Vector2(15, y), 130, UIKit.Accent);
        Cell(rt, "ctl.h.action", new Vector2(165, y), 170, UIKit.Accent);
        y -= 24;
        foreach (var (keys, pad, action) in rows)
        {
            Cell(rt, keys, new Vector2(-150, y), 190, UIKit.Ink);
            Cell(rt, pad, new Vector2(15, y), 130, UIKit.Ink);
            Cell(rt, action, new Vector2(165, y), 170, UIKit.Ink);
            y -= 24;
        }
        if (!inPhase)
            UIKit.LocText(rt, "ctl.menuNote", 12, UIKit.Ink).rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, y - 4), new Vector2(480, 20));

        var back = UIKit.Button(rt, "ui.back", onBack, new Vector2(160, 32));
        back.GetComponent<RectTransform>().Place(new Vector2(0.5f, 0f), new Vector2(0, 30), new Vector2(160, 32));
        UIKit.Select(back);
        return panel.gameObject;
    }

    // Uma célula de uma linha: se o texto não couber, encolhe em vez de passar para a linha de baixo.
    private static void Cell(RectTransform rt, string key, Vector2 pos, float width, Color color)
    {
        var t = UIKit.LocText(rt, key, 14, color, TextAnchor.MiddleLeft);
        t.verticalOverflow = VerticalWrapMode.Truncate;
        t.resizeTextForBestFit = true;
        t.resizeTextMinSize = 9;
        t.resizeTextMaxSize = 14;
        t.rectTransform.Place(new Vector2(0.5f, 1f), pos, new Vector2(width, 20));
    }
}
