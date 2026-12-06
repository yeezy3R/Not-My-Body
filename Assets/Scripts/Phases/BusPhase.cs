using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Fase 1: o Autocarro. Tropeça no degrau; o pensamento corre num autocarro DE PERNAS PARA O AR
// (câmara rodada 180°) com um rolo compressor que vai e vem pelo autocarro todo: salta-lhe por cima.
// O pensamento avança para -X no mundo, que com a câmara rodada é a direita do ecrã.
// Tudo é medido em "d": a distância percorrida desde o início (d = -x no mundo do pensamento).
public class BusPhase : PhaseBase
{
    [Header("Pensamento: movimento")]
    [SerializeField] private float moveSpeed = 6.5f;
    [SerializeField] private float accel = 60f;
    [SerializeField] private float gravity = 44f;
    [SerializeField] private float jumpVelocity = 15f;
    [Tooltip("Largar o botão cedo corta o salto (salto variável).")]
    [SerializeField] private float jumpCut = 0.5f;
    [SerializeField] private float jumpBuffer = 0.12f;

    [Header("Rolo compressor")]
    // Vai e vem pelo autocarro inteiro: do início ao lugar livre e de volta. Salta-lhe por cima.
    [SerializeField] private float rollerForwardSpeed = 8.5f;
    [SerializeField] private float rollerBackSpeed = 7f;
    [Tooltip("Onde o rolo começa e dá a volta, atrás do jogador.")]
    [SerializeField] private float rollerStartGap = 6f;
    [Tooltip("Tamanho do rolo (1 = original). A zona de choque encolhe junto.")]
    [SerializeField] private float rollerScale = 0.7f;
    [Tooltip("Abaixo desta altura do salto, o rolo apanha-te.")]
    [SerializeField] private float rollerHitHeight = 1.6f;
    [Tooltip("Meia largura da zona de choque do rolo.")]
    [SerializeField] private float rollerHitHalfWidth = 1.1f;
    [Tooltip("Quanto a câmara do pensamento olha para a frente do jogador.")]
    [SerializeField] private float cameraLead = 0.5f;

    [Header("Nível")]
    [SerializeField] private float goalDistance = 92f;
    [Tooltip("Distância de cada obstáculo desde o início. No máximo 2 seguidos (um par salta-se de uma vez); depois, espaço para aterrar.")]
    [SerializeField] private float[] obstacles = { 12, 19, 25, 26.8f, 36, 44, 47, 55, 62, 63.8f, 70, 76, 80, 84 };

    [Header("Fila de bancos ao fundo (profundidade)")]
    [SerializeField] private float backRowScale = 0.85f;
    [Tooltip("Quanto a fila sobe em relação ao chão do corredor (fica atrás).")]
    [SerializeField] private float backRowLift = 0.35f;
    [SerializeField] private Color backRowTint = new(0.7f, 0.65f, 0.75f, 0.75f);
    [Tooltip("Os passageiros seguem o herói com os olhos; a esta distância viram-se para ele.")]
    [SerializeField] private float watchTurnRange = 1.5f;
    [Tooltip("Depois de tropeçar num obstáculo, todos os passageiros olham para ele durante este tempo.")]
    [SerializeField] private float stareTime = 0.8f;

    [Header("Vergonha")]
    [SerializeField] private float tripShame = 0.12f;
    [SerializeField] private float rollerShame = 0.25f;
    [SerializeField] private float cleanJumpRelief = 0.05f;

    [Header("Juice")]
    [SerializeField] private float hitStop = 0.09f;

    protected override string NextScene => GameFlow.Bakery;
    protected override SplitScreen.Mode Mode => SplitScreen.Mode.TopBottom;
    protected override string NameKey => "bus.name";
    protected override string HandsSprite => "hands_bus";
    protected override string ThoughtKey => "bus.thought";
    protected override string OutsideKey => "bus.outside";
    protected override string MinigameMusic => "music_bus";
    protected override Color ThoughtClear => new(1f, 0.55f, 0.75f);

    private class Obstacle { public float d, halfW; public SpriteRenderer sr; public bool done, tripped, everTripped; }

    private readonly List<Obstacle> obs = new();
    private CharacterView realHero, thoughtHero;
    private SpriteRenderer roller, seatArrow;
    private readonly List<CharacterView> realPassengers = new();
    private readonly List<(CharacterView view, float d)> watchers = new();

