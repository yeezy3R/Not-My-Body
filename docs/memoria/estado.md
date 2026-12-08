# Estado de Not My Body

Atualizado: 2026-12-07

## O que é
Jogo para a jam "Up Side Down" (entrega 2026-12-06 01:30). Cada noite acorda noutro corpo, vive uma
vergonha do dia a dia e o jogador controla o pensamento intrusivo num ecrã dividido. Unity 6 2D URP.
Design: `docs/design.md` · Horário: `docs/jam.md` · Plano: [[2026-12-04-not-my-body]]

## Em que ponto está
- Código escrito: introdução (quarto, adormece → Autocarro), ciclo das fases, ecrã dividido, medidor de vergonha, Autocarro, Padaria, Cabeleireiro, Parque (fase 4, branch `feat/fase4-parque`: corrida automática, S desliza, Shift é impulso com stamina, multidão apanha, foge de carro), menu,
  opções, pausa, Em breve, final, créditos, PT/EN.
- Arte (59 PNG) e som (33 WAV) gerados por `tools/art/` e `tools/audio/`.
- Testado com o bot: Autocarro → Padaria → Cabeleireiro → Parque correm do início ao fim sem erros. Parque testado com o bot (2026-12-06): ganha com 0% de vergonha; à mão: apanhado → pilha → recomeça do zero; pausa a meio sem nada preso.
- Parque, real (2026-12-06, por testar): o eu real corre em sincronia com o pensamento (`realScale` 0.6 no Inspector; parque real ~190 de comprido, carro calculado a partir da meta), passantes param a olhar quando ele passa e às vezes dizem "EW", "OMG" ou "Jesus" (`commentChance` 0.25, `ParkPhase.Comment`); os dois chegam à porta e entram no carro no mesmo instante (Victory), o carro real arranca no Ending.
- Parque, arte (2026-12-07, por testar no jogo): fonte em pedra com musgo (`Props/fountain.png`, de imagem do Simão, PPU 26 no `ArtImporter`, não gerada; confirmar licença antes de publicar); pedras no lugar dos arbustos (`park_rock`, `_b`, `_c`; enum continua `Bush`); herói cansado e ansioso (`tired` em `specs.HERO_PARK`).
- Parque, juice (2026-12-07, por testar): no pensamento, lama em baixo e pegadas (`ParkPhase.Footprint`; o real sem pegadas); apanhado → nuvem de pancadaria 1.8 s (`ParkPhase.FightCloud`, `fight_cloud.png`).
- Padaria (2026-12-08, por testar no jogo): os 7 quadrados do letreiro do pensamento são a vida do monstro ativo (`BakeryPhase.UpdateLifeSquares`; já não estão pintados no `bakery_thought.png`).
- Fase 5, Sala de Espera (2026-12-08, por testar; ainda sem compilar no Unity): `WaitingRoomPhase`, cena `WaitingRoom` (Parque → Sala de Espera → Em breve). História: tosse 3 vezes, cara vermelha. Pensamento em cima (a mesma sala, ver abaixo): anel com zona vermelha e seta por cima da cabeça dele, Espaço com a seta no vermelho engole a tosse; falhar ou deixar passar = tosse (+0.16 vergonha). 12 tosses até chamarem a senha 47 (contador no canto). 7 pessoas sentadas (as mesmas nas duas metades), sorteadas em cada partida (5 doentes `patient_01..10` de `specs.PATIENTS`, com acessórios novos mask/bandage/sling/thermometer/eyepatch/plaster, e 2 `extra_*`; tipos e limites também sorteados), vão reparando (cada tosse conta 1, cada tosse engolida 0.35), e no pensamento ficam: zangadas (vermelhas, veia, "Shh!", "tsc"), só olham, julgam (inclinam-se a olhá-lo de cima a baixo) e indiferentes. Arte: `hero_wait`, `hero_wait_thought`, `waiting_real`, `waiting_thought`, `hands_wait`, `cough_ring`, `cough_needle`, `anger`; sons `cough`, `gulp`, `tsk`. Bot: `DevAutoPlay.DriveWaiting`. Música do minijogo: por agora `music_bus`.
- Sala de Espera (2026-12-08, por testar no jogo): cadeiras trocadas por bancos corridos verdes (`waiting_bench2`/`3`, grupos 3+3+2); o Cabeleireiro também usa `waiting_bench3`; sentados sobem para o assento (`PhaseBase.SitY`/`BenchY`). Porta branca saiu: a porta dupla é a do consultório, com o sinal por cima.
- Sala de Espera, as duas metades na mesma sala (2026-12-08, por testar no jogo): `waiting_thought` é agora a mesma sala (`backgrounds._waiting_room`) com as cores fortes dos outros pensamentos (`_waiting_room(bright=True)`: teto às riscas amarelo/roxo, parede ciano às bolinhas, ziguezague amarelo, parede de baixo rosa às riscas, rodapé vermelho, portas laranja, chão xadrez amarelo/roxo; a garganta saiu). Cada pessoa existe duas vezes (`Person.view` no real, `Person.mind` no pensamento). Real: calmas, sentadas a olhar para a porta, só espreitam às vezes quando ele tosse. Pensamento: as reações com cara a condizer: zangados `Pose.SitAngry` (frame 13: sobrancelhas em V, boca para baixo) + vermelho + veia + "Shh!"; a julgar `Pose.SitJudge` (frame 14: pálpebras pesadas, pupilas em baixo, sobrancelha no ar) + inclinar; os que olham `SitLookForward`. `patient_*` e `extra_*` têm agora 15 frames (`characters.render(react=True)`). O herói do pensamento está sentado no 1.º lugar e o anel fica por cima da cabeça dele (`PlaceRing`, `RingScale` 0.7). O editor refresca o catálogo sozinho quando uma tira de personagem cresce (`NotMyBodyTools.PngWidth`).
- Sala de Espera, herói com vergonha (2026-12-08, por testar): `ashamed=True` em `specs.HERO_WAIT` (e no `_T`): a cara normal passa a 'ashamed' (bochechas vermelhas, olhos em baixo a fugir, sobrancelhas aflitas, boca aos ziguezagues, gota de suor); a cara feliz do salto mantém-se. Cada tosse solta gotas de suor no pensamento.
- Sala de Espera, som da tosse (2026-12-08, por testar): gravação do Simão `Audio/SFX/cough_fit.mp3` (Pixabay, 4.1 s, várias tosses). No jogo é cortada em tosses soltas pelas pausas (`CoughSplit`, testes `CoughSplitChecks` → log "[Tosse] Testes: 5/5 OK") e `CoughSounds.Pick(força)` dá uma tosse fraca ou forte; sem a gravação, volta ao `cough.wav` gerado. O log diz quantas tosses saíram ("Tosse: N tosses cortadas"). Juntam-se mais 3 tosses curtas do Pixabay (`cough_short_a/b/c.mp3`, autores em `docs/creditos.md`); `CoughSounds` corta as 4 gravações, põe-nas ao mesmo volume e ordena as tosses pela força dentro de cada gravação. Os créditos do jogo ainda dizem "som gerado por código".
- Menus testados com Tools > Not My Body > Menu Tour (bot): opções, PT/EN, créditos, pausa, final. Opções (2026-12-07, por testar): sem "Ecrã inteiro"; botão "Controlos" abre `ControlsPanel` só com as teclas da fase atual (pela cena ativa; no menu só as gerais), colunas teclado / comando / ação. Veio do `feat/controlos` (cherry-pick), mas saiu da pausa: está dentro das Opções. Juice no Autocarro: pausa no choque do rolo, piscar invulnerável, partículas. Rolo menor, começa ao fundo. Fim de cada fase: relatório e segue sozinho para a próxima (sem "Jogar de novo"; repetir é pela pausa).
- Falta: alguém jogar à mão (sensação dos saltos, dificuldade), fonte em pixel (opcional), builds.

