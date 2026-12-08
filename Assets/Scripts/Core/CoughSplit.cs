using System;
using System.Collections.Generic;

// Corta uma gravação com várias tosses seguidas em tosses soltas, pelas pausas entre elas.
// Se várias vierem coladas, corta no ponto mais baixo do som, para nenhuma ficar comprida demais.
// Só mexe em números (amostras mono), para se poder testar sem o Unity.
public static class CoughSplit
{
    public struct Segment
    {
        public int start, length; // em amostras
        public float peak;        // amplitude máxima (0..1)
    }

    private const float Window = 0.01f;     // envelope em janelas de 10 ms
    private const float Threshold = 0.12f;  // abaixo disto (em fração do pico) é pausa
    private const float MinGap = 0.06f;     // pausas mais curtas não separam tosses
    private const float MinLength = 0.06f;  // mais curto do que isto é um estalo, não uma tosse
    private const float MaxLength = 0.8f;   // mais comprido do que isto: são várias tosses coladas
    private const float PadBefore = 0.015f, PadAfter = 0.04f;

    public static List<Segment> Segments(float[] mono, int rate)
    {
        var result = new List<Segment>();
        int win = Math.Max(1, (int)(rate * Window));
        int n = mono.Length / win;
        if (n == 0) return result;
        var env = new float[n];
        float peak = 0f;
        for (int w = 0; w < n; w++)
        {
            float m = 0f;
            for (int i = w * win; i < (w + 1) * win; i++) m = Math.Max(m, Math.Abs(mono[i]));
            env[w] = m;
            peak = Math.Max(peak, m);
        }
        if (peak < 0.01f) return result;

        // Janelas com som, juntando as que têm pausas curtas pelo meio.
        var runs = new List<(int a, int b)>(); // [a, b) em janelas
        float thr = peak * Threshold;
        int gapWin = (int)Math.Ceiling(MinGap / Window);
        int start = -1, lastLoud = -1;
        for (int w = 0; w < n; w++)
        {
            if (env[w] <= thr) continue;
            if (start >= 0 && w - lastLoud - 1 >= gapWin) { runs.Add((start, lastLoud + 1)); start = -1; }
            if (start < 0) start = w;
            lastLoud = w;
        }
        if (start >= 0) runs.Add((start, lastLoud + 1));

        // Tosses coladas: parte no ponto mais baixo do meio, até todas caberem no comprimento máximo.
        int maxWin = (int)(MaxLength / Window), minWin = (int)Math.Ceiling(MinLength / Window);
        var pieces = new List<(int a, int b)>();
        var todo = new Stack<(int a, int b)>(runs.Count);
        for (int r = runs.Count - 1; r >= 0; r--) todo.Push(runs[r]);
        while (todo.Count > 0)
        {
            var (a, b) = todo.Pop();
            if (b - a <= maxWin) { pieces.Add((a, b)); continue; }
            int lo = a + (b - a) / 5, hi = b - (b - a) / 5, cut = lo;
            for (int w = lo; w < hi; w++) if (Smooth(env, w) < Smooth(env, cut)) cut = w;
            todo.Push((cut, b));
            todo.Push((a, cut));
        }

        int before = (int)(PadBefore * rate), after = (int)(PadAfter * rate);
        for (int k = 0; k < pieces.Count; k++)
        {
            var (a, b) = pieces[k];
            if (b - a < minWin) continue;
            bool glued = k + 1 < pieces.Count && pieces[k + 1].a == b; // a seguinte começa logo aqui: sem folga no fim
            int s0 = Math.Max(0, a * win - before);
            int s1 = Math.Min(mono.Length, b * win + (glued ? 0 : after));
            float p = 0f;
            for (int w = a; w < b; w++) p = Math.Max(p, env[w]);
            result.Add(new Segment { start = s0, length = s1 - s0, peak = p });
        }
        return result;
    }

    private static float Smooth(float[] env, int w)
    {
        float s = 0f; int c = 0;
        for (int i = Math.Max(0, w - 2); i <= Math.Min(env.Length - 1, w + 2); i++) { s += env[i]; c++; }
        return s / c;
    }
}