    // Estado do pensamento
    private float d, vd, y, vy, bufferTimer, stun, invuln, stare;
    private bool grounded = true;
    // Estado do rolo
    private float rd, rollerDir = 1f, rollerSpeed;
    // Estado do eu real
    private float realX = 3.2f, realY, realVy, realTrip;

    private const float RealStart = 3.4f, RealSeat = 18f;
    // Queda na entrada: cai de cara já no chão do autocarro (os degraus acabam em x 3.06).
    private const float FallX = 3.2f, FaceLift = 7f / 16f;
    private bool fallen;
    private float ThoughtFloor => ThoughtY + Floor;

    protected override void Build()
    {
        // --- Mundo real: o autocarro visto de lado, passageiros sentados, um lugar livre ao fundo.
        Fx.Spawn("bus_real", realRoot, Vector3.zero, -100, 320, 180, true);
        var seats = new[] { 6f, 7.75f, 9.5f, 11.25f, 13f, 14.75f, 16.5f, RealSeat };
        var rng = new System.Random(7);
        for (int i = 0; i < seats.Length; i++)
        {
            Fx.Spawn("bus_seat", realRoot, new Vector3(seats[i], Floor, 0), -10, 24, 24);
            if (i < seats.Length - 1)
            {
                var p = CharacterView.Create($"extra_{rng.Next(1, 15):00}", realRoot, new Vector3(seats[i] + 0.1f, Floor, 0), -5);
                p.Set(CharacterView.Pose.Sit);
                realPassengers.Add(p);
            }
        }
        realHero = CharacterView.Create("hero_bus", realRoot, new Vector3(0.5f, Floor, 0), 5); // já dentro, no degrau
        split.Real.MinX = 0; split.Real.MaxX = 20; split.Real.TargetX = 10;

        // --- Mundo do pensamento: corredor comprido, saturado; o rolo começa ao fundo e vem de frente.
        for (int i = 0; i < 7; i++)
            Fx.Spawn("bus_thought", thoughtRoot, new Vector3(20 - 20 * (i + 1), 0, 0), -100, 320, 180, true);
        split.Thought.MinX = 20 - 20 * 7;
        split.Thought.MaxX = 20;
        split.Thought.Rotated = true;
        split.Thought.ViewOffset = 1f;
        split.Real.ViewOffset = 1f;

        // Fila de bancos ocupados atrás do corredor (mais pequena, escura e transparente: profundidade),
        // para não se confundir com os obstáculos no chão. Só o lugar livre do fim fica à frente e nítido.
        var backRow = new GameObject("BackRow").transform;
        backRow.SetParent(thoughtRoot, false);
        backRow.localPosition = new Vector3(0, Floor + backRowLift, 0);
        backRow.localScale = Vector3.one * backRowScale;
        for (float sd = 4f; sd < goalDistance - 1f; sd += 2f)
        {
            var seat = Fx.Spawn("bus_seat", backRow, new Vector3(-sd / backRowScale, 0, 0), -30, 24, 24);
            seat.flipX = true;
            seat.color = backRowTint;
            var p = CharacterView.Create($"extra_{rng.Next(1, 15):00}", backRow, new Vector3((-sd - 0.1f) / backRowScale, 0, 0), -25);
            p.Set(CharacterView.Pose.Sit);
            p.FaceRight(false);
            p.Renderer.color = backRowTint;
            watchers.Add((p, sd));
        }
        Fx.Spawn("bus_seat", thoughtRoot, new Vector3(-goalDistance, Floor, 0), -10, 24, 24).flipX = true;
        seatArrow = Fx.Spawn("seat_arrow", thoughtRoot, new Vector3(-goalDistance, Floor + 3.2f, 0), 30, 16, 16);

        string[] kinds = { "obstacle_suitcase", "obstacle_bag", "obstacle_dog", "obstacle_umbrella", "obstacle_puddle",
                           "obstacle_banana", "obstacle_backpack", "obstacle_groceries" };
        int[][] sizes = { new[] { 20, 16 }, new[] { 16, 14 }, new[] { 24, 16 }, new[] { 20, 12 }, new[] { 24, 6 },
                          new[] { 16, 8 }, new[] { 18, 14 }, new[] { 22, 14 } };
        for (int i = 0; i < obstacles.Length; i++)
        {
            int k = (i * 3 + 1) % kinds.Length;
            var sr = Fx.Spawn(kinds[k], thoughtRoot, new Vector3(-obstacles[i], Floor, 0), 0, sizes[k][0], sizes[k][1]);
            sr.flipX = true;
            obs.Add(new Obstacle { d = obstacles[i], halfW = sr.sprite.bounds.extents.x, sr = sr });
        }

        thoughtHero = CharacterView.Create("hero_bus_thought", thoughtRoot, new Vector3(-2, Floor, 0), 10);
        thoughtHero.FaceRight(false);
        roller = Fx.Spawn("roller", thoughtRoot, Vector3.zero, 20, 64, 48);
        d = 2f;
        roller.transform.localScale = Vector3.one * rollerScale;
        // Começa do lado contrário: ao fundo, junto ao lugar livre, e vem de frente contra o jogador.
        rd = goalDistance + 1f;
        rollerDir = -1f;
        PlaceThought();
    }

