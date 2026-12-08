# Estrutura

Cenas quase vazias: cada uma tem um só objeto com o script da cena; tudo o resto (câmaras, mundos,
UI) é construído em código no `Start`. Afinações no Inspector desse objeto.

| Pasta ou ficheiro | O que tem |
| --- | --- |
| `Assets/Scenes/` | `Menu`, `Intro`, `Bus`, `Bakery`, `Salon`, `Park`, `WaitingRoom`, `ComingSoon`, `Credits` (criadas por Tools > Not My Body > Build Scenes) |
| `Assets/Scripts/Core/` | `Loc` (PT/EN), `GameAssets` (catálogo), `AudioManager`, `Controls`, `CharacterView`, `SplitScreen`, `Fx` |
| `Assets/Scripts/Phases/` | `PhaseBase` (ciclo comum), `BusPhase`, `BakeryPhase`, `SalonPhase` (luta de palavras, ecrã ThoughtLeft), `ParkPhase` (corrida, ecrã ThoughtBottom) + `ParkRun` (lógica da corrida, sem cena), `WaitingRoomPhase` (fase 5: anel da tosse, ecrã TopBottom) |
| `Assets/Scripts/UI/` | `UIKit` (UI em código), `StoryUI`, `ShameMeter`, `PauseMenu`, `OptionsPanel` + `GameFlow`, `MenuScreens` (ScreenBase, Bob), `MainMenu` (Jogar, Opções, Créditos, Sobre nós, Capítulos), `AboutPanel`, `ChaptersPanel` (escolher a fase), `IntroScreen` (chega da escola e adormece → Bus), `ComingSoonScreen`, `CreditsScreen` (um ficheiro por componente de cena) |
| `Assets/Scripts/Editor/NotMyBodyTools.cs` | importa arte (16 PPU, point), corta tiras, cria o catálogo e as cenas |
| `Assets/Art/` | PNG gerados por `tools/art/generate.py` |
| `Assets/Audio/` | WAV gerados por `tools/audio/generate.py` |
| `Assets/Resources/GameAssets.asset` | catálogo nome → sprites/sons (Tools > Not My Body > Refresh Assets) |

## Ficheiros-chave
- `PhaseBase.cs`: dormir → mãos → situação → balão → divide → minijogo → junta → relatório → dormir.
- `SplitScreen.cs`: duas câmaras com viewport; mundo do pensamento em Y = -100; píxel sempre do mesmo tamanho.
- `BusPhase.cs`: tudo medido em `d` (distância); no mundo o pensamento avança para -X (câmara rodada).

## Como se faz
- Arte ou som novo: gerar com o script, depois Tools > Not My Body > Refresh Assets. O código pede por nome.
- Testar só a fase 3: Tools > Not My Body > Play: Cabeleireiro (`DevAutoPlayHook.cs`).
- Testar só a fase 5: Tools > Not My Body > Play: Sala de Espera. A cena `WaitingRoom.unity` foi escrita à mão (cópia da do Parque com o GUID do script).
- Testar só a fase 4: Tools > Not My Body > Play: Parque. Testes da lógica: Tools > Not My Body > Test: Parque (lógica) (`ParkRunChecks.cs`, correm também a cada compilação; resultado no log).
- Texto novo: chave em `Loc.cs` com PT e EN.
- Fase nova: herdar de `PhaseBase`, acrescentar a `GameFlow` e a `BuildScenes`.
