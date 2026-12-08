using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Fase 5: a Sala de Espera. Sentado à espera da vez, começa a tossir duas, três vezes... e fica constrangido.
// As duas metades são a mesma sala, com as mesmas pessoas nos mesmos lugares.
// No real (em baixo) toda a gente está normal, sentada a olhar para a porta (no máximo espreita quando ele tosse).
// No pensamento (em CIMA) vê-se o que ele acha que sentem: umas zangam-se, outras só olham, outras olham-no
// de cima a baixo, outras nada, cada uma com a cara da sua reação. Por cima dele, um anel com uma zona vermelha
// e uma seta a correr à volta: Espaço com a seta no vermelho = engole a tosse. Fora do vermelho (ou deixar
// passar) = tosse, e a vergonha sobe.
// Ganha quando chamam a senha dele.
public class WaitingRoomPhase : PhaseBase
{
    [Header("Tosse (anel)")]
    [Tooltip("Tosses a aguentar até chamarem a senha dele.")]
    [SerializeField] private int rounds = 12;
    [Tooltip("Velocidade da seta (graus por segundo) na primeira e na última tosse.")]
    [SerializeField] private float speedStart = 200f, speedEnd = 390f;
    [Tooltip("Tamanho da zona vermelha (graus) na primeira e na última tosse.")]
    [SerializeField] private float zoneStart = 75f, zoneEnd = 38f;
    [Tooltip("Pausa entre tosses (segundos, mínimo e máximo).")]
    [SerializeField] private float gapMin = 0.45f, gapMax = 1.1f;

    [Header("Vergonha")]
    [SerializeField] private float coughShame = 0.16f;
    [SerializeField] private float holdRelief = 0.02f;
    [Tooltip("Cada tosse conta 1 para as pessoas repararem; cada tosse contida conta isto.")]
    [SerializeField] private float holdAttention = 0.35f;

    protected override string NextScene => GameFlow.ComingSoon;
    protected override SplitScreen.Mode Mode => SplitScreen.Mode.TopBottom;
    protected override string NameKey => "wait.name";
    protected override string HandsSprite => "hands_wait";
    protected override string ThoughtKey => "wait.thought";
    protected override string OutsideKey => "wait.outside";
    protected override string MinigameMusic => "music_bus";
    protected override Color ThoughtClear => new(0.55f, 0.12f, 0.2f);

    // 8 lugares encostados à parede (nas duas salas); ele no primeiro, a porta do consultório à direita.
    private const float ChairX0 = 2.5f, ChairStep = 1.5f, DoorX = 18f, HeroX = ChairX0 + 0.1f;
    private const int Chairs = 8, MyTicket = 47, Patients = 10;
    // O anel fica por cima da cabeça dele no pensamento, mais pequeno, para não tapar as caras dos outros.
    private const float RingScale = 0.7f;

    private enum Kind { Angry, Stare, Judge, Ignore }

    private class Person
    {
        public CharacterView view, mind; // view: a pessoa no real; mind: a mesma pessoa no pensamento
        public Kind kind;
        public float threshold, phase, glance;
        public bool noticed;
        public SpriteRenderer anger;     // veia de zangado, só no pensamento
    }

    private readonly List<Person> people = new();
    private CharacterView realHero, thoughtHero;
    private SpriteRenderer doorLight, thoughtDoorLight;

    // Minijogo: estado do anel (lido pelo bot: active, angle, zoneAt, zoneSize).
    private RectTransform ringRoot, zoneRt, needleArm;
    private Image zoneImg, ringImg;
    private Text ticketText;
    private bool active, flushing;
    private float angle, zoneAt, zoneSize, speed, gap;
    private int round, coughs, holds, nowServing;
    private float attention;
    private bool redFace, calm;

