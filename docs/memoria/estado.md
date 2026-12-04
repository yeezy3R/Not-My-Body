# Estado de Not My Body

Atualizado: 2026-12-04

## O que é
Jogo para a jam "Up Side Down" (entrega 2026-12-06 01:30). Cada noite acorda noutro corpo, vive uma
vergonha do dia a dia e o jogador controla o pensamento intrusivo num ecrã dividido. Unity 6 2D URP.
Design: `docs/design.md` · Horário: `docs/jam.md` · Plano: [[2026-12-04-not-my-body]]

## Em que ponto está
- Código escrito: introdução (quarto, adormece → Autocarro), ciclo das fases, ecrã dividido, medidor de vergonha, Autocarro, Padaria, Cabeleireiro, menu,
  opções, pausa, Em breve, final, créditos, PT/EN.
- Arte (59 PNG) e som (33 WAV) gerados por `tools/art/` e `tools/audio/`.
- Testado com o bot: Autocarro → Padaria → Em breve correm do início ao fim sem erros.
- Menus testados com Tools > Not My Body > Menu Tour (bot): opções, PT/EN, créditos, pausa, final.
- Juice no Autocarro: pausa no choque do rolo, piscar invulnerável, partículas. Rolo menor, começa ao fundo.
- Fim de cada fase: botões "Jogar de novo" (repete a fase toda) e "Continuar" (o bot escolhe Continuar).
- Falta: alguém jogar à mão (sensação dos saltos, dificuldade), fonte em pixel (opcional), builds.

## Em curso
- Branch `fix/tema-e-bugs`: Padaria invertida, textos ligados ao tema, bugs. Já no GitHub.
- Branch `feat/cabeleireiro`: fase 3 (`SalonPhase`, cena `Salon`, arte e som novos) e mensagens em caixa bege
  (legendas, dicas, final). Faltava tudo no jogo porque o catálogo não tinha a arte do salão: agora o editor
  faz Refresh Assets sozinho quando há ficheiros novos. Salão do pensamento com móveis ao contrário (tema),
  mãos próprias (hoodie), Padaria sem anéis na mão direita. Falta: Auto Play no Unity e jogar à mão.

- Branch `feat/autocarro-bancos` (sobre `fix/creditos`: créditos "Equipa" com os 3 nomes): no pensamento do
  Autocarro, fila de bancos ocupados ao fundo (`BackRow`, 85%, 75% opaca) cujos passageiros seguem o herói
  com os olhos (frames 10-11 dos `extra_*`) e viram-se quando passa; obstáculos novos banana, mochila, saco
  de compras; no máximo 2 obstáculos seguidos. Compila; falta o Diogo jogar.
- Intro nova (`IntroScreen`): cena `Intro.unity` criada e no Build Profile; Menu → Jogar → Intro testado (sem erros).

## Próximos passos
1. Diogo joga o Autocarro e a Padaria; afinar números no Inspector.
2. Builds Windows + WebGL (precisam de aprovação do Diogo).
3. Página do itch.io.

Ver também: [[estrutura]] · [[decisoes]] · [[licoes]]
