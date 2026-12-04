using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Base dos ecrãs sem jogabilidade: câmara, fundo em pixel art e uma tela de UI.
public abstract class ScreenBase : MonoBehaviour
{
    protected Camera cam;
    protected Canvas canvas;
    protected Transform world;

    protected void Setup(string background, Color clear)
    {
        Fx.EnsureGlobalLight();
        cam = new GameObject("Main Camera").AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.orthographic = true;
        cam.orthographicSize = SplitScreen.FullHeight / 2f;
        cam.transform.position = new Vector3(10, SplitScreen.FullHeight / 2f, -10);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = clear;
        cam.gameObject.AddComponent<AudioListener>();
        world = new GameObject("World").transform;
        if (background != null) Fx.Spawn(background, world, Vector3.zero, -100, 320, 180, true);
        canvas = UIKit.Canvas("Canvas", 0);
    }

    protected Button[] Column(Transform parent, Vector2 anchor, Vector2 start, float step, params (string key, System.Action action)[] items)
    {
        var list = new Button[items.Length];
        for (int i = 0; i < items.Length; i++)
        {
            list[i] = UIKit.Button(parent, items[i].key, items[i].action, new Vector2(190, 32));
            list[i].GetComponent<RectTransform>().Place(anchor, start + new Vector2(0, -step * i), new Vector2(190, 32));
        }
        if (list.Length > 0) UIKit.Select(list[0]);
        return list;
    }

    // Passantes a andar: em baixo normais, em cima de pernas para o ar (o tema).
    protected IEnumerator Walkers()
    {
        var rng = new System.Random();
        while (true)
        {
            bool upside = rng.Next(2) == 0;
            bool right = rng.Next(2) == 0;
            var w = CharacterView.Create($"extra_{rng.Next(1, 15):00}", world, Vector3.zero, -50);
            w.Set(CharacterView.Pose.Walk);
            w.FaceRight(right);
            float y = upside ? SplitScreen.FullHeight - 0.2f : 0.3f;
            if (upside) w.transform.localRotation = Quaternion.Euler(0, 0, 180);
            float x = right ? -1.5f : 21.5f;
            StartCoroutine(Walk(w, x, y, right ? 1 : -1));
            yield return new WaitForSeconds((float)rng.NextDouble() * 2.5f + 1.2f);
        }
    }

    private IEnumerator Walk(CharacterView w, float x, float y, int dir)
    {
        float speed = 1.6f + Random.value;
        while (x > -2 && x < 22)
        {
            x += dir * speed * Time.deltaTime;
            w.transform.localPosition = new Vector3(x, y, 0);
            yield return null;
        }
        Destroy(w.gameObject);
    }
}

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
            ("menu.play", () => { PhaseBase.SkipIntro = false; GameFlow.Load(GameFlow.Bus); }),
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

