using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Fase 4: o Parque. A correr no parque, salta para uma poça de lama e fica todo sujo.
// No pensamento (metade de BAIXO do ecrã), toda a gente o persegue e o parque vira maratona:
// corre sozinho, salta (Espaço), desliza (S) e faz sprint (Shift) até chegar ao carro.
// A lógica da corrida está no ParkRun; aqui monta-se o mundo, lêem-se os controlos e desenha-se.
public class ParkPhase : PhaseBase
{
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

    private CharacterView realHero;
    private readonly List<(CharacterView view, float x, float dir, float speed)> walkers = new();
    private bool muddyFace;

    protected override void Build()
    {
        // --- Real: parque calmo, uma poça, pessoas a passear, o carro ao fundo.
        for (int i = 0; i < 2; i++)
            Fx.Spawn("park_real", realRoot, new Vector3(20 * i, 0, 0), -100, 320, 180, true);
        Fx.Spawn("mud_puddle", realRoot, new Vector3(PuddleX, Floor - 0.05f, 0), -20, 32, 6);
        Fx.Spawn("car", realRoot, new Vector3(CarX, Floor, 0), -10, 64, 32);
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
        split.Real.MinX = 0; split.Real.MaxX = RealWidth; split.Real.TargetX = 10;
        split.Real.ViewOffset = 1f;

        BuildThought();
    }

    // Pensamento: o parque-maratona (a corrida vem na tarefa seguinte).
    private void BuildThought()
    {
        for (int i = -1; i < 3; i++)
            Fx.Spawn("park_thought", thoughtRoot, new Vector3(20 * i, 0, 0), -100, 320, 180, true);
        split.Thought.MinX = -20; split.Thought.MaxX = 60; split.Thought.TargetX = 10;
        split.Thought.ViewOffset = 0f; // mostra o chão da pista (a dica fica por baixo, na terra)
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
        var mud = new Color(0.45f, 0.3f, 0.18f);
        Fx.Burst("dust", realHero.transform.position + Vector3.up * 0.3f, 16, mud, 5f, 14f, 0.6f, Vector2.up, 140f);
        muddyFace = true;
        StartCoroutine(RedFace());
        yield return story.Caption(Loc.T("park.splash"), 0.7f);
        // Quem passa olha um instante.
        foreach (var w in walkers) w.view.FaceRight(w.view.transform.localPosition.x < PuddleX);
        Fx.Burst("sweat", realHero.transform.position + new Vector3(0.3f, 2f, 0), 3, Color.white, 2.5f, 6f, 0.5f);
        yield return new WaitForSeconds(0.8f);
        foreach (var w in walkers) w.view.FaceRight(w.dir > 0);
    }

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

    // Pessoas a passear no real (sempre calmas: ninguém persegue ninguém).
    private void Update()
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

    protected override void StartMinigame()
    {
        muddyFace = false;
        realHero.Set(CharacterView.Pose.Walk);
    }

    protected override IEnumerator Victory() { yield break; }
    protected override IEnumerator Ending() { yield break; }
    protected override string[] ReportLines() => new string[0];
}
