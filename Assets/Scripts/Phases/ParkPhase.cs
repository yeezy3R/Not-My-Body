using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Fase 4: o Parque. A correr no parque, salta para uma poça de lama e fica todo sujo.
// No pensamento (metade de BAIXO do ecrã), toda a gente o persegue e o parque vira maratona:
// corre sozinho, salta (Espaço), desliza (S) e faz sprint (Shift) até chegar ao carro.
// A lógica da corrida está no ParkRun; aqui monta-se o mundo, lêem-se os controlos e desenha-se.
// O pensamento avança em +X: o herói está em x = run.D.
public class ParkPhase : PhaseBase
{
    [Header("Corrida (ver ParkRun)")]
    [SerializeField] private ParkRun.Settings runSettings = new();
    [Tooltip("Distância até ao carro.")]
    [SerializeField] private float goalDistance = 300f;

    [Header("Pista")]
    [Tooltip("Distância de cada obstáculo. Sem obstáculos seguidos: cada salto tem espaço para aterrar.")]
    [SerializeField] private float[] obstacleD =
        { 18, 32, 46, 58, 70, 80, 92, 104, 116, 128, 142, 154, 166, 178, 190, 202, 214, 222, 230, 244, 256, 266, 276, 286 };
    [Tooltip("Tipo de cada obstáculo (mesma ordem). Os primeiros Branch (32) e Bird (58) estão sozinhos, para treinar o S.")]
    [SerializeField] private ParkObstacle[] obstacleKind =
    {
        ParkObstacle.Bush, ParkObstacle.Branch, ParkObstacle.Bench, ParkObstacle.Bird, ParkObstacle.Bush, ParkObstacle.Fountain,
        ParkObstacle.Branch, ParkObstacle.Bench, ParkObstacle.Fountain, ParkObstacle.Bird, ParkObstacle.Branch, ParkObstacle.Bush,
        ParkObstacle.Bird, ParkObstacle.Bench, ParkObstacle.Branch, ParkObstacle.Fountain, ParkObstacle.Bush, ParkObstacle.Bench,
        ParkObstacle.Bird, ParkObstacle.Branch, ParkObstacle.Fountain, ParkObstacle.Bird, ParkObstacle.Bush, ParkObstacle.Branch,
    };

    [Header("Pássaros")]
    [Tooltip("Velocidade dos pássaros contra o herói.")]
    [SerializeField] private float birdSpeed = 1.5f;
    [Tooltip("A esta distância do herói, o pássaro começa a voar.")]
    [SerializeField] private float birdWake = 14f;
    [Tooltip("Altura do pássaro acima do chão.")]
    [SerializeField] private float birdHeight = 1.3f;
    [Tooltip("Quanto acima da cabeça o pássaro anda no céu antes de descer e depois de voltar a subir.")]
    [SerializeField] private float birdSky = 5f;
    [Tooltip("A esta distância à frente do herói o pássaro já está em baixo, à altura da cabeça.")]
    [SerializeField] private float birdLowAhead = 2f;
    [Tooltip("Distância que o pássaro leva a voltar ao céu depois de passar pelo herói.")]
    [SerializeField] private float birdClimb = 5f;

    [Header("Multidão")]
    [SerializeField] private int crowdSize = 9;
    [Tooltip("Quanto a câmara do pensamento olha para a frente do herói.")]
    [SerializeField] private float cameraLead = 4f;
    [SerializeField] private float crowdEdgeMargin = 3f; // a frente da multidão longe fica a esta distância da borda esquerda (as filas de trás cabem)

    [Header("Juice")]
    [SerializeField] private float hitStop = 0.06f;

    protected override string NextScene => GameFlow.ComingSoon;
    protected override SplitScreen.Mode Mode => SplitScreen.Mode.ThoughtBottom;
    protected override string NameKey => "park.name";
    protected override string HandsSprite => "hands_park";
    protected override string ThoughtKey => "park.thought";
    protected override string HintKey => "park.hint";
    protected override string OutsideKey => "park.outside";
    protected override string MinigameMusic => "music_park";
    protected override Color ThoughtClear => new(1f, 0.6f, 0.7f);

