# Fase 4 · O Parque: design

Data: 2026-12-06 · Pedido do Simão · Estado: à espera de aprovação (revisto pelo construtor)

## Intenção
É mais uma vergonha do dia a dia no ciclo do jogo. Ele está a correr no parque, salta para dentro de uma poça
de lama e fica todo sujo. Por fora não acontece quase nada. Na cabeça dele, toda a gente à volta começou a
persegui-lo e o parque virou uma maratona. Para escapar tem de chegar ao carro e entrar.
É uma fase de corrida que lembra o Autocarro (desviar-se de coisas no caminho), mas sem exagero na dificuldade.

## Objetivos
- Corrida automática: o herói avança sempre sozinho. O jogador só **salta** (Espaço), faz **sprint** (Shift,
  gasta stamina) e **desliza** (S).
- Uma multidão vem atrás dele. Se o **apanha**, ele perde: as pessoas saltam-lhe para cima e embrulham-no.
  Depois a fase repete-se (sem a história, como nas outras fases).
- Ganha quando **chega ao carro e entra**. Há uma linha de chegada atrás do carro.
- Ecrã dividido em cima e em baixo, com o **pensamento na metade de baixo** e o real em cima, ao contrário do
  Autocarro.
- Barra de stamina pequena no **canto inferior esquerdo** do ecrã.
- Obstáculos: árvores, arbustos, bancos, bebedouros. Pássaros que vêm pelo ar.
- Segue o ciclo comum (`PhaseBase`): situação → balão → ecrã divide-se → minijogo → visto de fora → relatório →
  dormir. Fica entre o Cabeleireiro e o "Em breve".

## Não-objetivos
- Não há controlo de direção (A/D), nem travar, nem voltar atrás.
- Não há vários níveis nem modo infinito: é uma só pista, com fim.
- Não há agachar parado: o S serve só para deslizar.

## Anti-objetivos (falha mesmo que funcione)
- Ficar difícil demais. A ideia é "parecido com o Autocarro, nada exagerado": quem joga com calma tem de chegar
  ao carro à primeira ou à segunda tentativa.
- Ficar assustador. A multidão é cómica (cartoon): corre de braços no ar e o "embrulho" é um monte de gente
  aos tombos, sem violência.
- Obrigar a decorar controlos: cada obstáculo pede uma só ação, e percebe-se pelo desenho qual é.

## Restrições
- Unity 6000.4.7f1, 2D URP, sprites a 16 PPU, personagens em tiras 24x32 (`CharacterView`).
- Arte gerada por `tools/art` (`py -3 tools/art/generate.py`). Som por `tools/audio`. Nada instalado sem
  aprovação.
- Valores de afinação como `[SerializeField]` com `[Tooltip]`, para afinar no Inspector.
- Um MonoBehaviour por ficheiro quando vai para uma cena.
- Textos PT/EN em `Loc.cs`.
- Nunca fazer push direto para `main`: branch + PR.

## Abordagens consideradas
1. **Como o Autocarro:** A/D para andar, Espaço para saltar, Shift para sprint, S para agachar, Shift+S para
   deslizar. Dava mais controlo e reaproveitava o movimento do `BusPhase`, mas eram cinco teclas.
2. **Corrida automática (escolhida pelo Simão):** avança sozinho, e só há salto, sprint e deslize. É mais
   simples de jogar e o perigo vem de trás, o que encaixa com uma perseguição.

## O que foi decidido
**Pelo Simão:**
- corrida automática;
- S faz um slide;
- Shift faz sprint, com uma barra de stamina pequena no canto inferior esquerdo;
- perde quando é apanhado pela multidão (as pessoas saltam-lhe para cima e embrulham-no);
- ganha quando chega ao carro e entra, com uma linha de chegada atrás do carro;
- o pensamento fica na metade de baixo do ecrã;
- os obstáculos são árvores, arbustos, bancos e bebedouros, e há pássaros.

**Propostas minhas** (marcadas **[proposta]**; o Simão pode mudar qualquer uma):

### Situação (real, ecrã inteiro)
Corre num parque calmo, com outras pessoas a passear e a fazer jogging. Salta para cima de uma poça, que
afinal é lama, e fica castanho dos pés à cabeça. Fica de cara vermelha e as pessoas olham um instante.
Aparece o balão do pensamento, por exemplo "Toda a gente viu. Vêm atrás de mim!" **[proposta]**.

### Minijogo (pensamento, metade de baixo)
- O parque vira maratona: fitas, grades, cartazes, papelinhos no ar. O mundo fica saturado, como nos outros
  pensamentos. Não vai rodado **[proposta]**.
- O herói corre para a direita a uma **velocidade base**. Com Shift corre mais depressa enquanto houver
  stamina. A stamina gasta-se com o Shift premido e recupera sozinha quando o largas. Se chega a zero, o sprint
  só volta quando a barra recuperar um pouco **[proposta]**.
- **A multidão** vem atrás à mesma velocidade base que ele: só ganha terreno quando ele tropeça. Ver a
  multidão no ecrã chega para perceber o perigo.
- **O Shift é só um impulso (decisão do Simão):** não é obrigatório. Quem nunca o usa pode ganhar se não
  tropeçar muito. Serve para fugir quando a multidão está muito perto, depois de um erro.
