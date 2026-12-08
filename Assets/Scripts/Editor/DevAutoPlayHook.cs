using UnityEditor;
using UnityEditor.SceneManagement;

// Liga o DevAutoPlay ao entrar em Play, se tiver sido pedido (Tools > Not My Body > Auto Play).
// Também faz o Play começar sempre no Menu, seja qual for a cena aberta (com a SampleScene o jogo não arrancava).
[InitializeOnLoad]
public static class DevAutoPlayHook
{
    static DevAutoPlayHook()
    {
        EditorApplication.delayCall += () => StartFrom("Menu");
        EditorApplication.playModeStateChanged += s =>
        {
            if (s == PlayModeStateChange.EnteredEditMode) { StartFrom("Menu"); return; }
            if (s != PlayModeStateChange.EnteredPlayMode) return;
            var prefix = SessionState.GetString("nmb.autoplay", "");
            if (prefix == "") return;
            SessionState.EraseString("nmb.autoplay");
            DevAutoPlay.Run(prefix, SessionState.GetFloat("nmb.autoplay.every", 2f), SessionState.GetBool("nmb.autoplay.play", true));
        };
    }

    private static void StartFrom(string scene) =>
        EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>($"Assets/Scenes/{scene}.unity");

    public static void Arm(string prefix, float every, bool play)
    {
        SessionState.SetString("nmb.autoplay", prefix);
        SessionState.SetFloat("nmb.autoplay.every", every);
        SessionState.SetBool("nmb.autoplay.play", play);
    }

    // O bot joga Autocarro → Padaria → Cabeleireiro → Parque → Sala de Espera → Em breve.
    [MenuItem("Tools/Not My Body/Auto Play (bot)")]
    private static void AutoPlay()
    {
        StartFrom("Bus");
        Arm("auto", 2f, true);
        EditorApplication.isPlaying = true;
    }

    // Testar a fase 3 sem jogar as anteriores (no Stop, o Play volta a começar no Menu).
    [MenuItem("Tools/Not My Body/Play: Cabeleireiro")]
    private static void PlaySalon()
    {
        StartFrom("Salon");
        EditorApplication.isPlaying = true;
    }

    // Testar a fase 4 sem jogar as anteriores.
    [MenuItem("Tools/Not My Body/Play: Parque")]
    private static void PlayPark()
    {
        StartFrom("Park");
        EditorApplication.isPlaying = true;
    }

    // Testar a fase 5 sem jogar as anteriores.
    [MenuItem("Tools/Not My Body/Play: Sala de Espera")]
    private static void PlayWaitingRoom()
    {
        StartFrom("WaitingRoom");
        EditorApplication.isPlaying = true;
    }

    [MenuItem("Tools/Not My Body/Menu Tour (bot)")]
    private static void Tour()
    {
        StartFrom("Menu");
        Arm("tour", 99f, false);
        EditorApplication.isPlaying = true;
    }
}