    // Mundo real: o parque tem 40 de largura; poça em x 8, carro em x 36 (a meta só existe no pensamento).
    private const float RealWidth = 40f, PuddleX = 8f, CarX = 36f, RealStart = 2f;

    private class Obstacle
    {
        public ParkObstacle kind;
        public float d, halfW;
        public SpriteRenderer sr;
        public bool resolved, awake, dead;
        public float y, vy;  // pássaro morto: altura acima do chão e velocidade a cair
    }

    private ParkRun run;
    private readonly List<Obstacle> obs = new();
    private int branchCount;
    private CharacterView realHero, thoughtHero;
    private readonly List<(CharacterView view, float x, float dir, float speed)> walkers = new();
    private readonly List<(CharacterView view, float dx, float dy)> crowd = new();
    private SpriteRenderer car, carArrow, realCar;
    private StaminaBar stamina;
    private bool muddyFace, wasSprinting, wasGrounded = true;
    private float peakShame;
    // O eu real a imitar o pensamento, em pequeno.
    private float realX = PuddleX, realY, realVy, realTrip, realSlide;

    private float ThoughtFloor => Floor;
    private float CarD => goalDistance + 1.2f;

    protected override void Build()
    {
        run = new ParkRun(runSettings);

        // --- Real: parque calmo, uma poça, pessoas a passear, o carro ao fundo.
        for (int i = 0; i < 2; i++)
            Fx.Spawn("park_real", realRoot, new Vector3(20 * i, 0, 0), -100, 320, 180, true);
        Fx.Spawn("mud_puddle", realRoot, new Vector3(PuddleX, Floor - 0.05f, 0), -20, 32, 6);
        realCar = Fx.Spawn("car", realRoot, new Vector3(CarX, Floor, 0), -10, 64, 32);
        var rng = new System.Random(4);
        float[] starts = { 13f, 19f, 25f, 30f };
        for (int i = 0; i < starts.Length; i++)
        {
            var w = CharacterView.Create($"extra_{rng.Next(1, 15):00}", realRoot, new Vector3(starts[i], Floor, 0), -5);
            w.Set(CharacterView.Pose.Walk);
            float dir = i % 2 == 0 ? -1f : 1f;
            w.FaceRight(dir > 0);
            walkers.Add((w, starts[i], dir, 0.8f + 0.2f * i));
        }
        realHero = CharacterView.Create("hero_park", realRoot, new Vector3(RealStart, Floor, 0), 5);
        realHero.FaceRight(true);
        // Ao repetir (sem a história), já vem da poça: enlameado e no sítio onde a corrida continua.
        if (SkipIntro)
        {
            realHero.SetSheet("hero_park_muddy");
            realHero.transform.localPosition = new Vector3(realX, Floor, 0);
        }
        split.Real.MinX = 0; split.Real.MaxX = RealWidth; split.Real.TargetX = 10;
        split.Real.ViewOffset = 1f;

        BuildThought(rng);
    }

    // Pensamento: o parque-maratona, obstáculos, pássaros, a multidão e o carro com a meta.
    private void BuildThought(System.Random rng)
    {
        int tiles = Mathf.CeilToInt((goalDistance + 60f) / 20f);
        for (int i = -1; i < tiles; i++)
            Fx.Spawn("park_thought", thoughtRoot, new Vector3(20 * i, 0, 0), -100, 320, 180, true);
        split.Thought.MinX = -20; split.Thought.MaxX = goalDistance + 30f; split.Thought.TargetX = cameraLead;
        split.Thought.ViewOffset = 0f; // mostra o chão da pista (a dica fica por baixo, na terra)

        int n = Mathf.Min(obstacleD.Length, obstacleKind.Length);
        for (int i = 0; i < n; i++)
            obs.Add(SpawnObstacle(obstacleKind[i], obstacleD[i]));

        // Meta atrás do carro; seta a piscar por cima do carro.
        Fx.Spawn("finish_arch", thoughtRoot, new Vector3(CarD, ThoughtFloor, 0), -20, 80, 64);
        car = Fx.Spawn("car", thoughtRoot, new Vector3(CarD, ThoughtFloor, 0), 5, 64, 32);
        carArrow = Fx.Spawn("seat_arrow", thoughtRoot, new Vector3(CarD, ThoughtFloor + 3f, 0), 30, 16, 16);

        thoughtHero = CharacterView.Create("hero_park_thought", thoughtRoot, new Vector3(0, ThoughtFloor, 0), 10);
        thoughtHero.FaceRight(true);

        // A multidão: três filas (as de trás um pouco acima e mais escuras), de braços no ar.
        for (int i = 0; i < crowdSize; i++)
        {
            int row = i % 3;
            var c = CharacterView.Create($"extra_{rng.Next(1, 15):00}", thoughtRoot, Vector3.zero, 8 - row);
            c.FaceRight(true);
            c.WalkFps = 16f;
            c.Set(CharacterView.Pose.Walk);
            if (row > 0) c.Renderer.color = Color.Lerp(Color.white, new Color(0.75f, 0.6f, 0.8f), row * 0.35f);
            crowd.Add((c, -(i / 3) * 0.9f - row * 0.35f, row * 0.3f));
        }
        PlaceThought();
    }

