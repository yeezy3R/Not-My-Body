using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Música e efeitos (baseado no template). Cria-se sozinho na primeira vez que é usado e passa
// entre cenas. Uso: AudioManager.Sfx("jump"); AudioManager.Music("music_bus"); AudioManager.Loop("water_loop", true);
public class AudioManager : MonoBehaviour
{
    private static AudioManager instance;

    [Tooltip("Variação aleatória do tom, para o mesmo som não cansar.")]
    [Range(0f, 0.3f)] [SerializeField] private float pitchVariation = 0.06f;
    [SerializeField] private float musicFade = 0.6f;

    private AudioSource musicA, musicB, sfxSource;
    private readonly Dictionary<string, AudioSource> loops = new();
    private Coroutine fadeRoutine;

    public static float MusicVolume
    {
        get => PlayerPrefs.GetFloat("vol_music", 0.6f);
        set { PlayerPrefs.SetFloat("vol_music", value); if (instance) instance.ApplyVolumes(); }
    }

    public static float SfxVolume
    {
        get => PlayerPrefs.GetFloat("vol_sfx", 0.8f);
        set { PlayerPrefs.SetFloat("vol_sfx", value); if (instance) instance.ApplyVolumes(); }
    }

    private static AudioManager I
    {
        get
        {
            if (instance == null)
            {
                var go = new GameObject("AudioManager");
                DontDestroyOnLoad(go);
                instance = go.AddComponent<AudioManager>();
                instance.musicA = go.AddComponent<AudioSource>();
                instance.musicB = go.AddComponent<AudioSource>();
                instance.musicA.loop = instance.musicB.loop = true;
                instance.sfxSource = go.AddComponent<AudioSource>();
                instance.sfxSource.ignoreListenerPause = true; // cliques no menu de pausa
                instance.ApplyVolumes();
            }
            return instance;
        }
    }

    private void ApplyVolumes()
    {
        if (fadeRoutine == null) musicA.volume = MusicVolume;
        foreach (var l in loops.Values) l.volume = SfxVolume * 0.6f;
    }

    public static void Sfx(string name, float volume = 1f, float pitch = 1f) => Sfx(GameAssets.Clip(name), volume, pitch);

    // O mesmo, para um som feito no código (ex.: uma tosse cortada da gravação).
    public static void Sfx(AudioClip clip, float volume = 1f, float pitch = 1f)
    {
        if (clip == null) return;
        var a = I;
        a.sfxSource.pitch = pitch + Random.Range(-a.pitchVariation, a.pitchVariation);
        a.sfxSource.PlayOneShot(clip, SfxVolume * volume);
    }

    // Toca uma música em ciclo com fade cruzado. Não recomeça se já estiver a tocar.
    public static void Music(string name)
    {
        var a = I;
        var clip = GameAssets.Clip(name);
        if (a.musicA.clip == clip && a.musicA.isPlaying) return;
        if (a.fadeRoutine != null) a.StopCoroutine(a.fadeRoutine);
        a.fadeRoutine = a.StartCoroutine(a.Crossfade(clip));
    }

    // Jingle sem ciclo: baixa a música por baixo enquanto toca.
    public static void Jingle(string name)
    {
        var clip = GameAssets.Clip(name);
        if (clip == null) return;
        I.sfxSource.pitch = 1f;
        I.sfxSource.PlayOneShot(clip, MusicVolume);
        I.StartCoroutine(I.Duck(clip.length));
    }

    public static void Loop(string name, bool on, float pitch = 1f)
    {
        var a = I;
        if (!a.loops.TryGetValue(name, out var src))
        {
            if (!on) return;
            var clip = GameAssets.Clip(name);
            if (clip == null) return;
            src = a.gameObject.AddComponent<AudioSource>();
            src.clip = clip;
            src.loop = true;
            a.loops[name] = src;
        }
        src.volume = SfxVolume * 0.6f;
        src.pitch = pitch;
        if (on && !src.isPlaying) src.Play();
        if (!on && src.isPlaying) src.Stop();
    }

    public static void StopAllLoops()
    {
        if (instance == null) return;
        foreach (var l in instance.loops.Values) l.Stop();
    }

    private IEnumerator Crossfade(AudioClip clip)
    {
        (musicA, musicB) = (musicB, musicA);
        musicA.clip = clip;
        musicA.volume = 0f;
        if (clip != null) musicA.Play();
        float startB = musicB.volume;
        for (float t = 0; t < musicFade; t += Time.unscaledDeltaTime)
        {
            float k = t / musicFade;
            musicA.volume = k * MusicVolume;
            musicB.volume = (1 - k) * startB;
            yield return null;
        }
        musicB.Stop();
        musicA.volume = MusicVolume;
        fadeRoutine = null;
    }

    private IEnumerator Duck(float seconds)
    {
        musicA.volume = MusicVolume * 0.25f;
        yield return new WaitForSecondsRealtime(seconds);
        if (fadeRoutine == null) musicA.volume = MusicVolume;
    }
}
