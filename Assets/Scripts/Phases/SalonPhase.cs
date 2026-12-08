using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Fase 3: o Cabeleireiro. Pergunta se já é a vez dele: "Não." (dano!). Depois senta-se, escolhe o corte
// (mullet ou risca ao meio), uma nuvem tapa o corte... e o cabelo fica mal feito. Pede o reembolso e
// começa a luta de palavras. Ecrã lado a lado: à ESQUERDA o pensamento (boss fight), à DIREITA o real.
// Os dois têm 100 de vida; as palavras do herói tiram mais do que as do cabeleireiro.
public class SalonPhase : PhaseBase
{
    [Header("Vida")]
    [SerializeField] private float heroMaxHp = 100f;
    [SerializeField] private float bossMaxHp = 250f; // 25 palavras certeiras (com 100 bastavam 10)
    [Tooltip("Dano de cada palavra do herói no cabeleireiro.")]
    [SerializeField] private float heroDamage = 10f;
    [Tooltip("Dano de cada palavra do cabeleireiro no herói (menos, para o jogo ser justo).")]
    [SerializeField] private float bossDamage = 8f;
    [SerializeField] private float invulnTime = 0.9f;

    [Header("Herói (pensamento)")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float gravity = 44f;
    [SerializeField] private float jumpVelocity = 14f;
    [SerializeField] private float throwCooldown = 0.3f;
    [SerializeField] private float heroWordSpeed = 11f;

    [Header("Cabeleireiro (boss)")]
    [SerializeField] private float attackEvery = 1.6f;
    [SerializeField] private float attackEveryAngry = 1.1f;
    [SerializeField] private float bossWordSpeed = 6.5f;
    [SerializeField] private float rainSpeed = 5f;

    // O corte escolhido fica guardado para quando a luta se repete (salta a história).
    private static string cut = "mullet";

    protected override string NextScene => GameFlow.Park;
    protected override SplitScreen.Mode Mode => SplitScreen.Mode.ThoughtLeft;
    protected override string NameKey => "salon.name";
    protected override string HandsSprite => "hands_salon";
    protected override string ThoughtKey => "salon.thought";
    protected override string OutsideKey => "salon.outside";
    protected override string MinigameMusic => "music_salon";
    protected override Color ThoughtClear => new(0.45f, 0.1f, 0.3f);

    private class Word { public Transform t; public MeshRenderer mr; public Vector2 v; public float life; public bool low; }

    private CharacterView realHero, realBarber, thoughtHero, boss;
    private Transform bossRoot, heroFill, bossFill;
    private TextMesh heroHpText, bossHpText;
    private readonly List<Word> heroWords = new();
    private readonly List<Word> bossWords = new();

    private float heroHp, bossHp, invuln, throwTimer, attackTimer;
    private float x = 2.5f, y, vy;
    private bool grounded = true;

    private const float ChairX = 11.25f, BenchX = 4.1f, BarberX = 13.4f;
    private CharacterView customer;
    // Cabide com um boné, entre as cadeiras de espera e a cadeira do barbeiro. No fim, E para o pegar.
    private const float RackX = 7.6f, RackReach = 0.9f, DoorX = 1.0f, ExitSpeed = 2.2f;
    private const float CapY = 26f / 16f; // a pala assenta 6 px abaixo do topo da cabeça (frame 24x32)
    private SpriteRenderer rackCap, heroCap;
    private bool exiting, hasCap; // exiting: o bot (DevAutoPlay) sabe que é para andar até à porta
    // O pensamento ocupa 65% do ecrã (13 unidades de largura): arena maior para desviar.
    private const float ThoughtShare = 0.65f, ThoughtWidth = 13f;
    private const float ArenaMin = 0.7f, ArenaMax = 8f, BossX = 10.6f;
    // As palavras podem ser longas: só o centro delas magoa, para haver espaço para desviar e saltar.
    private const float HitW = 1.6f, HitH = 0.6f, WordSize = 0.11f;
    private const int RainSlots = 4; // a chuva cai em 3 de 4 colunas: uma fica sempre livre

    // Cores: herói em amarelo-creme; boss em vermelho (baixa: salta), laranja (alta: fica no chão), rosa (chuva: foge).
    private static readonly Color HeroColor = new(1f, 0.93f, 0.45f), LowColor = new(1f, 0.32f, 0.32f),
        HighColor = new(1f, 0.62f, 0.18f), RainColor = new(1f, 0.45f, 0.9f);
    private string CutSheet => "hero_salon_" + cut;

    protected override void Build()
    {
        // --- Real: o salão; porta à esquerda, banco, cadeira por baixo do espelho, balcão.
        Fx.Spawn("salon_real", realRoot, Vector3.zero, -100, 320, 180, true);
        Fx.Spawn("barber_chair", realRoot, new Vector3(ChairX, Floor, 0), -5, 24, 24);
        Fx.Spawn("waiting_bench3", realRoot, new Vector3(BenchX, BenchY, 0), -10, 80, 34);
        Fx.Spawn("coat_rack", realRoot, new Vector3(RackX, Floor, 0), -12, 16, 40);
        // O boné está pendurado no gancho da direita do cabide.
        rackCap = Fx.Spawn("cap", realRoot, new Vector3(RackX + 5f / 16f, Floor + 33f / 16f, 0), -11, 14, 8);
        bool retry = SkipIntro;
        if (!retry)
        {
            // Já há alguém a cortar o cabelo: por isso "ainda não é a tua vez".
            customer = CharacterView.Create($"extra_{UnityEngine.Random.Range(1, 15):00}", realRoot, new Vector3(ChairX, SitY, 0), 3);
            customer.FaceRight(true);
            customer.Set(CharacterView.Pose.Sit);
        }
        realHero = CharacterView.Create(retry ? CutSheet : "hero_salon", realRoot, new Vector3(1.0f, Floor, 0), 5); // já dentro, à porta
        realBarber = CharacterView.Create("npc_barber", realRoot, new Vector3(BarberX, Floor, 0), 4);
        realBarber.FaceRight(false);
        split.Real.MinX = 0; split.Real.MaxX = 20; split.Real.TargetX = 10f;
        split.Real.FullHeightAlways = true;

        // --- Pensamento: arena do boss, sem rodar (o Diogo quis esta fase lado a lado).
        Fx.Spawn("salon_thought", thoughtRoot, Vector3.zero, -100, 320, 180, true);
        split.ThoughtShare = ThoughtShare;
        split.Thought.MinX = 0; split.Thought.MaxX = ThoughtWidth; split.Thought.TargetX = ThoughtWidth / 2f;
        split.Thought.FullHeightAlways = true;
        shame.HideBar(); // aqui conta a vida, não a vergonha

        thoughtHero = CharacterView.Create("hero_salon_thought_" + cut, thoughtRoot, new Vector3(x, Floor, 0), 10);
        thoughtHero.FaceRight(true);
        bossRoot = new GameObject("Boss").transform;
        bossRoot.SetParent(thoughtRoot, false);
        bossRoot.localPosition = new Vector3(BossX, Floor, 0);
        bossRoot.localScale = Vector3.one * 1.6f;
        boss = CharacterView.Create("npc_barber_thought", bossRoot, Vector3.zero, 8);
        boss.FaceRight(false);

        // Barras de vida no topo da arena.
        heroFill = Bar(new Vector3(0.5f, 10.2f, 0), 3.8f, new Color(0.4f, 0.9f, 0.5f), out heroHpText);
        bossFill = Bar(new Vector3(ThoughtWidth - 4.3f, 10.2f, 0), 3.8f, new Color(1f, 0.35f, 0.4f), out bossHpText);
        heroHp = heroMaxHp;
        bossHp = bossMaxHp;
        UpdateBars();
    }

    protected override Vector2 BubbleAnchor() => RealViewport(realHero.transform.position + Vector3.up * 2.2f);

    protected override IEnumerator Situation()
    {
        // Entra... e pergunta logo se já é a vez dele.
        realHero.Set(CharacterView.Pose.Walk);
        realHero.FaceRight(true);
        yield return WalkTo(realHero, BenchX, 2.2f);
        realHero.Set(CharacterView.Pose.Idle);
        yield return story.Say(Loc.T("salon.ask"));
        yield return story.Say(Loc.T("salon.no"), 0.6f);
        Damage(realHero, split.Real);
        realHero.Set(CharacterView.Pose.Blush);
        yield return new WaitForSeconds(0.3f);

        // Espera no banco.
        SitDown(realHero);
        if (customer) StartCoroutine(CustomerLeaves());
        yield return story.Caption(Loc.T("salon.wait"), 1.0f);
        yield return story.Say(Loc.T("salon.call"));

        // Senta-se na cadeira.
        realHero.Set(CharacterView.Pose.Walk);
        yield return WalkTo(realHero, ChairX, 2.2f);
        SitDown(realHero);
        yield return ChooseCut();

        // O corte, escondido numa nuvem: suspense.
        AudioManager.Music(null);
        realBarber.FaceRight(false);
        realBarber.Set(CharacterView.Pose.Walk);
        yield return WalkTo(realBarber, ChairX + 1.3f, 2.5f);
        var cloud = Fx.Spawn("cloud", realRoot, new Vector3(ChairX, Floor + 0.9f, 0), 20, 48, 40);
        for (float t = 0, snip = 0; t < 1.6f; t += Time.deltaTime)
        {
            cloud.transform.localScale = Vector3.one * (1f + Mathf.Sin(t * 14f) * 0.06f);
            realBarber.transform.localPosition = new Vector3(ChairX + 1.3f + Mathf.Sin(t * 20f) * 0.15f, Floor, 0);
            snip -= Time.deltaTime;
            if (snip <= 0)
            {
                snip = 0.22f;
                AudioManager.Sfx("snip");
                Fx.Burst("dust", cloud.transform.position + Vector3.up, 2, new Color(0.45f, 0.3f, 0.2f), 3f, 6f, 0.5f);
            }
            yield return null;
        }
        realBarber.Set(CharacterView.Pose.Idle);
        yield return story.Say(Loc.T("salon.done"));

        // A revelação: mal feito.
        Fx.Burst("dust", cloud.transform.position + Vector3.up, 12, new Color(0.8f, 0.8f, 0.8f), 4f, 0f, 0.5f);
        Destroy(cloud.gameObject);
        realHero.SetSheet(CutSheet);
        AudioManager.Sfx("bubble_pop");
        split.Real.Shake(0.2f, 0.1f);
        yield return new WaitForSeconds(0.6f);
        realHero.transform.localPosition = new Vector3(ChairX, Floor, 0); // levanta-se
        realHero.Set(CharacterView.Pose.Blush);
        yield return story.Say(Loc.T("salon.refund"));
        yield return story.Say(Loc.T("salon.never"));
    }

    // Escolha do corte: dois botões. O bot de teste escolhe sozinho.
    private IEnumerator ChooseCut()
    {
        UIKit.EnsureEventSystem();
        var panel = UIKit.Panel(story.Canvas.transform, "Choice").rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(380, 150));
        UIKit.LocText(panel, "salon.choose", 20, UIKit.Ink).rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0, -28), new Vector2(340, 30));
        string chosen = null;
        var a = UIKit.Button(panel, "salon.mullet", () => chosen = "mullet", new Vector2(160, 36));
        a.GetComponent<RectTransform>().Place(new Vector2(0.5f, 0f), new Vector2(-88, 40), new Vector2(160, 36));
        var b = UIKit.Button(panel, "salon.middle", () => chosen = "middle", new Vector2(160, 36));
        b.GetComponent<RectTransform>().Place(new Vector2(0.5f, 0f), new Vector2(88, 40), new Vector2(160, 36));
        UIKit.Select(a);
        for (float t = 0; chosen == null; t += Time.deltaTime)
        {
            if (Controls.BotActive && t > 0.8f) chosen = "mullet";
            yield return null;
        }
        cut = chosen;
        Destroy(panel.gameObject);
        yield return null;
    }

    protected override void StartMinigame()
    {
        // Ao repetir, o herói já está na cadeira com o corte feito.
        realHero.SetSheet(CutSheet);
        realHero.transform.localPosition = new Vector3(ChairX, Floor, 0);
        SitDown(realHero);
        realBarber.transform.localPosition = new Vector3(ChairX + 1.6f, Floor, 0);
        realBarber.FaceRight(false);
        realBarber.Set(CharacterView.Pose.Idle);
        split.Real.TargetX = ChairX + 0.6f;
        thoughtHero.SetSheet("hero_salon_thought_" + cut);
        attackTimer = 1.2f;
    }

    private void Update()
    {
        if (!Playing) return;
        float dt = Time.deltaTime;
        invuln -= dt;
        throwTimer -= dt;
        UpdateHero(dt);
        UpdateBoss(dt);
        UpdateWords(dt);
        thoughtHero.Renderer.enabled = invuln <= 0 || Mathf.Repeat(Time.time * 12f, 1f) > 0.4f;
    }

    private void UpdateHero(float dt)
    {
        x = Mathf.Clamp(x + Controls.Horizontal() * moveSpeed * dt, ArenaMin, ArenaMax);
        if (grounded && Controls.JumpPressed())
        {
            vy = jumpVelocity;
            grounded = false;
            AudioManager.Sfx("jump");
            thoughtHero.Squash(0.7f, 1.3f);
        }
        if (!grounded)
        {
            vy -= gravity * dt;
            y += vy * dt;
            if (y <= 0) { y = 0; vy = 0; grounded = true; AudioManager.Sfx("land", 0.5f); thoughtHero.Squash(1.25f, 0.8f); }
        }
        thoughtHero.transform.localPosition = new Vector3(x, Floor + y, 0);
        if (invuln <= 0.5f)
        {
            if (!grounded) thoughtHero.Set(CharacterView.Pose.Jump);
            else if (Mathf.Abs(Controls.Horizontal()) > 0.1f) thoughtHero.Set(CharacterView.Pose.Walk);
            else thoughtHero.Set(CharacterView.Pose.Idle);
        }

        // Clicar atira uma palavra para onde está o rato.
        if (Controls.MouseDown() && throwTimer <= 0)
        {
            throwTimer = throwCooldown;
            var from = thoughtHero.transform.position + new Vector3(0.5f, 1.3f, 0);
            Vector2 dir = ((Vector2)(AimPoint() - from)).normalized;
            if (dir.sqrMagnitude < 0.01f) dir = Vector2.right;
            heroWords.Add(MakeWord(Loc.T("salon.hw" + Random.Range(1, 7)), from, dir * heroWordSpeed, HeroColor, false));
            AudioManager.Sfx("word_throw");
            thoughtHero.Squash(1.15f, 0.9f);
            realHero.Squash(1.05f, 0.95f); // o eu real só levanta um bocadinho a voz
        }
    }

    private Vector3 AimPoint()
    {
        var m = Controls.MouseScreen();
        var w = split.Thought.Cam.ScreenToWorldPoint(new Vector3(m.x, m.y, 10));
        w.z = 0;
        return w;
    }

    private void UpdateBoss(float dt)
    {
        // Anda para a frente e para trás devagar, a abanar a tesoura.
        bossRoot.localPosition = new Vector3(BossX + Mathf.Sin(Time.time * 1.3f) * 0.6f, Floor, 0);
        bool angry = bossHp < bossMaxHp * 0.5f;
        attackTimer -= dt;
        if (attackTimer > 0) return;
        attackTimer = angry ? attackEveryAngry : attackEvery;
        boss.Squash(1.2f, 0.85f);
        AudioManager.Sfx("crumb_spit", 0.6f, 1.4f);
        var mouth = bossRoot.position + new Vector3(-1f, 0, 0);
        int pattern = Random.Range(0, angry ? 3 : 2);
        if (pattern == 0) // baixa: salta-lhe por cima
            bossWords.Add(MakeWord(BossLine(), new Vector3(mouth.x, thoughtRoot.position.y + Floor + 0.45f, 0), Vector2.left * bossWordSpeed, LowColor, true));
        else if (pattern == 1) // alta: fica no chão
            bossWords.Add(MakeWord(BossLine(), new Vector3(mouth.x, thoughtRoot.position.y + Floor + 2.45f, 0), Vector2.left * bossWordSpeed, HighColor, false));
        else // chuva de palavras curtas em colunas, com uma coluna livre para onde fugir
        {
            int safe = Random.Range(0, RainSlots);
            float step = (ArenaMax - ArenaMin) / (RainSlots - 1);
            for (int i = 0; i < RainSlots; i++)
            {
                if (i == safe) continue;
                float wx = ArenaMin + i * step;
                bossWords.Add(MakeWord(Loc.T("salon.rain" + Random.Range(1, 4)), new Vector3(thoughtRoot.position.x + wx, thoughtRoot.position.y + 10.5f, 0), Vector2.down * rainSpeed, RainColor, false));
            }
        }
    }

    // Caixa que magoa: o centro da palavra, não o texto todo.
    private static Bounds HitBox(Word w)
    {
        var s = w.mr.bounds.size;
        return new Bounds(w.mr.bounds.center, new Vector3(Mathf.Min(s.x, HitW), Mathf.Min(s.y, HitH), 1f));
    }

    private static string BossLine() => Loc.T("salon.bw" + Random.Range(1, 7));

    private void UpdateWords(float dt)
    {
        var heroBox = thoughtHero.Renderer.bounds;
        heroBox.Expand(new Vector3(-0.5f, -0.3f, 0));
        var bossBox = boss.Renderer.bounds;
        bossBox.Expand(new Vector3(-0.8f, -0.4f, 0));

        for (int i = heroWords.Count - 1; i >= 0; i--)
        {
            var w = heroWords[i];
            Move(w, dt);
            bool dead = w.life <= 0;
            // O cabeleireiro defende-se: palavra contra palavra, anulam-se.
            for (int j = bossWords.Count - 1; j >= 0 && !dead; j--)
            {
                if (!w.mr.bounds.Intersects(bossWords[j].mr.bounds)) continue;
                Fx.Burst("star", w.t.position, 5, Color.white, 4f, 0f, 0.3f);
                AudioManager.Sfx("word_block");
                Kill(bossWords, j);
                dead = true;
            }
            if (!dead && w.mr.bounds.Intersects(bossBox))
            {
                dead = true;
                HitBoss(w.t.position);
            }
            if (dead) Kill(heroWords, i);
        }

        for (int i = bossWords.Count - 1; i >= 0; i--)
        {
            var w = bossWords[i];
            Move(w, dt);
            bool dead = w.life <= 0 || w.t.position.y < thoughtRoot.position.y + Floor - 0.3f;
            if (!dead && invuln <= 0 && HitBox(w).Intersects(heroBox))
            {
                dead = true;
                HitHero();
            }
            if (dead) Kill(bossWords, i);
        }
    }

    private void HitBoss(Vector3 at)
    {
        bossHp = Mathf.Max(0, bossHp - heroDamage);
        UpdateBars();
        AudioManager.Sfx("word_hit");
        boss.Squash(0.8f, 1.15f);
        StartCoroutine(Flash(boss.Renderer, new Color(1f, 0.5f, 0.5f), 0.12f));
        split.Thought.Shake(0.15f, 0.12f);
        Fx.Burst("star", at, 6, new Color(1f, 0.95f, 0.4f), 5f, 4f, 0.4f);
        realBarber.Squash(0.95f, 1.05f);
        if (bossHp <= 0) Won = true;
    }

    private void HitHero()
    {
        heroHp = Mathf.Max(0, heroHp - bossDamage);
        UpdateBars();
        invuln = invulnTime;
        thoughtHero.Set(CharacterView.Pose.Trip);
        Damage(thoughtHero, split.Thought);
        StartCoroutine(Flash(realHero.Renderer, new Color(1f, 0.35f, 0.35f), 0.15f)); // o real cora em pequeno
        if (heroHp <= 0) Fail();
    }

    // Dano: o corpo fica todo vermelho por um instante e faz um som curto.
    private void Damage(CharacterView who, SplitCamera cam)
    {
        AudioManager.Sfx("damage");
        who.Squash(1.25f, 0.8f);
        cam.Shake(0.2f, 0.15f);
        StartCoroutine(Flash(who.Renderer, new Color(1f, 0.2f, 0.2f), 0.15f));
    }

    private static IEnumerator Flash(SpriteRenderer r, Color c, float seconds)
    {
        r.color = c;
        yield return new WaitForSeconds(seconds);
        if (r) r.color = Color.white;
    }

    private static void Move(Word w, float dt)
    {
        w.t.position += (Vector3)(w.v * dt);
        w.life -= dt;
    }

    private static void Kill(List<Word> list, int i)
    {
        Destroy(list[i].t.gameObject);
        list.RemoveAt(i);
    }

    // Palavra no mundo: texto maior com contorno escuro à volta (lê-se sobre qualquer fundo).
    private Word MakeWord(string text, Vector3 pos, Vector2 v, Color c, bool low)
    {
        var go = new GameObject("Word");
        go.transform.position = pos;
        var mr = Label(go.transform, text, c, 40, Vector3.zero, WordSize);
        const float o = 0.06f;
        foreach (var d in new[] { new Vector3(o, 0), new Vector3(-o, 0), new Vector3(0, o), new Vector3(0, -o), new Vector3(o, -o) })
            Label(go.transform, text, UIKit.Ink, 39, d, WordSize);
        return new Word { t = go.transform, mr = mr, v = v, life = 3f, low = low };
    }

    internal static MeshRenderer Label(Transform parent, string text, Color c, int order, Vector3 offset, float size = 0.09f)
    {
        var go = new GameObject("Text");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = offset;
        var tm = go.AddComponent<TextMesh>();
        tm.font = GameAssets.UIFont;
        tm.text = text;
        tm.fontSize = 48;
        tm.characterSize = size;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.color = c;
        var mr = go.GetComponent<MeshRenderer>();
        mr.sharedMaterial = tm.font.material;
        mr.sortingOrder = order;
        return mr;
    }

    // Barra de vida simples: fundo escuro + enchimento que encolhe a partir da esquerda.
    private Transform Bar(Vector3 pos, float width, Color color, out TextMesh label)
    {
        var white = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0f, 0.5f), 4);
        var bg = new GameObject("Bar").AddComponent<SpriteRenderer>();
        bg.transform.SetParent(thoughtRoot, false);
        bg.transform.localPosition = pos;
        bg.transform.localScale = new Vector3(width, 0.35f, 1);
        bg.sprite = white;
        bg.color = UIKit.Ink;
        bg.sortingOrder = 60;
        var fill = new GameObject("Fill").AddComponent<SpriteRenderer>();
        fill.transform.SetParent(thoughtRoot, false);
        fill.transform.localPosition = pos + new Vector3(0.05f, 0, 0);
        fill.sprite = white;
        fill.color = color;
        fill.sortingOrder = 61;
        var lr = Label(thoughtRoot, "", Color.white, 62, pos + new Vector3(width / 2f, 0.5f, 0), 0.07f);
        label = lr.GetComponent<TextMesh>();
        fill.transform.localScale = new Vector3(width - 0.1f, 0.25f, 1);
        return fill.transform;
    }

    private void UpdateBars()
    {
        heroFill.localScale = new Vector3(3.7f * heroHp / heroMaxHp, 0.25f, 1);
        bossFill.localScale = new Vector3(3.7f * bossHp / bossMaxHp, 0.25f, 1);
        heroHpText.text = $"{Loc.T("salon.you")} {Mathf.CeilToInt(heroHp)}";
        bossHpText.text = $"{Loc.T("salon.boss")} {Mathf.CeilToInt(bossHp)}";
    }

    // O cliente levanta-se da cadeira e sai pela porta enquanto o herói espera.
    private IEnumerator CustomerLeaves()
    {
        customer.Set(CharacterView.Pose.Walk);
        yield return WalkTo(customer, 0.5f, 4f);
        Destroy(customer.gameObject);
    }

    private void SitDown(CharacterView who)
    {
        who.Set(CharacterView.Pose.Sit);
        who.transform.localPosition = new Vector3(who.transform.localPosition.x, SitY, 0);
    }

    private IEnumerator WalkTo(CharacterView who, float targetX, float speed)
    {
        var p = who.transform.localPosition;
        p.y = Floor; // quem estava sentado levanta-se
        who.FaceRight(targetX > p.x);
        while (Mathf.Abs(p.x - targetX) > 0.01f)
        {
            p.x = Mathf.MoveTowards(p.x, targetX, speed * Time.deltaTime);
            who.transform.localPosition = p;
            yield return null;
        }
    }

    protected override IEnumerator Victory()
    {
        foreach (var w in heroWords) Destroy(w.t.gameObject);
        foreach (var w in bossWords) Destroy(w.t.gameObject);
        heroWords.Clear();
        bossWords.Clear();
        thoughtHero.Renderer.enabled = true;
        thoughtHero.Set(CharacterView.Pose.Jump);
        boss.Set(CharacterView.Pose.Trip);
        boss.Squash(1.4f, 0.6f);
        AudioManager.Sfx("cash");
        var line = MakeWord(Loc.T("salon.give"), bossRoot.position + Vector3.up * 4f, Vector2.zero, Color.white, false);
        for (int i = 0; i < 6; i++)
        {
            Fx.Burst("refund_money", bossRoot.position + Vector3.up * 2f, 2, Color.white, 6f, 6f, 1f, Vector2.left, 70f);
            yield return new WaitForSeconds(0.15f);
        }
        Fx.Confetti(thoughtHero.transform.position + Vector3.up * 2f, 30);
        yield return new WaitForSeconds(0.8f);
        Destroy(line.t.gameObject);
    }

    protected override IEnumerator Ending()
    {
        // Recebe o dinheiro... mas sai triste, com o cabelo na mesma.
        var up = realHero.transform.localPosition;
        realHero.transform.localPosition = new Vector3(up.x, Floor, 0);
        realHero.Set(CharacterView.Pose.Idle);
        yield return story.Say(Loc.T("salon.paid"));
        AudioManager.Sfx("cash");
        // Notas debaixo do braço: atrás do corpo (ordem 4 < 5), à altura do sovaco, a sair à frente e atrás do tronco.
        var money = Fx.Spawn("refund_money", realHero.transform, new Vector3(0f, 0.5f, 0), 4, 12, 8);
        money.transform.localScale = Vector3.one * 1.3f;
        money.transform.localEulerAngles = new Vector3(0, 0, -8f);
        yield return new WaitForSeconds(0.4f);
        realHero.Set(CharacterView.Pose.Blush);
        yield return new WaitForSeconds(0.3f);
        realHero.FaceRight(false);
        StartCoroutine(story.Caption(Loc.T("salon.sad"), 1.6f));

        // O jogador leva-o até à porta. No cabide há um boné: E para o pôr e esconder o cabelo.
        var prompt = MakeWord("E", Vector3.zero, Vector2.zero, Color.white, false).t;
        prompt.SetParent(realRoot, false);
        exiting = true;
        var p = realHero.transform.localPosition;
        while (p.x > DoorX)
        {
            float input = Controls.Horizontal();
            p.x = Mathf.Clamp(p.x + input * ExitSpeed * Time.deltaTime, DoorX, ChairX + 1f);
            realHero.transform.localPosition = p;
            if (Mathf.Abs(input) > 0.1f) realHero.FaceRight(input > 0);
            realHero.Set(Mathf.Abs(input) > 0.1f ? CharacterView.Pose.Walk : CharacterView.Pose.Blush);
            // As notas inclinam para o lado contrário ao que ele olha (debaixo do braço).
            money.transform.localEulerAngles = new Vector3(0, 0, realHero.Renderer.flipX ? 8f : -8f);
            if (heroCap) heroCap.flipX = realHero.Renderer.flipX;

            bool near = !hasCap && Mathf.Abs(p.x - RackX) < RackReach;
            prompt.gameObject.SetActive(near);
            if (near)
            {
                prompt.localPosition = new Vector3(RackX, Floor + 3.1f + Mathf.Sin(Time.time * 6f) * 0.12f, 0);
                if (Controls.InteractPressed()) TakeCap();
            }
            yield return null;
        }
        exiting = false;
        Destroy(prompt.gameObject);
        AudioManager.Sfx("click");
        realHero.Renderer.enabled = false; // sai pela porta
        money.enabled = false; // o dinheiro vai com ele
        if (heroCap) heroCap.enabled = false;
    }

    // Tira o boné do cabide e põe-no na cabeça: o corte fica escondido.
    private void TakeCap()
    {
        hasCap = true;
        Destroy(rackCap.gameObject);
        heroCap = Fx.Spawn("cap", realHero.transform, new Vector3(0, CapY, 0), 6, 14, 8);
        heroCap.flipX = realHero.Renderer.flipX;
        realHero.Squash(1.2f, 0.85f);
        AudioManager.Sfx("land", 0.8f);
        Fx.Burst("star", realHero.transform.position + Vector3.up * 2.2f, 5, new Color(1f, 0.95f, 0.4f), 4f, 3f, 0.5f);
        StartCoroutine(story.Caption(Loc.T("salon.cap"), 1.6f));
    }

    protected override string[] ReportLines() => new[]
    {
        Loc.T("salon.r1", Loc.T("salon." + cut)), Loc.T("salon.r2", Mathf.CeilToInt(heroHp)), Loc.T("salon.r3"),
        Loc.T(hasCap ? "salon.r4cap" : "salon.r4"),
    };
}