    // Deitado, a cabeça fica à frente dos pés: o balão vai para cima da cabeça.
    protected override Vector2 BubbleAnchor() => RealViewport(realHero.transform.position + new Vector3(fallen ? 1.6f : 0f, fallen ? 1.6f : 2.2f, 0));

    protected override IEnumerator Situation()
    {
        // Entra no autocarro... e tropeça no degrau.
        realHero.Set(CharacterView.Pose.Walk);
        realHero.FaceRight(true);
        for (float x = 0.5f; x < 2.4f; x += Time.deltaTime * 2.2f)
        {
            realHero.transform.localPosition = new Vector3(x, StepHeight(x), 0);
            yield return null;
        }
        realHero.Set(CharacterView.Pose.Trip);
        realHero.Squash(1.3f, 0.7f);
        AudioManager.Sfx("trip");
        // Cambaleia até ao chão do autocarro...
        for (float x = 2.4f; x < FallX; x += Time.deltaTime * 3f)
        {
            realHero.transform.localPosition = new Vector3(x, Floor, 0);
            yield return null;
        }
        // ...e cai de cara no chão: roda 90° para a frente à volta dos pés, a acelerar.
        for (float t = 0; t < 1f; t += Time.deltaTime / 0.22f)
        {
            SetFallen(t * t);
            yield return null;
        }
        SetFallen(1f);
        realHero.Set(CharacterView.Pose.Blush);
        realHero.Squash(1.15f, 0.8f);
        AudioManager.Sfx("hit");
        split.Real.Shake(0.3f, 0.15f);
        Fx.Burst("dust", realHero.transform.position + Vector3.right * 1.6f, 8, new Color(0.8f, 0.75f, 0.7f), 3f, 0f, 0.4f);
        StartCoroutine(RedFace()); // fica com a cara vermelha até o minijogo começar
        yield return story.Caption(Loc.T("bus.ouch"), 0.9f);
        // Os passageiros olham. Que vergonha.
        foreach (var p in realPassengers) p.FaceRight(false);
        Fx.Burst("sweat", realHero.transform.position + new Vector3(1.8f, 0.9f, 0), 3, Color.white, 2.5f, 6f, 0.5f);
        yield return new WaitForSeconds(0.4f);
    }

    // Caído de cara: k = 0 de pé, 1 deitado. Sobe um pouco para a cara assentar no chão (o pivot é nos pés).
    private void SetFallen(float k)
    {
        fallen = k > 0.5f;
        realHero.transform.localRotation = Quaternion.Euler(0, 0, -90f * k);
        realHero.transform.localPosition = new Vector3(FallX, Floor + FaceLift * k, 0);
    }

    // A cara (o corpo todo, já que está de cara no chão) pulsa entre corado e muito vermelho.
    private IEnumerator RedFace()
    {
        while (fallen)
        {
            float k = 0.5f + 0.5f * Mathf.Sin(Time.time * 5f);
            realHero.Renderer.color = Color.Lerp(new Color(1f, 0.62f, 0.62f), new Color(1f, 0.4f, 0.4f), k);
            yield return null;
        }
        realHero.Renderer.color = Color.white;
    }

    // Os degraus da entrada (na imagem): x 0-19 px a y 162, x 20-49 a y 157, depois o chão a y 152.
    private static float StepHeight(float x) => x < 1.25f ? 18f / 16f : x < 3.06f ? 23f / 16f : Floor;