- **Ensinar os controlos:** no início aparece a dica "Shift: correr · S: deslizar" (`HintKey`). O primeiro ramo
  e o primeiro pássaro aparecem cedo, com espaço livre à volta, para treinar o S sem castigo **[proposta]**.
- **O medidor de vergonha mostra a distância à multidão** **[proposta]**: quanto mais perto, mais cheio. Quando
  enche, a multidão apanha-o. Assim o medidor que já existe passa a contar o perigo.
  O `ShameMeter` precisa de um `Set(valor)` que acompanhe a distância sem o flash, o tremor e o som de cada
  `Add` (esses ficam só para os tropeções). No relatório, "Vergonha: N%" mostra o pior momento, ou seja, a
  vez em que a multidão esteve mais perto **[proposta]**.
- **Obstáculos** (cada um pede uma ação, e o desenho diz qual) **[proposta]**:
  - arbustos, bancos e bebedouros: **saltar**;
  - árvores com um ramo baixo atravessado: **deslizar** por baixo;
  - pássaros a voar à altura da cabeça: **deslizar** (ou saltar por cima, se o salto for alto).
- **Bater num obstáculo** faz tropeçar: fica lento um instante, a multidão ganha terreno e a câmara treme.
  Atravessa o obstáculo aos tropeções e não fica preso, como no Autocarro. Um desvio limpo dá estrelinhas e
  afasta um pouco a multidão. **[proposta]**
- **Deslizar (S):** dura cerca de meio segundo e baixa a altura do herói. Não dá para saltar durante o
  deslize. Usar S no ar faz uma descida rápida e desliza ao aterrar **[proposta]**.
- **Fim da pista:** o carro está parado ao fundo, com o arco da linha de chegada por trás. Uma seta pisca por
  cima do carro, como a seta do lugar livre no Autocarro.
- **Duração:** cerca de 40 a 50 segundos numa corrida sem erros. A pista é fixa, com os obstáculos espaçados à
  mão (no máximo 2 seguidos), como no Autocarro **[proposta]**.

### O real (metade de cima) durante o minijogo
Ele faz jogging normal no parque, sujo de lama, e imita em pequeno o pensamento: salto = pulinho, tropeção =
escorregadela, deslize = baixa-se. As pessoas à volta continuam a passear e ninguém o persegue.
**[proposta]**

### Perder (apanhado)
A multidão alcança-o, as pessoas saltam-lhe para cima uma a uma e fica um monte de gente com ele embrulhado
por baixo (pó e estrelinhas). Depois aparece "A vergonha ganhou. Outra vez!" e a fase repete-se sem a
história. É preciso que o `PhaseBase` deixe a fase mostrar esta animação antes da legenda de falhanço (por
exemplo, um `virtual IEnumerator Caught()`).

### Ganhar
Chega ao carro e entra: a porta fecha, o carro arranca e passa a linha de chegada, com confetes. A multidão
pára, desiludida. De volta ao real: entra no carro, todo enlameado, e vai embora.
Visto de fora, por exemplo: "Pisou uma poça e foi para o carro. Ninguém correu atrás dele." **[proposta]**

### Relatório (exemplos) [proposta]
- Vergonha: N%
- Lama: até às orelhas
- Perseguidores reais: 0 (um cão, talvez)
- Carro: precisa de ser lavado

## O que fica para quem constrói
- Números iniciais (velocidades, stamina, distâncias, tempos) como `[SerializeField]`, afinados a jogar.
- Novo modo no `SplitScreen` com o pensamento em baixo (por exemplo, `ThoughtBottom`). O medidor de vergonha
  continua na linha entre as metades.
- Controlos novos em `Controls`: `SprintHeld()` (Shift, e um botão do comando) e `SlidePressed()` (S, ↓ e um
  botão do comando), com campos para o bot (`BotSprint`, `BotSlide`).
- Poses novas em `CharacterView`: deslizar (e, se der, sujo de lama: pode ser uma folha à parte
  `hero_park_muddy` em vez de uma cor por cima).
- Arte nova em `tools/art`: fundos `park_real` e `park_thought`; obstáculos `tree_branch`, `bush`, `park_bench`
  e `fountain`; `bird` com 2 frames; `car`; `finish_arch`; `mud_puddle`; `hands_park`; heróis `hero_park` e
  `hero_park_thought`. A multidão usa os `extra_*`.
- Som: música `music_park` e efeitos `slide`, `splash_mud`, `crowd_loop`, `car_door`. Reaproveitar os
  existentes quando servirem.
- Cena `Park.unity`, `GameFlow.Park`, entrada no Build Scenes e no menu Tools (`Play: Parque`). O
  `SalonPhase.NextScene` passa a `GameFlow.Park`, e `ParkPhase.NextScene = GameFlow.ComingSoon`. Atualizar
  o ecrã "Em breve" se ainda falar do Cabeleireiro.
- O bot (`DevAutoPlay`) tem de saber jogar o Parque: saltar obstáculos baixos, deslizar nos ramos e nos
  pássaros, e fazer sprint quando a multidão está perto.
- Atualizar `docs/design.md`, `docs/memoria/estado.md`, `docs/memoria/estrutura.md` e `docs/creditos.md`.
