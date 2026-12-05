using System.Collections;
using UnityEngine;

// Início da história: o adolescente chega da escola, cansadíssimo, e deita-se.
// Adormece... e acorda no Autocarro, noutro corpo ("Estas mãos... não são minhas").
public class IntroScreen : ScreenBase
{
    [Tooltip("Velocidade a entrar no quarto.")]
    [SerializeField] private float walkSpeed = 2.5f;

    private StoryUI story;

    private void Start()
    {
        Setup("bedroom", new Color(0.12f, 0.1f, 0.22f));
        story = StoryUI.Create();
        story.SetFade(1f);
        AudioManager.Music("music_real");
        StartCoroutine(Run());
    }

    private void Update()
    {
        // Esc salta a introdução.
        if (Controls.PausePressed()) GameFlow.Load(GameFlow.Bus);
    }

    private IEnumerator Run()
    {
        var me = CharacterView.Create("hero_self", world, new Vector3(0.8f, PhaseBase.Floor, 0), 5); // já dentro do quarto
        me.FaceRight(true);
        StartCoroutine(story.Fade(0f, 0.5f));

        // Entra pela esquerda, arrastado.
        me.Set(CharacterView.Pose.Walk);
        StartCoroutine(story.Caption(Loc.T("intro.home"), 1.2f));
        while (me.transform.localPosition.x < 9f)
        {
            me.transform.localPosition += Vector3.right * walkSpeed * Time.deltaTime;
            yield return null;
        }
        me.Set(CharacterView.Pose.Idle);
        me.Squash(1.2f, 0.8f); // suspiro
        yield return new WaitForSeconds(0.3f);
        yield return story.Caption(Loc.T("intro.tired"), 1.6f, true);

        // Até à cama e cai de cara no colchão.
        me.Set(CharacterView.Pose.Walk);
        while (me.transform.localPosition.x < 14.5f)
        {
            me.transform.localPosition += Vector3.right * walkSpeed * Time.deltaTime;
            yield return null;
        }
        me.Set(CharacterView.Pose.Idle);
        me.transform.localPosition = new Vector3(15.6f, 5.1f, 0);
        me.transform.localRotation = Quaternion.Euler(0, 0, -90); // deitado, cabeça na almofada
        me.Squash(1.2f, 0.8f);
        AudioManager.Sfx("land");
        yield return new WaitForSeconds(0.3f);
        yield return story.Caption(Loc.T("intro.nap"), 1.4f, true);

        AudioManager.Music(null);
        StartCoroutine(story.Fade(1f, 0.9f));
        yield return story.Zzz(1.6f);
        yield return story.Caption(Loc.T("intro.next"), 1.4f);
        PhaseBase.SkipIntro = false;
        GameFlow.Load(GameFlow.Bus);
    }
}