    protected override void StartMinigame()
    {
        // Levanta-se: o minijogo começa.
        fallen = false;
        realHero.transform.localRotation = Quaternion.identity;
        realHero.Renderer.color = Color.white;
        realHero.Squash(0.8f, 1.25f);
        realHero.transform.localPosition = new Vector3(RealStart, Floor, 0);
        realHero.Set(CharacterView.Pose.Idle);
        foreach (var p in realPassengers) p.FaceRight(true);
        AudioManager.Loop("roller_loop", true);
    }

    private void Update()
    {
        if (seatArrow) seatArrow.transform.localPosition = new Vector3(-goalDistance, Floor + 3.4f + Mathf.Sin(Time.time * 6f) * 0.25f, 0);
        UpdateWatchers();
        if (!Playing) return;
        float dt = Time.deltaTime;
        UpdateThought(dt);
        UpdateRoller(dt);
        UpdateReal(dt);
        PlaceThought(); // também faz o piscar da invulnerabilidade
    }

    private void UpdateThought(float dt)
    {
        stun -= dt;
        invuln -= dt;
        bufferTimer -= dt;
        // Direita do ecrã = avançar (d cresce), apesar de o mundo estar rodado.
        float input = stun > 0 ? 0f : Controls.Horizontal();
        vd = Mathf.MoveTowards(vd, input * moveSpeed, accel * dt);
        if (Controls.JumpPressed()) bufferTimer = jumpBuffer;

        if (grounded && bufferTimer > 0 && stun <= 0)
        {
            bufferTimer = 0;
            vy = jumpVelocity;
            grounded = false;
            AudioManager.Sfx("jump");
            thoughtHero.Squash(0.7f, 1.35f);
            // O eu real imita... em pequeno: um pulinho estranho.
            realVy = 4.5f;
            Fx.Burst("dust", thoughtHero.transform.position, 4, Color.white, 3f, 0f, 0.3f);
        }

        if (!grounded)
        {
            if (vy > 0 && !Controls.JumpHeld()) vy *= Mathf.Pow(jumpCut, dt * 20f);
            vy -= gravity * dt;
            y += vy * dt;
            if (y <= 0)
            {
                y = 0;
                vy = 0;
                grounded = true;
                AudioManager.Sfx("land", 0.6f);
                thoughtHero.Squash(1.3f, 0.75f);
                Fx.Burst("dust", thoughtHero.transform.position, 5, Color.white, 2.5f, 0f, 0.35f);
            }
        }

        d = Mathf.Max(0.5f, d + vd * dt);

        // Obstáculos: no chão por cima de um = tropeção; passar por cima no ar = salto limpo.
        // Continuam a fazer tropeçar depois de passados: voltar atrás e pisá-los outra vez também conta.
        foreach (var o in obs)
        {
            bool over = Mathf.Abs(d - o.d) < o.halfW + 0.35f;
            if (over && grounded && !o.tripped && stun <= 0)
            {
                o.tripped = true;
                o.everTripped = true;
                Trip(o);
            }
            else if (!over) o.tripped = false; // saiu de cima: da próxima vez que o pisar, tropeça de novo
            if (!o.done && d > o.d + o.halfW + 0.3f)
            {
                o.done = true; // o alívio do salto limpo só conta uma vez
                if (!o.everTripped)
                {
                    shame.Add(-cleanJumpRelief);
                    Fx.Burst("star", o.sr.transform.position + Vector3.up, 5, new Color(1f, 0.95f, 0.4f), 5f, 4f, 0.5f);
                }
            }
        }

        if (grounded && Mathf.Abs(vd) > 0.5f && Random.value < dt * 6f)
            Fx.Burst("dust", thoughtHero.transform.position, 1, new Color(1, 1, 1, 0.7f), 1.5f, 0f, 0.3f);

        if (d >= goalDistance - 0.2f) Won = true;
    }

    // Os passageiros sentados seguem o herói com os olhos; quando ele passa mesmo ao lado, viram-se.
    // Olham para a frente do autocarro (d a crescer); o herói atrás deles é d menor.
    // Depois de um tropeção, todos se viram para ele durante stareTime segundos (ver Trip).
    private void UpdateWatchers()
    {
        stare -= Time.deltaTime;
        foreach (var (view, wd) in watchers)
        {
            float dx = d - wd;
            bool behind = dx < 0;
            bool turn = behind && (stare > 0 || -dx < watchTurnRange);
            view.FaceRight(turn); // FaceRight(false) = olhar para a frente do autocarro
            view.Set(turn || !behind ? CharacterView.Pose.SitLookForward : CharacterView.Pose.SitLookBack);
        }
    }

