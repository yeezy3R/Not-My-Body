using UnityEngine;

// Desenha uma personagem chibi a partir da tira de 10 frames (24x32):
// 0-1 parado, 2-5 a andar, 6 salto, 7 tropeção, 8 sentado, 9 a corar.
// Figurantes têm mais 2: 10 sentado a olhar para trás, 11 sentado a olhar para a frente.
// Figurantes e doentes têm ainda 13 sentado zangado e 14 sentado a julgar (Sala de Espera, no pensamento).
// Também faz o "squash and stretch" para dar vida aos saltos e quedas.
public class CharacterView : MonoBehaviour
{
    public enum Pose { Idle, Walk, Jump, Trip, Sit, Blush, SitLookBack, SitLookForward, Slide, SitAngry, SitJudge }

    [SerializeField] private float idleFps = 3f;
    [SerializeField] private float walkFps = 10f;

    public SpriteRenderer Renderer { get; private set; }
    public Pose Current { get; private set; }

    private Sprite[] frames;
    private float timer;
    private Vector3 baseScale = Vector3.one;
    private Vector2 squash = Vector2.one;

    public static CharacterView Create(string sheet, Transform parent, Vector3 pos, int order = 10)
    {
        var go = new GameObject(sheet);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        var v = go.AddComponent<CharacterView>();
        v.Renderer = go.AddComponent<SpriteRenderer>();
        v.Renderer.sortingOrder = order;
        v.frames = GameAssets.Character(sheet);
        v.Renderer.sprite = v.frames[0];
        v.timer = Random.value * 2f; // figurantes não respiram todos ao mesmo tempo
        return v;
    }

    public void SetSheet(string sheet)
    {
        frames = GameAssets.Character(sheet);
        Renderer.sprite = Frame(0);
    }

    public void Set(Pose p)
    {
        if (p == Current) return;
        Current = p;
        timer = 0f;
        Refresh();
    }

    public void FaceRight(bool right) => Renderer.flipX = !right;

    // Velocidade da animação de andar (o Parque acelera-a ao correr e em sprint).
    public float WalkFps { get => walkFps; set => walkFps = value; }

    // Achata ou estica por um instante; volta sozinho ao normal.
    public void Squash(float x, float y) => squash = new Vector2(x, y);

    private Sprite Frame(int i) => frames[Mathf.Min(i, frames.Length - 1)];

    private void Update()
    {
        timer += Time.deltaTime;
        Refresh();
        squash = Vector2.Lerp(squash, Vector2.one, Time.deltaTime * 12f);
        transform.localScale = new Vector3(baseScale.x * squash.x, baseScale.y * squash.y, 1f);
    }

    private void Refresh()
    {
        switch (Current)
        {
            case Pose.Idle: Renderer.sprite = Frame((int)(timer * idleFps) % 2); break;
            case Pose.Walk: Renderer.sprite = Frame(2 + (int)(timer * walkFps) % 4); break;
            case Pose.Jump: Renderer.sprite = Frame(6); break;
            case Pose.Trip: Renderer.sprite = Frame(7); break;
            case Pose.Sit: Renderer.sprite = Frame(8); break;
            case Pose.Blush: Renderer.sprite = Frame(9); break;
            case Pose.SitLookBack: Renderer.sprite = frames.Length > 10 ? Frame(10) : Frame(8); break;
            case Pose.SitLookForward: Renderer.sprite = frames.Length > 11 ? Frame(11) : Frame(8); break;
            case Pose.Slide: Renderer.sprite = frames.Length > 12 ? Frame(12) : Frame(7); break; // heróis do Parque
            case Pose.SitAngry: Renderer.sprite = frames.Length > 14 ? Frame(13) : Frame(frames.Length > 11 ? 11 : 8); break;
            case Pose.SitJudge: Renderer.sprite = frames.Length > 14 ? Frame(14) : Frame(frames.Length > 11 ? 11 : 8); break;
        }
    }
}
