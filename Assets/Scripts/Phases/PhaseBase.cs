using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// O ciclo comum de todas as fases:
// dormir → acordar noutro corpo → situação → balão do pensamento → ecrã divide-se → minijogo →
// regresso à realidade → "visto de fora" → relatório → dormir → fase seguinte.
// Cada fase só implementa a montagem dos mundos, a situação, o minijogo e o final.
public abstract class PhaseBase : MonoBehaviour
{
    // Ao repetir (vergonha cheia ou "Repetir fase"), salta a história e vai direto ao minijogo.
    public static bool SkipIntro;

    public const float ThoughtY = -100f; // o mundo do pensamento vive 100 unidades abaixo
    public const float Floor = 1.75f;    // chão a 28 px do fundo da imagem

    [Header("Ciclo")]
    [Tooltip("Tempo do ecrã a dividir-se.")]
    [SerializeField] protected float splitDuration = 0.7f;

    protected SplitScreen split;
    protected StoryUI story;
    protected ShameMeter shame;
    protected Transform realRoot, thoughtRoot;
    protected bool Playing { get; private set; }
    protected bool Won { get; set; }
    private bool failed;

    protected abstract string NextScene { get; }
    protected abstract SplitScreen.Mode Mode { get; }
    protected abstract string NameKey { get; }
    protected abstract string HandsSprite { get; }
    protected abstract string ThoughtKey { get; }
    protected abstract string HintKey { get; }
    protected abstract string OutsideKey { get; }
    protected abstract string MinigameMusic { get; }
    protected virtual Color RealClear => new(0.12f, 0.1f, 0.14f);
    protected virtual Color ThoughtClear => new(0.35f, 0.1f, 0.4f);

    protected abstract void Build();
    protected abstract IEnumerator Situation();          // ecrã inteiro, mundo real
    protected abstract Vector2 BubbleAnchor();           // onde nasce o balão (0..1 do ecrã)
    protected abstract void StartMinigame();
    protected abstract IEnumerator Victory();            // ainda dividido
    protected abstract IEnumerator Ending();             // de volta ao real
    protected abstract string[] ReportLines();

    private void Start()
    {
        Fx.EnsureGlobalLight();
        split = SplitScreen.Create(Mode, RealClear, ThoughtClear);
        realRoot = new GameObject("Real World").transform;
        thoughtRoot = new GameObject("Thought World").transform;
        thoughtRoot.position = new Vector3(0, ThoughtY, 0);
        split.Thought.BottomY = ThoughtY;
        split.Real.BottomY = 0f;

        story = StoryUI.Create();
        shame = ShameMeter.Create(story.Canvas, split);
        shame.Locked = true;
        shame.Full += () => failed = true;
        PauseMenu.Create();

        Build();
        split.Real.Snap();
        split.Thought.Snap();
        StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        story.SetFade(1f);
        bool skip = SkipIntro;
        SkipIntro = false;

        if (!skip)
        {
            AudioManager.Music("music_real");
            yield return story.Zzz(1.6f);
            AudioManager.Sfx("wake");
            yield return story.Caption(Loc.T(NameKey), 1.2f);
            yield return story.Fade(0f, 0.6f);
            yield return story.Hands(HandsSprite);
            yield return Situation();
            yield return story.Think(Loc.T(ThoughtKey), BubbleAnchor());
            yield return new WaitForSeconds(1.4f);
            AudioManager.Sfx("whoosh_split");
            StartCoroutine(story.HideThought());
            split.Real.Shake(0.3f, 0.15f);
            yield return split.Animate(1f, splitDuration);
        }
        else
        {
            split.SetT(1f);
            yield return story.Fade(0f, 0.4f);
        }

        AudioManager.Music(MinigameMusic);
        story.Hint(Loc.T(HintKey), 20f, split.ThoughtCenterX); // 8 s era pouco para descobrir a torneira
        shame.Locked = false;
        Playing = true;
        StartMinigame();

        while (!Won && !failed) yield return null;
        Playing = false;
        shame.Locked = true;
        story.Hint("");

        if (failed && !Won)
        {
            AudioManager.StopAllLoops();
            AudioManager.Music(null);
            AudioManager.Jingle("jingle_lose");
            split.Real.Shake(0.4f, 0.2f);
            split.Thought.Shake(0.4f, 0.3f);
            yield return story.Caption(Loc.T("cycle.fail"), 1.8f);
            yield return story.Fade(1f, 0.5f);
            SkipIntro = true;
            GameFlow.Load(SceneManager.GetActiveScene().name);
            yield break;
        }

        AudioManager.StopAllLoops();
        AudioManager.Jingle("jingle_win");
        yield return Victory();

        // O pensamento desaparece: o ecrã volta a ser um só.
        AudioManager.Sfx("whoosh_merge");
        AudioManager.Music("music_real");
        yield return split.Animate(0f, splitDuration);
        yield return Ending();
        yield return story.Caption(Loc.T("cycle.outside") + "\n" + Loc.T(OutsideKey), 2.2f, true);
        yield return story.Report(ReportLines());

        // Fim da fase: jogar outra vez esta fase ou seguir para a próxima.
        bool replay = false;
        yield return EndChoice(r => replay = r);
        if (replay)
        {
            yield return story.Fade(1f, 0.5f);
            GameFlow.Load(SceneManager.GetActiveScene().name);
            yield break;
        }
        yield return story.Caption(Loc.T("cycle.sleep"), 0.8f);
        StartCoroutine(story.Fade(1f, 1.2f));
        yield return story.Zzz(1.4f);
        GameFlow.Load(NextScene);
    }

    private IEnumerator EndChoice(System.Action<bool> done)
    {
        UIKit.EnsureEventSystem();
        var panel = UIKit.Panel(story.Canvas.transform, "End Choice").rectTransform.Place(new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(380, 90));
        int pick = -1;
        var again = UIKit.Button(panel, "cycle.again", () => pick = 1, new Vector2(160, 36));
        again.GetComponent<RectTransform>().Place(new Vector2(0.5f, 0.5f), new Vector2(-88, 0), new Vector2(160, 36));
        var next = UIKit.Button(panel, "cycle.next", () => pick = 0, new Vector2(160, 36));
        next.GetComponent<RectTransform>().Place(new Vector2(0.5f, 0.5f), new Vector2(88, 0), new Vector2(160, 36));
        UIKit.Select(next);
        for (float t = 0; pick < 0; t += Time.deltaTime)
        {
            if (Controls.BotActive && t > 0.8f) pick = 0; // o bot de teste segue em frente
            yield return null;
        }
        Destroy(panel.gameObject);
        done(pick == 1);
    }

    protected int ShamePercent => Mathf.RoundToInt(shame.Value * 100f);

    // Para fases que perdem por outra razão que não a vergonha (ex.: vida a 0 no Cabeleireiro).
    protected void Fail() => failed = true;

    // Ponto do mundo real em coordenadas de ecrã 0..1 (para o balão).
    protected Vector2 RealViewport(Vector3 world)
    {
        var v = split.Real.Cam.WorldToViewportPoint(world);
        return new Vector2(Mathf.Clamp(v.x, 0.25f, 0.75f), Mathf.Clamp(v.y, 0.2f, 0.75f));
    }
}
