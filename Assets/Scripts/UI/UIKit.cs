using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Constrói a interface em código (uGUI), para as cenas não precisarem de ser montadas à mão.
// Resolução de referência 640x360: 1 unidade de UI = 1 píxel da arte a 2x.
public static class UIKit
{
    public static readonly Color Ink = new(0.16f, 0.12f, 0.18f);
    public static readonly Color Cream = new(1f, 0.96f, 0.87f);
    public static readonly Color Accent = new(1f, 0.45f, 0.55f);

    public static Canvas Canvas(string name, int order)
    {
        EnsureEventSystem();
        var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var c = go.GetComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = order;
        c.pixelPerfect = false;
        var s = go.GetComponent<CanvasScaler>();
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        s.referenceResolution = new Vector2(640, 360);
        s.matchWidthOrHeight = 0.5f;
        return c;
    }

    public static void EnsureEventSystem()
    {
        if (EventSystem.current != null) return;
        var go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        UnityEngine.Object.DontDestroyOnLoad(go);
    }

    public static RectTransform Rect(Transform parent, string name)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    // Posiciona por âncora (0..1) e posição/tamanho em unidades de referência.
    public static RectTransform Place(this RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return rt;
    }

    public static RectTransform Stretch(this RectTransform rt, float margin = 0f)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(margin, margin);
        rt.offsetMax = new Vector2(-margin, -margin);
        return rt;
    }

    public static Image Image(Transform parent, string name, Sprite sprite, Color color)
    {
        var rt = Rect(parent, name);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        if (sprite != null && sprite.border != Vector4.zero)
        {
            img.type = UnityEngine.UI.Image.Type.Sliced;
            // Bordas a 2 unidades de UI por píxel da arte: (100 / 16) / 3.125 = 2.
            img.pixelsPerUnitMultiplier = 3.125f;
        }
        img.raycastTarget = false;
        return img;
    }

    public static Image Panel(Transform parent, string name)
    {
        var sprite = GameAssets.Has("panel") ? GameAssets.Sprite("panel") : null;
        return Image(parent, name, sprite, sprite != null ? Color.white : Cream);
    }

    public static Text Text(Transform parent, string text, int size, Color color, TextAnchor align = TextAnchor.MiddleCenter)
    {
        var rt = Rect(parent, "Text");
        var t = rt.gameObject.AddComponent<Text>();
        t.font = GameAssets.UIFont;
        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.alignment = align;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }

    // Texto traduzido que se atualiza quando a língua muda.
    public static Text LocText(Transform parent, string key, int size, Color color, TextAnchor align = TextAnchor.MiddleCenter, Func<object[]> args = null)
    {
        var t = Text(parent, "", size, color, align);
        var l = t.gameObject.AddComponent<LocLabel>();
        l.Init(key, args);
        return t;
    }

    public static Text Outlined(this Text t, Color outline)
    {
        var o = t.gameObject.AddComponent<Outline>();
        o.effectColor = outline;
        o.effectDistance = new Vector2(1.5f, -1.5f);
        return t;
    }

    public static Button Button(Transform parent, string locKey, Action onClick, Vector2 size)
    {
        var sprite = GameAssets.Has("button") ? GameAssets.Sprite("button") : null;
        var img = Image(parent, "Button " + locKey, sprite, sprite != null ? Color.white : Cream);
        img.raycastTarget = true;
        img.rectTransform.sizeDelta = size;
        var b = img.gameObject.AddComponent<Button>();
        if (sprite != null && GameAssets.Has("button_hover") && GameAssets.Has("button_pressed"))
        {
            // Troca de imagem: amarelo com o rato por cima / selecionado, afundado ao carregar.
            b.transition = Selectable.Transition.SpriteSwap;
            var hover = GameAssets.Sprite("button_hover");
            b.spriteState = new SpriteState
            {
                highlightedSprite = hover,
                selectedSprite = hover,
                pressedSprite = GameAssets.Sprite("button_pressed"),
            };
        }
        else
        {
            var colors = b.colors;
            colors.highlightedColor = new Color(1f, 0.85f, 0.7f);
            colors.selectedColor = new Color(1f, 0.85f, 0.7f);
            colors.pressedColor = new Color(0.8f, 0.7f, 0.6f);
            b.colors = colors;
        }
        b.onClick.AddListener(() => { AudioManager.Sfx("click"); onClick?.Invoke(); });
        var label = LocText(img.transform, locKey, 18, Ink);
        label.rectTransform.Stretch();
        img.gameObject.AddComponent<ButtonHoverSound>();
        img.gameObject.AddComponent<ButtonJuice>().Init(label.rectTransform);
        return b;
    }

    public static Slider Slider(Transform parent, float value, Action<float> onChange, Vector2 size)
    {
        var root = Rect(parent, "Slider");
        root.sizeDelta = size;
        var bg = Image(root, "Background", null, new Color(0, 0, 0, 0.35f));
        bg.rectTransform.Stretch();
        bg.rectTransform.offsetMin = new Vector2(0, size.y * 0.35f);
        bg.rectTransform.offsetMax = new Vector2(0, -size.y * 0.35f);
        var fillArea = Rect(root, "Fill Area").Stretch();
        fillArea.offsetMin = new Vector2(0, size.y * 0.35f);
        fillArea.offsetMax = new Vector2(0, -size.y * 0.35f);
        var fill = Image(fillArea, "Fill", null, Accent);
        fill.rectTransform.Stretch();
        var handleArea = Rect(root, "Handle Area").Stretch();
        var handle = Image(handleArea, "Handle", null, Cream);
        handle.rectTransform.sizeDelta = new Vector2(size.y * 0.8f, 0);
        handle.raycastTarget = true;
        handle.gameObject.AddComponent<Outline>().effectColor = Ink;
        var s = root.gameObject.AddComponent<Slider>();
        s.fillRect = fill.rectTransform;
        s.handleRect = handle.rectTransform;
        s.targetGraphic = handle;
        s.minValue = 0;
        s.maxValue = 1;
        s.value = value;
        s.onValueChanged.AddListener(v => onChange(v));
        return s;
    }

    public static void Select(Selectable s)
    {
        if (s != null && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(s.gameObject);
    }
}