    private void Trip(Obstacle o)
    {
        stun = 0.45f;
        vd = 0;
        thoughtHero.Set(CharacterView.Pose.Trip);
        thoughtHero.Squash(1.3f, 0.7f);
        AudioManager.Sfx("trip");
        split.Thought.Shake(0.25f, 0.2f);
        shame.Add(tripShame);
        realTrip = 0.5f;
        // Toda a gente se vira para ver. Um saltinho de surpresa só em quem ainda não estava a olhar.
        if (stare <= 0)
            foreach (var (view, _) in watchers) view.Squash(0.85f, 1.2f);
        stare = stareTime;
        // Passa por cima do obstáculo aos tropeções: perde tempo, não fica preso.
        StartCoroutine(StumbleOver(o));
    }

    private IEnumerator StumbleOver(Obstacle o)
    {
        float target = o.d + o.halfW + 0.6f;
        while (stun > 0 && d < target)
        {
            d = Mathf.MoveTowards(d, target, Time.deltaTime * 3f);
            yield return null;
        }
    }

    private void UpdateRoller(float dt)
    {
        // rd é o centro do rolo. Dá a volta nas pontas, com um apertão de "travagem".
        float min = 2f - rollerStartGap, max = goalDistance + 1f;
        if (rollerDir > 0 && rd >= max) TurnRoller(-1f);
        else if (rollerDir < 0 && rd <= min) TurnRoller(1f);
        float target = rollerDir > 0 ? rollerForwardSpeed : -rollerBackSpeed;
        rollerSpeed = Mathf.MoveTowards(rollerSpeed, target, 14f * dt);
        rd += rollerSpeed * dt;
        roller.transform.localScale = Vector3.Lerp(roller.transform.localScale, Vector3.one * rollerScale, dt * 10f);

        // Apanhou o jogador? (no ar e alto o suficiente, passa por baixo)
        if (Mathf.Abs(rd - d) < rollerHitHalfWidth * rollerScale && y < rollerHitHeight * rollerScale && invuln <= 0)
        {
            invuln = 1.2f;
            shame.Add(rollerShame);
            AudioManager.Sfx("hit");
            split.Thought.Shake(0.35f, 0.35f);
            split.Real.Shake(0.15f, 0.06f);
            thoughtHero.Set(CharacterView.Pose.Trip);
            realTrip = 0.6f;
            vy = 9f; grounded = false;
            vd = rollerDir * moveSpeed; // atirado para onde o rolo vai
            stun = 0.4f;
            Fx.Burst("star", thoughtHero.transform.position + Vector3.up, 8, new Color(1f, 0.6f, 0.5f), 6f, 0f, 0.5f);
            Fx.Burst("sweat", realHero.transform.position + Vector3.up * 2f, 3, Color.white, 2.5f, 6f, 0.5f);
            StartCoroutine(HitStop());
        }

        // O som do motor sobe quando ele se aproxima.
        float gap = Mathf.Clamp01(1f - Mathf.Abs(d - rd) / 14f);
        AudioManager.Loop("roller_loop", true, 0.8f + gap * 0.5f);
    }

    private void TurnRoller(float dir)
    {
        rollerDir = dir;
        rollerSpeed = 0f;
        AudioManager.Sfx("roller_flip", 0.8f);
        roller.transform.localScale = new Vector3(1.25f, 0.8f, 1) * rollerScale;
        Fx.Burst("dust", roller.transform.position, 6, new Color(0.85f, 0.8f, 0.7f), 4f, 0f, 0.4f);
    }

    // Pausa curtinha no impacto: o choque sente-se. Não mexe se o jogo estiver em pausa.
    private IEnumerator HitStop()
    {
        Time.timeScale = 0.05f;
        yield return new WaitForSecondsRealtime(hitStop);
        if (!PauseMenu.Paused) Time.timeScale = 1f;
    }