    private Obstacle SpawnObstacle(ParkObstacle kind, float d)
    {
        var o = new Obstacle { kind = kind, d = d };
        switch (kind)
        {
            case ParkObstacle.Bush: o.sr = Fx.Spawn("park_bush", thoughtRoot, new Vector3(d, ThoughtFloor, 0), 0, 24, 14); break;
            case ParkObstacle.Bench: o.sr = Fx.Spawn("park_bench", thoughtRoot, new Vector3(d, ThoughtFloor, 0), 0, 32, 18); break;
            case ParkObstacle.Fountain: o.sr = Fx.Spawn("fountain", thoughtRoot, new Vector3(d, ThoughtFloor, 0), 0, 20, 21); break;
            case ParkObstacle.Branch: o.sr = Fx.Spawn(branchCount++ % 2 == 0 ? "tree_branch" : "tree_branch_b", thoughtRoot, new Vector3(d, ThoughtFloor, 0), -5, 48, 64); break; // pinheiro e árvore torcida, alternados
            case ParkObstacle.Bird:
                o.sr = Fx.Spawn("bird", thoughtRoot, new Vector3(d, ThoughtFloor + birdHeight + birdSky, 0), 15, 16, 12); // começa no céu
                break;
        }
        // Zona de choque: um pouco mais estreita que o desenho (perdoa os raspões).
        o.halfW = kind switch
        {
            ParkObstacle.Branch => 0.9f,
            ParkObstacle.Bird => 0.4f,
            _ => o.sr.sprite.bounds.extents.x * 0.8f,
        };
        return o;
    }

    protected override Vector2 BubbleAnchor() => RealViewport(realHero.transform.position + Vector3.up * 2.2f);

    protected override IEnumerator Situation()
    {
        // Jogging tranquilo... até à poça.
        realHero.Set(CharacterView.Pose.Walk);
        float x = RealStart;
        while (x < PuddleX - 1.2f)
        {
            x += Time.deltaTime * 3.5f;
            realHero.transform.localPosition = new Vector3(x, Floor, 0);
            split.Real.TargetX = Mathf.Max(10f, x);
            yield return null;
        }
        // Pulinho... para dentro da lama.
        realHero.Set(CharacterView.Pose.Jump);
        AudioManager.Sfx("jump", 0.7f);
        float x0 = x;
        for (float t = 0; t < 1f; t += Time.deltaTime / 0.35f)
        {
            realHero.transform.localPosition = new Vector3(Mathf.Lerp(x0, PuddleX, t), Floor + Mathf.Sin(t * Mathf.PI) * 0.9f, 0);
            yield return null;
        }
        realHero.transform.localPosition = new Vector3(PuddleX, Floor, 0);
        AudioManager.Sfx("splash_mud");
        realHero.SetSheet("hero_park_muddy");
        realHero.Set(CharacterView.Pose.Blush);
        realHero.Squash(1.35f, 0.7f);
        split.Real.Shake(0.3f, 0.15f);
        Fx.Burst("dust", realHero.transform.position + Vector3.up * 0.3f, 16, Mud, 5f, 14f, 0.6f, Vector2.up, 140f);
        muddyFace = true;
        StartCoroutine(RedFace());
        yield return story.Caption(Loc.T("park.splash"), 0.7f);
        // Quem passa olha um instante.
        foreach (var w in walkers) w.view.FaceRight(w.view.transform.localPosition.x < PuddleX);
        Fx.Burst("sweat", realHero.transform.position + new Vector3(0.3f, 2f, 0), 3, Color.white, 2.5f, 6f, 0.5f);
        yield return new WaitForSeconds(0.8f);
        foreach (var w in walkers) w.view.FaceRight(w.dir > 0);
    }

