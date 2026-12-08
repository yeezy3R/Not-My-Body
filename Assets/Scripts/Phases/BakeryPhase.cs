using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Fase 2: a Padaria. Pede o pão com o nome errado. Ecrã esquerda/direita: à esquerda o real a
// corar com a fila impaciente; à direita (70% do ecrã) o pão errado vira monstro. Clicar na torneira
// e segurar o rato para regar até o pão murchar; A/D anda e Espaço salta para fugir às migalhas,
// preso à torneira pela mangueira. A água também desfaz as migalhas que o monstro cospe.
public class BakeryPhase : PhaseBase
{
    [Header("Mangueira")]
    [SerializeField] private float dropsPerSecond = 45f;
    [SerializeField] private float dropSpeed = 15f;
    [SerializeField] private float dropGravity = 7f;
    [SerializeField] private float spreadDegrees = 5f;

    [Header("Herói do pensamento")]
    [SerializeField] private float moveSpeed = 4.5f;
    [SerializeField] private float accel = 40f;
    [SerializeField] private float gravity = 40f;
    [SerializeField] private float jumpVelocity = 12f;
    [Tooltip("Até onde a mangueira estica a partir da torneira.")]
    [SerializeField] private float hoseLength = 6.5f;
    [SerializeField] private float minHeroX = 3.8f;

    [Header("Monstros (pão, croissant, baguete: um de cada vez)")]
    [Tooltip("Vida de cada um dos 3 monstros.")]
    [SerializeField] private float monsterHp = 80f;
    [SerializeField] private float damagePerDrop = 0.6f;
    [SerializeField] private float attackEvery = 1.25f;
    [SerializeField] private float attackEveryAngry = 0.8f;
    [SerializeField] private float crumbFlightTime = 0.95f;
    [Tooltip("Raio em que as gotas acertam no monstro.")]
    [SerializeField] private float monsterHitRadius = 1.15f;
    [Tooltip("Quanto o monstro passeia pela arena (x, y).")]
    [SerializeField] private Vector2 monsterRoam = new(2.6f, 1.7f);
    [Tooltip("Abaixo desta vida cospe 2 migalhas; abaixo de metade disto, 3.")]
    [SerializeField] private float angryAt = 0.6f;

    [Header("Vergonha")]
    [SerializeField] private float crumbShame = 0.14f;
    [Tooltip("Por cada 10 de vida tirada ao monstro, a vergonha desce isto.")]
    [SerializeField] private float reliefPer10 = 0.02f;

    protected override string NextScene => GameFlow.Salon;
    protected override SplitScreen.Mode Mode => SplitScreen.Mode.LeftRight;
    protected override string NameKey => "bakery.name";
    protected override string HandsSprite => "hands_bakery";
    protected override string ThoughtKey => "bakery.thought";
    protected override string HintKey => "bakery.tap";
    protected override string OutsideKey => "bakery.outside";
    protected override string MinigameMusic => "music_bakery";
    protected override Color ThoughtClear => new(0.25f, 0.1f, 0.35f);

    private class Drop { public Transform t; public Vector2 v; public float life; }
    private class Crumb { public Transform t; public Vector2 v; public float life; }
    // Os 3 monstros: só o ativo passeia, dispara e leva dano; os outros esperam lá em cima, mais escuros.
    private class Monster { public SpriteRenderer sr; public string sheet; public Vector3 wait; public float hp, roamPhase, attackAnim, hurtAnim, enter; }
    private static readonly string[] MonsterSheets = { "bread_monster", "croissant_monster", "baguette_monster" };
    private static readonly Color Waiting = new(0.6f, 0.6f, 0.75f);
    private readonly List<Monster> monsters = new();
    private int active;

    private CharacterView realHero, baker, thoughtHero;
    private readonly List<CharacterView> queue = new();
    private SpriteRenderer faucet, nozzle, smallBread;
    private SpriteRenderer monster; // o monstro ativo (o bot de teste aponta para ele)
    private LineRenderer hose;
    private readonly List<Drop> drops = new();
    private readonly List<Crumb> crumbs = new();
    private Sprite dropSprite, crumbSprite;
    // Os 7 quadrados do letreiro são a vida do monstro ativo.
    private readonly SpriteRenderer[] lifeSquares = new SpriteRenderer[7];

