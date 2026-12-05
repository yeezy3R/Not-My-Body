using System.Collections;
using UnityEngine;

// Divide o ecrã entre o mundo real e o mundo do pensamento, com duas câmaras e viewports.
// Os dois mundos vivem na mesma cena, afastados em Y. O tamanho do píxel fica sempre igual:
// a câmara de uma metade mostra metade da altura, presa ao chão.
public class SplitScreen : MonoBehaviour
{
    public enum Mode { TopBottom, LeftRight, ThoughtLeft } // ThoughtLeft: pensamento à esquerda, real à direita

    public const float FullHeight = 11.25f; // 180 px a 16 PPU

    public SplitCamera Real { get; private set; }
    public SplitCamera Thought { get; private set; }
    public Mode CurrentMode { get; private set; }
    public float T { get; private set; } // 0 = só o real, 1 = dividido
    // Parte do ecrã que o pensamento ocupa quando dividido (0.5 = ao meio; a Padaria usa 0.7).
    public float ThoughtShare = 0.5f;

    public static SplitScreen Create(Mode mode, Color realClear, Color thoughtClear)
    {
        var go = new GameObject("SplitScreen");
        var s = go.AddComponent<SplitScreen>();
        s.CurrentMode = mode;
        s.Real = SplitCamera.Create("Real Camera", go.transform, realClear, -1);
        s.Thought = SplitCamera.Create("Thought Camera", go.transform, thoughtClear, 0);
        s.Real.gameObject.AddComponent<AudioListener>();
        s.Apply();
        return s;
    }

    public IEnumerator Animate(float to, float duration)
    {
        float from = T;
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            // Ease com ressalto ligeiro: o ecrã "parte-se" com energia.
            float k = t / duration;
            float e = 1f + 2.2f * Mathf.Pow(k - 1f, 3) + 1.2f * Mathf.Pow(k - 1f, 2);
            T = Mathf.LerpUnclamped(from, to, e);
            Apply();
            yield return null;
        }
        T = to;
        Apply();
    }

    public void SetT(float t) { T = t; Apply(); }

    private void Apply()
    {
        float h = ThoughtShare * Mathf.Clamp(T, 0f, 1.1f);
        if (CurrentMode == Mode.TopBottom)
        {
            Real.Cam.rect = new Rect(0, 0, 1, 1 - h);
            Thought.Cam.rect = new Rect(0, 1 - h, 1, h);
        }
        else if (CurrentMode == Mode.LeftRight)
        {
            Real.Cam.rect = new Rect(0, 0, 1 - h, 1);
            Thought.Cam.rect = new Rect(1 - h, 0, h, 1);
        }
        else
        {
            Real.Cam.rect = new Rect(h, 0, 1 - h, 1);
            Thought.Cam.rect = new Rect(0, 0, h, 1);
        }
        Thought.Cam.enabled = h > 0.001f;
    }

    // Posição no ecrã (0..1) da linha que separa as metades.
    public float Seam => CurrentMode == Mode.ThoughtLeft ? ThoughtShare * T : 1f - ThoughtShare * T;

    // Centro horizontal (0..1) da metade do pensamento, para pôr lá as dicas.
    public float ThoughtCenterX => CurrentMode switch
    {
        Mode.LeftRight => (1f + Seam) * 0.5f,
        Mode.ThoughtLeft => Seam * 0.5f,
        _ => 0.5f,
    };
}

// Câmara presa ao chão de um mundo que segue um alvo em X dentro dos limites.
public class SplitCamera : MonoBehaviour
{
    public Camera Cam { get; private set; }
    public float MinX = 0f, MaxX = 20f, BottomY = 0f;
    public float TargetX = 10f;
    public float Follow = 6f;
    public bool Rotated;
    public bool FullHeightAlways; // esquerda/direita: cada metade mostra a altura toda
    [Tooltip("Quando a metade é baixa, sobe a vista isto (mostra menos chão e mais cenário).")]
    public float ViewOffset;

    private float x;
    private Vector3 shake;
    private float shakeTime, shakeStrength;

    public static SplitCamera Create(string name, Transform parent, Color clear, int depth)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var c = go.AddComponent<Camera>();
        c.orthographic = true;
        c.clearFlags = CameraClearFlags.SolidColor;
        c.backgroundColor = clear;
        c.depth = depth;
        c.nearClipPlane = -50;
        c.farClipPlane = 50;
        var s = go.AddComponent<SplitCamera>();
        s.Cam = c;
        return s;
    }

    public void Snap() => x = TargetX;

    public void Shake(float time, float strength)
    {
        shakeTime = time;
        shakeStrength = strength;
    }

    private void LateUpdate()
    {
        float h = FullHeightAlways ? 1f : Cam.rect.height;
        if (Cam.rect.height <= 0.001f) return;
        float size = Mathf.Max(0.5f, SplitScreen.FullHeight * 0.5f * h);
        // Ecrã cheio: nunca mostrar mais largura do que o cenário tem (senão aparecem barras pretas dos lados).
        size = Mathf.Min(size, (MaxX - MinX) * 0.5f / Mathf.Max(0.01f, Cam.aspect));
        Cam.orthographicSize = size;
        float half = size * Cam.aspect;
        x = Mathf.Lerp(x, TargetX, 1f - Mathf.Exp(-Follow * Time.deltaTime));
        float cx = MaxX - MinX < half * 2 ? (MinX + MaxX) * 0.5f : Mathf.Clamp(x, MinX + half, MaxX - half);

        if (shakeTime > 0)
        {
            shakeTime -= Time.unscaledDeltaTime;
            shake = (Vector3)(Random.insideUnitCircle * shakeStrength * Mathf.Clamp01(shakeTime * 4f));
        }
        else shake = Vector3.zero;

        // Arredonda ao píxel da arte para não tremeluzir.
        float crop = SplitScreen.FullHeight - 2f * size;
        float offset = Mathf.Min(Mathf.Max(ViewOffset, crop * 0.5f), crop); // corte repartido entre cima e baixo
        var p = new Vector3(cx, BottomY + offset + size, -10) + shake;
        p.x = Mathf.Round(p.x * 16f) / 16f;
        p.y = Mathf.Round(p.y * 16f) / 16f;
        transform.position = p;
        transform.rotation = Rotated ? Quaternion.Euler(0, 0, 180) : Quaternion.identity;
    }
}
