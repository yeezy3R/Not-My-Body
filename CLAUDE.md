# My project

Jogo Unity feito com a equipa de agentes `equipa-jogos` (instalada como plugin). Comandos:
`/equipa-jogos:<comando>`; agentes: `equipa-jogos:<agente>`.

## Idioma

Responde na língua do Diogo: português de Portugal ou inglês. Relatórios dos subagentes e planos
em `docs/planos/` seguem a língua do pedido. Código, nomes de scripts e commits podem ser em inglês.
(Reply in the user's language, PT-PT or English.)

## Motor e comandos do jogo

**Unity 6 (6000.4.7f1), 2D, URP** (Renderer2D), Input System 1.19 (`Assets/InputSystem_Actions.inputactions`).
Jogo: **Not My Body** (jam "Up Side Down"). Cenas em `Assets/Scenes/` (começar por `Menu`), criadas por
Tools > Not My Body > Build Scenes; arte/som por `python tools/art/generate.py` e `python tools/audio/generate.py`,
depois Tools > Not My Body > Refresh Assets. Teste automático: Tools > Not My Body > Auto Play (bot).

- Abrir: Unity Hub → `My project` · Correr: Play no editor (ou pelo MCP for Unity)
- Build: File → Build Profiles (ou `/build`) · Testes: Unity Test Runner, se existirem

## Game jam

Se existir `docs/jam.md`, é o horário e a equipa: o relógio aparece no início de cada sessão.
Primeiro a mecânica com formas simples, depois jogável do início ao fim, só depois arte e som.
Atrasado? Corta (`/jam cortar`), nunca acrescentes. O build fica feito antes do último bloco.

## Memória do projeto (Obsidian)

Notas curtas em `docs/memoria/` (o Diogo abre a pasta `docs/` no Obsidian):
`estado.md` (o que o jogo é, o que funciona, em curso, próximos passos; mostrada no início de
cada sessão), `estrutura.md` (cenas, scripts e pastas) e `decisoes.md` (decisões e porquê).

- **Antes de explorar o projeto**, lê as notas e abre só os ficheiros que elas apontam.
- **No fim de cada tarefa**, quem coordena atualiza as notas desatualizadas. Os subagentes não
  as editam: põem no relatório "Para a memória".
- `estado.md` até 40 linhas, `estrutura.md` até 60. Resume em vez de acrescentar. Ligações com
  `[[nome-da-nota]]`. Se não existirem, sugere `/memoria`.

## Poupar tokens

- Não leias `Library/`, `Temp/`, `Obj/`, `Logs/`, `.godot/`, `node_modules`, builds nem lockfiles
  (o hook `poupar.mjs` bloqueia). Cenas e prefabs grandes: procura com Grep, lê por partes.
- Relatórios dos subagentes: no máximo 25 linhas, sem colar código; indica ficheiro e linha.
- Ao chamar um subagente, passa-lhe as linhas das notas e do plano que interessam.
- Chama só os agentes necessários. Os scripts base vêm dos templates de `convencoes-jogo`.
- Código: segue a skill `ponytail` (a alteração mais pequena que resolve tudo). Respostas ao
  Diogo: estilo da skill `caveman` (curtas, todos os factos técnicos), exceto quando ele escrever
  "explica" ou "normal mode". Planos, documentos e mensagens para colegas ficam em texto normal.

## Fluxo de trabalho

1. **Desenhar:** mecânicas novas ou mudanças ao que o jogador faz passam pelo `game-designer`.
2. **Planear:** o `produtor` divide em tarefas com "feito quando", para agentes e para colegas reais.
3. **Construir:** `gamedev` (código), `level-designer`, `narrativa`, `artista`, `som` e
   `game-feel`; tarefas independentes em paralelo, cada uma na sua worktree.
4. **Testar:** o `playtester` joga ou prepara o teste; bugs voltam a quem os fez.
5. **Rever:** só está feito quando o `revisor` aprova.
6. **Aprender e lembrar:** erros repetidos em `docs/licoes.md`; notas em `docs/memoria/`.

## Hooks

Bloqueiam comandos perigosos e leituras que gastam tokens à toa, pedem confirmação antes de
publicar no itch.io ou fazer builds do Unity, e correm lint e testes dos jogos web antes de
terminar (desligar: `AGENTES_SEM_VERIFICACAO=1`). Nunca contornes um hook: explica ao Diogo.

## Regras gerais

- Alterações pequenas e focadas. Valores de afinação no Inspector, não no código.
- Trabalha num branch e entrega por pull request. Nunca faças push direto para o `main`.
- Nada de chaves ou tokens no código (por exemplo a chave do itch.io): variáveis de ambiente.
- Só recursos com licença que permita usar no jogo; tudo em `docs/creditos.md`, incluindo IA.
- Não instales pacotes do Unity, addons, dependências, plugins ou MCP sem aprovação.
- Commits e pull requests sem o Claude como autor ou coautor (sem `Co-Authored-By: Claude` nem
  "Generated with Claude Code").
- Com a equipa instalada como plugin, agentes e comandos têm o prefixo `equipa-jogos:`.
