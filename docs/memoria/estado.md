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
- Parque, real (2026-12-06, por testar): o eu real corre em sincronia com o pensamento (`realScale` 0.6 no Inspector; parque real ~190 de comprido, carro calculado a partir da meta), passantes param a olhar quando ele passa; os dois chegam à porta e entram no carro no mesmo instante (Victory), o carro real arranca no Ending.
- Parque, arte (2026-12-07, por testar no jogo): fonte em pedra com musgo (`Props/fountain.png`, de imagem do Simão, PPU 26 no `ArtImporter`, não gerada; confirmar licença antes de publicar); pedras no lugar dos arbustos (`park_rock`, `_b`, `_c`; enum continua `Bush`); herói cansado e ansioso (`tired` em `specs.HERO_PARK`).
- Parque, juice (2026-12-07, por testar): no pensamento, lama em baixo e pegadas (`ParkPhase.Footprint`; o real sem pegadas); apanhado → nuvem de pancadaria 1.8 s (`ParkPhase.FightCloud`, `fight_cloud.png`).
- Menus testados com Tools > Not My Body > Menu Tour (bot): opções, PT/EN, créditos, pausa, final.
- Opções (2026-12-07, por testar): sem "Ecrã inteiro"; botão "Controlos" abre `ControlsPanel` só com as teclas da fase atual (pela cena ativa; no menu só as gerais), colunas teclado / comando / ação. Veio do `feat/controlos` (cherry-pick), mas saiu da pausa: está dentro das Opções.
- Juice no Autocarro: pausa no choque do rolo, piscar invulnerável, partículas. Rolo menor, começa ao fundo.
- Fim de cada fase: relatório e segue sozinho para a próxima (sem "Jogar de novo"; repetir é pela pausa).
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