    private static readonly Color Mud = new(0.45f, 0.3f, 0.18f);

    // Cara (e corpo) a pulsar de vergonha até o minijogo começar.
    private IEnumerator RedFace()
    {
        while (muddyFace)
        {
            float k = 0.5f + 0.5f * Mathf.Sin(Time.time * 5f);
            realHero.Renderer.color = Color.Lerp(Color.white, new Color(1f, 0.6f, 0.6f), k);
            yield return null;
        }
        realHero.Renderer.color = Color.white;
    }

    protected override void StartMinigame()
    {
        muddyFace = false;
        realHero.Set(CharacterView.Pose.Walk);
        stamina = StaminaBar.Create(story.Canvas);
        AudioManager.Loop("crowd_loop", true);
    }

    private void Update()
    {
        UpdateWalkers();
        if (carArrow) carArrow.transform.localPosition = new Vector3(CarD, ThoughtFloor + 3.1f + Mathf.Sin(Time.time * 6f) * 0.25f, 0);
        // Só corre durante o minijogo: o Shift premido na história não gasta stamina (risco 3 do plano).
        if (!Playing) return;
        float dt = Time.deltaTime;

        float prevD = run.D;
        bool slid = false, jumped = false;
        if (Controls.SlidePressed()) slid = run.Slide();
        else if (Controls.JumpPressed()) jumped = run.Jump();
        run.Step(dt, Controls.SprintHeld());

        if (jumped)
        {
            AudioManager.Sfx("jump");
            thoughtHero.Squash(0.7f, 1.35f);
            realVy = 4.5f;
        }
        if (slid)
        {
            AudioManager.Sfx("slide");
            thoughtHero.Squash(1.3f, 0.8f);
            realSlide = 0.35f;
            Fx.Burst("dust", thoughtHero.transform.position, 5, Color.white, 3f, 0f, 0.35f, Vector2.left, 60f);
        }
        if (run.Grounded && !wasGrounded)
        {
            AudioManager.Sfx("land", 0.6f);
            thoughtHero.Squash(1.3f, 0.75f);
            Fx.Burst("dust", thoughtHero.transform.position, 4, Color.white, 2.5f, 0f, 0.35f);
        }
        wasGrounded = run.Grounded;
        if (run.Sprinting && !wasSprinting) AudioManager.Sfx("sprint", 0.8f);
        wasSprinting = run.Sprinting;
        if (run.Sprinting && Random.value < dt * 20f)
            Fx.Burst("dust", thoughtHero.transform.position, 1, new Color(1, 1, 1, 0.8f), 2f, 0f, 0.3f, Vector2.left, 40f);

        UpdateObstacles(prevD, dt);

        shame.Set(run.Shame);
        peakShame = Mathf.Max(peakShame, run.Shame);
        AudioManager.Loop("crowd_loop", true, 0.85f + run.Shame * 0.45f);
        stamina.Value = run.Stamina;
        stamina.Locked = run.SprintLocked;

        UpdateReal(dt);
        PlaceThought();

        if (run.Caught) Fail();
        else if (run.D >= goalDistance) Won = true;
    }