    private void UpdateReal(float dt)
    {
        // O eu real avança no autocarro ao ritmo do pensamento, em pequeno.
        float progress = Mathf.Clamp01(d / goalDistance);
        float targetX = Mathf.Lerp(RealStart, RealSeat - 1.2f, progress);
        bool walking = Mathf.Abs(targetX - realX) > 0.01f;
        realX = Mathf.MoveTowards(realX, targetX, dt * 2.5f);
        realVy -= 40f * dt;
        realY = Mathf.Max(0, realY + realVy * dt);
        realTrip -= dt;
        realHero.transform.localPosition = new Vector3(realX, Floor + realY, 0);
        if (realTrip > 0) realHero.Set(CharacterView.Pose.Trip);
        else if (realY > 0.01f) realHero.Set(CharacterView.Pose.Jump);
        else if (walking) realHero.Set(CharacterView.Pose.Walk);
        else realHero.Set(shame.Value > 0.5f ? CharacterView.Pose.Blush : CharacterView.Pose.Idle);
    }

    private void PlaceThought()
    {
        thoughtHero.transform.localPosition = new Vector3(-d, Floor + y, 0);
        if (Playing && stun <= 0)
        {
            if (!grounded) thoughtHero.Set(CharacterView.Pose.Jump);
            else if (Mathf.Abs(vd) > 0.3f) thoughtHero.Set(CharacterView.Pose.Walk);
            else thoughtHero.Set(shame.Value > 0.5f ? CharacterView.Pose.Blush : CharacterView.Pose.Idle);
            if (Mathf.Abs(vd) > 0.1f) thoughtHero.FaceRight(vd < 0); // avançar = olhar para -X
        }
        // Pisca enquanto está invulnerável.
        thoughtHero.Renderer.enabled = invuln <= 0 || Mathf.Repeat(Time.time * 12f, 1f) > 0.4f;

        float rollerCenter = rd;
        roller.transform.localPosition = new Vector3(-rollerCenter, Floor, 0);
        roller.flipX = rollerDir > 0; // a frente do rolo aponta para onde vai
        var frames = GameAssets.Frames("roller", 64, 48, 2);
        roller.sprite = frames[(int)(Time.time * 8f) % frames.Length];

        split.Thought.TargetX = -(d + cameraLead); // mostra o que vem à frente e o rolo atrás
        split.Real.TargetX = 10f;
    }

    protected override IEnumerator Victory()
    {
        AudioManager.Sfx("seat");
        thoughtHero.transform.localPosition = new Vector3(-goalDistance, Floor, 0);
        thoughtHero.Set(CharacterView.Pose.Sit);
        thoughtHero.FaceRight(false);
        thoughtHero.Renderer.enabled = true;
        seatArrow.enabled = false;
        Fx.Confetti(thoughtHero.transform.position + Vector3.up * 1.5f, 40);
        // O rolo dá meia-volta, envergonhado.
        rollerDir = -1;
        for (float t = 0; t < 1.6f; t += Time.deltaTime)
        {
            rd -= rollerBackSpeed * 2f * Time.deltaTime;
            PlaceRollerOnly();
            realX = Mathf.MoveTowards(realX, RealSeat, Time.deltaTime * 2.5f);
            realHero.transform.localPosition = new Vector3(realX, Floor, 0);
            realHero.Set(realX < RealSeat ? CharacterView.Pose.Walk : CharacterView.Pose.Sit);
            yield return null;
        }
    }

    private void PlaceRollerOnly()
    {
        float rollerCenter = rd;
        roller.transform.localPosition = new Vector3(-rollerCenter, Floor, 0);
        roller.flipX = false;
    }

    protected override IEnumerator Ending()
    {
        realHero.transform.localPosition = new Vector3(RealSeat + 0.1f, Floor, 0);
        realHero.Set(CharacterView.Pose.Sit);
        yield return new WaitForSeconds(0.5f);
    }

    protected override string[] ReportLines() => new[]
    {
        Loc.T("bus.r1", ShamePercent), NoticedLine(), Loc.T("bus.r3"), Loc.T("bus.r4"),
    };

    // Quantos passageiros repararam: cresce com a vergonha do fim da fase.
    private string NoticedLine()
    {
        int total = Mathf.Max(realPassengers.Count, 3);
        if (ShamePercent < 10) return Loc.T("bus.r2");
        if (ShamePercent >= 80) return Loc.T("bus.r2.all", total);
        int n = Mathf.Clamp(Mathf.RoundToInt(ShamePercent / 100f * total), 2, total - 1);
        return Loc.T(ShamePercent < 45 ? "bus.r2.few" : "bus.r2.many", n);
    }
}
