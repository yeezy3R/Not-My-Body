using System.Collections.Generic;
using UnityEngine;

// Tosses soltas cortadas das gravações de tosse (cada uma pode ter várias tosses seguidas),
// da mais fraca à mais forte. O corte é feito uma vez, ao primeiro pedido (CoughSplit).
// Cada gravação é posta ao mesmo volume, e a força de cada tosse conta em relação à mais forte da sua gravação.
// Sem nenhuma gravação, Pick devolve null.
public static class CoughSounds
{
    private static readonly string[] Sources = { "cough_fit", "cough_short_a", "cough_short_b", "cough_short_c" };
    private const float TargetPeak = 0.9f;

    private static AudioClip[] pieces;
    private static bool tried;

    // strength 0 = tossezinha, 1 = a tosse mais forte (com um bocadinho de sorteio para não repetir sempre).
    public static AudioClip Pick(float strength)
    {
        var p = Pieces();
        if (p.Length == 0) return null;
        int spread = Mathf.Max(1, p.Length / 5);
        int i = Mathf.RoundToInt(Mathf.Clamp01(strength) * (p.Length - 1)) + Random.Range(-spread, spread + 1);
        return p[Mathf.Clamp(i, 0, p.Length - 1)];
    }

    public static AudioClip[] Pieces()
    {
        if (tried) return pieces;
        tried = true;
        var all = new List<(float force, AudioClip clip)>();
        foreach (var name in Sources) Cut(name, all);
        all.Sort((a, b) => a.force.CompareTo(b.force));
        pieces = all.ConvertAll(x => x.clip).ToArray();
        if (pieces.Length > 0) Debug.Log($"[Not My Body] Tosse: {pieces.Length} tosses cortadas de {Sources.Length} gravações.");
        return pieces;
    }

    private static void Cut(string name, List<(float force, AudioClip clip)> into)
    {
        var clip = GameAssets.Clip(name);
        if (clip == null) return;
        int ch = clip.channels;
        var data = new float[clip.samples * ch];
        // Só dá para ler as amostras se o som for descomprimido ao carregar (o normal no Unity).
        if (clip.loadType != AudioClipLoadType.DecompressOnLoad || !clip.GetData(data, 0)) return;
        var mono = new float[clip.samples];
        for (int i = 0; i < mono.Length; i++)
        {
            float s = 0f;
            for (int c = 0; c < ch; c++) s += data[i * ch + c];
            mono[i] = s / ch;
        }
        var seg = CoughSplit.Segments(mono, clip.frequency);
        float filePeak = 0f;
        foreach (var s in seg) filePeak = Mathf.Max(filePeak, s.peak);
        if (filePeak <= 0f) return;
        float gain = Mathf.Min(4f, TargetPeak / filePeak);
        for (int k = 0; k < seg.Count; k++)
        {
            var part = new float[seg[k].length * ch];
            System.Array.Copy(data, seg[k].start * ch, part, 0, part.Length);
            for (int i = 0; i < part.Length; i++) part[i] *= gain;
            var pc = AudioClip.Create($"{name}_{k}", seg[k].length, ch, clip.frequency, false);
            pc.SetData(part, 0);
            into.Add((seg[k].peak / filePeak, pc));
        }
    }
}
