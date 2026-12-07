using System;
using UnityEngine;

// Obstáculos do Parque: os três primeiros saltam-se; ramo e pássaro passam-se a deslizar.
public enum ParkObstacle { Bush, Bench, Fountain, Branch, Bird }

// Lógica da corrida do Parque, sem cena: distância, salto, slide, stamina e multidão.
// A ParkPhase lê os controlos, chama isto e desenha. Testes: Tools > Not My Body > Test: Parque (lógica).
// A multidão corre à velocidade base: só ganha terreno quando ele tropeça (o Shift serve para fugir).
public class ParkRun
{
    [Serializable]
    public class Settings
    {
        [Tooltip("Velocidade da corrida automática (e da multidão).")]
        public float baseSpeed = 6.5f;
        [Tooltip("Velocidade com Shift.")]
        public float sprintSpeed = 8.5f;
        [Tooltip("Stamina gasta por segundo de sprint (1 = barra cheia).")]
        public float staminaDrain = 0.5f;
        [Tooltip("Stamina recuperada por segundo sem Shift.")]
        public float staminaRegen = 0.25f;
        [Tooltip("Depois de chegar a 0, o sprint só volta com esta stamina.")]
        public float staminaUnlock = 0.3f;
        [Tooltip("Distância inicial da multidão.")]
        public float startGap = 8f;
        [Tooltip("O sprint não afasta a multidão mais do que isto.")]
        public float maxGap = 9f;
        [Tooltip("A esta distância, a multidão apanha-o.")]
        public float catchGap = 0.6f;
        [Tooltip("Distância perdida de imediato num tropeção (além da que perde a andar devagar).")]
        public float tripGapLoss = 0.5f;
        [Tooltip("Distância ganha num desvio limpo.")]
        public float cleanGain = 0.4f;
        public float stunTime = 0.45f, stunSpeed = 2f;
        public float slideTime = 0.55f;
        public float gravity = 44f, jumpVelocity = 14f;
        [Tooltip("S no ar: desce a esta velocidade e desliza ao aterrar.")]
        public float fastFall = 22f;
    }

    private readonly Settings s;
    private float stun, slide;
    private bool slideOnLanding;

    public ParkRun(Settings settings)
    {
        s = settings;
        Stamina = 1f;
        Gap = s.startGap;
        Grounded = true;
        Speed = s.baseSpeed;
    }

    public float D { get; private set; }
    public float Y { get; private set; }
    public float Vy { get; private set; }
    public bool Grounded { get; private set; }
    public float Speed { get; private set; }
    public float Stamina { get; private set; }
    public bool SprintLocked { get; private set; }
    public bool Sprinting { get; private set; }
    public float Gap { get; private set; }
    public bool Sliding => slide > 0f;
    public bool Stunned => stun > 0f;
    public bool Caught => Gap <= s.catchGap;
    public float Shame => Mathf.Clamp01(1f - (Gap - s.catchGap) / (s.startGap - s.catchGap));

    public void Step(float dt, bool sprintHeld)
    {
        stun -= dt;
        slide -= dt;

        Sprinting = sprintHeld && !SprintLocked && Stamina > 0f && !Stunned;
        if (Sprinting)
        {
            Stamina -= s.staminaDrain * dt;
            if (Stamina <= 1e-4f) { Stamina = 0f; SprintLocked = true; }
        }
        else if (!sprintHeld)
        {
            Stamina = Mathf.Min(1f, Stamina + s.staminaRegen * dt);
            if (SprintLocked && Stamina >= s.staminaUnlock) SprintLocked = false;
        }

        Speed = Stunned ? s.stunSpeed : Sprinting ? s.sprintSpeed : s.baseSpeed;
        D += Speed * dt;
        Gap = Mathf.Min(s.maxGap, Gap + (Speed - s.baseSpeed) * dt);

        if (!Grounded)
        {
            Vy -= s.gravity * dt;
            Y += Vy * dt;
            if (Y <= 0f)
            {
                Y = 0f;
                Vy = 0f;
                Grounded = true;
                if (slideOnLanding) { slideOnLanding = false; slide = s.slideTime; }
            }
        }
    }

    public bool Jump()
    {
        if (!Grounded || Sliding || Stunned || slideOnLanding) return false;
        Vy = s.jumpVelocity;
        Grounded = false;
        return true;
    }

    public bool Slide()
    {
        if (Sliding || Stunned || slideOnLanding) return false;
        if (!Grounded)
        {
            Vy = -s.fastFall;
            slideOnLanding = true;
            return true;
        }
        slide = s.slideTime;
        return true;
    }

    public bool Trip()
    {
        if (Stunned) return false;
        stun = s.stunTime;
        slide = 0f;
        slideOnLanding = false;
        Gap -= s.tripGapLoss;
        return true;
    }

    public void CleanDodge() => Gap = Mathf.Min(s.maxGap, Gap + s.cleanGain);

    public static float Height(ParkObstacle k) => k switch
    {
        ParkObstacle.Bush => 0.9f,
        ParkObstacle.Bench => 1.1f,
        ParkObstacle.Fountain => 1.3f,
        _ => 0f,
    };

    public static bool Hits(ParkObstacle k, float y, bool sliding) =>
        k == ParkObstacle.Branch || k == ParkObstacle.Bird ? !sliding : y < Height(k);

    // O intervalo percorrido neste fotograma toca o obstáculo? (não falha com fotogramas lentos)
    public static bool Crossed(float prevD, float d, float obsD, float halfW) =>
        Mathf.Max(prevD, d) >= obsD - halfW && Mathf.Min(prevD, d) <= obsD + halfW;

    // Onde desenhar a frente da multidão: no sítio real, mas nunca fora da borda esquerda da câmara.
    public static float CrowdFront(float d, float gap, float camLeft, float margin) =>
        Mathf.Max(d - gap, camLeft + margin);

    // Quanto o pássaro está acima da altura da cabeça (0 = em baixo, 1 = no céu), pela distância à frente do herói:
    // desce entre swoopFrom e lowAhead, fica em baixo até passar por ele e sobe de novo ao longo de climbOver.
    public static float BirdLift(float rel, float lowAhead, float swoopFrom, float climbOver)
    {
        if (rel >= 0f) return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(lowAhead, swoopFrom, rel));
        return Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(-rel / climbOver));
    }
}
