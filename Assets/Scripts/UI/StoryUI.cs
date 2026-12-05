using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Camada de história de cada fase: fade a preto, legendas, falas, balão do pensamento,
// mãos ao acordar, dica de controlos e relatório cómico.
public class StoryUI : MonoBehaviour
{
    public Canvas Canvas { get; private set; }

    private Image fade, hands;
    private Text caption, hint;
    private RectTransform bubble, speech, report, reportLines, zzz;
    private Text bubbleText, speechText, reportTitle;
    private Image stamp;
    private Text stampText;
    // Todas as mensagens para o jogador ler vão numa caixa bege, como o relatório.
    private GameObject captionBox;
    private CanvasGroup hintBox;

    // As caixas ficam só do tamanho do texto (antes eram fixas e grandes demais).
    private const float BoxPad = 10f, HintPad = 6f;

    private static void Fit(RectTransform box, Text t, string text, float maxWidth, float pad)
    {
        var gen = t.cachedTextGeneratorForLayout;
        float w = Mathf.Min(maxWidth, gen.GetPreferredWidth(text, t.GetGenerationSettings(Vector2.zero)) / t.pixelsPerUnit + 2f);
        float h = gen.GetPreferredHeight(text, t.GetGenerationSettings(new Vector2(w, 0))) / t.pixelsPerUnit;
        box.sizeDelta = new Vector2(w + pad * 2f, h + pad * 2f);
    }

