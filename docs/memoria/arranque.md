# Arranque: continuar o projeto noutra conta ou noutro PC

Lê isto primeiro, depois [[estado]], [[estrutura]], [[decisoes]] e `docs/licoes.md`.
Regras de trabalho: `CLAUDE.md` na raiz do projeto, que se aplica sempre.

## O jogo
- **Not My Body**, jam "Up Side Down". Entrega a **2026-12-06 01:30** (horário em `docs/jam.md`).
- Unity **6000.4.7f1**, 2D, URP, Input System 1.19. O design está em `docs/design.md` e as instruções em `README.md`.
- Fluxo: Menu → Intro (quarto) → Autocarro → Padaria → Cabeleireiro → Em breve (Sala de aula, Apresentação) → final → créditos.
- Tema: o mundo do pensamento é o real exagerado. O Autocarro está de pernas para o ar (câmara rodada 180°).
  A Padaria e o Cabeleireiro ficam lado a lado, **sem inverter**, por decisão do Diogo.

## Pessoas e repositório
- Repo: `https://github.com/yeezy3R/Not-My-Body`. Dono: yeezy3R (Diogo, direção e testes).
- Equipa nos créditos: Simão Barreto e Daniel Ribeiro (GitHub `Ribeiro-MD`).
- PRs: os #1, #2, #4 e #5 já foram integrados. O #3 (`docs/readme`, do yeezy3R) está aberto e ninguém lhe mexeu.

## Branches (estado em 2026-12-04, fim da tarde)
- `main` no GitHub: a cópia local está atrasada, faz `git pull` antes de criar branches.
- `fix/tema-e-bugs` (já no GitHub, sem PR): textos ligados ao tema, correções (gotas, dica, Play no Menu) e Burst desligado no build.
- `feat/cabeleireiro` (já no GitHub, sem PR, sai do anterior): fase 3 Cabeleireiro, caixas de texto bege do tamanho
  do texto, mãos da senhora, Padaria sem inverter, Intro no quarto.
- **Por fazer:** abrir um PR de `feat/cabeleireiro` para o `main`, que leva os dois branches juntos, depois de testar no Unity.
- Nunca fazer push direto para o `main`. Os commits e os PRs não levam o Claude como autor nem como coautor.
  Neste PC o git não tem identidade configurada: confirma com o utilizador que nome usar.

## Preparar o ambiente
1. Plugin da equipa (no Claude Code): `/plugin marketplace add yeezy3R/404-Sleep-Not-Found-Game-Agents`, depois
   `/plugin install equipa-jogos@yeezy3r-jogos`. Os agentes chamam-se `equipa-jogos:<agente>`.
2. Python 3.12, com Pillow e numpy, para a arte e o som. Neste PC está em
   `%LOCALAPPDATA%\Programs\Python\Python312\python.exe` (o `python` do PATH é o atalho da Store e não funciona).
   - `python tools/art/generate.py` e `python tools/audio/generate.py` geram sempre o mesmo resultado.
   - Depois, no Unity: **Tools > Not My Body > Refresh Assets** (o editor também o faz sozinho quando há ficheiros novos).
3. Unity: no menu **Jobs > Burst > Enable Compilation**, desliga. O Smart App Control do Windows bloqueia as DLLs
   do Burst (erro 4551). O jogo não usa Burst.
4. O MCP for Unity não está ligado. Para ver erros, lê `%LOCALAPPDATA%\Unity\Editor\Editor.log`
   (procura `error CS` e `Tundra build`). O Unity só recompila com a janela dele em primeiro plano.

## Testar
- O Play começa sempre no **Menu** (`DevAutoPlayHook`), seja qual for a cena aberta.
- **Tools > Not My Body > Auto Play (bot)**: o bot começa no Autocarro e joga todas as fases.
  As capturas ficam em `tools/shots/`.
- **Tools > Not My Body > Menu Tour (bot)**: percorre os menus, as opções, PT/EN, a pausa e o final.
- Para ver um PNG, copia-o para `tools/art/_preview/` (o hook `poupar.mjs` bloqueia leituras na pasta Temp).

## Cabeleireiro (fase 3), resumo
- `Assets/Scripts/Phases/SalonPhase.cs`, cena `Salon`. Modo de ecrã `SplitScreen.Mode.ThoughtLeft`:
  pensamento à esquerda, real à direita.
- Chegada: "Já é a minha vez?" e "Não." → o corpo fica vermelho 0,15 s e toca o som `damage`. Depois escolhe o corte
  (Mullet ou Risca ao meio), uma nuvem tapa o corte, o cabelo aparece mal feito e ele pede o reembolso.
- Luta: vida 100 para os dois (herói -10, boss -8). Clicar atira palavras para onde está o rato; as palavras chocam e anulam-se.
  Palavras baixas saltam-se, nas altas fica-se no chão, e a chuva de palavras começa a meio da vida do boss.
  Vida 0 repete a luta.
- No fim recebe o reembolso e sai triste. O medidor de vergonha fica escondido (`ShameMeter.HideBar`).

## Próximos passos
1. Testar no Unity: Refresh Assets, Auto Play e jogar à mão, sobretudo a luta do Cabeleireiro e as caixas de texto.
2. Corrigir o que aparecer, abrir o PR e integrá-lo, com aprovação do Diogo.
3. Builds Windows e WebGL, depois a página do itch.io (publicar sempre com aprovação; a chave do butler fica em variável de ambiente).
