using UnityEngine;
using UnityEngine.Rendering.Universal;

// Partículas simples feitas de sprites (pó, estrelas, confetes, gotas de suor) e utilitários de cena.
public class Fx : MonoBehaviour
{
    private Vector2 velocity;
    private float gravity, life, maxLife, spin;
    private SpriteRenderer sr;
    private Color baseColor;

    public static void Burst(string sprite, Vector3 pos, int count, Color color, float speed, float gravity = 10f, float life = 0.6f, Vector2? dir = null, float spread = 360f)
    {
        var s = GameAssets.Sprite(sprite, 3, 3, false);
        for (int i = 0; i < count; i++)
        {
            var go = new GameObject("fx");
            go.transform.position = pos;
            var p = go.AddComponent<Fx>();
            p.sr = go.AddComponent<SpriteRenderer>();
            p.sr.sprite = s;
            p.sr.sortingOrder = 50;
            p.baseColor = color;
            p.sr.color = color;
            float baseAngle = dir.HasValue ? Mathf.Atan2(dir.Value.y, dir.Value.x) * Mathf.Rad2Deg : 0f;
            float a = (baseAngle + Random.Range(-spread / 2f, spread / 2f)) * Mathf.Deg2Rad;
            p.velocity = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * speed * Random.Range(0.5f, 1.1f);
            p.gravity = gravity;
            p.maxLife = p.life = life * Random.Range(0.7f, 1.2f);
            p.spin = Random.Range(-360f, 360f);
        }
    }

    public static Color RandomConfetti() => Color.HSVToRGB(Random.value, 0.7f, 1f);

    public static void Confetti(Vector3 pos, int count)
    {
        for (int i = 0; i < count; i++)
            Burst("confetti", pos, 1, RandomConfetti(), 9f, 12f, 1.4f, Vector2.up, 120f);
    }

    private void Update()
    {
        life -= Time.deltaTime;
        if (life <= 0) { Destroy(gameObject); return; }
        velocity.y -= gravity * Time.deltaTime;
        transform.position += (Vector3)(velocity * Time.deltaTime);
        transform.Rotate(0, 0, spin * Time.deltaTime);
        var c = baseColor;
        c.a = Mathf.Clamp01(life / maxLife * 2f);
        sr.color = c;
    }

    // Sprite simples num mundo. Para fundos, alinha o canto inferior esquerdo com pos.
    public static SpriteRenderer Spawn(string name, Transform parent, Vector3 pos, int order, int w = 16, int h = 16, bool alignBottomLeft = false)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = GameAssets.Sprite(name, w, h);
        sr.sortingOrder = order;
        if (alignBottomLeft)
        {
            var b = sr.sprite.bounds;
            go.transform.localPosition = pos - new Vector3(b.min.x, b.min.y, 0);
        }
        return sr;
    }

    // Luz global para os sprites "Lit" do renderer 2D aparecerem com as cores certas.
    public static void EnsureGlobalLight()
    {
        if (FindAnyObjectByType<Light2D>() != null) return;
        var l = new GameObject("Global Light 2D").AddComponent<Light2D>();
        l.lightType = Light2D.LightType.Global;
        l.intensity = 1f;
        l.color = Color.white;
    }
}
