using UnityEngine;
using UnityEngine.SceneManagement;

// Pausa com Esc, P ou Start (baseado no template): continuar, opções, controlos, repetir fase, menu.
public class PauseMenu : MonoBehaviour
{
    public static bool Paused { get; private set; }

    private Canvas canvas;
    private GameObject root, options; // options = submenu aberto (Opções ou Controlos)

    public static PauseMenu Create()
    {
        var p = new GameObject("PauseMenu").AddComponent<PauseMenu>();
        p.canvas = UIKit.Canvas("Pause Canvas", 50);
        p.canvas.transform.SetParent(p.transform);
        Paused = false;
        return p;
    }

    private void Update()
    {
        if (!Controls.PausePressed()) return;
        if (options != null) { CloseOptions(); return; }
        if (Paused) Resume(); else Pause();
    }

    private void Pause()
    {
        Paused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        AudioManager.Sfx("pause");
        root = UIKit.Rect(canvas.transform, "Pause").Stretch().gameObject;
        var dim = UIKit.Image(root.transform, "Dim", null, new Color(0.1f, 0.05f, 0.15f, 0.7f));
        dim.rectTransform.Stretch();
        dim.raycastTarget = true;
        var panel = UIKit.Panel(root.transform, "Panel").rectTransform.Place(new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(260, 292));
        UIKit.LocText(panel, "pause.title", 26, UIKit.Ink).rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -30), new Vector2(240, 40));
        string[] keys = { "pause.resume", "menu.options", "pause.controls", "pause.restart", "pause.menu" };
        System.Action[] actions =
        {
            Resume,
            () => { root.SetActive(false); options = OptionsPanel.Create(canvas.transform, CloseOptions); },
            () => { root.SetActive(false); options = ControlsPanel.Create(canvas.transform, CloseOptions); },
            () => { Resume(); PhaseBase.SkipIntro = true; GameFlow.Load(SceneManager.GetActiveScene().name); },
            () => { Resume(); GameFlow.Load(GameFlow.Menu); },
        };
        for (int i = 0; i < keys.Length; i++)
        {
            var b = UIKit.Button(panel, keys[i], actions[i], new Vector2(200, 32));
            b.GetComponent<RectTransform>().Place(new Vector2(0.5f, 1f), new Vector2(0, -74 - i * 42), new Vector2(200, 32));
            if (i == 0) UIKit.Select(b);
        }
    }

    private void CloseOptions()
    {
        Destroy(options);
        options = null;
        root.SetActive(true);
        UIKit.Select(root.GetComponentInChildren<UnityEngine.UI.Button>());
    }

    private void Resume()
    {
        Paused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        if (root) Destroy(root);
    }

    private void OnDestroy()
    {
        if (Paused) { Time.timeScale = 1f; AudioListener.pause = false; Paused = false; }
    }
}
