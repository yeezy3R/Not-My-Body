using UnityEngine;
using UnityEngine.UI;

// Menu principal: jogar, opções, créditos, sair.
public class MainMenu : ScreenBase
{
    private GameObject main, options;

    private void Start()
    {
        Setup("menu", new Color(0.1f, 0.08f, 0.2f));
        AudioManager.Music("music_menu");
        StartCoroutine(Walkers());
        main = UIKit.Rect(canvas.transform, "Main").Stretch().gameObject;

        if (GameAssets.Has("logo"))
        {
            var logo = UIKit.Image(main.transform, "Logo", GameAssets.Sprite("logo", 200, 60, false), Color.white);
            var s = logo.sprite.rect.size * 2f;
            logo.rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -80), s);
            logo.gameObject.AddComponent<Bob>();
        }
        else
        {
            var title = UIKit.Text(main.transform, "NOT MY BODY", 48, UIKit.Cream).Outlined(UIKit.Ink);
            title.rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -80), new Vector2(600, 70));
            title.gameObject.AddComponent<Bob>();
        }
        UIKit.LocText(main.transform, "menu.tagline", 13, UIKit.Cream).Outlined(UIKit.Ink)
            .rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -146), new Vector2(500, 24));

        var items = new System.Collections.Generic.List<(string, System.Action)>
        {
            ("menu.play", () => { PhaseBase.SkipIntro = false; GameFlow.Load(GameFlow.Intro); }),
            ("menu.options", OpenOptions),
            ("menu.credits", () => GameFlow.Load(GameFlow.Credits)),
        };
#if !UNITY_WEBGL
        items.Add(("menu.quit", Application.Quit));
#endif
        Column(main.transform, new Vector2(0.5f, 0.5f), new Vector2(0, -10), 40, items.ToArray());
    }

    private void OpenOptions()
    {
        main.SetActive(false);
        options = OptionsPanel.Create(canvas.transform, () =>
        {
            Destroy(options);
            main.SetActive(true);
            UIKit.Select(main.GetComponentInChildren<Button>());
        });
    }
}