    protected override void Build()
    {
        // --- As duas salas: real (dessaturada) e pensamento (a mesma, com as cores do pensamento).
        Fx.Spawn("waiting_real", realRoot, Vector3.zero, -100, 320, 180, true);
        Fx.Spawn("waiting_thought", thoughtRoot, Vector3.zero, -100, 320, 180, true);
        doorLight = DoorLight(realRoot);
        thoughtDoorLight = DoorLight(thoughtRoot);
        // Cada partida é diferente: quem está na sala, onde se senta e como reage são sorteados.
        var rng = new System.Random();
        var kinds = new List<Kind> { Kind.Angry, Kind.Stare, Kind.Judge, Kind.Ignore, Kind.Angry, Kind.Judge, Kind.Stare };
        var thresholds = new List<float> { 0.8f, 1.6f, 2.4f, 3.2f, 4.0f, 4.8f, 5.6f };
        Shuffle(kinds, rng);
        Shuffle(thresholds, rng);
        // Sobretudo doentes (patient_*: máscara, ligadura, braço ao peito...), com dois figurantes à mistura.
        var sheets = new List<string>();
        for (int i = 1; i <= Patients; i++) sheets.Add($"patient_{i:00}");
        Shuffle(sheets, rng);
        sheets.RemoveRange(5, sheets.Count - 5);
        var extras = new List<string>();
        for (int i = 1; i <= 14; i++) extras.Add($"extra_{i:00}");
        Shuffle(extras, rng);
        sheets.AddRange(extras.GetRange(0, Chairs - 1 - sheets.Count));
        Shuffle(sheets, rng);
        Benches(realRoot);
        Benches(thoughtRoot);
        for (int i = 1; i < Chairs; i++)
        {
            float x = ChairX0 + ChairStep * i + 0.1f;
            var p = new Person
            {
                view = Seat(sheets[i - 1], realRoot, x, -5),
                mind = Seat(sheets[i - 1], thoughtRoot, x, -5),
                kind = kinds[i - 1], threshold = thresholds[i - 1], phase = (float)rng.NextDouble() * 6f,
            };
            p.anger = Fx.Spawn("anger", p.mind.transform, new Vector3(0.35f, 2.15f, 0), 0, 11, 11);
            p.anger.enabled = false;
            people.Add(p);
        }
        realHero = Seat("hero_wait", realRoot, HeroX, 5);
        thoughtHero = Seat("hero_wait_thought", thoughtRoot, HeroX, 5);
        split.Real.MinX = 0; split.Real.MaxX = 20; split.Real.TargetX = 10;
        split.Real.ViewOffset = 1f;
        split.Thought.MinX = 0; split.Thought.MaxX = 20; split.Thought.TargetX = 10;
        split.Thought.ViewOffset = 1f;
    }

    // Luz verde em cima do sinal da porta: acende quando chamam a senha dele.
    private static SpriteRenderer DoorLight(Transform root)
    {
        var light = Fx.Spawn("star", root, new Vector3(DoorX, 8f, 0), -50, 8, 8);
        light.color = new Color(0.6f, 1f, 0.5f);
        light.enabled = false;
        return light;
    }

    // Bancos corridos 3 + 3 + 2: cada lugar fica centrado onde cada pessoa se senta.
    private static void Benches(Transform root)
    {
        for (int first = 0; first < Chairs; first += 3)
        {
            int n = Mathf.Min(3, Chairs - first);
            float cx = ChairX0 + ChairStep * (first + (n - 1) * 0.5f);
            Fx.Spawn($"waiting_bench{n}", root, new Vector3(cx, BenchY, 0), -10, n * 24 + 8, 34);
        }
    }

    // Alguém sentado no banco, virado para a porta.
    private static CharacterView Seat(string sheet, Transform root, float x, int order)
    {
        var v = CharacterView.Create(sheet, root, new Vector3(x, SitY, 0), order);
        v.Set(CharacterView.Pose.Sit);
        v.FaceRight(true);
        return v;
    }

    private static void Shuffle<T>(List<T> list, System.Random rng)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    protected override Vector2 BubbleAnchor() => RealViewport(realHero.transform.position + new Vector3(0.6f, 2.2f, 0));

    protected override IEnumerator Situation()
    {
        yield return new WaitForSeconds(0.8f);
        // Duas tossezinhas... e a terceira, que ninguém consegue ignorar.
        yield return CoughReal(0.55f, false);
        yield return new WaitForSeconds(0.9f);
        yield return CoughReal(0.75f, false);
        yield return new WaitForSeconds(0.5f);
        yield return CoughReal(1f, true);
        // Quem está mais perto olha um instante.
        for (int i = 0; i < 3 && i < people.Count; i++) people[i].glance = 1.6f;
        redFace = true;
        StartCoroutine(RedFace());
        Fx.Burst("sweat", realHero.transform.position + new Vector3(0.3f, 2f, 0), 3, Color.white, 2.5f, 6f, 0.5f);
        yield return story.Caption(Loc.T("wait.cough"), 0.9f);
        yield return new WaitForSeconds(0.4f);
    }

