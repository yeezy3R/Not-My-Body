using UnityEngine;
using UnityEngine.UI;

// Menu principal: jogar, opções, créditos, sobre nós, capítulos; ícone do itch.io no canto.
public class MainMenu : ScreenBase
{
    private const string ItchUrl = "https://ribeiro-md.itch.io/not-my-body";

    private GameObject main, options, about, chapters;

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
            ("menu.about", OpenAbout),
            ("menu.chapters", OpenChapters),
        };
        // Botões mais pequenos para caberem os cinco abaixo da frase do título.
        Column(main.transform, new Vector2(0.5f, 0.5f), new Vector2(0, -20), 29, new Vector2(150, 25), 15, items.ToArray());
        ItchButton();
    }

    // Botão pequeno no canto inferior direito com o logótipo do itch.io; abre a página do jogo.
    private void ItchButton()
    {
        var img = UIKit.Image(main.transform, "Itch", GameAssets.Has("itch_icon") ? GameAssets.Sprite("itch_icon", 24, 24, false) : null, Color.white);
        img.rectTransform.Place(new Vector2(1f, 0f), new Vector2(-34, 34), new Vector2(48, 48));
        img.raycastTarget = true;
        var b = img.gameObject.AddComponent<Button>();
        var c = b.colors;
        c.highlightedColor = c.selectedColor = new Color(1f, 0.9f, 0.75f);
        c.pressedColor = new Color(0.8f, 0.7f, 0.65f);
        b.colors = c;
        b.onClick.AddListener(() => { AudioManager.Sfx("click"); Application.OpenURL(ItchUrl); });
        img.gameObject.AddComponent<ButtonHoverSound>();
    }

    private void OpenAbout()
    {
        main.SetActive(false);
        about = AboutPanel.Create(canvas.transform, () =>
        {
            Destroy(about);
            main.SetActive(true);
            UIKit.Select(main.GetComponentInChildren<Button>());
        });
    }

    private void OpenChapters()
    {
        main.SetActive(false);
        chapters = ChaptersPanel.Create(canvas.transform, () =>
        {
            Destroy(chapters);
            main.SetActive(true);
            UIKit.Select(main.GetComponentInChildren<Button>());
        });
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
