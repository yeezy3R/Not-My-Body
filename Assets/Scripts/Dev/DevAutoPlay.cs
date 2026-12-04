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

    private IEnumerator Start()
    {
        var dir = System.IO.Path.GetFullPath(Application.dataPath + "/../tools/shots");
        System.IO.Directory.CreateDirectory(dir);
        while (true)
        {
            yield return new WaitForSeconds(shotEvery);
            ScreenCapture.CaptureScreenshot($"{dir}/{prefix}_{shot++:00}.png");
        }
    }

    private void Update()
    {
        Controls.BotActive = play;
        if (!play) return;
        Controls.BotJumpDown = false;
        Controls.BotMouseDown = false;
        confirmTimer -= Time.deltaTime;
        Controls.BotConfirm = confirmTimer <= 0;
        if (confirmTimer <= 0) confirmTimer = 0.6f;

        var bus = FindAnyObjectByType<BusPhase>();
        if (bus != null) DriveBus(bus);
        var bakery = FindAnyObjectByType<BakeryPhase>();
        if (bakery != null) DriveBakery(bakery);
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
