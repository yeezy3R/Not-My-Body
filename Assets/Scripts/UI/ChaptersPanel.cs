using System;
using UnityEngine;

// "Capítulos": escolher a fase para jogar a partir do menu (com a história da fase).
public static class ChaptersPanel
{
    private static readonly (string key, string scene)[] Chapters =
    {
        ("bus.name", GameFlow.Bus),
        ("bakery.name", GameFlow.Bakery),
        ("salon.name", GameFlow.Salon),
        ("park.name", GameFlow.Park),
        ("wait.name", GameFlow.WaitingRoom),
    };

    public static GameObject Create(Transform parent, Action onBack)
    {
        var panel = UIKit.Panel(parent, "Chapters");
        panel.raycastTarget = true;
        var rt = panel.rectTransform.Place(new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(340, 326));

        UIKit.LocText(rt, "chapters.title", 26, UIKit.Ink).rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -30), new Vector2(300, 40));

        UnityEngine.UI.Button first = null;
        for (int i = 0; i < Chapters.Length; i++)
        {
            string scene = Chapters[i].scene;
            var b = UIKit.Button(rt, Chapters[i].key, () => { PhaseBase.SkipIntro = false; GameFlow.Load(scene); }, new Vector2(270, 30));
            b.GetComponent<RectTransform>().Place(new Vector2(0.5f, 1f), new Vector2(0, -76 - 38 * i), new Vector2(270, 30));
            b.GetComponentInChildren<UnityEngine.UI.Text>().fontSize = 16;
            if (first == null) first = b;
        }

        var back = UIKit.Button(rt, "ui.back", onBack, new Vector2(160, 30));
        back.GetComponent<RectTransform>().Place(new Vector2(0.5f, 0f), new Vector2(0, 28), new Vector2(160, 30));
        UIKit.Select(first);
        return panel.gameObject;
    }
}