    private void UpdateObstacles(float prevD, float dt)
    {
        foreach (var o in obs)
        {
            if (o.kind == ParkObstacle.Bird) UpdateBird(o, dt);
            if (o.resolved) continue;
            // Colisão por intervalo: um fotograma lento não deixa atravessar o obstáculo (risco 1 do plano).
            if (ParkRun.Crossed(prevD, run.D, o.d, o.halfW) && ParkRun.Hits(o.kind, run.Y, run.Sliding))
            {
                o.resolved = true;
                if (run.Trip()) Tripped(o);
                if (o.kind == ParkObstacle.Bird) KillBird(o); // mesmo já atordoado: o pássaro não fica no ar
            }
            else if (run.D > o.d + o.halfW)
            {
                o.resolved = true;
                run.CleanDodge();
                Fx.Burst("star", o.sr.transform.position + Vector3.up, 5, new Color(1f, 0.95f, 0.4f), 5f, 4f, 0.5f);
            }
        }
    }

    // Tropeção: lento um instante, a multidão aproxima-se, a câmara treme; no real, uma escorregadela.
    private void Tripped(Obstacle o)
    {
        AudioManager.Sfx("trip");
        thoughtHero.Set(CharacterView.Pose.Trip);
        thoughtHero.Squash(1.3f, 0.7f);
        split.Thought.Shake(0.25f, 0.2f);
        realTrip = 0.5f;
        Fx.Burst("star", thoughtHero.transform.position + Vector3.up * 1.8f, 5, new Color(1f, 0.6f, 0.5f), 4f, 0f, 0.45f);
        StartCoroutine(HitStop());
    }

    // Pássaro: dorme no céu (fora do ecrã); quando o herói se aproxima voa contra ele, desce em mergulho até à
    // altura da cabeça, passa e volta a subir. A altura vem só da distância ao herói (ParkRun.BirdLift),
    // por isso está sempre em baixo quando se cruzam. Morto: cai a rodar e fica de barriga para o ar no chão.
    private void UpdateBird(Obstacle o, float dt)
    {
        var t = o.sr.transform;
        if (o.dead)
        {
            if (o.y > 0f)
            {
                o.vy -= 30f * dt;
                o.y = Mathf.Max(0f, o.y + o.vy * dt);
                t.Rotate(0f, 0f, 720f * dt);
                if (o.y <= 0f)
                {
                    t.localRotation = Quaternion.Euler(0f, 0f, 180f); // de barriga para o ar
                    Fx.Burst("dust", thoughtRoot.position + new Vector3(o.d, ThoughtFloor, 0), 6, new Color(0.75f, 0.72f, 0.7f), 3f, 3f, 0.4f, Vector2.up, 120f);
                }
            }
            // Virado ao contrário, o pivô (em baixo) fica em cima: sobe meio desenho para assentar no chão.
            float rest = o.y <= 0f ? 12f / 16f : 0f;
            t.localPosition = new Vector3(o.d, ThoughtFloor + o.y + rest, 0);
            return;
        }
        if (!o.awake && o.d - run.D < birdWake) o.awake = true;
        if (o.awake) o.d -= birdSpeed * dt;
        float rel = o.d - run.D;
        float lift = ParkRun.BirdLift(rel, birdLowAhead, birdWake - 2f, birdClimb);
        t.localPosition = new Vector3(o.d, ThoughtFloor + birdHeight + lift * birdSky + Mathf.Sin(Time.time * 8f + o.d) * 0.08f, 0);
        // Bico para baixo a mergulhar, para cima a subir (o pássaro voa para a esquerda: ângulo positivo = bico em baixo).
        t.localRotation = Quaternion.Euler(0f, 0f, (rel > 0f ? 1f : -1f) * 35f * Mathf.Sin(lift * Mathf.PI));
        var frames = GameAssets.Frames("bird", 16, 12, 2);
        o.sr.sprite = frames[(int)(Time.time * 10f + o.d) % frames.Length];
    }

    private void KillBird(Obstacle o)
    {
        o.dead = true;
        o.y = Mathf.Max(0.01f, o.sr.transform.localPosition.y - ThoughtFloor);
        o.vy = 4f; // um saltinho antes de cair
        o.sr.sprite = GameAssets.Frames("bird", 16, 12, 2)[1];
        Fx.Burst("dust", o.sr.transform.position, 10, new Color(0.85f, 0.85f, 0.9f), 4f, 5f, 0.5f); // penas
    }

