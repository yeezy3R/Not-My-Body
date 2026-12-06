using System;
using UnityEngine;
using UnityEngine.UI;

// Medidor de vergonha, desenhado sobre a linha que divide o ecrã.
// Sobe ao falhar, desce ao acertar; cheio dispara Full (a fase repete).
public class ShameMeter : MonoBehaviour
{
    public event Action Full;
    public float Value { get; private set; }
    public bool Locked { get; set; } // durante as cenas de história não mexe

    private SplitScreen split;
    private RectTransform seamLine, bar, fill;
    private Image fillImg, seamImg, barBg;
    private Text label;
    private CanvasGroup group;
    private float shown, shakeTime, flashTime;
    private Color flashColor;

    public static ShameMeter Create(Canvas canvas, SplitScreen split)
    {
        var root = UIKit.Rect(canvas.transform, "ShameMeter").Stretch();
        var m = root.gameObject.AddComponent<ShameMeter>();
        m.split = split;
        m.group = root.gameObject.AddComponent<CanvasGroup>();
        m.group.blocksRaycasts = false;

        m.seamImg = UIKit.Image(root, "Seam", null, UIKit.Ink);
        m.seamLine = m.seamImg.rectTransform;

        m.barBg = UIKit.Image(root, "Bar", null, UIKit.Ink);
        m.bar = m.barBg.rectTransform;
        var inner = UIKit.Image(m.bar, "Inner", null, new Color(0.3f, 0.25f, 0.35f));
        inner.rectTransform.Stretch(3);
        m.fillImg = UIKit.Image(inner.transform, "Fill", null, UIKit.Accent);
        m.fill = m.fillImg.rectTransform;
        m.fill.pivot = Vector2.zero;
        m.fill.anchorMin = Vector2.zero;
        m.fill.offsetMin = m.fill.offsetMax = Vector2.zero;

        var icon = UIKit.Image(m.bar, "Icon", GameAssets.Has("shame_icon") ? GameAssets.Sprite("shame_icon") : null, Color.white);
        icon.rectTransform.sizeDelta = new Vector2(28, 28);
        icon.enabled = GameAssets.Has("shame_icon");

        m.label = UIKit.Text(m.bar, "", 13, Color.white).Outlined(UIKit.Ink);
        m.label.rectTransform.Stretch();
        return m;
    }

    public void Add(float delta)
    {
        if (Locked || delta == 0) return;
        float before = Value;
        Value = Mathf.Clamp01(Value + delta);
        if (delta > 0)
        {
            shakeTime = 0.35f;
            flashTime = 0.3f;
            flashColor = new Color(1f, 0.15f, 0.2f);
            AudioManager.Sfx("shame_up");
            if (Value >= 1f && before < 1f) Full?.Invoke();
        }
        else
        {
            flashTime = 0.25f;
            flashColor = new Color(0.5f, 1f, 0.6f);
            AudioManager.Sfx("shame_down", 0.7f);
        }
    }

    // Acompanha um valor que muda sempre (ex.: distância à multidão no Parque), sem flash, tremor nem som.
    public void Set(float v)
    {
        if (Locked) return;
        float before = Value;
        Value = shown = Mathf.Clamp01(v);
        if (Value >= 1f && before < 1f) Full?.Invoke();
    }

    public void ResetValue() { Value = shown = 0f; }

    // Esconde a barra e deixa só a linha do meio (fases com vida própria).
    public void HideBar() => bar.gameObject.SetActive(false);

    private void Update()
    {
        float t = split.T;
        group.alpha = Mathf.Clamp01(t * 1.5f - 0.3f);
        shown = Mathf.MoveTowards(shown, Value, Time.deltaTime * 0.8f);
        shakeTime -= Time.unscaledDeltaTime;
        flashTime -= Time.unscaledDeltaTime;

        var shake = shakeTime > 0 ? UnityEngine.Random.insideUnitCircle * 4f : Vector2.zero;
        var canvasSize = ((RectTransform)transform).rect.size;
        bool horizontal = split.CurrentMode == SplitScreen.Mode.TopBottom || split.CurrentMode == SplitScreen.Mode.ThoughtBottom;
        float seam = split.Seam;

        if (horizontal)
        {
            seamLine.anchorMin = new Vector2(0, seam);
            seamLine.anchorMax = new Vector2(1, seam);
            seamLine.sizeDelta = new Vector2(0, 6);
            seamLine.anchoredPosition = Vector2.zero;
            bar.Place(new Vector2(0.5f, seam), shake, new Vector2(260, 24));
            fill.anchorMax = new Vector2(shown, 1);
            bar.GetChild(1).GetComponent<RectTransform>().Place(new Vector2(0, 0.5f), new Vector2(-16, 0), new Vector2(28, 28));
        }
        else
        {
            seamLine.anchorMin = new Vector2(seam, 0);
            seamLine.anchorMax = new Vector2(seam, 1);
            seamLine.sizeDelta = new Vector2(6, 0);
            seamLine.anchoredPosition = Vector2.zero;
            bar.Place(new Vector2(seam, 0.5f), shake, new Vector2(24, 220));
            fill.anchorMax = new Vector2(1, shown);
            bar.GetChild(1).GetComponent<RectTransform>().Place(new Vector2(0.5f, 1f), new Vector2(0, 16), new Vector2(28, 28));
        }

        // Cor: verde-calmo a vermelho-vergonha, com flash nos eventos.
        var baseColor = Color.Lerp(new Color(1f, 0.75f, 0.8f), new Color(1f, 0.15f, 0.3f), shown);
        fillImg.color = flashTime > 0 ? Color.Lerp(baseColor, flashColor, flashTime / 0.3f) : baseColor;
        label.text = horizontal ? $"{Loc.T("cycle.shame")} {Mathf.RoundToInt(shown * 100)}%" : $"{Mathf.RoundToInt(shown * 100)}%";
        label.fontSize = horizontal ? 13 : 10;
    }
}