## Em curso
- Cabeleireiro (fase 3) e caixas bege já no `main` (PR #6). O editor faz Refresh Assets sozinho com ficheiros novos.
- Branches locais empilhados, sem push: `fix/creditos` → `feat/autocarro-bancos` → `feat/padaria-boss`.
- `feat/padaria-boss`: ecrã 30/70 (`SplitScreen.ThoughtShare`), herói anda (A/D) e salta, preso à torneira
  (`hoseLength`); boss novo 48x48 (pão de forma + baguetes + croissant), passeia mais, ataca 1.6 s / 1.05 s,
  rajadas de 2 e 3 migalhas; pão errado normal na mão do padeiro; dicas à frente da linha, no lado do pensamento.
  2026-12-05: mais difícil (140 vida, 1.25 s / 0.8 s, migalhas 0.95 s) e sem salto ao levar dano; Diogo jogou: está bom.
- `feat/autocarro-bancos` (sobre `fix/creditos`, créditos "Equipa" com os 3 nomes): fila de bancos ocupados ao fundo (`BackRow`) cujos passageiros seguem o herói com os olhos (frames 10-11 dos `extra_*`);
  obstáculos novos banana, mochila, saco de compras; no máximo 2 seguidos. Compila; falta o Diogo jogar.
- Intro nova (`IntroScreen`): cena `Intro.unity` criada e no Build Profile; Menu → Jogar → Intro testado (sem erros).

## Próximos passos
1. Diogo joga o Autocarro e a Padaria; afinar números no Inspector.
2. Builds Windows + WebGL (precisam de aprovação do Diogo).
3. Página do itch.io.

Arranque noutra conta: [[arranque]] · Ver também: [[estrutura]] · [[decisoes]] · [[licoes]]
