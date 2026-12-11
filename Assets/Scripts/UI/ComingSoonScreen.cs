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
        yield return new WaitForSeconds(1.0f);
        // Já é de manhã: o mesmo quarto, mas de dia (sol na janela).
        Fx.Spawn("bedroom_day", world, Vector3.zero, -100, 320, 180, true);
        // Acorda deitado na cama (mesma posição da Intro).
        var me = CharacterView.Create("hero_self", world, new Vector3(15.6f, 5.1f, 0), 5);
        me.transform.localRotation = Quaternion.Euler(0, 0, -90);
        me.Set(CharacterView.Pose.Idle);
        AudioManager.Sfx("wake");
        for (float t = 0; t < 1f; t += Time.deltaTime) { fade.color = new Color(0, 0, 0, 1 - t); yield return null; }
        fade.color = Color.clear;
        yield return new WaitForSeconds(0.8f);

        // Senta-se, salta da cama e vai até ao meio do ecrã.
        me.transform.localRotation = Quaternion.identity;
        me.transform.localPosition = new Vector3(14.8f, 4.5f, 0);
        me.FaceRight(false);
        me.Squash(0.8f, 1.2f);
        yield return new WaitForSeconds(0.4f);
        me.Set(CharacterView.Pose.Jump);
        AudioManager.Sfx("jump", 0.5f);
        var from = me.transform.localPosition;
        var to = new Vector3(13.6f, PhaseBase.Floor, 0);
        for (float t = 0; t < 0.4f; t += Time.deltaTime)
        {
            float k = t / 0.4f;
            me.transform.localPosition = Vector3.Lerp(from, to, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 0.8f;
            yield return null;
        }
        me.transform.localPosition = to;
        me.Squash(1.2f, 0.8f);
        AudioManager.Sfx("land", 0.5f);
        me.Set(CharacterView.Pose.Walk);
        while (me.transform.localPosition.x > 10f)
        {
            me.transform.localPosition += Vector3.left * 2.5f * Time.deltaTime;
            yield return null;
        }

        // No meio: pula de felicidade, para sempre.
        me.FaceRight(true);
        AudioManager.Jingle("jingle_end");
        var thanksBox = UIKit.Panel(canvas.transform, "ThanksBox").rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -50), new Vector2(250, 38));
        UIKit.LocText(thanksBox, "end.thanks", 18, UIKit.Ink).rectTransform.Stretch(6);
        // Botões como no menu: coluna de 36 em 36, por baixo do "Obrigado", acima do salto.
        Column(canvas.transform, new Vector2(0.5f, 1f), new Vector2(0, -100), 36,
            ("menu.credits", () => GameFlow.Load(GameFlow.Credits)),
            ("pause.menu", () => GameFlow.Load(GameFlow.Menu)));
        AudioManager.Music("music_soon");
        StartCoroutine(HappyJumps(me));
    }

    private IEnumerator HappyJumps(CharacterView me)
    {
        var ground = new Vector3(10f, PhaseBase.Floor, 0);
        while (true)
        {
            me.Set(CharacterView.Pose.Jump);
            for (float t = 0; t < 0.5f; t += Time.deltaTime)
            {
                me.transform.localPosition = ground + Vector3.up * Mathf.Sin(t / 0.5f * Mathf.PI) * 1.4f;
                yield return null;
            }
            me.transform.localPosition = ground;
            me.Set(CharacterView.Pose.Idle);
            me.Squash(1.25f, 0.75f);
            Fx.Confetti(ground + Vector3.up * 2f, 12);
            yield return new WaitForSeconds(0.25f);
        }
    }
}