    // Uma tosse no real: o corpo dá um solavanco, pó a sair da boca e um "cof" por cima.
    private IEnumerator CoughReal(float strength, bool big)
    {
        PlayCough(strength, 0.6f + 0.4f * strength);
        realHero.Squash(1f + 0.25f * strength, 1f - 0.2f * strength);
        var mouth = realHero.transform.position + new Vector3(0.45f, 1.35f, 0);
        Fx.Burst("dust", mouth, big ? 7 : 3, new Color(1f, 1f, 1f, 0.85f), 3f * strength, -1f, 0.4f, Vector2.right, 50f);
        StartCoroutine(Word(realRoot, realHero.transform.localPosition + new Vector3(0.7f, 2.4f, 0), Loc.T(big ? "wait.cof" : "wait.cofSmall"), Color.white, big ? 0.07f : 0.05f));
        if (big) split.Real.Shake(0.2f, 0.08f);
        foreach (var p in people)
            if (!p.noticed && p.kind != Kind.Ignore && Random.value < 0.3f) p.glance = 0.8f; // espreita e volta a olhar para a porta
        yield return new WaitForSeconds(0.25f);
    }

    // Tosse de verdade (gravação cortada em tosses soltas); sem a gravação, a tosse gerada.
    private static void PlayCough(float strength, float volume)
    {
        var clip = CoughSounds.Pick(strength);
        if (clip != null) AudioManager.Sfx(clip, volume, Random.Range(0.95f, 1.05f));
        else AudioManager.Sfx("cough", volume, Random.Range(0.92f, 1.08f));
    }

    // Cara vermelha a pulsar até o minijogo começar.
    private IEnumerator RedFace()
    {
        while (redFace)
        {
            float k = 0.5f + 0.5f * Mathf.Sin(Time.time * 5f);
            realHero.Renderer.color = Color.Lerp(Color.white, new Color(1f, 0.6f, 0.6f), k);
            yield return null;
        }
        realHero.Renderer.color = Color.white;
    }

    protected override void StartMinigame()
    {
        redFace = false;
        BuildRing();
        nowServing = MyTicket - rounds;
        UpdateTicket();
        gap = 0.8f;
        active = false;
    }

