using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Painel de opções, usado no menu e na pausa: música, efeitos, língua e controlos.
public static class OptionsPanel
{
    public static GameObject Create(Transform parent, Action onBack)
    {
        var panel = UIKit.Panel(parent, "Options");
        panel.raycastTarget = true;
        var rt = panel.rectTransform.Place(new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(360, 280));

        UIKit.LocText(rt, "opt.title", 26, UIKit.Ink).rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -30), new Vector2(300, 40));

        UIKit.LocText(rt, "opt.music", 16, UIKit.Ink, TextAnchor.MiddleLeft).rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(-90, -78), new Vector2(120, 24));
        UIKit.Slider(rt, AudioManager.MusicVolume, v => AudioManager.MusicVolume = v, new Vector2(150, 24)).GetComponent<RectTransform>().Place(new Vector2(0.5f, 1f), new Vector2(70, -78), new Vector2(150, 24));

        UIKit.LocText(rt, "opt.sfx", 16, UIKit.Ink, TextAnchor.MiddleLeft).rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(-90, -114), new Vector2(120, 24));
        UIKit.Slider(rt, AudioManager.SfxVolume, v => { AudioManager.SfxVolume = v; }, new Vector2(150, 24)).GetComponent<RectTransform>().Place(new Vector2(0.5f, 1f), new Vector2(70, -114), new Vector2(150, 24));

        var lang = UIKit.Button(rt, "opt.lang", () =>
        {
            Loc.Current = Loc.Current == Loc.Lang.PT ? Loc.Lang.EN : Loc.Lang.PT;
        }, new Vector2(260, 32));
        lang.GetComponent<RectTransform>().Place(new Vector2(0.5f, 1f), new Vector2(0, -156), new Vector2(260, 32));

        // Controlos: abre por cima das opções (como filho, para a pausa o fechar junto com elas)
        // e mostra só as teclas da fase que se está a jogar.
        Button controls = null;
        controls = UIKit.Button(rt, "opt.controls", () =>
        {
            var hidden = new System.Collections.Generic.List<GameObject>();
            foreach (Transform c in rt)
                if (c.gameObject.activeSelf) { hidden.Add(c.gameObject); c.gameObject.SetActive(false); }
            panel.enabled = false;
            GameObject sub = null;
            sub = ControlsPanel.Create(rt, () =>
            {
                UnityEngine.Object.Destroy(sub);
                foreach (var g in hidden) g.SetActive(true);
                panel.enabled = true;
                UIKit.Select(controls);
            });
        }, new Vector2(260, 32));
        controls.GetComponent<RectTransform>().Place(new Vector2(0.5f, 1f), new Vector2(0, -194), new Vector2(260, 32));

        var back = UIKit.Button(rt, "ui.back", onBack, new Vector2(160, 32));
        back.GetComponent<RectTransform>().Place(new Vector2(0.5f, 0f), new Vector2(0, 30), new Vector2(160, 32));
        UIKit.Select(back);
        return panel.gameObject;
    }
}

// Nomes das cenas e mudança de cena.
public static class GameFlow
{
    public const string Menu = "Menu", Intro = "Intro", Bus = "Bus", Bakery = "Bakery", Salon = "Salon", Park = "Park", WaitingRoom = "WaitingRoom", ComingSoon = "ComingSoon", Credits = "Credits";

    public static void Load(string scene)
    {
        Time.timeScale = 1f;
        AudioManager.StopAllLoops();
        SceneManager.LoadScene(scene);
    }
}
