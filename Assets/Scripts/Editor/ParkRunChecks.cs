using System;
using UnityEditor;
using UnityEngine;

// Testes da lógica da corrida do Parque (ParkRun), sem cena.
// Correm pelo menu e também sozinhos depois de cada compilação; o resultado fica no log:
// "[Park] Testes: N/N OK" ou "[Park] FALHOU: <nome> (<motivo>)".
public static class ParkRunChecks
{
    private const float Dt = 0.02f;

    [InitializeOnLoadMethod]
    private static void AfterCompile() => EditorApplication.delayCall += RunAll;

    [MenuItem("Tools/Not My Body/Test: Parque (lógica)")]
    public static void RunAll()
    {
        var tests = new (string name, Action run)[]
        {
            (nameof(BaseSpeedKeepsGap), BaseSpeedKeepsGap),
            (nameof(SprintDrainsAndGains), SprintDrainsAndGains),
            (nameof(StaminaLocksAtZero), StaminaLocksAtZero),
            (nameof(TripCostsGap), TripCostsGap),
            (nameof(ShameFollowsGap), ShameFollowsGap),
            (nameof(SlideLastsAndBlocksJump), SlideLastsAndBlocksJump),
            (nameof(SlideAndJumpSameFrame), SlideAndJumpSameFrame),
            (nameof(AirSlideFastFalls), AirSlideFastFalls),
            (nameof(HitsRules), HitsRules),
            (nameof(Crossed_BigStep), Crossed_BigStep),
            (nameof(CrowdFront_StaysOnScreen), CrowdFront_StaysOnScreen),
            (nameof(BirdSwoop_LowAtHero), BirdSwoop_LowAtHero),
        };
        int ok = 0;
        foreach (var (name, run) in tests)
        {
            try { run(); ok++; }
            catch (Exception e) { Debug.LogError($"[Park] FALHOU: {name} ({e.Message})"); }
        }
        var line = $"[Park] Testes: {ok}/{tests.Length} {(ok == tests.Length ? "OK" : "COM FALHAS")}";
        if (ok == tests.Length) Debug.Log(line); else Debug.LogError(line);
    }

    private static ParkRun New() => new(new ParkRun.Settings());

    private static void Run(ParkRun r, float seconds, bool sprint = false)
    {
        for (float t = 0; t < seconds - 1e-4f; t += Dt) r.Step(Dt, sprint);
    }

    private static void Check(bool ok, string what)
    {
        if (!ok) throw new Exception(what);
    }

    private static bool Near(float a, float b, float tol) => Mathf.Abs(a - b) <= tol;

    private static void BaseSpeedKeepsGap()
    {
        var r = New();
        Run(r, 10f);
        Check(Near(r.Gap, 8f, 0.01f), $"Gap {r.Gap} != 8");
        Check(Near(r.D, 65f, 0.1f), $"D {r.D} != 65");
    }

    private static void SprintDrainsAndGains()
    {
        var r = New();
        Run(r, 1f, true);
        Check(Near(r.Stamina, 0.5f, 0.02f), $"Stamina {r.Stamina} != 0.5");
        Check(Near(r.Gap, 9f, 0.01f), $"Gap {r.Gap} != 9 (limite maxGap)");
    }

    private static void StaminaLocksAtZero()
    {
        var r = New();
        Run(r, 2.1f, true);
        Check(r.SprintLocked, "não ficou preso a 0");
        Check(Near(r.Speed, 6.5f, 0.001f), $"Speed {r.Speed} != base");
        Run(r, 1.0f);
        Check(Near(r.Stamina, 0.25f, 0.02f), $"Stamina {r.Stamina} != 0.25");
        Check(r.SprintLocked, "soltou antes de 0.3");
        Run(r, 0.3f);
        Check(!r.SprintLocked, "não soltou depois de 0.3");
    }

    private static void TripCostsGap()
    {
        var r = New();
        Check(r.Trip(), "Trip() devolveu false");
        Check(r.Stunned, "não ficou atordoado");
        Check(!r.Trip(), "segundo Trip() devia ser false");
        Run(r, 0.45f);
        float expected = 8f - 0.5f - (6.5f - 2f) * 0.45f;
        Check(Near(r.Gap, expected, 0.05f), $"Gap {r.Gap} != {expected}");
        Check(!r.Stunned, "continua atordoado");
    }

