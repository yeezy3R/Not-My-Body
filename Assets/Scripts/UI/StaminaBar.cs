using UnityEngine;
using UnityEngine.UI;

// Barra pequena de stamina (sprint do Parque) no canto inferior esquerdo, com uma sapatilha ao lado.
// Fica cinzenta enquanto o sprint está bloqueado (gastou tudo e ainda não recuperou).
public class StaminaBar : MonoBehaviour
{
    private RectTransform fill;
    private Image fillImg;
    private float value = 1f;
    private bool locked;

    private static readonly Color Ready = new(1f, 0.78f, 0.2f);
    private static readonly Color Empty = new(0.55f, 0.5f, 0.58f);

    public float Value { set => this.value = Mathf.Clamp01(value); }
    public bool Locked { set => locked = value; }

    public static StaminaBar Create(Canvas canvas)
    {
        var root = UIKit.Rect(canvas.transform, "StaminaBar").Place(new Vector2(0f, 0f), new Vector2(62, 18), new Vector2(96, 16));
        var bar = root.gameObject.AddComponent<StaminaBar>();
        if (GameAssets.Has("stamina_icon"))
            UIKit.Image(root, "Icon", GameAssets.Sprite("stamina_icon", 12, 12, false), Color.white)
                .rectTransform.Place(new Vector2(0f, 0.5f), new Vector2(10, 0), new Vector2(20, 20));
        var bg = UIKit.Image(root, "Bg", null, UIKit.Ink);
        bg.rectTransform.Place(new Vector2(0f, 0.5f), new Vector2(57, 0), new Vector2(74, 12));
        var inner = UIKit.Image(bg.transform, "Inner", null, new Color(0.3f, 0.25f, 0.35f));
        inner.rectTransform.Stretch(2);
        bar.fillImg = UIKit.Image(inner.transform, "Fill", null, Ready);
        bar.fill = bar.fillImg.rectTransform;
        bar.fill.pivot = Vector2.zero;
        bar.fill.anchorMin = Vector2.zero;
        bar.fill.anchorMax = Vector2.one;
        bar.fill.offsetMin = bar.fill.offsetMax = Vector2.zero;
        return bar;
    }

    private void Update()
    {
        fill.anchorMax = new Vector2(value, 1f);
        fillImg.color = locked ? Empty : Ready;
    }
}
