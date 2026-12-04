using System.Collections;
using UnityEngine;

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
        // O Cabeleireiro já é jogável (fase 3): ficam só duas fases por vir.
        string[] imgs = { "soon_class", "soon_presentation" };
        string[] keys = { "soon.class", "soon.presentation" };
        for (int i = 0; i < imgs.Length; i++)
        {
            var card = UIKit.Panel(root, "Card").rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(-110 + i * 220, 10), new Vector2(180, 200));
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
        // Mensagens na caixa bege, como o relatório.
        var box = UIKit.Panel(canvas.transform, "CaptionBox").rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -50), new Vector2(620, 60));
        var caption = UIKit.Text(box, "", 20, UIKit.Ink);
        caption.rectTransform.Stretch(10);
        caption.text = Loc.T("end.wake");
        yield return new WaitForSeconds(2f);
        me.Set(CharacterView.Pose.Idle);
        me.Squash(0.8f, 1.2f);
        AudioManager.Jingle("jingle_end");
        caption.text = Loc.T("end.message");
        box.Place(new Vector2(0.5f, 1f), new Vector2(0, -70), new Vector2(620, 110)); // 3 linhas
        yield return new WaitForSeconds(3.5f);
        var thanksBox = UIKit.Panel(canvas.transform, "ThanksBox").rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(340, 54));
        UIKit.LocText(thanksBox, "end.thanks", 24, UIKit.Ink).rectTransform.Stretch(6);
        Fx.Confetti(new Vector3(10, 2, 0), 60);
        AudioManager.Music("music_soon");
        Column(canvas.transform, new Vector2(0.5f, 0f), new Vector2(0, 70), 40,
            ("menu.credits", () => GameFlow.Load(GameFlow.Credits)),
            ("pause.menu", () => GameFlow.Load(GameFlow.Menu)));
    }
}