    private static void ShameFollowsGap()
    {
        var r = New();
        Check(Near(r.Shame, 0f, 0.001f), $"Shame inicial {r.Shame} != 0");
        for (int i = 0; i < 50 && !r.Caught; i++)
        {
            r.Trip();
            Run(r, 0.5f);
        }
        Check(r.Caught, "nunca foi apanhado");
        Check(Near(r.Shame, 1f, 0.001f), $"Shame {r.Shame} != 1 ao ser apanhado");
    }

    private static void SlideLastsAndBlocksJump()
    {
        var r = New();
        Check(r.Slide(), "Slide() devolveu false");
        Check(r.Sliding, "não está a deslizar");
        Check(!r.Jump(), "saltou a deslizar");
        Check(!r.Slide(), "segundo Slide() devia ser false");
        Run(r, 0.56f);
        Check(!r.Sliding, "o slide não acabou");
    }

    private static void SlideAndJumpSameFrame()
    {
        var r = New();
        r.Slide();
        r.Jump();
        Check(r.Sliding, "não está a deslizar");
        Check(r.Y == 0f && r.Grounded, "saiu do chão");
    }

    private static void AirSlideFastFalls()
    {
        var r = New();
        Check(r.Jump(), "Jump() devolveu false");
        Run(r, 0.1f);
        r.Slide();
        Check(r.Vy < 0f, $"Vy {r.Vy} não é negativo");
        for (int i = 0; i < 200 && !r.Grounded; i++) r.Step(Dt, false);
        Check(r.Grounded, "não aterrou");
        Check(r.Sliding, "não desliza ao aterrar");
    }

    private static void HitsRules()
    {
        Check(ParkRun.Hits(ParkObstacle.Bench, 0.5f, false), "banco baixo devia bater");
        Check(!ParkRun.Hits(ParkObstacle.Bench, 1.2f, false), "banco saltado não devia bater");
        Check(ParkRun.Hits(ParkObstacle.Bird, 2f, false), "pássaro devia bater sem slide");
        Check(!ParkRun.Hits(ParkObstacle.Branch, 0f, true), "ramo não devia bater a deslizar");
    }

    private static void Crossed_BigStep()
    {
        Check(ParkRun.Crossed(9f, 12f, 10.5f, 0.4f), "salto grande devia contar");
        Check(!ParkRun.Crossed(9f, 9.5f, 10.5f, 0.4f), "ainda não chegou");
    }

    // Revisão final: com a multidão longe, a câmara deixava-a fora do ecrã; fica sempre na borda esquerda.
    private static void CrowdFront_StaysOnScreen()
    {
        Check(Near(ParkRun.CrowdFront(100f, 8f, 93f, 1.2f), 94.2f, 0.001f), "multidão longe devia ficar na borda");
        Check(Near(ParkRun.CrowdFront(100f, 3f, 93f, 1.2f), 97f, 0.001f), "multidão perto fica no sítio real");
    }

    // O pássaro desce do céu, passa à altura da cabeça junto ao herói e volta a subir depois de passar.
    private static void BirdSwoop_LowAtHero()
    {
        Check(ParkRun.BirdLift(20f, 2f, 12f, 5f) == 1f, "longe devia estar no céu");
        Check(ParkRun.BirdLift(12f, 2f, 12f, 5f) == 1f, "no início da descida ainda está no céu");
        float mid = ParkRun.BirdLift(7f, 2f, 12f, 5f);
        Check(mid > 0f && mid < 1f, $"a meio da descida devia estar entre o céu e o chão ({mid})");
        Check(ParkRun.BirdLift(2f, 2f, 12f, 5f) == 0f, "junto ao herói devia estar em baixo");
        Check(ParkRun.BirdLift(0f, 2f, 12f, 5f) == 0f, "ao passar devia estar em baixo");
        float up = ParkRun.BirdLift(-2.5f, 2f, 12f, 5f);
        Check(up > 0f && up < 1f, $"depois de passar devia estar a subir ({up})");
        Check(ParkRun.BirdLift(-5f, 2f, 12f, 5f) == 1f, "depois de subir volta ao céu");
    }
}