    private IEnumerator HitStop()
    {
        Time.timeScale = 0.05f;
        yield return new WaitForSecondsRealtime(hitStop);
        if (!PauseMenu.Paused) Time.timeScale = 1f;
    }

    // Pessoas a passear no real (sempre calmas: ninguém persegue ninguém).
    private void UpdateWalkers()
    {
        for (int i = 0; i < walkers.Count; i++)
        {
            var (view, wx, dir, speed) = walkers[i];
            if (view.Current != CharacterView.Pose.Walk) continue;
            wx += dir * speed * Time.deltaTime;
            if (wx < 11f || wx > 33f) { dir = -dir; view.FaceRight(dir > 0); }
            view.transform.localPosition = new Vector3(wx, Floor, 0);
            walkers[i] = (view, wx, dir, speed);
        }
    }

    // O eu real faz jogging pelo parque ao ritmo do pensamento e imita em pequeno.
    private void UpdateReal(float dt)
    {
        float target = Mathf.Lerp(PuddleX + 0.5f, CarX - 2.2f, Mathf.Clamp01(run.D / goalDistance));
        realX = Mathf.MoveTowards(realX, target, dt * 3f);
        realVy -= 40f * dt;
        realY = Mathf.Max(0f, realY + realVy * dt);
        realTrip -= dt;
        realSlide -= dt;
        realHero.transform.localPosition = new Vector3(realX, Floor + realY, 0);
        if (realTrip > 0) realHero.Set(CharacterView.Pose.Trip);
        else if (realSlide > 0) realHero.Set(CharacterView.Pose.Slide);
        else if (realY > 0.01f) realHero.Set(CharacterView.Pose.Jump);
        else realHero.Set(CharacterView.Pose.Walk);
        split.Real.TargetX = realX;
    }

    private void PlaceThought()
    {
        thoughtHero.transform.localPosition = new Vector3(run.D, ThoughtFloor + run.Y, 0);
        if (run.Stunned) thoughtHero.Set(CharacterView.Pose.Trip);
        else if (run.Sliding) thoughtHero.Set(CharacterView.Pose.Slide);
        else if (!run.Grounded) thoughtHero.Set(CharacterView.Pose.Jump);
        else thoughtHero.Set(CharacterView.Pose.Walk);
        thoughtHero.WalkFps = run.Sprinting ? 18f : 13f;

        // A multidão: x = herói - distância; aos saltinhos, metade de braços no ar a cada instante.
        // Longe demais, ficaria fora do ecrã (a câmara vai à frente): fica na borda, o medidor diz a distância real.
        var cam = split.Thought.Cam;
        float camLeft = cam.transform.position.x - thoughtRoot.position.x - cam.orthographicSize * cam.aspect;
        float front = ParkRun.CrowdFront(run.D, run.Gap, camLeft, crowdEdgeMargin);
        for (int i = 0; i < crowd.Count; i++)
        {
            var (view, dx, dy) = crowd[i];
            float bob = Mathf.Abs(Mathf.Sin(Time.time * 11f + i * 1.7f)) * 0.25f;
            view.transform.localPosition = new Vector3(front + dx, ThoughtFloor + dy + bob, 0);
            bool armsUp = ((int)(Time.time * 4f) + i) % 2 == 0;
            view.Set(armsUp ? CharacterView.Pose.Jump : CharacterView.Pose.Walk);
        }
        split.Thought.TargetX = run.D + cameraLead;
    }

    // Apanhado: um a um, saltam-lhe para cima e fica um monte de gente com ele embrulhado por baixo.
    protected override IEnumerator Caught()
    {
        thoughtHero.Set(CharacterView.Pose.Trip);
        thoughtHero.Squash(1.3f, 0.7f);
        var heroPos = thoughtHero.transform.localPosition;
        for (int i = 0; i < crowd.Count; i++)
        {
            float ox = (i % 2 == 0 ? -1f : 1f) * Random.Range(0.1f, 0.4f);
            var target = new Vector3(heroPos.x + ox, ThoughtFloor + 0.35f * (i / 2 + 1) * 0.8f, 0);
            StartCoroutine(JumpOnto(crowd[i].view, target, 12 + i));
            yield return new WaitForSeconds(0.08f);
        }
        yield return new WaitForSeconds(0.35f);
        split.Thought.Shake(0.35f, 0.3f);
        yield return new WaitForSeconds(0.6f);
    }

