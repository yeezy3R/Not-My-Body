#if UNITY_EDITOR
using System.Collections;
using System.Reflection;
using UnityEngine;

// Só no editor: joga sozinho o Autocarro ou a Padaria e tira capturas para tools/shots/.
// Serve para testar o ciclo inteiro sem ninguém ao teclado. Não entra nos builds.
[DefaultExecutionOrder(-100)]
public class DevAutoPlay : MonoBehaviour
{
    public float shotEvery = 2f;
    public string prefix = "auto";
    public bool play = true;

    private const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Instance;
    private int shot;
    private float confirmTimer;
    private bool jumpHeldLastFrame;

    public static void Run(string prefix, float every, bool play)
    {
        var d = new GameObject("DevAutoPlay").AddComponent<DevAutoPlay>();
        DontDestroyOnLoad(d.gameObject);
        d.prefix = prefix;
        d.shotEvery = every;
        d.play = play;
    }

    private string dir;

    private IEnumerator Start()
    {
        dir = System.IO.Path.GetFullPath(Application.dataPath + "/../tools/shots");
        System.IO.Directory.CreateDirectory(dir);
        if (prefix == "tour") { play = false; yield return Tour(); yield break; }
        while (true)
        {
            yield return new WaitForSeconds(shotEvery);
            ScreenCapture.CaptureScreenshot($"{dir}/{prefix}_{shot++:00}.png");
        }
    }

    // Passeio pelos menus: opções, língua, créditos, pausa e final, com capturas.
    private IEnumerator Tour()
    {
        yield return Wait(1.5f, "menu");
        Click("Button menu.options"); yield return Wait(0.8f, "options_pt");
        Click("Button opt.lang"); yield return Wait(0.8f, "options_en");
        Click("Button opt.lang"); Click("Button ui.back"); yield return Wait(0.5f, null);
        Click("Button menu.credits"); yield return Wait(1.5f, "credits");
        Click("Button ui.back"); yield return Wait(1f, null);
        Click("Button menu.play"); yield return Wait(3f, null);
        Controls.BotPause = true; yield return null; Controls.BotPause = false;
        yield return new WaitForSecondsRealtime(0.8f); Shot("pause"); yield return null; yield return null;
        Click("Button menu.options"); yield return new WaitForSecondsRealtime(0.8f); Shot("pause_options"); yield return null; yield return null;
        Click("Button ui.back"); yield return new WaitForSecondsRealtime(0.3f);
        Click("Button pause.resume"); yield return Wait(1f, "resumed");
        GameFlow.Load(GameFlow.ComingSoon); yield return Wait(3f, "soon");
        Click("Button ui.continue"); yield return Wait(4f, "end_wake");
        yield return Wait(4f, "end_jump");
        yield return Wait(2f, "end_buttons");
        Click("Button menu.credits"); yield return Wait(1.5f, "credits_end");
        Debug.Log("[Tour] fim");
    }

    private IEnumerator Wait(float s, string shotName)
    {
        yield return new WaitForSeconds(s);
        if (shotName != null) { Shot(shotName); yield return null; yield return null; }
    }

    private void Shot(string n) => ScreenCapture.CaptureScreenshot($"{dir}/tour_{shot++:00}_{n}.png");

    private static void Click(string name)
    {
        foreach (var b in FindObjectsByType<UnityEngine.UI.Button>())
            if (b.name == name && b.isActiveAndEnabled) { b.onClick.Invoke(); return; }
        Debug.LogWarning("[Tour] botão em falta: " + name);
    }

    private void Update()
    {
        Controls.BotActive = play;
        if (!play) return;
        Controls.BotJumpDown = false;
        Controls.BotMouseDown = false;
        Controls.BotInteract = false;
        Controls.BotSlide = false;
        Controls.BotSprint = false;
        confirmTimer -= Time.deltaTime;
        Controls.BotConfirm = confirmTimer <= 0;
        if (confirmTimer <= 0) confirmTimer = 0.6f;

        var bus = FindAnyObjectByType<BusPhase>();
        if (bus != null) DriveBus(bus);
        var bakery = FindAnyObjectByType<BakeryPhase>();
        if (bakery != null) DriveBakery(bakery);
        var salon = FindAnyObjectByType<SalonPhase>();
        if (salon != null) DriveSalon(salon);
        var park = FindAnyObjectByType<ParkPhase>();
        if (park != null) DrivePark(park);
        var wait = FindAnyObjectByType<WaitingRoomPhase>();
        if (wait != null) DriveWaiting(wait);
    }

    // Sala de Espera: carrega no Espaço quando a seta chega ao meio da zona vermelha.
    private void DriveWaiting(WaitingRoomPhase w)
    {
        if (!Get<bool>(w, "active")) return;
        float a = Get<float>(w, "angle"), at = Get<float>(w, "zoneAt"), size = Get<float>(w, "zoneSize");
        Controls.BotJumpDown = a >= at + size * 0.4f && a <= at + size;
    }