    // --- O anel (UI por cima da metade do pensamento).
    private void BuildRing()
    {
        var canvas = story.Canvas.transform;
        ringRoot = UIKit.Rect(canvas, "CoughRing");
        ringRoot.pivot = new Vector2(0.5f, 0f); // cresce para cima a partir da cabeça dele
        ringRoot.sizeDelta = new Vector2(120, 120);
        ringRoot.localScale = Vector3.one * RingScale;
        PlaceRing();
        ringRoot.SetAsFirstSibling(); // por baixo das legendas e do fade

        var ringSprite = GameAssets.Sprite("cough_ring", 48, 48, false);
        ringImg = UIKit.Image(ringRoot, "Ring", ringSprite, new Color(0.85f, 0.82f, 0.88f));
        ringImg.rectTransform.Stretch();

        zoneImg = UIKit.Image(ringRoot, "Zone", ringSprite, new Color(0.9f, 0.2f, 0.25f));
        zoneRt = zoneImg.rectTransform;
        zoneRt.Stretch();
        zoneImg.type = Image.Type.Filled;
        zoneImg.fillMethod = Image.FillMethod.Radial360;
        zoneImg.fillOrigin = (int)Image.Origin360.Top;
        zoneImg.fillClockwise = true;

        needleArm = UIKit.Rect(ringRoot, "NeedleArm");
        needleArm.Stretch();
        var needle = UIKit.Image(needleArm, "Needle", GameAssets.Sprite("cough_needle", 12, 12, false), Color.white);
        needle.rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -2), new Vector2(26, 26));

        // Tecla ao centro, como no esboço: caixa escura com "ESPAÇO".
        var key = UIKit.Image(ringRoot, "Key", null, UIKit.Ink);
        key.rectTransform.Place(new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(78, 26));
        var inner = UIKit.Image(key.transform, "Inner", null, new Color(0.25f, 0.2f, 0.3f));
        inner.rectTransform.Stretch(2);
        UIKit.LocText(key.transform, "wait.key", 14, UIKit.Cream).rectTransform.Stretch();

        // Senha no canto da metade real: quanto falta para ser chamado.
        var box = UIKit.Panel(canvas, "Ticket");
        box.rectTransform.Place(new Vector2(1f, 0f), new Vector2(-104, 22), new Vector2(190, 28));
        box.rectTransform.SetAsFirstSibling();
        ticketText = UIKit.Text(box.transform, "", 13, UIKit.Ink);
        ticketText.rectTransform.Stretch();
        ticketRoot = box.gameObject;
        ringRoot.gameObject.SetActive(false);
    }

    private GameObject ticketRoot;

    // Põe o anel por cima da cabeça do herói do pensamento (sem sair do ecrã).
    private void PlaceRing()
    {
        var cam = split.Thought.Cam;
        var v = cam.WorldToViewportPoint(thoughtHero.transform.position + new Vector3(0.2f, 2.1f, 0));
        var r = cam.rect;
        float h = 120f * RingScale / 360f; // altura do anel em fração do ecrã (canvas de 360 de altura)
        var a = new Vector2(Mathf.Clamp(r.x + v.x * r.width, 0.08f, 0.92f), Mathf.Clamp(r.y + v.y * r.height, r.y + 0.02f, 0.99f - h));
        ringRoot.anchorMin = ringRoot.anchorMax = a;
        ringRoot.anchoredPosition = Vector2.zero;
    }

    private void UpdateTicket() { if (ticketText) ticketText.text = Loc.T("wait.ticket", MyTicket, nowServing); }

    private void NewRound()
    {
        float k = rounds > 1 ? round / (float)(rounds - 1) : 1f;
        speed = Mathf.Lerp(speedStart, speedEnd, k);
        zoneSize = Mathf.Lerp(zoneStart, zoneEnd, k);
        zoneAt = Random.Range(100f, 330f - zoneSize);
        angle = 0f;
        zoneImg.fillAmount = zoneSize / 360f;
        zoneRt.localEulerAngles = new Vector3(0, 0, -zoneAt);
        PlaceRing();
        ringRoot.gameObject.SetActive(true);
        ringRoot.localScale = Vector3.one * (1.25f * RingScale);
        active = true;
    }

    private bool InZone => angle >= zoneAt && angle <= zoneAt + zoneSize;

    private void Update()
    {
        UpdatePeople();
        if (ringRoot) ringRoot.localScale = Vector3.Lerp(ringRoot.localScale, Vector3.one * RingScale, Time.unscaledDeltaTime * 10f);
        if (!Playing || flushing) return;
        float dt = Time.deltaTime;

        // A garganta faz cócegas: ele treme no pensamento enquanto a seta corre.
        float jitter = active ? 0.03f : 0f;
        thoughtHero.transform.localPosition = new Vector3(HeroX + Random.Range(-jitter, jitter), SitY, 0);

        if (!active)
        {
            gap -= dt;
            if (gap <= 0f) NewRound();
            return;
        }

        angle += speed * dt;
        needleArm.localEulerAngles = new Vector3(0, 0, -angle);
        zoneImg.color = InZone ? new Color(1f, 0.35f, 0.4f) : new Color(0.9f, 0.2f, 0.25f);

        if (Controls.JumpPressed()) { if (InZone) Hold(); else Cough(); }
        else if (angle > zoneAt + zoneSize) Cough(); // deixou passar: a tosse escapa
    }

    private void EndRound()
    {
        active = false;
        round++;
        nowServing++;
        UpdateTicket();
        gap = Random.Range(gapMin, gapMax);
        if (round >= rounds) Won = true;
        else StartCoroutine(HideRingSoon());
    }

    private IEnumerator HideRingSoon()
    {
        yield return new WaitForSeconds(0.25f);
        if (!active && ringRoot) ringRoot.gameObject.SetActive(false);
    }

    // Engoliu a tosse: gole, bochechas cheias, estrelas verdes.
    private void Hold()
    {
        holds++;
        attention += holdAttention;
        AudioManager.Sfx("gulp");
        shame.Add(-holdRelief);
        thoughtHero.Squash(1.25f, 0.8f);
        realHero.Squash(1.1f, 0.92f);
        ringRoot.localScale = Vector3.one * (1.15f * RingScale);
        Fx.Burst("star", thoughtHero.transform.position + Vector3.up * 1.6f, 6, new Color(0.7f, 1f, 0.4f), 4f, 2f, 0.45f);
        EndRound();
    }

    // Tossiu: "COF!" gigante no pensamento, tosse no real, a sala repara um bocadinho mais.
    private void Cough()
    {
        coughs++;
        attention += 1f;
        shame.Add(coughShame);
        thoughtHero.Squash(1.35f, 0.7f);
        Fx.Burst("sweat", thoughtHero.transform.position + new Vector3(0.3f, 1.8f, 0), 3, Color.white, 2.5f, 6f, 0.5f); // que vergonha
        split.Thought.Shake(0.25f, 0.22f);
        Fx.Burst("dust", thoughtHero.transform.position + new Vector3(0.6f, 1.1f, 0), 12, new Color(0.7f, 1f, 0.35f), 6f, 0f, 0.5f, Vector2.right, 70f);
        StartCoroutine(Word(thoughtRoot, new Vector3(HeroX + 2.4f, SitY + 1.9f, 0), Loc.T("wait.cof"), new Color(1f, 0.9f, 0.3f), 0.12f));
        ringRoot.localScale = Vector3.one * (0.85f * RingScale);
        StartCoroutine(CoughReal(1f, true));
        // No pensamento, os zangados reagem logo a cada tosse.
        foreach (var p in people)
            if (p.noticed && p.kind == Kind.Angry)
            {
                p.mind.Squash(1.15f, 0.85f);
                if (Random.value < 0.4f) StartCoroutine(Word(thoughtRoot, p.mind.transform.localPosition + Vector3.up * 2.6f, Loc.T("wait.shh"), new Color(1f, 0.75f, 0.75f), 0.05f));
            }
        if (people.Exists(p => p.noticed && p.kind == Kind.Angry)) AudioManager.Sfx("tsk", 0.8f);
        EndRound();
    }

    // Texto no mundo com contorno escuro: salta, sobe um pouco e desaparece.
    private IEnumerator Word(Transform root, Vector3 pos, string text, Color c, float size)
    {
        var go = new GameObject("Word");
        go.transform.SetParent(root, false);
        go.transform.localPosition = pos;
        SalonPhase.Label(go.transform, text, c, 40, Vector3.zero, size);
        const float o = 0.06f;
        foreach (var d in new[] { new Vector3(o, 0), new Vector3(-o, 0), new Vector3(0, o), new Vector3(0, -o), new Vector3(o, -o) })
            SalonPhase.Label(go.transform, text, UIKit.Ink, 39, d, size);
        for (float t = 0; t < 0.9f; t += Time.deltaTime)
        {
            go.transform.localPosition = pos + Vector3.up * (t * 0.4f);
            go.transform.localScale = Vector3.one * (1f + 0.6f * Mathf.Max(0f, 1f - t * 6f));
            yield return null;
        }
        Destroy(go);
    }

    // As pessoas vão reparando com o tempo (cada tosse conta mais do que cada tosse contida).
    // No real ficam normais: sentadas a olhar para a porta, no máximo espreitam um instante.
    // No pensamento, cada uma com a cara da sua reação: zangados (cara zangada, vermelhos, veia por cima),
    // os que só olham (olham para ele), os que julgam (olhar de cima a baixo, a inclinar-se devagar), os outros nada.
    private void UpdatePeople()
    {
        foreach (var p in people)
        {
            if (!p.noticed && Playing && p.kind != Kind.Ignore && attention >= p.threshold)
            {
                p.noticed = true;
                p.mind.Squash(0.85f, 1.2f);
                if (p.kind == Kind.Angry) AudioManager.Sfx("tsk", 0.7f);
            }
            p.glance -= Time.deltaTime;
            bool look = p.glance > 0f && !calm;
            p.view.FaceRight(!look);
            p.view.Set(look ? CharacterView.Pose.SitLookForward : CharacterView.Pose.Sit);

            var m = p.mind;
            m.transform.localRotation = Quaternion.identity;
            m.Renderer.color = Color.white;
            p.anger.enabled = false;
            if (!p.noticed || calm)
            {
                m.FaceRight(!look);
                m.Set(look ? CharacterView.Pose.SitLookForward : CharacterView.Pose.Sit);
                continue;
            }
            m.FaceRight(false);
            switch (p.kind)
            {
                case Kind.Angry:
                    m.Set(CharacterView.Pose.SitAngry);
                    float k = 0.5f + 0.5f * Mathf.Sin(Time.time * 6f + p.phase);
                    m.Renderer.color = Color.Lerp(Color.white, new Color(1f, 0.6f, 0.55f), 0.4f + 0.4f * k);
                    p.anger.enabled = true;
                    p.anger.transform.localPosition = new Vector3(-0.35f, 2.15f + 0.08f * k, 0);
                    p.anger.transform.localScale = Vector3.one * (0.9f + 0.2f * k);
                    break;
                case Kind.Judge:
                    // Inclina para trás e para a frente: olha-o dos pés à cabeça.
                    m.Set(CharacterView.Pose.SitJudge);
                    m.transform.localRotation = Quaternion.Euler(0, 0, -6f * Mathf.Sin(Time.time * 1.8f + p.phase));
                    break;
                default:
                    m.Set(CharacterView.Pose.SitLookForward);
                    break;
            }
        }
    }

    protected override IEnumerator Victory()
    {
        flushing = true;
        active = false;
        if (ringRoot) ringRoot.gameObject.SetActive(false);
        AudioManager.Sfx("gong", 0.7f);
        doorLight.enabled = true;
        thoughtDoorLight.enabled = true;
        thoughtHero.Set(CharacterView.Pose.Jump);
        thoughtHero.Squash(0.7f, 1.35f);
        Fx.Confetti(thoughtHero.transform.position + Vector3.up * 1.5f, 40);
        yield return story.Caption(Loc.T("wait.next", MyTicket), 1.2f);
        thoughtHero.Set(CharacterView.Pose.Sit);
    }

    // De volta ao real: levanta-se, vai até ao consultório... e tosse à porta.
    protected override IEnumerator Ending()
    {
        if (ticketRoot) ticketRoot.SetActive(false);
        calm = true; // a sala volta ao normal (as contagens do relatório ficam)
        float x = realHero.transform.localPosition.x;
        realHero.Set(CharacterView.Pose.Walk);
        realHero.FaceRight(true);
        // Passa à frente das cadeiras (um pouco mais à frente, para não atravessar as pessoas).
        realHero.Renderer.sortingOrder = 8;
        while (x < DoorX)
        {
            x = Mathf.MoveTowards(x, DoorX, Time.deltaTime * 3f);
            realHero.transform.localPosition = new Vector3(x, Floor - 0.15f, 0);
            yield return null;
        }
        AudioManager.Sfx("car_door", 0.6f);
        realHero.Renderer.enabled = false;
        yield return new WaitForSeconds(0.5f);
        PlayCough(0f, 0.45f);
        yield return Word(realRoot, new Vector3(DoorX, Floor + 3f, 0), Loc.T("wait.cofSmall"), Color.white, 0.05f);
    }

    // Perdeu: um ataque de tosse, e a sala inteira vira-se.
    protected override IEnumerator Caught()
    {
        flushing = true;
        active = false;
        if (ringRoot) ringRoot.gameObject.SetActive(false);
        foreach (var p in people) if (p.kind != Kind.Ignore) p.noticed = true;
        for (int i = 0; i < 4; i++)
        {
            yield return CoughReal(1f, true);
            thoughtHero.Squash(1.3f, 0.75f);
            yield return new WaitForSeconds(0.15f);
        }
    }

    protected override string[] ReportLines()
    {
        int angry = people.FindAll(p => p.noticed && p.kind == Kind.Angry).Count;
        int looked = people.FindAll(p => p.noticed).Count;
        return new[]
        {
            Loc.T("wait.r1", ShamePercent),
            Loc.T("wait.r2", coughs, holds),
            angry > 0 ? Loc.T("wait.r3", looked, angry) : Loc.T("wait.r3.none"),
            Loc.T("wait.r4"),
        };
    }
}