    private IEnumerator JumpOnto(CharacterView v, Vector3 target, int order)
    {
        v.Set(CharacterView.Pose.Jump);
        v.Renderer.sortingOrder = order;
        var from = v.transform.localPosition;
        for (float t = 0; t < 1f; t += Time.deltaTime / 0.3f)
        {
            v.transform.localPosition = Vector3.Lerp(from, target, t) + Vector3.up * Mathf.Sin(t * Mathf.PI) * 1.6f;
            yield return null;
        }
        v.transform.localPosition = target;
        v.Set(CharacterView.Pose.Trip);
        v.Squash(1.3f, 0.75f);
        AudioManager.Sfx("hit", 0.35f);
        Fx.Burst("dust", target, 4, Color.white, 3f, 0f, 0.35f);
    }

    // Vitória: entra no carro, o carro arranca e passa a meta; a multidão pára, desiludida.
    protected override IEnumerator Victory()
    {
        AudioManager.Loop("crowd_loop", false);
        if (stamina) stamina.gameObject.SetActive(false); // a corrida acabou: a barra não fica no carro nem no relatório
        carArrow.enabled = false;
        foreach (var (view, _, _) in crowd) view.Set(CharacterView.Pose.Idle);
        thoughtHero.Set(CharacterView.Pose.Walk);
        float door = CarD - 0.2f;
        while (thoughtHero.transform.localPosition.x < door)
        {
            var p = thoughtHero.transform.localPosition;
            thoughtHero.transform.localPosition = new Vector3(Mathf.MoveTowards(p.x, door, Time.deltaTime * 8f), ThoughtFloor, 0);
            yield return null;
        }
        AudioManager.Sfx("car_door");
        thoughtHero.Renderer.enabled = false;
        car.transform.localScale = new Vector3(1.05f, 0.95f, 1f);
        yield return new WaitForSeconds(0.3f);
        car.transform.localScale = Vector3.one;
        Fx.Confetti(new Vector3(CarD, ThoughtFloor + 3.5f, 0) + thoughtRoot.position, 40);
        float x = CarD, v = 0f;
        for (float t = 0; t < 1.5f; t += Time.deltaTime)
        {
            v += 14f * Time.deltaTime;
            x += v * Time.deltaTime;
            car.transform.localPosition = new Vector3(x, ThoughtFloor, 0);
            if (Random.value < Time.deltaTime * 25f)
                Fx.Burst("dust", car.transform.position + Vector3.left * 1.8f, 1, Color.white, 2f, 0f, 0.4f, Vector2.left, 50f);
            split.Thought.TargetX = Mathf.Min(x, goalDistance + 20f);
            yield return null;
        }
    }

    // De volta ao real: entra no carro, todo enlameado, e vai-se embora.
    protected override IEnumerator Ending()
    {
        realHero.Set(CharacterView.Pose.Walk);
        float door = CarX - 0.3f;
        while (realX < door)
        {
            realX = Mathf.MoveTowards(realX, door, Time.deltaTime * 3f);
            realHero.transform.localPosition = new Vector3(realX, Floor, 0);
            split.Real.TargetX = realX;
            yield return null;
        }
        AudioManager.Sfx("car_door");
        realHero.Renderer.enabled = false;
        yield return new WaitForSeconds(0.3f);
        float x = CarX;
        for (float t = 0; t < 1.2f; t += Time.deltaTime)
        {
            x += (2f + t * 8f) * Time.deltaTime;
            realCar.transform.localPosition = new Vector3(x, Floor, 0);
            yield return null;
        }
    }

    protected override string[] ReportLines() => new[]
    {
        Loc.T("park.r1", Mathf.RoundToInt(peakShame * 100f)), Loc.T("park.r2"), Loc.T("park.r3"), Loc.T("park.r4"),
    };
}
