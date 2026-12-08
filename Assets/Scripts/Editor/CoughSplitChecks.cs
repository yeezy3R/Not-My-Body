using System;
using UnityEditor;
using UnityEngine;

// Testes do corte da gravação de tosse em tosses soltas (CoughSplit), sem cena.
// Correm pelo menu e também sozinhos depois de cada compilação; o resultado fica no log:
// "[Tosse] Testes: N/N OK" ou "[Tosse] FALHOU: <nome> (<motivo>)".
public static class CoughSplitChecks
{
    private const int Rate = 8000;

    [InitializeOnLoadMethod]
    private static void AfterCompile() => EditorApplication.delayCall += RunAll;

    [MenuItem("Tools/Not My Body/Test: Tosse (corte do som)")]
    public static void RunAll()
    {
        var tests = new (string name, Action run)[]
        {
            (nameof(TwoBursts_TwoSegments), TwoBursts_TwoSegments),
            (nameof(ShortGap_Merges), ShortGap_Merges),
            (nameof(Silence_NoSegments), Silence_NoSegments),
            (nameof(TinyBlip_Dropped), TinyBlip_Dropped),
            (nameof(LongFit_SplitsAtDip), LongFit_SplitsAtDip),
        };
        int ok = 0;
        foreach (var (name, run) in tests)
        {
            try { run(); ok++; }
            catch (Exception e) { Debug.LogError($"[Tosse] FALHOU: {name} ({e.Message})"); }
        }
        var line = $"[Tosse] Testes: {ok}/{tests.Length} {(ok == tests.Length ? "OK" : "COM FALHAS")}";
        if (ok == tests.Length) Debug.Log(line); else Debug.LogError(line);
    }

    // Gravação de teste: pedaços de silêncio (amp 0) e de ruído (amp > 0), cada um com a sua duração.
    private static float[] Sound(params (float seconds, float amp)[] parts)
    {
        int n = 0;
        foreach (var p in parts) n += (int)(p.seconds * Rate);
        var s = new float[n];
        var rnd = new System.Random(3);
        int i = 0;
        foreach (var p in parts)
            for (int k = 0; k < (int)(p.seconds * Rate); k++, i++)
                s[i] = p.amp * (float)(rnd.NextDouble() * 2 - 1);
        return s;
    }

    private static void Check(bool ok, string why) { if (!ok) throw new Exception(why); }

    private static void TwoBursts_TwoSegments()
    {
        var s = Sound((0.3f, 0f), (0.2f, 0.8f), (0.3f, 0f), (0.25f, 0.5f), (0.2f, 0f));
        var seg = CoughSplit.Segments(s, Rate);
        Check(seg.Count == 2, $"esperava 2 tosses, deu {seg.Count}");
        Check(Math.Abs(seg[0].start / (float)Rate - 0.3f) < 0.04f, $"1.ª começa em {seg[0].start / (float)Rate:0.00}s");
        Check(Math.Abs(seg[1].start / (float)Rate - 0.8f) < 0.04f, $"2.ª começa em {seg[1].start / (float)Rate:0.00}s");
        Check(Math.Abs(seg[0].length / (float)Rate - 0.2f) < 0.08f, $"1.ª dura {seg[0].length / (float)Rate:0.00}s");
        Check(seg[0].peak > seg[1].peak, "a 1.ª devia ser mais forte");
        Check(seg[1].start + seg[1].length <= s.Length, "passa do fim do som");
    }

    private static void ShortGap_Merges()
    {
        var s = Sound((0.2f, 0f), (0.15f, 0.7f), (0.03f, 0f), (0.15f, 0.7f), (0.2f, 0f));
        Check(CoughSplit.Segments(s, Rate).Count == 1, "uma pausa de 30 ms não separa tosses");
    }

    private static void Silence_NoSegments()
    {
        Check(CoughSplit.Segments(new float[Rate], Rate).Count == 0, "silêncio não tem tosses");
    }

    private static void TinyBlip_Dropped()
    {
        var s = Sound((0.3f, 0f), (0.01f, 0.9f), (0.3f, 0f));
        Check(CoughSplit.Segments(s, Rate).Count == 0, "um estalo de 10 ms não é uma tosse");
    }

    // Tosses seguidas sem pausa verdadeira: corta no sítio mais baixo, para nenhuma ficar comprida demais.
    private static void LongFit_SplitsAtDip()
    {
        var s = Sound((0.2f, 0f), (0.5f, 0.8f), (0.06f, 0.25f), (0.5f, 0.8f), (0.2f, 0f));
        var seg = CoughSplit.Segments(s, Rate);
        Check(seg.Count == 2, $"esperava 2 tosses, deu {seg.Count}");
        float cut = (seg[0].start + seg[0].length) / (float)Rate;
        Check(cut > 0.66f && cut < 0.8f, $"corte em {cut:0.00}s, devia ser na descida (~0.73s)");
        Check(seg[1].start >= seg[0].start + seg[0].length - Rate / 50, "as tosses sobrepõem-se demais");
    }
}
