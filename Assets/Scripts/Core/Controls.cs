using UnityEngine;
using UnityEngine.InputSystem;

// Input de teclado, rato e comando num só sítio (template Controls, só com o novo Input System,
// que é o único ativo neste projeto).
public static class Controls
{
    // Só para testes automáticos no editor (DevAutoPlay): quando ativo, substitui o input real.
    public static bool BotActive;
    public static float BotX;
    public static bool BotJumpDown, BotJumpHeld, BotConfirm, BotMouseDown, BotSpray, BotPause, BotInteract, BotSprint, BotSlide;
    public static Vector2 BotMouse;

    // Em pausa, o jogo não recebe input (os botões da pausa usam o EventSystem).
    private static bool Blocked => PauseMenu.Paused;

    public static float Horizontal()
    {
        if (Blocked) return 0f;
        if (BotActive) return BotX;
        float x = 0f;
        var k = Keyboard.current;
        if (k != null)
        {
            if (k.aKey.isPressed || k.leftArrowKey.isPressed) x -= 1f;
            if (k.dKey.isPressed || k.rightArrowKey.isPressed) x += 1f;
        }
        var g = Gamepad.current;
        if (g != null)
        {
            float s = g.leftStick.x.ReadValue() + g.dpad.x.ReadValue();
            if (Mathf.Abs(s) > 0.2f) x = s;
        }
        return Mathf.Clamp(x, -1f, 1f);
    }

    public static bool JumpPressed()
    {
        if (Blocked) return false;
        if (BotActive) return BotJumpDown;
        var k = Keyboard.current;
        var g = Gamepad.current;
        return (k != null && (k.spaceKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame))
            || (g != null && g.buttonSouth.wasPressedThisFrame);
    }

    public static bool JumpHeld()
    {
        if (Blocked) return false;
        if (BotActive) return BotJumpHeld;
        var k = Keyboard.current;
        var g = Gamepad.current;
        return (k != null && (k.spaceKey.isPressed || k.wKey.isPressed || k.upArrowKey.isPressed))
            || (g != null && g.buttonSouth.isPressed);
    }

    // Avançar texto: espaço, enter, clique ou botão A.
    public static bool ConfirmPressed()
    {
        if (Blocked) return false;
        if (BotActive && BotConfirm) return true;
        var k = Keyboard.current;
        var g = Gamepad.current;
        var m = Mouse.current;
        return (k != null && (k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame))
            || (g != null && g.buttonSouth.wasPressedThisFrame)
            || (m != null && m.leftButton.wasPressedThisFrame);
    }

    // Interagir com objetos (ex.: pegar no boné): E, ou X / quadrado no comando.
    public static bool InteractPressed()
    {
        if (Blocked) return false;
        if (BotActive) return BotInteract;
        var k = Keyboard.current;
        var g = Gamepad.current;
        return (k != null && k.eKey.wasPressedThisFrame) || (g != null && g.buttonWest.wasPressedThisFrame);
    }

    // Sprint (Parque): Shift, ou RB no comando.
    public static bool SprintHeld()
    {
        if (Blocked) return false;
        if (BotActive) return BotSprint;
        var k = Keyboard.current;
        var g = Gamepad.current;
        return (k != null && (k.leftShiftKey.isPressed || k.rightShiftKey.isPressed))
            || (g != null && g.rightShoulder.isPressed);
    }

    // Deslizar (Parque): S ou seta para baixo, ou B / baixo no comando.
    public static bool SlidePressed()
    {
        if (Blocked) return false;
        if (BotActive) return BotSlide;
        var k = Keyboard.current;
        var g = Gamepad.current;
        return (k != null && (k.sKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame))
            || (g != null && (g.buttonEast.wasPressedThisFrame || g.dpad.down.wasPressedThisFrame));
    }

    public static bool PausePressed()
    {
        if (BotPause) return true;
        var k = Keyboard.current;
        var g = Gamepad.current;
        return (k != null && (k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame))
            || (g != null && g.startButton.wasPressedThisFrame);
    }

    public static bool MouseDown() => !Blocked && (BotActive ? BotMouseDown : Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);

    // Regar: rato, ou segurar Espaço / botão do comando como alternativa.
    public static bool SprayHeld()
    {
        if (Blocked) return false;
        if (BotActive) return BotSpray;
        return (Mouse.current != null && Mouse.current.leftButton.isPressed)
            || (Keyboard.current != null && Keyboard.current.spaceKey.isPressed)
            || (Gamepad.current != null && Gamepad.current.rightTrigger.isPressed);
    }

    public static Vector2 MouseScreen() => BotActive ? BotMouse : Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
}
