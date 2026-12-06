# Fase 4 · O Parque: plano de implementação

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Objetivo:** fazer a fase 4 (Parque). O herói corre sozinho num parque-maratona no pensamento (metade de baixo do
ecrã), salta, desliza e faz sprint para fugir de uma multidão, até chegar ao carro.

**Arquitetura:** a lógica da corrida (distância, salto, slide, stamina, distância à multidão, colisões) fica numa
classe C# simples, `ParkRun`, testável sem cena. A `ParkPhase : PhaseBase` só monta os mundos, lê os controlos,
chama o `ParkRun` e desenha. Há peças partilhadas pequenas: um modo novo no `SplitScreen`, `ShameMeter.Set`,
`Controls.SprintHeld/SlidePressed`, `Pose.Slide` e o gancho `PhaseBase.Caught()`.

**Tecnologia:** Unity 6000.4.7f1, 2D URP, UI legacy em código (`UIKit`), arte e som gerados em Python
(`py -3 tools/art/generate.py`, `py -3 tools/audio/generate.py`).

**Spec:** `docs/superpowers/specs/2026-12-06-fase4-parque-design.md`

## Restrições globais
- O projeto não tem `.asmdef`, por isso não há NUnit para o código do jogo. Os testes da lógica vão num menu do
  editor: `Tools > Not My Body > Test: Parque (lógica)`. Escreve no log `[Park] Testes: N/N OK` ou
  `[Park] FALHOU: <nome>`. A verificação do jogo inteiro faz-se com o bot (`Auto Play`) e com o `Editor.log`
  sem `error CS`.
- Ler os resultados em `%LOCALAPPDATA%\Unity\Editor\Editor.log`. O Unity só corre o Play com a janela à frente.
- Valores de afinação: `[SerializeField]` com `[Tooltip]` na `ParkPhase`, que os passa ao `ParkRun.Settings`.
- Um MonoBehaviour por ficheiro, com o nome da classe. Textos PT/EN só em `Loc.cs`.
- Sprites a 16 PPU, personagens 24x32. Pivô em baixo (`Fx.Spawn`).
- Nunca fazer push para `main`. Trabalhar no branch `feat/fase4-parque`.
- Commits sem autor nem coautor Claude: a equipa retirou isso (`chore/sem-nome-claude`).
- Python: `py -3` (o `python` não está no PATH).
- Antes da tarefa 1: a pasta de trabalho já tem alterações por guardar que não são desta fase (`cap`,
  `coat_rack`, `Controls.cs`, `DevAutoPlay.cs`, `_Recovery/`…). Perguntar ao Simão se as guarda num commit em
  `fix/ecra-cheio` antes de criar `feat/fase4-parque`. Não apagar nem reverter nada sem a resposta dele.

## Riscos a rever
1. **Fotograma lento** (WebGL a engasgar, `dt` grande): o herói pode saltar por cima de um obstáculo sem tocar.
   Esperado: a colisão conta se o obstáculo ficou entre a posição anterior e a nova. Teste `Crossed_BigStep` na
   tarefa 1.
2. **Espaço e S no mesmo fotograma:** esperado, o slide ganha e o salto é ignorado. Teste
   `SlideAndJumpSameFrame` na tarefa 1.
3. **Shift premido durante a história** (antes do minijogo): a stamina não se gasta e a multidão não mexe.
   Teste: a `ParkPhase.Update` só chama `run.Step` com `Playing`. Verificação na tarefa 6.
4. **Pausa a meio de sprint, slide, tropeção ou da animação de ser apanhado:** ao voltar, nada fica preso
   (`timeScale` volta a 1 e o slide acaba). Verificação manual na tarefa 7.
5. **"Repetir fase" na pausa e repetir depois de ser apanhado:** começa do zero (distância 0, multidão à
   distância inicial, barra cheia). Verificação na tarefa 7.

---

### Tarefa 1: Lógica da corrida (`ParkRun`) com testes

