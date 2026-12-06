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
        => Column(parent, anchor, start, step, new Vector2(190, 32), 18, items);

    // Igual, com tamanho de botão e de letra à escolha (o menu principal usa botões mais pequenos).
    protected Button[] Column(Transform parent, Vector2 anchor, Vector2 start, float step, Vector2 size, int fontSize, params (string key, System.Action action)[] items)
    {
        var list = new Button[items.Length];
        for (int i = 0; i < items.Length; i++)
        {
            list[i] = UIKit.Button(parent, items[i].key, items[i].action, size);
            list[i].GetComponent<RectTransform>().Place(anchor, start + new Vector2(0, -step * i), size);
            list[i].GetComponentInChildren<Text>().fontSize = fontSize;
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