    // Parque: corre sozinho; desliza sob ramos e pássaros, salta o resto; sprint quando a multidão encosta.
    private void DrivePark(ParkPhase p)
    {
        var run = Get<ParkRun>(p, "run");
        if (run == null) return;
        bool jump = false, slide = false;
        foreach (var o in Get<IList>(p, "obs"))
        {
            var t = o.GetType();
            if ((bool)t.GetField("resolved").GetValue(o)) continue;
            float ahead = (float)t.GetField("d").GetValue(o) - run.D;
            if (ahead < 0.6f || ahead > 1.8f) continue;
            var kind = (ParkObstacle)t.GetField("kind").GetValue(o);
            if (kind == ParkObstacle.Branch || kind == ParkObstacle.Bird) slide = true;
            else jump = true;
        }
        Controls.BotSlide = slide && !run.Sliding;
        Controls.BotJumpDown = jump && !slide && run.Grounded && !jumpHeldLastFrame;
        Controls.BotJumpHeld = (jump && !slide) || !run.Grounded;
        jumpHeldLastFrame = Controls.BotJumpHeld && !run.Grounded;
        Controls.BotSprint = run.Gap < 3f && !run.SprintLocked;
    }

    // Cabeleireiro: aponta ao boss e clica; salta as palavras baixas; foge das que caem.
    private void DriveSalon(SalonPhase s)
    {
        // Fim: anda até à porta e pega no boné do cabide pelo caminho.
        if (Get<bool>(s, "exiting"))
        {
            Controls.BotX = -1f;
            Controls.BotInteract = Time.frameCount % 10 == 0;
            return;
        }
        var cam = Get<SplitScreen>(s, "split").Thought.Cam;
        var boss = Get<CharacterView>(s, "boss");
        var hero = Get<CharacterView>(s, "thoughtHero");
        bool grounded = Get<bool>(s, "grounded");
        Controls.BotMouse = cam.WorldToScreenPoint(boss.transform.position + Vector3.up * 1.5f);
        Controls.BotMouseDown = Time.frameCount % 18 == 0;
        Controls.BotX = 0f;
        bool jump = false;
        float hx = hero.transform.position.x;
        foreach (var w in Get<IList>(s, "bossWords"))
        {
            var t = (Transform)w.GetType().GetField("t").GetValue(w);
            var v = (Vector2)w.GetType().GetField("v").GetValue(w);
            bool low = (bool)w.GetType().GetField("low").GetValue(w);
            float dx = t.position.x - hx;
            if (low && dx > 0.3f && dx < 2.0f) jump = true;
            if (v.y < 0 && Mathf.Abs(dx) < 1.3f) Controls.BotX = dx > 0 ? -1f : 1f;
        }
        Controls.BotJumpDown = jump && grounded;
        Controls.BotJumpHeld = jump || !grounded;
    }

    private static T Get<T>(object o, string field) => (T)o.GetType().GetField(field, F).GetValue(o);

    private void DriveBus(BusPhase bus)
    {
        float d = Get<float>(bus, "d");
        bool grounded = Get<bool>(bus, "grounded");
        Controls.BotX = 1f;
        bool want = false;
        foreach (var o in Get<IList>(bus, "obs"))
        {
            float od = (float)o.GetType().GetField("d").GetValue(o);
            if (od - d > 0.8f && od - d < 2.2f) want = true;
        }
        // Rolo: se vem de trás, espera parado e salta quando chega; se vem de frente, salta mais cedo.
        float rd = Get<float>(bus, "rd"), dir = Get<float>(bus, "rollerDir");
        float gap = rd - d;
        if (dir > 0 && gap < 0 && gap > -4.5f) { Controls.BotX = 0f; if (gap > -1.9f) want = true; }
        if (dir < 0 && gap > 0 && gap < 3.4f) want = true;
        Controls.BotJumpDown = want && grounded && !jumpHeldLastFrame;
        Controls.BotJumpHeld = want || !grounded;
        jumpHeldLastFrame = Controls.BotJumpHeld && !grounded;
    }

    private void DriveBakery(BakeryPhase b)
    {
        var split = Get<SplitScreen>(b, "split");
        var cam = split.Thought.Cam;
        bool tapOn = Get<bool>(b, "tapOn");
        if (!tapOn)
        {
            var faucet = (Vector3)b.GetType().GetProperty("FaucetPos", F).GetValue(b);
            Controls.BotMouse = cam.WorldToScreenPoint(faucet + Vector3.up * 0.4f);
            Controls.BotMouseDown = Time.frameCount % 30 == 0;
            Controls.BotSpray = false;
            return;
        }
        var monster = Get<SpriteRenderer>(b, "monster");
        Controls.BotMouse = cam.WorldToScreenPoint(monster.transform.position);
        Controls.BotSpray = true;
    }
}
#endif
