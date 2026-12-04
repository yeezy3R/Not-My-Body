using UnityEngine;

// Créditos (texto em Loc: credits.body).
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
