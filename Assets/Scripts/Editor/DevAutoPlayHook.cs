using UnityEditor;

// Liga o DevAutoPlay ao entrar em Play, se tiver sido pedido (Tools > Not My Body > Auto Play).
[InitializeOnLoad]
public static class DevAutoPlayHook
{
    static DevAutoPlayHook()
    {
        EditorApplication.playModeStateChanged += s =>
        {
            if (s != PlayModeStateChange.EnteredPlayMode) return;
            var prefix = SessionState.GetString("nmb.autoplay", "");
            if (prefix == "") return;
            SessionState.EraseString("nmb.autoplay");
            DevAutoPlay.Run(prefix, SessionState.GetFloat("nmb.autoplay.every", 2f), SessionState.GetBool("nmb.autoplay.play", true));
        };
    }

    public static void Arm(string prefix, float every, bool play)
    {
        SessionState.SetString("nmb.autoplay", prefix);
        SessionState.SetFloat("nmb.autoplay.every", every);
        SessionState.SetBool("nmb.autoplay.play", play);
    }

    [MenuItem("Tools/Not My Body/Auto Play (bot)")]
    private static void AutoPlay()
    {
        Arm("auto", 2f, true);
        EditorApplication.isPlaying = true;
    }

    [MenuItem("Tools/Not My Body/Menu Tour (bot)")]
    private static void Tour()
    {
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Menu.unity");
        Arm("tour", 99f, false);
        EditorApplication.isPlaying = true;
    }
}