// Ecrã "Em breve" com as três fases cortadas, seguido do final e da mensagem.
public class ComingSoonScreen : ScreenBase
{
    private void Start()
    {
        Setup(null, new Color(0.12f, 0.1f, 0.22f));
        AudioManager.Music("music_soon");
        StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        var root = UIKit.Rect(canvas.transform, "Soon").Stretch();
        UIKit.LocText(root, "soon.title", 34, UIKit.Cream).Outlined(UIKit.Ink)
            .rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -40), new Vector2(400, 50));
        string[] imgs = { "soon_salon", "soon_class", "soon_presentation" };
        string[] keys = { "soon.salon", "soon.class", "soon.presentation" };
        for (int i = 0; i < 3; i++)
        {
            var card = UIKit.Panel(root, "Card").rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(-200 + i * 200, 10), new Vector2(180, 200));
            var img = UIKit.Image(card, "Img", GameAssets.Sprite(imgs[i], 96, 64, false), Color.white);
            img.rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -60), new Vector2(160, 107));
            UIKit.LocText(card, keys[i], 13, UIKit.Ink).rectTransform.Place(new Vector2(0.5f, 0f), new Vector2(0, 45), new Vector2(160, 70));
            card.localScale = Vector3.zero;
            AudioManager.Sfx("bubble_pop");
            for (float t = 0; t < 0.3f; t += Time.deltaTime)
            {
                card.localScale = Vector3.one * Mathf.Sin(t / 0.3f * Mathf.PI * 0.6f) / Mathf.Sin(Mathf.PI * 0.6f);
                yield return null;
            }
            card.localScale = Vector3.one;
            yield return new WaitForSeconds(0.35f);
        }
        bool next = false;
        Column(root, new Vector2(0.5f, 0f), new Vector2(0, 40), 0, ("ui.continue", () => next = true));
        while (!next) yield return null;
        Destroy(root.gameObject);

        // Final: dorme mais uma vez... e acorda finalmente no próprio corpo.
        var fade = UIKit.Image(canvas.transform, "Fade", null, Color.black);
        fade.rectTransform.Stretch();
        AudioManager.Music(null);
        AudioManager.Sfx("zzz");
        yield return new WaitForSeconds(1.5f);
        Fx.Spawn("bedroom", world, Vector3.zero, -100, 320, 180, true);
        var me = CharacterView.Create("hero_self", world, new Vector3(10, PhaseBase.Floor, 0), 5);
        me.Set(CharacterView.Pose.Sit);
        AudioManager.Sfx("wake");
        for (float t = 0; t < 1f; t += Time.deltaTime) { fade.color = new Color(0, 0, 0, 1 - t); yield return null; }
        fade.color = Color.clear;
        var caption = UIKit.Text(canvas.transform, "", 20, Color.white).Outlined(UIKit.Ink);
        caption.rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -60), new Vector2(600, 60));
        caption.text = Loc.T("end.wake");
        yield return new WaitForSeconds(2f);
        me.Set(CharacterView.Pose.Idle);
        me.Squash(0.8f, 1.2f);
        AudioManager.Jingle("jingle_end");
        caption.text = Loc.T("end.message");
        caption.rectTransform.sizeDelta = new Vector2(600, 90);
        yield return new WaitForSeconds(3.5f);
        var thanks = UIKit.LocText(canvas.transform, "end.thanks", 24, UIKit.Cream).Outlined(UIKit.Ink);
        thanks.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0, 20), new Vector2(500, 40));
        Fx.Confetti(new Vector3(10, 2, 0), 60);
        AudioManager.Music("music_soon");
        Column(canvas.transform, new Vector2(0.5f, 0f), new Vector2(0, 70), 40,
            ("menu.credits", () => GameFlow.Load(GameFlow.Credits)),
            ("pause.menu", () => GameFlow.Load(GameFlow.Menu)));
    }
}

public class CreditsScreen : ScreenBase
{
    private void Start()
    {
        Setup("menu", new Color(0.1f, 0.08f, 0.2f));
        AudioManager.Music("music_soon");
        var panel = UIKit.Panel(canvas.transform, "Panel").rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(460, 300));
        UIKit.LocText(panel, "credits.title", 26, UIKit.Ink).rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -28), new Vector2(400, 36));
        UIKit.LocText(panel, "credits.body", 14, UIKit.Ink).rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0, -12), new Vector2(420, 220));
        Column(canvas.transform, new Vector2(0.5f, 0f), new Vector2(0, 26), 0, ("ui.back", () => GameFlow.Load(GameFlow.Menu)));
    }

    private void Update()
    {
        if (Controls.PausePressed()) GameFlow.Load(GameFlow.Menu);
    }
}

// Flutua devagar (título do menu).
public class Bob : MonoBehaviour
{
    private Vector2 start;
    private RectTransform rt;
    private void Start() { rt = (RectTransform)transform; start = rt.anchoredPosition; }
    private void Update()
    {
        rt.anchoredPosition = start + new Vector2(0, Mathf.Sin(Time.time * 1.6f) * 5f);
        rt.localEulerAngles = new Vector3(0, 0, Mathf.Sin(Time.time * 1.1f) * 2f);
    }
}