    private bool tapOn;
    private float dealt, dropTimer, attackTimer, heroHit, splatCooldown;
    private float heroX = 7.4f, heroVx, heroY, heroVy, realHop, realVy;
    private bool heroGrounded = true;
    private Vector3 monsterHome;

    private Vector3 FaucetPos => thoughtRoot.position + new Vector3(6.3f, Floor + 2.6f, 0);
    private Vector3 HandPos => thoughtHero.transform.position + new Vector3(0.45f, 0.95f, 0);

    protected override void Build()
    {
        // --- Real: a fila, o herói ao balcão, o padeiro.
        Fx.Spawn("bakery_real", realRoot, Vector3.zero, -100, 320, 180, true);
        var rng = new System.Random(3);
        for (int i = 0; i < 4; i++)
        {
            var q = CharacterView.Create($"extra_{rng.Next(1, 15):00}", realRoot, new Vector3(7.2f - i * 1.5f, Floor, 0), 4 - i);
            q.FaceRight(true);
            queue.Add(q);
        }
        realHero = CharacterView.Create("hero_bakery", realRoot, new Vector3(9.2f, Floor, 0), 6);
        realHero.FaceRight(true);
        baker = CharacterView.Create("npc_baker", realRoot, new Vector3(12.6f, Floor, 0), 3);
        baker.FaceRight(false);
        split.Real.MinX = 0; split.Real.MaxX = 20; split.Real.TargetX = 10.9f; // herói e padeiro na fatia de 30%
        split.ThoughtShare = 0.7f;

        // --- Pensamento: a mesma padaria, em pesadelo de desenho animado.
        Fx.Spawn("bakery_thought", thoughtRoot, Vector3.zero, -100, 320, 180, true);
        split.Thought.MinX = 0; split.Thought.MaxX = 20; split.Thought.TargetX = 10.5f;
        split.Thought.FullHeightAlways = true; // pensamento normal, sem inverter (pedido do Diogo)
        split.Real.FullHeightAlways = true;

        thoughtHero = CharacterView.Create("hero_bakery_thought", thoughtRoot, new Vector3(7.4f, Floor, 0), 10);
        thoughtHero.FaceRight(true);
        faucet = Fx.Spawn("faucet", thoughtRoot, FaucetPos - thoughtRoot.position, 5, 32, 32);
        faucet.sprite = GameAssets.Frames("faucet", 32, 32, 2)[0];

        hose = new GameObject("Hose").AddComponent<LineRenderer>();
        hose.transform.SetParent(thoughtRoot, false);
        hose.useWorldSpace = false; // pontos relativos ao mundo do pensamento
        hose.positionCount = 12;
        hose.startWidth = hose.endWidth = 0.16f;
        hose.material = new Material(Shader.Find("Sprites/Default"));
        hose.startColor = hose.endColor = new Color(0.25f, 0.7f, 0.3f);
        hose.sortingOrder = 8;
        hose.enabled = false;

        nozzle = Fx.Spawn("hose_nozzle", thoughtRoot, Vector3.zero, 12, 16, 8);
        nozzle.enabled = false;

        monsterHome = thoughtRoot.position + new Vector3(14.6f, Floor + 3.2f, 0);
        // O pão começa à frente; o croissant e a baguete esperam no alto, à vez deles.
        var waits = new[] { monsterHome, thoughtRoot.position + new Vector3(11.5f, Floor + 7.6f, 0), thoughtRoot.position + new Vector3(15.5f, Floor + 7.6f, 0) };
        for (int i = 0; i < MonsterSheets.Length; i++)
        {
            string sheet = GameAssets.Has(MonsterSheets[i]) ? MonsterSheets[i] : "bread_monster"; // sem arte nova, repete o pão
            var sr = Fx.Spawn(sheet, thoughtRoot, waits[i] - thoughtRoot.position, 6 - i, 48, 48);
            sr.flipX = true; // olha para o herói
            if (i > 0) { sr.color = Waiting; sr.transform.localScale = Vector3.one * 0.7f; }
            monsters.Add(new Monster { sr = sr, sheet = sheet, wait = waits[i], hp = monsterHp, enter = i == 0 ? 1f : 0f });
        }
        monster = monsters[0].sr;
        BuildLifeSquares();

        dropSprite = GameAssets.Sprite("water_drop", 4, 4, false);
        crumbSprite = GameAssets.Sprite("crumb", 8, 8, false);
    }