    public static StoryUI Create()
    {
        var s = new GameObject("StoryUI").AddComponent<StoryUI>();
        s.Canvas = UIKit.Canvas("Story Canvas", 10);
        s.Canvas.transform.SetParent(s.transform);
        var root = s.Canvas.transform;

        var hintPanel = UIKit.Panel(root, "HintBox").rectTransform.Place(new Vector2(0.5f, 0f), new Vector2(0, 26), new Vector2(300, 30));
        s.hintBox = hintPanel.gameObject.AddComponent<CanvasGroup>();
        s.hintBox.blocksRaycasts = false;
        s.hint = UIKit.Text(hintPanel, "", 11, UIKit.Ink);
        s.hint.rectTransform.Stretch(HintPad);
        hintPanel.gameObject.SetActive(false);

        // Balão do pensamento: nuvem branca com bolinhas.
        s.bubble = UIKit.Rect(root, "Bubble");
        var bImg = UIKit.Image(s.bubble, "Body", GameAssets.Has("bubble") ? GameAssets.Sprite("bubble", 48, 48, false) : null, Color.white);
        bImg.rectTransform.Stretch();
        if (!GameAssets.Has("bubble")) bImg.gameObject.AddComponent<Outline>().effectColor = UIKit.Ink;
        var dots = UIKit.Image(s.bubble, "Dots", GameAssets.Has("bubble_dots") ? GameAssets.Sprite("bubble_dots", 24, 12, false) : null, Color.white);
        dots.rectTransform.Place(new Vector2(0.2f, 0f), new Vector2(-10, -18), new Vector2(48, 24));
        s.bubbleText = UIKit.Text(s.bubble, "", 18, UIKit.Ink);
        s.bubbleText.rectTransform.Stretch(14);
        s.bubble.gameObject.SetActive(false);

        // Fala de uma personagem: caixa em baixo.
        s.speech = UIKit.Panel(root, "Speech").rectTransform.Place(new Vector2(0.5f, 0f), new Vector2(0, 56), new Vector2(300, 40));
        s.speechText = UIKit.Text(s.speech, "", 14, UIKit.Ink);
        s.speechText.rectTransform.Stretch(BoxPad);
        s.speech.gameObject.SetActive(false);

        s.hands = UIKit.Image(root, "Hands", GameAssets.Has("hands_bus") ? GameAssets.Sprite("hands_bus", 128, 64, false) : null, Color.white);
        s.hands.rectTransform.Place(new Vector2(0.5f, 0f), new Vector2(0, -200), new Vector2(512, 256));
        s.hands.gameObject.SetActive(false);

        // Relatório cómico.
        s.report = UIKit.Panel(root, "Report").rectTransform.Place(new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(400, 250));
        s.reportTitle = UIKit.LocText(s.report, "cycle.report", 24, UIKit.Ink);
        s.reportTitle.rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -28), new Vector2(380, 36));
        s.reportLines = UIKit.Rect(s.report, "Lines").Place(new Vector2(0.5f, 0.5f), new Vector2(0, -16), new Vector2(360, 170));
        var vl = s.reportLines.gameObject.AddComponent<VerticalLayoutGroup>();
        vl.childAlignment = TextAnchor.UpperLeft;
        vl.spacing = 6;
        vl.childControlHeight = vl.childControlWidth = true;
        vl.childForceExpandHeight = false;
        s.stamp = UIKit.Image(s.report, "Stamp", GameAssets.Has("report_stamp") ? GameAssets.Sprite("report_stamp", 48, 24, false) : null, new Color(0.85f, 0.15f, 0.2f, GameAssets.Has("report_stamp") ? 1f : 0.2f));
        s.stamp.rectTransform.Place(new Vector2(1f, 0f), new Vector2(-80, 40), new Vector2(144, 72));
        s.stamp.rectTransform.localEulerAngles = new Vector3(0, 0, 12);
        s.stampText = UIKit.Text(s.stamp.transform, "OK!", 26, new Color(0.85f, 0.15f, 0.2f));
        s.stampText.rectTransform.Stretch();
        s.report.gameObject.SetActive(false);

        s.zzz = UIKit.Rect(root, "Zzz").Place(new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(200, 200));

        s.fade = UIKit.Image(root, "Fade", null, Color.black);
        s.fade.rectTransform.Stretch();
        s.fade.raycastTarget = true;

        var capPanel = UIKit.Panel(root, "CaptionBox").rectTransform.Place(new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(300, 60));
        s.captionBox = capPanel.gameObject;
        s.caption = UIKit.Text(capPanel, "", 17, UIKit.Ink);
        s.caption.rectTransform.Stretch(BoxPad);
        s.captionBox.SetActive(false);
        return s;
    }

    public void SetFade(float a)
    {
        fade.color = new Color(0, 0, 0, a);
        fade.raycastTarget = a > 0.5f;
    }

    public IEnumerator Fade(float to, float duration = 0.5f)
    {
        float from = fade.color.a;
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            SetFade(Mathf.Lerp(from, to, t / duration));
            yield return null;
        }
        SetFade(to);
    }

    private Coroutine hintRoutine;

    // Dica de controlos; some sozinha ao fim de uns segundos para não tapar o jogo.
    // centerX: onde fica no ecrã (0..1); fica sempre à frente da linha e do medidor de vergonha.
    public void Hint(string text, float seconds = 8f, float centerX = 0.5f)
    {
        if (hintRoutine != null) StopCoroutine(hintRoutine);
        hint.text = text;
        Fit((RectTransform)hintBox.transform, hint, text, 560f, HintPad);
        var rt = (RectTransform)hintBox.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(centerX, 0f);
        rt.SetAsLastSibling();
        hintBox.alpha = 1f;
        hintBox.gameObject.SetActive(text != "");
        if (text != "") hintRoutine = StartCoroutine(FadeHint(seconds));
    }

    private IEnumerator FadeHint(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        for (float t = 0; t < 1f; t += Time.deltaTime)
        {
            hintBox.alpha = 1 - t;
            yield return null;
        }
        hint.text = "";
        hintBox.gameObject.SetActive(false);
    }

    public IEnumerator Caption(string text, float hold = 1.6f, bool waitConfirm = false)
    {
        captionBox.SetActive(true);
        Fit((RectTransform)captionBox.transform, caption, text, 440f, BoxPad);
        StartCoroutine(Pop((RectTransform)captionBox.transform, 0.2f));
        yield return Type(caption, text);
        if (waitConfirm)
        {
            // Linha pequena por baixo: o jogador sabe que tem de carregar.
            caption.text = text + "\n<size=12><color=#7a6a55>" + Loc.T("ui.pressContinue") + "</color></size>";
            Fit((RectTransform)captionBox.transform, caption, caption.text, 440f, BoxPad);
        }
        yield return Hold(hold, waitConfirm);
        caption.text = "";
        captionBox.SetActive(false);
    }

    public void SetCaption(string text) { caption.text = text; Fit((RectTransform)captionBox.transform, caption, text, 440f, BoxPad); captionBox.SetActive(text != ""); }

    public IEnumerator Say(string text, float hold = 1.4f)
    {
        speech.gameObject.SetActive(true);
        Fit(speech, speechText, text, 440f, BoxPad);
        StartCoroutine(Pop(speech, 0.2f));
        yield return Type(speechText, text);
        yield return Hold(hold, true);
        speech.gameObject.SetActive(false);
    }

    // Balão do pensamento a sair de um ponto do ecrã (0..1).
    public IEnumerator Think(string text, Vector2 screenAnchor)
    {
        bubble.gameObject.SetActive(true);
        bubble.Place(screenAnchor, new Vector2(0, 70), new Vector2(330, 90));
        bubbleText.text = text;
        AudioManager.Sfx("bubble_pop");
        yield return Pop(bubble, 0.35f);
    }

    public IEnumerator HideThought()
    {
        for (float t = 0; t < 0.25f; t += Time.deltaTime)
        {
            bubble.localScale = Vector3.one * (1f - t / 0.25f);
            yield return null;
        }
        bubble.gameObject.SetActive(false);
        bubble.localScale = Vector3.one;
    }

    public IEnumerator Hands(string sprite)
    {
        hands.sprite = GameAssets.Has(sprite) ? GameAssets.Sprite(sprite, 128, 64, false) : null;
        hands.gameObject.SetActive(true);
        var rt = hands.rectTransform;
        for (float t = 0; t < 0.5f; t += Time.deltaTime)
        {
            float k = 1f - Mathf.Pow(1f - t / 0.5f, 3);
            rt.anchoredPosition = new Vector2(Mathf.Sin(t * 9f) * 6f, Mathf.Lerp(-260, 110, k));
            yield return null;
        }
        // Mãos a tremer devagar enquanto se lê a frase.
        var shaker = StartCoroutine(Wiggle(rt));
        yield return Caption(Loc.T("cycle.hands"), 1.4f, true);
        StopCoroutine(shaker);
        for (float t = 0; t < 0.3f; t += Time.deltaTime)
        {
            rt.anchoredPosition = new Vector2(0, Mathf.Lerp(110, -280, t / 0.3f));
            yield return null;
        }
        hands.gameObject.SetActive(false);
    }

    public IEnumerator Report(string[] lines)
    {
        foreach (Transform c in reportLines) Destroy(c.gameObject);
        report.gameObject.SetActive(true);
        stamp.gameObject.SetActive(false);
        AudioManager.Sfx("whoosh_merge");
        yield return Pop(report, 0.3f);
        foreach (var line in lines)
        {
            var t = UIKit.Text(reportLines, "", 17, UIKit.Ink, TextAnchor.MiddleLeft);
            yield return Type(t, "• " + line);
            yield return new WaitForSeconds(0.12f);
        }
        stamp.gameObject.SetActive(true);
        AudioManager.Sfx("stamp");
        yield return Pop(stamp.rectTransform, 0.15f, 2f);
        yield return Hold(1.5f, true);
        report.gameObject.SetActive(false);
    }

    public IEnumerator Zzz(float duration)
    {
        AudioManager.Sfx("zzz");
        var sprite = GameAssets.Has("zzz") ? GameAssets.Sprite("zzz", 16, 16, false) : null;
        for (int i = 0; i < 3; i++)
        {
            var z = sprite != null ? (Graphic)UIKit.Image(zzz, "z", sprite, Color.white) : UIKit.Text(zzz, "Z", 30, new Color(0.6f, 0.8f, 1f));
            z.rectTransform.sizeDelta = new Vector2(32, 32);
            StartCoroutine(FloatZ(z, duration));
            yield return new WaitForSeconds(duration / 4f);
        }
        yield return new WaitForSeconds(duration / 4f);
    }

    private IEnumerator FloatZ(Graphic g, float duration)
    {
        var rt = g.rectTransform;
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            float k = t / duration;
            rt.anchoredPosition = new Vector2(Mathf.Sin(k * 8f) * 20f + k * 40f, k * 120f);
            rt.localScale = Vector3.one * (0.6f + k);
            g.color = new Color(g.color.r, g.color.g, g.color.b, 1f - k);
            yield return null;
        }
        Destroy(g.gameObject);
    }

    // Texto a aparecer letra a letra; um clique mostra-o todo.
    private IEnumerator Type(Text target, string text)
    {
        target.text = "";
        float perChar = 0.02f;
        int shown = 0;
        float t = 0;
        yield return null;
        while (shown < text.Length)
        {
            if (Controls.ConfirmPressed()) { shown = text.Length; }
            t += Time.deltaTime;
            int next = Mathf.Min(text.Length, Mathf.FloorToInt(t / perChar));
            if (next > shown)
            {
                if (next / 3 != shown / 3 && text[next - 1] != ' ') AudioManager.Sfx("tick", 0.25f);
                shown = next;
            }
            target.text = text.Substring(0, shown);
            yield return null;
        }
        target.text = text;
    }

    private IEnumerator Hold(float seconds, bool waitConfirm)
    {
        yield return null;
        // Um clique avança sempre; sem clique, as legendas com tempo seguem sozinhas
        // e as que pedem confirmação esperam um pouco mais (dá para ler com calma).
        float limit = waitConfirm ? seconds + 2.5f : seconds;
        float minShow = waitConfirm ? 0.25f : 0.6f; // quem carrega no salto sem querer ainda vê a legenda
        for (float t = 0; t < limit; t += Time.deltaTime)
        {
            if (t > minShow && Controls.ConfirmPressed()) yield break;
            yield return null;
        }
    }

    private static IEnumerator Pop(RectTransform rt, float duration, float from = 0.3f)
    {
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            float k = t / duration;
            float s = Mathf.LerpUnclamped(from, 1f, 1f + 2.70158f * Mathf.Pow(k - 1, 3) + 1.70158f * Mathf.Pow(k - 1, 2));
            rt.localScale = Vector3.one * s;
            yield return null;
        }
        rt.localScale = Vector3.one;
    }

    private static IEnumerator Wiggle(RectTransform rt)
    {
        for (float t = 0; ; t += Time.deltaTime)
        {
            rt.anchoredPosition = new Vector2(Mathf.Sin(t * 3f) * 8f, 110 + Mathf.Sin(t * 5f) * 4f);
            yield return null;
        }
    }
}