**Ficheiros:**
- Criar: `Assets/Scripts/Phases/ParkRun.cs` (C# simples, sem MonoBehaviour)
- Criar: `Assets/Scripts/Editor/ParkRunChecks.cs`

**Interfaces:**
- Produz:
```csharp
public enum ParkObstacle { Bush, Bench, Fountain, Branch, Bird }

public class ParkRun
{
    [System.Serializable] public class Settings
    {
        public float baseSpeed = 6.5f, sprintSpeed = 8.5f;
        public float staminaDrain = 0.5f, staminaRegen = 0.25f, staminaUnlock = 0.3f; // por segundo / fração
        public float startGap = 8f, maxGap = 9f, catchGap = 0.6f;
        public float tripGapLoss = 0.5f, cleanGain = 0.4f;
        public float stunTime = 0.45f, stunSpeed = 2f;
        public float slideTime = 0.55f;
        public float gravity = 44f, jumpVelocity = 14f, fastFall = 22f;
    }
    public ParkRun(Settings s);
    public float D { get; }          // distância percorrida
    public float Y { get; }          // altura acima do chão (0 = no chão)
    public bool Grounded { get; }
    public float Speed { get; }
    public float Stamina { get; }    // 0..1
    public bool SprintLocked { get; }// ficou a 0: só volta a dar com Stamina >= staminaUnlock
    public bool Sprinting { get; }
    public float Gap { get; }        // distância da multidão ao herói
    public bool Sliding { get; }
    public bool Stunned { get; }
    public bool Caught => Gap <= s.catchGap;
    public float Shame { get; }      // Clamp01(1 - (Gap - catchGap) / (startGap - catchGap))
    public void Step(float dt, bool sprintHeld); // avança, gasta/recupera stamina, multidão a baseSpeed, gravidade
    public bool Jump();              // false se no ar, a deslizar ou atordoado
    public bool Slide();             // false se já a deslizar ou atordoado; no ar: vy = -fastFall e desliza ao aterrar
    public bool Trip();              // false se já atordoado; atordoa stunTime, Gap -= tripGapLoss, acaba o slide
    public void CleanDodge();        // Gap = Min(maxGap, Gap + cleanGain)
    public static float Height(ParkObstacle k); // Bush 0.9, Bench 1.1, Fountain 1.3 (Branch/Bird: 0)
    public static bool Hits(ParkObstacle k, float y, bool sliding); // saltáveis: y < Height; Branch/Bird: !sliding
    public static bool Crossed(float prevD, float d, float obsD, float halfW); // o intervalo [prevD,d] toca [obsD-halfW, obsD+halfW]
}
```
- O `Gap` muda em `(Speed - baseSpeed) * dt` em cada `Step`. Atordoado: `Speed = stunSpeed`. Sprint:
  `Speed = sprintSpeed`, e só com `sprintHeld && !SprintLocked && Stamina > 0`.

- [ ] **Passo 1: escrever os testes em `ParkRunChecks.cs`**

`[MenuItem("Tools/Not My Body/Test: Parque (lógica)")]` corre cada verificação, apanha as exceções e escreve
o resumo no log. Cada verificação é um método `static void Nome()` que usa um `Check(bool, string)`. Os
testes, com `new ParkRun(new ParkRun.Settings())` e passos de `dt = 0.02` salvo indicação:
- `BaseSpeedKeepsGap`: 10 s sem sprint → `Gap` igual a 8 (±0.01) e `D` igual a 65 (±0.1).
- `SprintDrainsAndGains`: 1 s com sprint → `Stamina` igual a 0.5 (±0.02) e `Gap` igual a 10 limitado a
  `maxGap`, ou seja 9.
- `StaminaLocksAtZero`: 2.1 s com sprint → `SprintLocked` e `Speed == baseSpeed`. Depois 1.0 s sem Shift →
  `Stamina` igual a 0.25 e continua preso. Mais 0.3 s → `!SprintLocked`.
- `TripCostsGap`: `Trip()` → `Stunned`, e `Trip()` outra vez dá false. Depois 0.45 s → `Gap` igual a
  `8 - 0.5 - (6.5-2)*0.45` (±0.05) e `!Stunned`.
- `ShameFollowsGap`: no início `Shame == 0`. Com `Trip()` repetido até `Caught` → `Shame == 1`.
- `SlideLastsAndBlocksJump`: `Slide()` → `Sliding`, `Jump()` false e `Slide()` false. Depois 0.56 s →
  `!Sliding`.
- `SlideAndJumpSameFrame`: `Slide()` e logo `Jump()` no mesmo fotograma → `Sliding`, `Y == 0`, `Grounded`.
- `AirSlideFastFalls`: `Jump()`, 0.1 s, `Slide()` → `vy` negativo. Passos até `Grounded` → `Sliding`.
- `HitsRules`: `Hits(Bench, 0.5f, false)` true; `Hits(Bench, 1.2f, false)` false; `Hits(Bird, 2f, false)`
  true; `Hits(Branch, 0f, true)` false.
- `Crossed_BigStep`: `Crossed(9f, 12f, 10.5f, 0.4f)` true; `Crossed(9f, 9.5f, 10.5f, 0.4f)` false.

- [ ] **Passo 2: criar `ParkRun.cs` só com as assinaturas (`throw new System.NotImplementedException()`)**
- [ ] **Passo 3: correr o menu de testes.** Esperado: compila e o log diz `[Park] FALHOU: …` em todos.
- [ ] **Passo 4: implementar o `ParkRun`** conforme as interfaces acima.
- [ ] **Passo 5: correr o menu de testes.** Esperado: `[Park] Testes: 10/10 OK` e nenhum `error CS` no log.
- [ ] **Passo 6: commit** `feat(parque): lógica da corrida com testes`

---

### Tarefa 2: Peças partilhadas (ecrã, medidor, controlos, pose, gancho)

**Ficheiros:**
- Modificar: `Assets/Scripts/Core/SplitScreen.cs`. Novo `Mode.ThoughtBottom` no `Apply`: real
  `Rect(0, h, 1, 1-h)` e pensamento `Rect(0, 0, 1, h)`. `Seam => ThoughtShare * T` neste modo.
  `ThoughtCenterX` 0.5.
- Modificar: `Assets/Scripts/UI/ShameMeter.cs`. `horizontal` passa a ser `TopBottom || ThoughtBottom`.
  Novo `public void Set(float v)`, que não faz nada se `Locked`: só muda `Value` e `shown`, sem flash, tremor nem
  som, e chama `Full` ao passar de <1 para 1.
- Modificar: `Assets/Scripts/Core/Controls.cs`. `public static bool BotSprint, BotSlide;`,
  `public static bool SprintHeld()` (Shift esquerdo/direito, `rightShoulder` do comando) e
  `public static bool SlidePressed()` (S, ↓, `buttonEast` ou `dpad.down` do comando, no fotograma em que
  carrega). Os dois respeitam `Blocked` e `BotActive`.
- Modificar: `Assets/Scripts/Core/CharacterView.cs`. `Pose.Slide` mostra
  `frames.Length > 12 ? Frame(12) : Frame(7)`.
- Modificar: `Assets/Scripts/Phases/PhaseBase.cs`. `protected virtual IEnumerator Caught() { yield break; }`,
  chamado no ramo de falhanço entre `StopAllLoops` e o `Caption("cycle.fail")`. Os jingles ficam como estão.

**Interfaces:**
- Produz: `SplitScreen.Mode.ThoughtBottom`, `ShameMeter.Set(float)`, `Controls.SprintHeld()`,
  `Controls.SlidePressed()`, `Controls.BotSprint/BotSlide`, `CharacterView.Pose.Slide`, `PhaseBase.Caught()`.

- [ ] **Passo 1: fazer as cinco alterações**
- [ ] **Passo 2: verificar a compilação.** Sem `error CS` no `Editor.log`.
- [ ] **Passo 3: regressão com `Tools > Not My Body > Auto Play (bot)`.** Autocarro → Padaria → Cabeleireiro →
  Em breve sem `Exception` no log. As capturas em `tools/shots/auto_*.png` mostram o medidor do Autocarro no
  sítio de sempre.
- [ ] **Passo 4: commit** `feat(parque): modo pensamento-em-baixo, ShameMeter.Set, sprint/slide, pose Slide`

---

### Tarefa 3: Arte do Parque

**Ficheiros:**
- Modificar: `tools/art/characters.py`. `make_poses(sp, look=False, slide=False)`: com `slide`, junta o frame 12,
  deitado para trás, com as pernas esticadas para a frente e `dy` de cerca de 10 px (fica com cerca de metade da
  altura). `render(..., slide=False)` passa-o. Com `slide` e sem `look`, os frames 10-11 repetem o 8, para o
  índice 12 bater certo.
  Novo `render(..., mud=False)`: com `mud`, pinta manchas castanhas (`P['brown']`/`P['brown_d']`, com semente fixa)
  nos píxeis opacos da metade de baixo e salpicos na cara.
- Modificar: `tools/art/specs.py`. `HERO_PARK` (roupa de corrida: `top='shirt'`, `top_c='teal'`, calções, faixa
  na cabeça, se o gerador tiver acessório) e `HERO_PARK_T = dict(HERO_PARK, thought=True, hair='spiky')`.
- Modificar: `tools/art/backgrounds.py`. `park_real()`: parque calmo e dessaturado, relva, caminho, árvores ao
  fundo, céu. `park_thought()`: o mesmo parque saturado, com fitas, grades, cartazes e papelinhos. As duas
  imagens são 320x180 e repetem-se na horizontal (a ponta esquerda junta com a direita). Juntar ao `ALL`.
- Modificar: `tools/art/props.py`. `park_bush` 24x14, `park_bench` 32x18, `fountain` 16x21 (bebedouro),
  `tree_branch` 48x64 (tronco à direita e ramo para a esquerda; a parte de baixo do ramo fica a 22-26 px do chão),
  `bird_frame(f)` 16x12 com 2 frames, `car` 64x32 (de lado, a olhar para a direita, porta no meio),
  `finish_arch` 80x64 (arco com faixa de meta), `mud_puddle` 32x6, `stamina_icon` 12x12 (sapatilha), e
  `hands('park')` (pele `skin3`, manga `teal`).
- Modificar: `tools/art/generate.py`. Registar `hero_park` (`render(HERO_PARK,'real',.5,look=False,slide=True)`),
  `hero_park_muddy` (o mesmo com `mud=True`), `hero_park_thought` (`'thought',1.0,slide=True`), os fundos, os props,
  `bird` com `strip([bird_frame(0), bird_frame(1)])` e `hands_park`.
- Modificar: `docs/creditos.md`, com uma linha "arte da fase 4 gerada por código".

**Interfaces:**
- Produz os nomes de sprite usados pela tarefa 5: `park_real`, `park_thought`, `park_bush`, `park_bench`,
  `fountain`, `tree_branch`, `bird` (2 frames de 16x12), `car`, `finish_arch`, `mud_puddle`, `stamina_icon`,
  `hands_park`, `hero_park`, `hero_park_muddy`, `hero_park_thought` (13 frames; slide no 12).

- [ ] **Passo 1: implementar os geradores**
- [ ] **Passo 2: `py -3 tools/art/generate.py`.** Esperado: lista os ficheiros novos sem erro, e os heróis do
  parque saem com 312x32 (13 frames).
- [ ] **Passo 3: pré-visualizar** os PNG novos ampliados 4x em `tools/art/_preview/` e confirmar à vista:
  - o ramo dá para passar a deslizar;
  - o banco e o bebedouro parecem saltáveis;
  - a lama vê-se bem;
  - os fundos repetem-se sem costura.
- [ ] **Passo 4: no Unity, `Tools > Not My Body > Refresh Assets`.** Esperado: o log `Catálogo: N imagens`
  sobe 15.
- [ ] **Passo 5: commit** `feat(parque): arte gerada (parque, obstáculos, carro, herói com slide e lama)`

---

### Tarefa 4: Som do Parque

**Ficheiros:**
- Modificar: `tools/audio/sfx.py`, com:
  - `slide`: ruído filtrado a descer, 0.35 s;
  - `splash_mud`: splat grave e húmido;
  - `crowd_loop`: murmúrio e passos em loop, a juntar sem salto;
  - `car_door`: thump e clique;
  - `sprint`: whoosh curto.
  Juntar todos ao `ALL`.
- Modificar: `tools/audio/songs.py`, com `music_park`: loop rápido e animado, tipo maratona, mais acelerado que o
  `music_bus`. Juntar ao `LOOPS`.

- [ ] **Passo 1: implementar**
- [ ] **Passo 2: `py -3 tools/audio/generate.py`.** Esperado: a tabela de verificação mostra `OK` em todas as
  linhas, e o `crowd_loop` e o `music_park` dizem `OK` na junção do loop.
- [ ] **Passo 3: Refresh Assets.** Esperado: o número de sons no log sobe 6.
- [ ] **Passo 4: commit** `feat(parque): sons e música`

---

### Tarefa 5: Cena, ligações e situação (a poça)

**Ficheiros:**
- Criar: `Assets/Scripts/Phases/ParkPhase.cs`
- Modificar: `Assets/Scripts/UI/OptionsPanel.cs`, com `GameFlow.Park = "Park"`.
- Modificar: `Assets/Scripts/Editor/NotMyBodyTools.cs`, com `(GameFlow.Park, typeof(ParkPhase))` entre o Salon e o
  ComingSoon.
- Modificar: `Assets/Scripts/Editor/DevAutoPlayHook.cs`, com o menu `Play: Parque` (`StartFrom("Park")`).
- Modificar: `Assets/Scripts/Phases/SalonPhase.cs`, com `NextScene => GameFlow.Park`.
- Modificar: `Assets/Scripts/UI/ChaptersPanel.cs`, com `("park.name", GameFlow.Park)`. O painel cresce de 250
  para 288 de altura.
- Modificar: `Assets/Scripts/Core/Loc.cs`, com as chaves PT/EN:
  - `park.name` ("Fase 4 · O Parque" / "Phase 4 · The Park");
  - `park.splash` ("*SPLASH*");
  - `park.thought` ("Toda a gente viu. Vêm atrás de mim!" / "Everyone saw. They're coming for me!");
  - `park.hint` ("Shift: correr · S: deslizar" / "Shift: sprint · S: slide");
  - `park.outside` ("Pisou uma poça e foi para o carro. Ninguém correu atrás dele." / "Stepped in a puddle and
    went to the car. Nobody chased him.");
  - `park.r1` ("Vergonha (pior momento): {0}%" / "Embarrassment (worst moment): {0}%");
  - `park.r2` ("Lama: até às orelhas" / "Mud: up to the ears");
  - `park.r3` ("Perseguidores reais: 0 (um cão, talvez)" / "Actual chasers: 0 (a dog, maybe)");
  - `park.r4` ("Carro: precisa de ser lavado" / "Car: needs a wash").
- Modificar: `docs/design.md`, `docs/memoria/estrutura.md` e `docs/memoria/estado.md`, com a fase 4 e o menu
  `Play: Parque`.

**Interfaces:**
- Consome: as tarefas 2 e 3.
- Produz, na `ParkPhase`: `Mode => ThoughtBottom`, `NextScene => GameFlow.ComingSoon`, `HandsSprite =>
  "hands_park"`, `ThoughtKey => "park.thought"`, `HintKey => "park.hint"`, `OutsideKey => "park.outside"`,
  `MinigameMusic => "music_park"`. Campos `realRoot`/`thoughtRoot` como no `BusPhase`. Real: fundo `park_real`
  repetido duas vezes (x 0 a 40), `mud_puddle` em x 8, outras pessoas a passear (`extra_*`, `Walk`), e o carro e o
  arco em x 36. `split.Real.MinX = 0`, `MaxX = 40`.

- [ ] **Passo 1: implementar `Build()`, `Situation()` e `BubbleAnchor()`.** Na situação:
  - o herói faz jogging da esquerda até à poça e dá um pulinho para dentro dela;
  - sobe um `Burst("dust")` castanho, toca `splash_mud`, aparece a legenda `park.splash` e a câmara treme;
  - o `CharacterView` troca para `hero_park_muddy` (`SetSheet` ou novo `Create`), com `Blush` e a cara a
    vermelho;
  - as pessoas perto viram-se 0.8 s.

  `StartMinigame()`, `Victory()`, `Ending()` e `ReportLines()` ficam vazios por agora (o `Victory` dá
  `yield break`).
- [ ] **Passo 2: `Tools > Not My Body > Build Scenes`.** Esperado: cria `Assets/Scenes/Park.unity` e o log diz
  `Cenas criadas`.
- [ ] **Passo 3: `Play: Parque`.** Esperado:
  - aparecem o nome da fase, as mãos, a poça e o balão;
  - o ecrã divide-se com o pensamento EM BAIXO;
  - o medidor fica na linha do meio;
  - a dica aparece em baixo;
  - não há `Exception` no log.
- [ ] **Passo 4: commit** `feat(parque): cena, ligações, textos e situação da poça`

---

### Tarefa 6: Minijogo (corrida, obstáculos, multidão, stamina, real a imitar)

**Ficheiros:**
- Modificar: `Assets/Scripts/Phases/ParkPhase.cs`
- Criar: `Assets/Scripts/UI/StaminaBar.cs`. `public static StaminaBar Create(Canvas canvas)` e
  `public float Value { set; }`. A barra mede 70x8 e fica no canto inferior esquerdo, a (14, 14) do canto, com o
  `stamina_icon` à esquerda. Fica cinzenta enquanto `SprintLocked` (`public bool Locked { set; }`). Só aparece
  depois de o ecrã se dividir.

**Interfaces:**
- Consome: `ParkRun` (tarefa 1), `Controls.SprintHeld/SlidePressed/JumpPressed`, `ShameMeter.Set`, `Pose.Slide`.
- Valores na `ParkPhase`:
  - `[SerializeField] ParkRun.Settings runSettings`;
  - `goalDistance = 300f`;
  - pista em `[SerializeField] float[] obstacleD` e `ParkObstacle[] obstacleKind`, com estes 24 pares:

| # | d | tipo | # | d | tipo | # | d | tipo |
|---|---|------|---|---|------|---|---|------|
| 1 | 18 | Bush | 9 | 116 | Fountain | 17 | 214 | Bush |
| 2 | 32 | Branch | 10 | 128 | Bird | 18 | 222 | Bench |
| 3 | 46 | Bench | 11 | 142 | Branch | 19 | 230 | Bird |
| 4 | 58 | Bird | 12 | 154 | Bush | 20 | 244 | Branch |
| 5 | 70 | Bush | 13 | 166 | Bird | 21 | 256 | Fountain |
| 6 | 80 | Fountain | 14 | 178 | Bench | 22 | 266 | Bird |
| 7 | 92 | Branch | 15 | 190 | Branch | 23 | 276 | Bush |
| 8 | 104 | Bench | 16 | 202 | Fountain | 24 | 286 | Branch |

  Os primeiros Branch (32) e Bird (58) estão sozinhos, com espaço livre à volta, para treinar o S. Não há
  obstáculos seguidos: cada salto tem espaço para aterrar ("nada exagerado").
- Os pássaros voam devagar contra o herói (−1.5 u/s) a partir de `d + 14` quando ficam a 14 do herói. Estão a
  `Y` 1.4 do chão e batem as asas com 2 frames.
- Mundo do pensamento: avança em +X. O herói está em `x = D` e a câmara em `TargetX = D + 4`.
  `split.Thought.ViewOffset = 1`. O fundo `park_thought` repete-se de 0 a `goalDistance + 20`.

- [ ] **Passo 1: ligar o `Update`.** A física só corre com `Playing`:
  - `prevD = run.D`;
  - `if (Controls.SlidePressed()) run.Slide();`, e, se não, `if (Controls.JumpPressed()) run.Jump();`;
  - `run.Step(dt, Controls.SprintHeld())`;
  - para cada obstáculo ainda não resolvido com `ParkRun.Crossed(prevD, run.D, o.d, o.halfW)`:
    - se `ParkRun.Hits(o.kind, run.Y, run.Sliding)`, chama `Trip()` e conta como apanhado;
    - se não, e quando `run.D > o.d + o.halfW`, chama `CleanDodge()` e mostra estrelinhas;
  - `shame.Set(run.Shame)`;
  - `peakShame = Max(peakShame, run.Shame)`;
  - quando `run.Caught`, chama `Fail()`; quando `run.D >= goalDistance`, põe `Won = true`.

  Tropeçar faz isto (como o `BusPhase.Trip`): toca `trip`, mostra a pose `Trip`, faz Squash, treme a câmara do
  pensamento 0.25/0.2 e põe `realTrip = 0.5`.
- [ ] **Passo 2: a multidão.** São 9 `extra_*` com a pose `Walk` e `walkFps` a 16, com os braços no ar
  (Squash aleatório), espalhados em 3 linhas com Y de 0, 0.3 e 0.6, em `x = D - Gap - i*0.7`. O `crowd_loop` sobe
  de volume quando o `Gap` desce. Com o sprint aparece pó atrás do herói e toca `sprint` no momento em que
  começa.
- [ ] **Passo 3: o real a imitar, metade de cima.** O herói enlameado faz jogging de x 9 até 34 conforme
  `D / goalDistance`, e o `realHero` imita: salto = pulinho (`realVy 4.5`), slide = pose `Slide` 0.3 s,
  tropeção = `Trip` 0.5 s. As outras pessoas continuam a passear. Câmara: `split.Real.TargetX = realX`.
- [ ] **Passo 4: `StaminaBar`.** Criada em `StartMinigame`, recebe `Value = run.Stamina` e
  `Locked = run.SprintLocked`.
- [ ] **Passo 5: testar com `Play: Parque` e as mãos no teclado.** Esperado:
  - corre sozinho;
  - o Espaço salta o arbusto, o banco e o bebedouro;
  - o S passa por baixo do ramo e do pássaro;
  - o Shift gasta a barra e afasta a multidão;
  - ao tropeçar, a multidão aproxima-se e o medidor sobe;
  - o Shift premido durante a história não gasta a barra (risco 3);
  - não há `Exception`.

  Correr também o menu de testes, que continua a dar 10/10.
- [ ] **Passo 6: commit** `feat(parque): corrida, obstáculos, pássaros, multidão e stamina`

---

### Tarefa 7: Apanhado, vitória, fim e relatório

**Ficheiros:**
- Modificar: `Assets/Scripts/Phases/ParkPhase.cs`

**Interfaces:**
- Consome: `PhaseBase.Caught()` (tarefa 2).

- [ ] **Passo 1: implementar `Caught()`.** Pára a corrida e o `crowd_loop`. Os da multidão saltam um a um,
  0.08 s entre cada, em arco (pose `Jump`), para cima do herói, e empilham-se com desvios de ±0.4 em X e degraus
  de 0.35 em Y. A cada aterragem há pó, `hit` baixinho e um Squash. O herói fica por baixo com a pose `Trip` e a
  câmara treme. No fim espera 0.6 s.
- [ ] **Passo 2: implementar `Victory()`.** O herói pára junto à porta do `car` (`goalDistance`) e o
  `car_door` toca. O herói desaparece para dentro do carro e o carro arranca para +X, passando por baixo do
  `finish_arch`, que fica atrás. Há `Fx.Confetti` e a multidão pára e baixa os braços (Idle). Dura cerca de 1.8 s.
- [ ] **Passo 3: implementar `Ending()`.** No real, o herói enlameado entra no carro, ouve-se a porta e o carro
  sai do ecrã. Dura cerca de 1 s.
- [ ] **Passo 4: implementar `ReportLines()`.** Devolve `park.r1` com `Mathf.RoundToInt(peakShame*100)`,
  depois `park.r2`, `park.r3` e `park.r4`.
- [ ] **Passo 5: testar.** Esperado:
  - deixar-se apanhar mostra a pilha de gente, o "Outra vez!" e a fase recomeça do zero sem a história, com
    distância 0, multidão a 8 e barra cheia (risco 5);
  - ganhar mostra o carro, o "Visto de fora", o relatório e o "Em breve";
  - pausar a meio de um sprint, de um slide e da pilha, e continuar, não deixa nada preso (risco 4);
  - "Repetir fase" na pausa recomeça limpo.
- [ ] **Passo 6: commit** `feat(parque): apanhado pela multidão, fuga de carro e relatório`

---

### Tarefa 8: Bot e volta completa

**Ficheiros:**
- Modificar: `Assets/Scripts/Dev/DevAutoPlay.cs`, com `DrivePark(ParkPhase p)` chamado como o `DriveBus`.
  Lê `run` (`ParkRun`) e a pista por reflexão (`Get<T>`). Por cada obstáculo à frente (entre 0.6 e 1.8 de
  distância):
  - nos Branch e Bird, põe `BotSlide = true` só nesse fotograma;
  - nos outros, carrega no salto como o `DriveBus`;
  - mete `BotSprint = run.Gap < 3f && !run.SprintLocked`.
- Modificar: `Assets/Scripts/Editor/DevAutoPlayHook.cs`. O comentário do Auto Play passa a incluir o Parque. A
  ordem vem do `NextScene`, por isso não há mais nada a mudar.
- Modificar: `docs/memoria/estado.md` com "Parque testado com o bot".

- [ ] **Passo 1: implementar `DrivePark`**
- [ ] **Passo 2: `Tools > Not My Body > Auto Play (bot)`.** Esperado: Autocarro → Padaria → Cabeleireiro → Parque
  → Em breve sem `Exception`. As capturas `tools/shots/auto_*.png` do Parque mostram o pensamento em baixo, a
  barra de stamina no canto inferior esquerdo e o carro no fim.
- [ ] **Passo 3: correr outra vez o menu de testes** (10/10) e confirmar que não há `error CS`.
- [ ] **Passo 4: commit** `test(parque): bot joga a fase 4; notas atualizadas`