// Mantém um texto traduzido em dia quando a língua muda.
public class LocLabel : MonoBehaviour
{
    private string key;
    private Func<object[]> args;
    private Text text;

    public void Init(string k, Func<object[]> a)
    {
        key = k;
        args = a;
        text = GetComponent<Text>();
        Refresh();
    }

    public void SetKey(string k) { key = k; Refresh(); }

    private void OnEnable() { Loc.Changed += Refresh; if (text) Refresh(); }
    private void OnDisable() => Loc.Changed -= Refresh;

    private void Refresh()
    {
        if (text == null || key == null) return;
        text.text = args != null ? Loc.T(key, args()) : Loc.T(key);
    }
}

// O som toca ao selecionar; passar o rato por cima também seleciona (ver ButtonJuice).
public class ButtonHoverSound : MonoBehaviour, ISelectHandler
{
    public void OnSelect(BaseEventData e) => AudioManager.Sfx("hover", 0.5f);
}

// Vida nos botões: o rato por cima seleciona o botão (rato e teclado partilham o mesmo destaque),
// o selecionado cresce um pouco e ganha setas > < a mexer; ao carregar, o texto afunda com a imagem.
// Usa tempo real para funcionar no menu de pausa (timeScale 0).
public class ButtonJuice : MonoBehaviour, IPointerEnterHandler, IPointerDownHandler, IPointerUpHandler,
    ISelectHandler, IDeselectHandler
{
    private const float FaceLift = 4f; // a face do botão normal fica 2 px da arte (4 de UI) acima do centro

    private RectTransform rt, label;
    private Text left, right;
    private Selectable sel;
    private bool selected, down;
    private float scale = 1f;

    public void Init(RectTransform labelRect)
    {
        rt = (RectTransform)transform;
        label = labelRect;
        sel = GetComponent<Selectable>();
        left = Arrow(">");
        right = Arrow("<");
        Show(false);
        Place();
    }

    private Text Arrow(string s)
    {
        var t = UIKit.Text(transform, s, 14, UIKit.Cream).Outlined(UIKit.Ink);
        t.rectTransform.sizeDelta = new Vector2(20, 20);
        return t;
    }

    public void OnPointerEnter(PointerEventData e)
    {
        if (sel != null && sel.IsInteractable()) UIKit.Select(sel);
    }

    public void OnPointerDown(PointerEventData e) { down = true; Place(); }
    public void OnPointerUp(PointerEventData e) { down = false; Place(); }
    public void OnSelect(BaseEventData e) { selected = true; Show(true); }
    public void OnDeselect(BaseEventData e) { selected = false; down = false; Show(false); Place(); }

    private void OnDisable()
    {
        selected = down = false;
        scale = 1f;
        if (rt) rt.localScale = Vector3.one;
        if (left) Show(false);
        if (label) Place();
    }

    private void Show(bool on)
    {
        left.enabled = on;
        right.enabled = on;
    }

    private void Place()
    {
        label.offsetMin = new Vector2(0, down ? 0f : FaceLift);
        label.offsetMax = new Vector2(0, down ? 0f : FaceLift);
    }

    private void Update()
    {
        float target = selected && !down ? 1.06f : 1f;
        scale = Mathf.Lerp(scale, target, 1f - Mathf.Exp(-18f * Time.unscaledDeltaTime));
        rt.localScale = Vector3.one * scale;
        if (selected)
        {
            float w = rt.rect.width * 0.5f + 12f + Mathf.Sin(Time.unscaledTime * 8f) * 2.5f;
            float y = down ? 0f : FaceLift;
            left.rectTransform.anchoredPosition = new Vector2(-w, y);
            right.rectTransform.anchoredPosition = new Vector2(w, y);
        }
    }
}