    // Cada quadrado fica no sítio onde estava pintado no fundo (6x7 px, de 8 em 8 a partir do px 186,16).
    private void BuildLifeSquares()
    {
        var white = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), Vector2.zero, 4);
        for (int i = 0; i < lifeSquares.Length; i++)
        {
            var sr = new GameObject("LifeSquare").AddComponent<SpriteRenderer>();
            sr.transform.SetParent(thoughtRoot, false);
            sr.transform.localPosition = new Vector3((186 + 8 * i) / 16f, (180 - 23) / 16f, 0);
            sr.transform.localScale = new Vector3(6 / 16f, 7 / 16f, 1);
            sr.sprite = white;
            sr.color = new Color32(226, 60, 72, 255);
            sr.sortingOrder = -90;
            lifeSquares[i] = sr;
        }
    }

    // Desaparecem da direita para a esquerda com a vida; voltam a encher enquanto o pão seguinte desce.
    private void UpdateLifeSquares()
    {
        int n = 0;
        if (active < monsters.Count)
        {
            var m = monsters[active];
            float fill = m.enter < 1f ? m.enter : m.hp / monsterHp;
            n = Mathf.CeilToInt(fill * lifeSquares.Length);
        }
        for (int i = 0; i < lifeSquares.Length; i++) lifeSquares[i].enabled = i < n;
    }

    protected override Vector2 BubbleAnchor() => RealViewport(realHero.transform.position + Vector3.up * 2.2f);

    protected override IEnumerator Situation()
    {
        foreach (var q in queue) q.Set(CharacterView.Pose.Idle);
        yield return story.Say(Loc.T("bakery.order"));
        // O padeiro entrega o pão errado: no real é só um pão de forma normal, na mão dele.
        smallBread = Fx.Spawn("bread_wrong", realRoot, new Vector3(11.9f, Floor + 0.8f, 0), 7, 14, 10);
        AudioManager.Sfx("click");
        yield return story.Say(Loc.T("bakery.wrong"));
        realHero.Set(CharacterView.Pose.Blush);
        foreach (var q in queue) q.Set(CharacterView.Pose.Walk); // batem o pé, impacientes
        yield return new WaitForSeconds(0.3f);
    }

    protected override void StartMinigame()
    {
        attackTimer = attackEvery;
    }

    private void Update()
    {
        UpdateQueue();
        if (!Playing) return;
        float dt = Time.deltaTime;

        var aim = AimPoint();
        if (!tapOn)
        {
            // A torneira pulsa até ser clicada.
            faucet.transform.localScale = Vector3.one * (1f + Mathf.Abs(Mathf.Sin(Time.time * 5f)) * 0.25f);
            bool clicked = Controls.MouseDown() && Vector2.Distance(aim, FaucetPos + Vector3.up * 0.4f) < 1.6f;
            bool key = UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.eKey.wasPressedThisFrame;
            if (clicked || key) OpenTap();
        }
        else UpdateSpray(dt, aim);

        UpdateHero(dt);
        UpdateMonster(dt);
        UpdateCrumbs(dt);
        UpdateRealMimic(dt);
        UpdateLifeSquares();
    }

    private Vector3 AimPoint()
    {
        var cam = split.Thought.Cam;
        var m = Controls.MouseScreen();
        var w = cam.ScreenToWorldPoint(new Vector3(m.x, m.y, 10));
        w.z = 0;
        return w;
    }

    private void OpenTap()
    {
        tapOn = true;
        faucet.transform.localScale = Vector3.one;
        faucet.sprite = GameAssets.Frames("faucet", 32, 32, 2)[^1];
        AudioManager.Sfx("faucet");
        hose.enabled = true;
        nozzle.enabled = true;
        Fx.Burst("water_drop", FaucetPos, 8, new Color(0.6f, 0.85f, 1f), 3f, 8f, 0.5f);
    }

    private void UpdateSpray(float dt, Vector3 aim)
    {
        var hand = HandPos;
        Vector2 dir = ((Vector2)(aim - hand)).normalized;
        if (dir.sqrMagnitude < 0.01f) dir = Vector2.right;
        // Não deixa apontar para trás das costas.
        if (dir.x < 0.15f) dir = new Vector2(0.15f, Mathf.Sign(dir.y) * 0.99f).normalized;

        nozzle.transform.position = hand;
        nozzle.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);

        // Mangueira: curva da torneira até à mão; quanto mais esticada, menos barriga.
        var a = FaucetPos + new Vector3(0.2f, -0.3f, 0);
        float slack = 1f - Mathf.Clamp01(Vector2.Distance(a, hand) / hoseLength);
        for (int i = 0; i < hose.positionCount; i++)
        {
            float k = i / (hose.positionCount - 1f);
            var p = Vector3.Lerp(a, hand, k);
            p.y -= Mathf.Sin(k * Mathf.PI) * (0.2f + 1.2f * slack);
            hose.SetPosition(i, p - thoughtRoot.position);
        }

        bool spraying = Controls.SprayHeld() && heroHit <= 0;
        AudioManager.Loop("water_loop", spraying);
        if (spraying)
        {
            dropTimer += dt * dropsPerSecond;
            while (dropTimer >= 1f)
            {
                dropTimer -= 1f;
                float ang = Random.Range(-spreadDegrees, spreadDegrees) * Mathf.Deg2Rad;
                var v = new Vector2(dir.x * Mathf.Cos(ang) - dir.y * Mathf.Sin(ang), dir.x * Mathf.Sin(ang) + dir.y * Mathf.Cos(ang)) * dropSpeed * Random.Range(0.9f, 1.1f);
                drops.Add(new Drop { t = MakeBit("drop", dropSprite, hand + (Vector3)(dir * 0.6f), new Color(0.7f, 0.9f, 1f)), v = v, life = 1.2f });
            }
        }

        // Só o monstro ativo leva dano, e só depois de chegar à frente.
        bool canHit = active < monsters.Count && monsters[active].enter >= 1f;
        var mPos = monster.transform.position;
        for (int i = drops.Count - 1; i >= 0; i--)
        {
            var dr = drops[i];
            dr.v.y -= dropGravity * dt;
            dr.t.position += (Vector3)(dr.v * dt);
            dr.life -= dt;
            bool dead = dr.life <= 0 || dr.t.position.y < thoughtRoot.position.y + Floor;
            if (!dead && canHit && Vector2.Distance(dr.t.position, mPos) < monsterHitRadius)
            {
                HitMonster(dr.t.position);
                dead = true;
            }
            if (!dead)
            {
                for (int c = crumbs.Count - 1; c >= 0; c--)
                {
                    if (Vector2.Distance(dr.t.position, crumbs[c].t.position) < 0.45f)
                    {
                        Fx.Burst("crumb", crumbs[c].t.position, 4, new Color(0.9f, 0.75f, 0.5f), 3f, 8f, 0.4f);
                        AudioManager.Sfx("splat", 0.6f, 1.3f);
                        Destroy(crumbs[c].t.gameObject);
                        crumbs.RemoveAt(c);
                        dead = true;
                        break;
                    }
                }
            }
            if (dead)
            {
                Destroy(dr.t.gameObject);
                drops.RemoveAt(i);
            }
        }
        splatCooldown -= dt;
    }

    // A/D anda e Espaço salta; a mangueira prende o herói à torneira (não passa do comprimento dela).
    private void UpdateHero(float dt)
    {
        bool hit = heroHit > 0;
        float input = hit ? 0f : Controls.Horizontal();
        heroVx = Mathf.MoveTowards(heroVx, input * moveSpeed, accel * dt);
        if (!hit && heroGrounded && Controls.JumpPressed())
        {
            heroVy = jumpVelocity;
            heroGrounded = false;
            AudioManager.Sfx("jump");
            thoughtHero.Squash(0.75f, 1.3f);
            realVy = 3.5f; // o eu real dá um pulinho
        }
        if (!heroGrounded)
        {
            heroVy -= gravity * dt;
            heroY += heroVy * dt;
            if (heroY <= 0f)
            {
                heroY = 0f; heroVy = 0f; heroGrounded = true;
                AudioManager.Sfx("land", 0.5f);
                thoughtHero.Squash(1.25f, 0.8f);
            }
        }
        float maxX = FaucetPos.x - thoughtRoot.position.x + hoseLength;
        heroX = Mathf.Clamp(heroX + heroVx * dt, minHeroX, maxX);
        if (heroX <= minHeroX || heroX >= maxX) heroVx = 0f;
        thoughtHero.transform.localPosition = new Vector3(heroX, Floor + heroY, 0);

        if (hit) return; // UpdateCrumbs pôs a pose de tropeção
        if (!heroGrounded || (tapOn && Controls.SprayHeld())) thoughtHero.Set(CharacterView.Pose.Jump); // braços no ar
        else if (Mathf.Abs(heroVx) > 0.3f) thoughtHero.Set(CharacterView.Pose.Walk);
        else thoughtHero.Set(CharacterView.Pose.Idle);
    }

    private void HitMonster(Vector3 at)
    {
        if (active >= monsters.Count || monsters[active].enter < 1f) return; // acabou de morrer: o próximo ainda vem a caminho
        var m = monsters[active];
        float before = dealt;
        m.hp = Mathf.Max(0, m.hp - damagePerDrop);
        dealt += damagePerDrop;
        m.hurtAnim = 0.12f;
        if (Mathf.Floor(dealt / 10f) > Mathf.Floor(before / 10f)) shame.Add(-reliefPer10);
        if (splatCooldown <= 0)
        {
            splatCooldown = 0.12f;
            AudioManager.Sfx("splat", 0.5f);
            Fx.Burst("water_drop", at, 2, new Color(0.7f, 0.9f, 1f), 3f, 8f, 0.3f);
        }
        if (m.hp <= 0)
        {
            AudioManager.Sfx("wilt");
            StartCoroutine(Fall(m));
            active++;
            if (active >= monsters.Count) { Won = true; UpdateLifeSquares(); return; }
            // O próximo desce do alto para a frente e só começa a disparar depois de chegar.
            monster = monsters[active].sr;
            attackTimer = attackEvery;
            AudioManager.Sfx("bubble_pop");
        }
    }

    // O monstro murcho cai no chão e fica lá em papa.
    private IEnumerator Fall(Monster m)
    {
        m.sr.sprite = GameAssets.Frames(m.sheet, 48, 48, 7)[6];
        m.sr.transform.localScale = Vector3.one;
        m.sr.sortingOrder = 4;
        var start = m.sr.transform.position;
        var end = new Vector3(start.x, thoughtRoot.position.y + Floor + 1f, 0);
        for (float t = 0; t < 0.8f; t += Time.deltaTime)
        {
            m.sr.transform.position = Vector3.Lerp(start, end, t * t / 0.64f);
            yield return null;
        }
        m.sr.transform.position = end;
        AudioManager.Sfx("land");
        split.Thought.Shake(0.2f, 0.15f);
    }

    private void UpdateMonster(float dt)
    {
        for (int i = 0; i < monsters.Count; i++)
        {
            var m = monsters[i];
            if (m.hp <= 0) continue; // já caiu (Fall)
            var frames = GameAssets.Frames(m.sheet, 48, 48, 7);
            if (i != active)
            {
                // À espera: flutua no alto, mais pequeno e escuro.
                m.sr.transform.position = m.wait + Vector3.up * Mathf.Sin(Time.time * 2f + i) * 0.15f;
                m.sr.sprite = frames[(int)(Time.time * 2f + i) % 2];
                continue;
            }
            UpdateActive(m, frames, dt);
        }
    }

    private void UpdateActive(Monster m, Sprite[] frames, float dt)
    {
        float life = m.hp / monsterHp;
        // Passeia pela arena num oito largo, cada vez mais devagar à medida que murcha.
        float speed = Mathf.Lerp(0.5f, 1.3f, life);
        m.roamPhase += dt * speed; // acumulada: a velocidade muda com a vida sem o monstro saltar de sítio
        float t = m.roamPhase;
        var roam = monsterHome + new Vector3(Mathf.Sin(t * 0.6f) * monsterRoam.x, Mathf.Sin(t * 1.2f) * monsterRoam.y, 0);
        // Ao entrar, desce do sítio de espera até à frente e ganha cor e tamanho.
        m.enter = Mathf.Min(1f, m.enter + dt * 1.2f);
        float e = Mathf.SmoothStep(0f, 1f, m.enter);
        m.sr.color = Color.Lerp(Waiting, Color.white, e);
        m.sr.transform.position = Vector3.Lerp(m.wait, roam, e)
            + (m.hurtAnim > 0 ? (Vector3)(Random.insideUnitCircle * 0.08f) : Vector3.zero);

        m.attackAnim -= dt;
        m.hurtAnim -= dt;
        if (m.enter >= 1f)
        {
            attackTimer -= dt;
            if (attackTimer <= 0)
            {
                attackTimer = life < angryAt ? attackEveryAngry : attackEvery;
                m.attackAnim = 0.35f;
                // Zangado cospe em rajada: 2 migalhas, e 3 quando está quase a murchar.
                int n = life < angryAt * 0.5f ? 3 : life < angryAt ? 2 : 1;
                for (int i = 0; i < n; i++) SpitCrumb((i - (n - 1) * 0.5f) * 1.2f);
                AudioManager.Sfx("crumb_spit");
            }
        }

        int f;
        if (m.attackAnim > 0) f = 2;
        else if (m.hurtAnim > 0) f = 3;
        else if (life > 0.66f) f = (int)(Time.time * 3f) % 2;
        else if (life > 0.33f) f = 4;
        else f = 5;
        m.sr.sprite = frames[Mathf.Min(f, frames.Length - 1)];
        float size = Mathf.Lerp(0.7f, 1f, e);
        m.sr.transform.localScale = Vector3.one * size * (1f + Mathf.Sin(Time.time * 4f) * 0.04f + (m.attackAnim > 0 ? 0.12f : 0f));
    }

    private void SpitCrumb(float spread)
    {
        var from = monster.transform.position + new Vector3(-0.4f, -0.3f, 0); // a boca
        var target = thoughtHero.transform.position + new Vector3(spread, 1f, 0);
        float tFlight = crumbFlightTime;
        float g = 8f;
        var v = new Vector2((target.x - from.x) / tFlight, (target.y - from.y) / tFlight + 0.5f * g * tFlight);
        crumbs.Add(new Crumb { t = MakeBit("crumb", crumbSprite, from, Color.white), v = v, life = 3f });
    }

    private void UpdateCrumbs(float dt)
    {
        heroHit -= dt;
        var heroCenter = thoughtHero.transform.position + Vector3.up;
        for (int i = crumbs.Count - 1; i >= 0; i--)
        {
            var c = crumbs[i];
            c.v.y -= 8f * dt;
            c.t.position += (Vector3)(c.v * dt);
            c.t.Rotate(0, 0, 400 * dt);
            c.life -= dt;
            bool dead = c.life <= 0 || c.t.position.y < thoughtRoot.position.y + Floor - 0.5f;
            if (!dead && Vector2.Distance(c.t.position, heroCenter) < 0.9f)
            {
                dead = true;
                shame.Add(crumbShame);
                heroHit = 0.4f;
                thoughtHero.Set(CharacterView.Pose.Trip);
                thoughtHero.Squash(1.25f, 0.75f);
                AudioManager.Sfx("hit");
                split.Thought.Shake(0.25f, 0.2f);
                Fx.Burst("crumb", heroCenter, 6, new Color(0.9f, 0.75f, 0.5f), 4f, 10f, 0.5f);
            }
            if (dead)
            {
                Destroy(c.t.gameObject);
                crumbs.RemoveAt(i);
            }
        }
    }

    private void UpdateRealMimic(float dt)
    {
        // O eu real imita em pequeno: treme quando o pensamento rega, encolhe-se quando leva com migalhas.
        bool spraying = tapOn && Controls.SprayHeld();
        realVy -= 40f * dt;
        realHop = Mathf.Max(0f, realHop + realVy * dt);
        var basePos = new Vector3(9.2f, Floor + realHop, 0);
        realHero.transform.localPosition = basePos + (spraying ? new Vector3(Random.Range(-0.04f, 0.04f), 0, 0) : Vector3.zero);
        if (heroHit > 0) realHero.Set(CharacterView.Pose.Trip);
        else realHero.Set(shame.Value > 0.4f || spraying ? CharacterView.Pose.Blush : CharacterView.Pose.Idle);
        if (spraying && Random.value < dt * 3f)
            Fx.Burst("sweat", realHero.transform.position + new Vector3(0.3f, 1.8f, 0), 1, new Color(0.6f, 0.8f, 1f), 1.5f, 6f, 0.5f);
    }

    private void UpdateQueue()
    {
        // A fila bate o pé: cada um dá um pulinho de impaciência de vez em quando.
        for (int i = 0; i < queue.Count; i++)
        {
            float phase = Mathf.Repeat(Time.time * 0.7f + i * 0.37f, 1f);
            var q = queue[i];
            float hop = phase < 0.08f ? Mathf.Sin(phase / 0.08f * Mathf.PI) * 0.15f : 0f;
            var p = q.transform.localPosition;
            q.transform.localPosition = new Vector3(p.x, Floor + hop, 0);
        }
    }

    private Transform MakeBit(string name, Sprite s, Vector3 pos, Color c)
    {
        var go = new GameObject(name);
        go.transform.position = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.color = c;
        sr.sortingOrder = 15;
        return go.transform;
    }

    protected override IEnumerator Victory()
    {
        AudioManager.Loop("water_loop", false);
        foreach (var c in crumbs) Destroy(c.t.gameObject);
        crumbs.Clear();
        // As gotas ficavam congeladas no ar depois de ganhar.
        foreach (var dr in drops) Destroy(dr.t.gameObject);
        drops.Clear();
        thoughtHero.Set(CharacterView.Pose.Jump);
        Fx.Confetti(thoughtHero.transform.position + Vector3.up * 2, 30);
        yield return new WaitForSeconds(1.6f); // o último monstro cai (Fall)
    }

    protected override IEnumerator Ending()
    {
        realHero.transform.localPosition = new Vector3(9.2f, Floor, 0);
        realHero.Set(CharacterView.Pose.Blush);
        if (smallBread) Destroy(smallBread.gameObject);
        yield return story.Say(Loc.T("bakery.fixed"));
        var good = Fx.Spawn("bread_good", realRoot, new Vector3(11.9f, Floor + 0.8f, 0), 7, 16, 10);
        AudioManager.Sfx("bubble_pop");
        yield return new WaitForSeconds(0.3f);
        var bonus = Fx.Spawn("bread_bonus", realRoot, new Vector3(11.9f, Floor + 1.4f, 0), 7, 12, 10);
        AudioManager.Sfx("shame_down");
        Fx.Burst("star", bonus.transform.position + Vector3.up * 0.4f, 6, new Color(1f, 0.95f, 0.4f), 3f, 2f, 0.6f);
        realHero.Set(CharacterView.Pose.Idle);
        foreach (var q in queue) q.Set(CharacterView.Pose.Idle);
        yield return new WaitForSeconds(0.6f);
        _ = good;
    }

    protected override string[] ReportLines() => new[]
    {
        Loc.T("bakery.r1", ShamePercent), Loc.T("bakery.r2"), Loc.T("bakery.r3"), Loc.T("bakery.r4"),
    };
}
