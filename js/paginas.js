// Páginas da wiki. Cada uma tem PT e EN; o texto é HTML simples (usa as classes de .texto).
// Os números vêm do código do jogo (BusPhase.cs, BakeryPhase.cs) e de docs/design.md.

const spr = (f, nome, w = 72, h = 96) =>
  `<figure><img src="sprites/${f}.png" alt="" style="width:${w}px;height:${h}px;object-fit:cover;object-position:0 0"><span>${nome}</span></figure>`;

export const paginas = [
  {
    slug: 'como-jogar', capa: 'bedroom', rel: ['vergonha', 'real-e-pensamento', 'controlos'],
    pt: {
      titulo: 'Como se joga',
      resumo: 'O ciclo de cada fase: dormir, acordar noutro corpo, a vergonha, o minijogo e o relatório.',
      texto: `
<p>Em <b>Not My Body</b>, o protagonista acorda todas as manhãs no corpo de outra pessoa e tem de sobreviver a uma pequena vergonha do dia a dia. Tu não controlas o corpo: controlas o <b>pensamento intrusivo exagerado</b> que lhe passa pela cabeça.</p>
<h3>O ciclo</h3>
<ol>
  <li><b>Dormir.</b> “E de repente… sono.”</li>
  <li><b>Acordar noutro corpo.</b> Olha para as mãos: “Estas mãos… não são minhas.”</li>
  <li><b>A situação.</b> Um degrau, um balcão, uma fila. Aparece o balão do pensamento.</li>
  <li><b>O ecrã divide-se.</b> De um lado o real, do outro o pensamento. O minijogo acontece no pensamento.</li>
  <li><b>O eu real imita, em pequeno.</b> Um salto no pensamento é um pulinho no real; um choque é um tropeção.</li>
  <li><b>Visto de fora.</b> Volta-se ao real e aparece o que os outros viram (quase nada) e um <b>relatório do dia</b>.</li>
</ol>
<p>Entre as duas metades está o <a href="?p=vergonha">medidor de vergonha</a>. Se encher, “A vergonha ganhou. Outra vez!” e repetes a fase.</p>
<h3>Tom</h3>
<p>Cómico, do género “isto já me aconteceu”. Os pensamentos são exageros de cartoon, nunca coisas graves.</p>`,
    },
    en: {
      titulo: 'How to play',
      resumo: 'The loop of every phase: sleep, wake up in another body, the cringe, the minigame and the report.',
      texto: `
<p>In <b>Not My Body</b>, the protagonist wakes up every morning in someone else's body and has to survive a small everyday embarrassment. You don't control the body: you control the <b>overblown intrusive thought</b> running through their head.</p>
<h3>The loop</h3>
<ol>
  <li><b>Sleep.</b> “And suddenly… sleepy.”</li>
  <li><b>Wake up in another body.</b> Look at the hands: “These hands… aren't mine.”</li>
  <li><b>The situation.</b> A step, a counter, a queue. The thought bubble pops up.</li>
  <li><b>The screen splits.</b> Reality on one side, the thought on the other. The minigame happens in the thought.</li>
  <li><b>The real you copies it, smaller.</b> A jump in the thought is a little hop in reality; a hit is a stumble.</li>
  <li><b>Seen from outside.</b> Back to reality, with what others saw (almost nothing) and a <b>daily report</b>.</li>
</ol>
<p>Between the two halves sits the <a href="?p=vergonha">embarrassment meter</a>. If it fills up, “Embarrassment won. Again!” and you replay the phase.</p>
<h3>Tone</h3>
<p>Comedic, the “this happened to me once” kind. The thoughts are cartoon exaggerations, never anything serious.</p>`,
    },
  },
  {
    slug: 'vergonha', icone: 'shame_icon', rel: ['autocarro', 'padaria'],
    pt: {
      titulo: 'Medidor de vergonha',
      resumo: 'A barra entre as duas metades do ecrã. Sobe quando falhas, desce quando acertas.',
      texto: `
<p>O medidor de vergonha fica desenhado em cima da linha que divide o ecrã. Começa vazio em cada fase e só mexe durante o minijogo (nas cenas de história fica parado).</p>
<ul>
  <li><b>Sobe</b> quando falhas: abana e pisca.</li>
  <li><b>Desce</b> quando acertas.</li>
  <li><b>Cheio</b> (100%): a fase acaba com “A vergonha ganhou. Outra vez!” e começa de novo.</li>
</ul>
<p>O valor no fim aparece no relatório do dia (“Vergonha: 34%”). Com mais de metade, o herói fica corado nas duas metades do ecrã.</p>
<h3>Quanto vale cada coisa</h3>
<div class="tabela"><table>
<tr><th>Fase</th><th>O que aconteceu</th><th>Vergonha</th></tr>
<tr><td>Autocarro</td><td>Tropeçar num obstáculo</td><td>+12%</td></tr>
<tr><td>Autocarro</td><td>Ser apanhado pelo rolo</td><td>+25%</td></tr>
<tr><td>Autocarro</td><td>Saltar um obstáculo sem lhe tocar</td><td>−5%</td></tr>
<tr><td>Padaria</td><td>Levar com uma migalha</td><td>+10%</td></tr>
<tr><td>Padaria</td><td>Cada 10 de vida tirados ao pão monstro</td><td>−3%</td></tr>
</table></div>`,
    },
    en: {
      titulo: 'Embarrassment meter',
      resumo: 'The bar between the two halves of the screen. It goes up when you fail and down when you succeed.',
      texto: `
<p>The embarrassment meter is drawn over the line that splits the screen. It starts empty every phase and only moves during the minigame (it stays frozen during story scenes).</p>
<ul>
  <li><b>Goes up</b> when you fail: it shakes and flashes.</li>
  <li><b>Goes down</b> when you do well.</li>
  <li><b>Full</b> (100%): the phase ends with “Embarrassment won. Again!” and starts over.</li>
</ul>
<p>The final value shows up in the daily report (“Embarrassment: 34%”). Above half, the hero blushes on both halves of the screen.</p>
<h3>What each thing is worth</h3>
<div class="tabela"><table>
<tr><th>Phase</th><th>What happened</th><th>Embarrassment</th></tr>
<tr><td>Bus</td><td>Tripping on an obstacle</td><td>+12%</td></tr>
<tr><td>Bus</td><td>Getting caught by the roller</td><td>+25%</td></tr>
<tr><td>Bus</td><td>Clearing an obstacle without touching it</td><td>−5%</td></tr>
<tr><td>Bakery</td><td>Getting hit by a crumb</td><td>+10%</td></tr>
<tr><td>Bakery</td><td>Every 10 HP taken from the monster bread</td><td>−3%</td></tr>
</table></div>`,
    },
  },
  {
    slug: 'autocarro', capa: 'bus_thought', rel: ['inimigos', 'vergonha', 'padaria'],
    pt: {
      titulo: 'Fase 1 · O Autocarro',
      resumo: 'Ecrã cima/baixo com o pensamento de pernas para o ar. Salta o rolo e chega ao lugar livre.',
      texto: `
<p>O herói entra no autocarro e <i>*tropeça no degrau*</i>. Pensamento: <b>“Quero que o chão me engula!”</b></p>
<h3>O ecrã</h3>
<p>Dividido <b>cima / baixo</b>. Em baixo, o real: o autocarro visto de lado, os passageiros sentados e um único lugar livre ao fundo. Em cima, o pensamento, com a câmara <b>rodada 180°</b>: o autocarro está de pernas para o ar, que é o tema da jam. Esquerda e direita seguem o ecrã, e o salto vai em direção ao meio do ecrã.</p>
<h3>Objetivo</h3>
<p>Atravessar o autocarro todo até ao <b>lugar livre</b>, marcado com uma seta. Pelo caminho há 14 obstáculos no chão, alguns juntos para obrigar a saltos seguidos, e um <a href="?p=inimigos">rolo compressor</a> que vai do início ao fim do autocarro e volta, sem parar.</p>
<ul>
  <li>Segurar o botão de salto dá um salto mais alto; largar cedo corta-o.</li>
  <li>Depois de levar com o rolo ficas uns instantes a piscar e não levas outra vez.</li>
  <li>No real, o herói dá pulinhos e tropeções ao mesmo tempo que tu.</li>
</ul>
<h3>Obstáculos</h3>
<div class="linha-spr">
  ${spr('obstacle_bag', 'Saco', 48, 42)}${spr('obstacle_suitcase', 'Mala', 60, 48)}${spr('obstacle_dog', 'Cão', 72, 48)}${spr('obstacle_umbrella', 'Guarda-chuva', 60, 36)}${spr('obstacle_puddle', 'Poça', 72, 18)}
</div>
<h3>Visto de fora</h3>
<p>“Tropeçou num degrau e sentou-se. Ninguém reparou.”</p>
<p><b>Relatório:</b> passageiros que repararam: 1 (era um bebé). Lugar: conquistado. Dignidade: parcialmente recuperada.</p>`,
    },
    en: {
      titulo: 'Phase 1 · The Bus',
      resumo: 'Top/bottom split with the thought upside down. Jump the roller and reach the free seat.',
      texto: `
<p>The hero gets on the bus and <i>*trips on the step*</i>. Thought: <b>“I want the floor to swallow me!”</b></p>
<h3>The screen</h3>
<p>Split <b>top / bottom</b>. Below is reality: the bus seen from the side, seated passengers and a single free seat at the back. Above is the thought, with the camera <b>rotated 180°</b>: the bus is upside down, which is the jam's theme. Left and right follow the screen, and jumping goes towards the middle of the screen.</p>
<h3>Goal</h3>
<p>Cross the whole bus to the <b>free seat</b>, marked with an arrow. On the way there are 14 obstacles on the floor, some grouped to force back-to-back jumps, and a <a href="?p=inimigos">steamroller</a> that drives from one end of the bus to the other and back, non-stop.</p>
<ul>
  <li>Holding jump gives a higher jump; letting go early cuts it short.</li>
  <li>After the roller hits you, you blink for a moment and can't be hit again.</li>
  <li>In reality, the hero hops and stumbles at the same time as you.</li>
</ul>
<h3>Obstacles</h3>
<div class="linha-spr">
  ${spr('obstacle_bag', 'Bag', 48, 42)}${spr('obstacle_suitcase', 'Suitcase', 60, 48)}${spr('obstacle_dog', 'Dog', 72, 48)}${spr('obstacle_umbrella', 'Umbrella', 60, 36)}${spr('obstacle_puddle', 'Puddle', 72, 18)}
</div>
<h3>Seen from outside</h3>
<p>“Tripped on a step and sat down. Nobody noticed.”</p>
<p><b>Report:</b> passengers who noticed: 1 (a baby). Seat: conquered. Dignity: partially recovered.</p>`,
    },
  },
  {
    slug: 'padaria', capa: 'bakery_thought', rel: ['inimigos', 'vergonha', 'em-breve'],
    pt: {
      titulo: 'Fase 2 · A Padaria',
      resumo: 'Ecrã esquerda/direita. O pão errado virou monstro: rega-o até murchar.',
      texto: `
<p>Ao balcão: “Queria uma… bola de Berlinda? Berlim! Berlim.” O padeiro: “Aqui tem. Uma broa.” Pensamento: <b>“Vou mudar de país.”</b></p>
<h3>O ecrã</h3>
<p>Dividido <b>esquerda / direita</b>. À esquerda, o real: o herói a corar ao balcão, com a fila impaciente atrás. À direita, o pensamento: a broa errada transformou-se num <a href="?p=inimigos">pão monstro</a>.</p>
<h3>Como se ganha</h3>
<ol>
  <li><b>Clica na torneira</b> para a abrir e pegar na mangueira.</li>
  <li><b>Segura o botão esquerdo</b> do rato para regar. A água vai para onde apontas.</li>
  <li>Rega o pão até ele <b>murchar</b> por completo (100 de vida).</li>
</ol>
<p>O monstro cospe <b>migalhas</b> contra ti, e mais depressa quando está zangado. A água desfaz as migalhas no ar; se uma te acerta, a vergonha sobe 10%.</p>
<p>O pão vai murchando à medida que perde vida:</p>
<img class="tira px" src="sprites/bread_monster.png" alt="O pão monstro, do mais zangado ao completamente murcho" style="width:448px;image-rendering:pixelated">
<h3>Visto de fora</h3>
<p>O padeiro troca o pão: “Ah, era uma bola de Berlim! Leve mais esta, por conta da casa.” Por fora: “Trocou um nome. O padeiro até achou graça.”</p>
<p><b>Relatório:</b> pão: murcho. Bónus: um bolo grátis. Dignidade: parcialmente recuperada.</p>`,
    },
    en: {
      titulo: 'Phase 2 · The Bakery',
      resumo: 'Left/right split. The wrong bread turned into a monster: spray it until it wilts.',
      texto: `
<p>At the counter: “I'd like a… croissoint? Croissant! Croissant.” The baker: “Here you go. Cornbread.” Thought: <b>“I'm moving to another country.”</b></p>
<h3>The screen</h3>
<p>Split <b>left / right</b>. On the left, reality: the hero blushing at the counter, with an impatient queue behind. On the right, the thought: the wrong loaf has turned into a <a href="?p=inimigos">monster bread</a>.</p>
<h3>How to win</h3>
<ol>
  <li><b>Click the tap</b> to turn it on and grab the hose.</li>
  <li><b>Hold the left mouse button</b> to spray. The water goes where you aim.</li>
  <li>Spray the bread until it <b>wilts</b> completely (100 HP).</li>
</ol>
<p>The monster spits <b>crumbs</b> at you, faster when it's angry. Water dissolves crumbs mid-air; if one hits you, embarrassment goes up 10%.</p>
<p>The bread wilts as it loses HP:</p>
<img class="tira px" src="sprites/bread_monster.png" alt="The monster bread, from angriest to fully wilted" style="width:448px;image-rendering:pixelated">
<h3>Seen from outside</h3>
<p>The baker swaps the bread: “Oh, you meant a croissant! Have this one too, on the house.” From outside: “Mixed up a name. The baker found it funny.”</p>
<p><b>Report:</b> bread: soggy. Bonus: a free pastry. Dignity: partially recovered.</p>`,
    },
  },
  {
    slug: 'em-breve', capa: 'soon_salon', rel: ['padaria', 'como-jogar'],
    pt: {
      titulo: 'Em breve',
      resumo: 'Cabeleireiro, Sala de aula e Apresentação: as fases que ficaram para depois da jam.',
      texto: `
<p>A ideia era ter cinco fases. Com 48 horas de jam, ficaram duas jogáveis; as outras três aparecem no ecrã <b>“Em breve”</b>, cada uma com uma imagem e uma frase.</p>
<div class="tabela"><table>
<tr><th></th><th>Fase</th><th>A vergonha</th></tr>
<tr><td><img class="px" src="sprites/soon_salon.png" alt="" style="width:96px"></td><td>Cabeleireiro</td><td>Pediste “só as pontinhas”.</td></tr>
<tr><td><img class="px" src="sprites/soon_class.png" alt="" style="width:96px"></td><td>Sala de aula</td><td>A mão no ar, e a professora não te vê.</td></tr>
<tr><td><img class="px" src="sprites/soon_presentation.png" alt="" style="width:96px"></td><td>Apresentação</td><td>Esqueceste-te de tudo. Tudo.</td></tr>
</table></div>
<h3>O fim da demo</h3>
<p>Depois do “Em breve”, o herói acorda: “E as mãos… são as dele.” A mensagem final é:</p>
<p class="nota">Nem tudo corre como queremos.<br>Às vezes basta respirar, rir de nós próprios e continuar.</p>`,
    },
    en: {
      titulo: 'Coming soon',
      resumo: 'Hair salon, Classroom and Presentation: the phases left for after the jam.',
      texto: `
<p>The plan was five phases. With a 48-hour jam, two made it in as playable; the other three appear on the <b>“Coming soon”</b> screen, each with a picture and a line.</p>
<div class="tabela"><table>
<tr><th></th><th>Phase</th><th>The cringe</th></tr>
<tr><td><img class="px" src="sprites/soon_salon.png" alt="" style="width:96px"></td><td>Hair salon</td><td>You asked for “just a trim”.</td></tr>
<tr><td><img class="px" src="sprites/soon_class.png" alt="" style="width:96px"></td><td>Classroom</td><td>Hand up, and the teacher can't see you.</td></tr>
<tr><td><img class="px" src="sprites/soon_presentation.png" alt="" style="width:96px"></td><td>Presentation</td><td>You forgot everything. Everything.</td></tr>
</table></div>
<h3>The end of the demo</h3>
<p>After “Coming soon”, the hero wakes up: “And the hands… are their own.” The final message is:</p>
<p class="nota">Not everything goes the way we want.<br>Sometimes all it takes is to breathe, laugh at ourselves and keep going.</p>`,
    },
  },
  {
    slug: 'inimigos', capa: 'roller', icone: true, frame: [64, 48, 2], rel: ['autocarro', 'padaria'],
    pt: {
      titulo: 'Rolo, pão monstro e companhia',
      resumo: 'Tudo o que o pensamento atira contra ti: o rolo compressor, o pão monstro e as migalhas.',
      texto: `
<h3>Rolo compressor</h3>
<img class="tira px" src="sprites/roller.png" alt="" style="width:256px;image-rendering:pixelated">
<p>Só existe no pensamento do <a href="?p=autocarro">Autocarro</a>. Começa atrás de ti e anda <b>de uma ponta à outra do autocarro, ida e volta, sem parar</b> (mais depressa a ir do que a voltar). A única forma de passar é <b>saltar-lhe por cima</b>: se estiveres baixo demais quando ele passa, apanha-te.</p>
<ul><li>Apanhado pelo rolo: <b>+25%</b> de vergonha, o jogo congela por um instante e ficas a piscar.</li></ul>
<h3>Pão monstro</h3>
<img class="tira px" src="sprites/bread_monster.png" alt="" style="width:448px;image-rendering:pixelated">
<p>A broa errada da <a href="?p=padaria">Padaria</a>. Tem <b>100 de vida</b>; cada gota de água tira 0,6. Ataca de 1,9 em 1,9 segundos, e de 1,25 em 1,25 quando fica zangado.</p>
<h3>Migalhas</h3>
<p><img class="px" src="sprites/crumb.png" alt="" style="width:32px;image-rendering:pixelated"></p>
<p>O pão cospe-as num arco até ti. Rega-as para as desfazer antes de chegarem. Cada uma que acerta: <b>+10%</b>.</p>`,
    },
    en: {
      titulo: 'Roller, monster bread and friends',
      resumo: 'Everything the thought throws at you: the steamroller, the monster bread and the crumbs.',
      texto: `
<h3>Steamroller</h3>
<img class="tira px" src="sprites/roller.png" alt="" style="width:256px;image-rendering:pixelated">
<p>Only exists in the <a href="?p=autocarro">Bus</a> thought. It starts behind you and drives <b>from one end of the bus to the other and back, non-stop</b> (faster going than coming back). The only way past is to <b>jump over it</b>: if you're too low when it passes, it gets you.</p>
<ul><li>Caught by the roller: <b>+25%</b> embarrassment, the game freezes for a moment and you blink.</li></ul>
<h3>Monster bread</h3>
<img class="tira px" src="sprites/bread_monster.png" alt="" style="width:448px;image-rendering:pixelated">
<p>The wrong loaf from the <a href="?p=padaria">Bakery</a>. It has <b>100 HP</b>; each water drop takes 0.6. It attacks every 1.9 seconds, every 1.25 when angry.</p>
<h3>Crumbs</h3>
<p><img class="px" src="sprites/crumb.png" alt="" style="width:32px;image-rendering:pixelated"></p>
<p>The bread spits them at you in an arc. Spray them to dissolve them before they land. Each one that hits: <b>+10%</b>.</p>`,
    },
  },
  {
    slug: 'personagens', capa: 'hero_self', icone: true, frame: [24, 32, 10], rel: ['real-e-pensamento', 'como-jogar'],
    pt: {
      titulo: 'Personagens',
      resumo: 'O protagonista, os corpos onde acorda, o padeiro e os passageiros.',
      texto: `
<p>Todas as personagens são chibi de 24×32 píxeis, com 10 frames cada: parado, a andar, a saltar, a tropeçar, sentado e corado.</p>
<div class="linha-spr">
  ${spr('hero_self', 'O próprio')}${spr('hero_bus', 'Corpo do autocarro')}${spr('hero_bakery', 'Corpo da padaria')}${spr('npc_baker', 'Padeiro')}
</div>
<h3>O protagonista</h3>
<p>Nunca sabemos bem como é: cada noite acorda num corpo diferente. Só no fim da demo acorda no seu, e as mãos são finalmente as dele.</p>
<h3>Versões do pensamento</h3>
<p>Cada corpo tem uma versão para o pensamento, mais saturada e exagerada:</p>
<div class="linha-spr">
  ${spr('hero_bus_thought', 'Autocarro (pensamento)')}${spr('hero_bakery_thought', 'Padaria (pensamento)')}
</div>
<h3>Figurantes</h3>
<p>Há 14 figurantes para os passageiros do autocarro e a fila da padaria.</p>
<div class="linha-spr">
  ${[1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14].map(n => spr('extra_' + String(n).padStart(2, '0'), '', 48, 64)).join('')}
</div>`,
    },
    en: {
      titulo: 'Characters',
      resumo: 'The protagonist, the bodies they wake up in, the baker and the passengers.',
      texto: `
<p>Every character is a 24×32 pixel chibi with 10 frames: idle, walking, jumping, tripping, sitting and blushing.</p>
<div class="linha-spr">
  ${spr('hero_self', 'Themself')}${spr('hero_bus', 'Bus body')}${spr('hero_bakery', 'Bakery body')}${spr('npc_baker', 'Baker')}
</div>
<h3>The protagonist</h3>
<p>We never really know what they look like: every night they wake up in a different body. Only at the end of the demo do they wake up in their own, and the hands are finally theirs.</p>
<h3>Thought versions</h3>
<p>Each body has a thought version, more saturated and exaggerated:</p>
<div class="linha-spr">
  ${spr('hero_bus_thought', 'Bus (thought)')}${spr('hero_bakery_thought', 'Bakery (thought)')}
</div>
<h3>Extras</h3>
<p>There are 14 extras for the bus passengers and the bakery queue.</p>
<div class="linha-spr">
  ${[1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14].map(n => spr('extra_' + String(n).padStart(2, '0'), '', 48, 64)).join('')}
</div>`,
    },
  },
  {
    slug: 'real-e-pensamento', capa: 'bakery_real', rel: ['personagens', 'como-jogar'],
    pt: {
      titulo: 'Real e pensamento',
      resumo: 'Porque metade do ecrã é cinzenta e a outra é cartoon: o estilo visual do jogo.',
      texto: `
<p>O jogo mostra sempre dois mundos ao mesmo tempo, e cada um tem o seu aspeto.</p>
<div class="tabela"><table>
<tr><th></th><th>Real</th><th>Pensamento</th></tr>
<tr><td>Cores</td><td>Lavadas, mais escuras e um pouco frias</td><td>Saturadas e brilhantes</td></tr>
<tr><td>O que acontece</td><td>Quase nada: um pulinho, um tropeção, corar</td><td>Rolos compressores, pães monstro, mangueiras</td></tr>
<tr><td>Música</td><td>Calma</td><td>Uma faixa chiptune por fase</td></tr>
</table></div>
<figure><img class="px" src="sprites/bakery_real.png" alt="" style="width:100%;border:4px solid var(--celula-borda)"><figcaption>A padaria no real…</figcaption></figure>
<figure><img class="px" src="sprites/bakery_thought.png" alt="" style="width:100%;border:4px solid var(--celula-borda)"><figcaption>…e a mesma padaria no pensamento.</figcaption></figure>
<h3>Pixel art</h3>
<p>Personagens de 24×32, cenários de 320×180 e uma paleta de 32 cores. Os contornos nunca são pretos: são um roxo-acastanhado escuro. As sombras puxam para o roxo e as luzes para o creme.</p>`,
    },
    en: {
      titulo: 'Reality and thought',
      resumo: 'Why half the screen is grey and the other half is a cartoon: the game\'s visual style.',
      texto: `
<p>The game always shows two worlds at once, and each has its own look.</p>
<div class="tabela"><table>
<tr><th></th><th>Reality</th><th>Thought</th></tr>
<tr><td>Colours</td><td>Washed out, darker and slightly cool</td><td>Saturated and bright</td></tr>
<tr><td>What happens</td><td>Almost nothing: a hop, a stumble, blushing</td><td>Steamrollers, monster bread, hoses</td></tr>
<tr><td>Music</td><td>Calm</td><td>One chiptune track per phase</td></tr>
</table></div>
<figure><img class="px" src="sprites/bakery_real.png" alt="" style="width:100%;border:4px solid var(--celula-borda)"><figcaption>The bakery in reality…</figcaption></figure>
<figure><img class="px" src="sprites/bakery_thought.png" alt="" style="width:100%;border:4px solid var(--celula-borda)"><figcaption>…and the same bakery in the thought.</figcaption></figure>
<h3>Pixel art</h3>
<p>24×32 characters, 320×180 backgrounds and a 32-colour palette. Outlines are never black: they're a dark purple-brown. Shadows lean purple and highlights lean cream.</p>`,
    },
  },
  {
    slug: 'controlos', icone: 'seat_arrow', rel: ['autocarro', 'padaria', 'menus'],
    pt: {
      titulo: 'Controlos',
      resumo: 'Teclado, rato e comando em cada fase.',
      texto: `
<div class="tabela"><table>
<tr><th>Ação</th><th>Teclado / rato</th><th>Comando</th></tr>
<tr><td>Andar (Autocarro)</td><td><code>A</code> / <code>D</code> ou <code>←</code> / <code>→</code></td><td>Stick esquerdo</td></tr>
<tr><td>Saltar (Autocarro)</td><td><code>Espaço</code>, <code>W</code> ou <code>↑</code></td><td><code>A</code></td></tr>
<tr><td>Abrir a torneira (Padaria)</td><td>Clicar na torneira</td><td>—</td></tr>
<tr><td>Regar (Padaria)</td><td>Segurar o botão esquerdo e apontar com o rato</td><td>—</td></tr>
<tr><td>Pausa</td><td><code>Esc</code> ou <code>P</code></td><td>—</td></tr>
<tr><td>Passar as falas</td><td>Clicar ou <code>Espaço</code></td><td>—</td></tr>
</table></div>
<p class="nota">No Autocarro, o pensamento está de pernas para o ar, mas esquerda e direita seguem sempre o ecrã: <code>D</code> é sempre para a direita.</p>`,
    },
    en: {
      titulo: 'Controls',
      resumo: 'Keyboard, mouse and gamepad for each phase.',
      texto: `
<div class="tabela"><table>
<tr><th>Action</th><th>Keyboard / mouse</th><th>Gamepad</th></tr>
<tr><td>Move (Bus)</td><td><code>A</code> / <code>D</code> or <code>←</code> / <code>→</code></td><td>Left stick</td></tr>
<tr><td>Jump (Bus)</td><td><code>Space</code>, <code>W</code> or <code>↑</code></td><td><code>A</code></td></tr>
<tr><td>Turn on the tap (Bakery)</td><td>Click the tap</td><td>—</td></tr>
<tr><td>Spray (Bakery)</td><td>Hold the left button and aim with the mouse</td><td>—</td></tr>
<tr><td>Pause</td><td><code>Esc</code> or <code>P</code></td><td>—</td></tr>
<tr><td>Skip dialogue</td><td>Click or <code>Space</code></td><td>—</td></tr>
</table></div>
<p class="nota">On the Bus the thought is upside down, but left and right always follow the screen: <code>D</code> always goes right.</p>`,
    },
  },
  {
    slug: 'menus', capa: 'menu', rel: ['controlos', 'creditos'],
    pt: {
      titulo: 'Menus e opções',
      resumo: 'Menu principal, opções (música, efeitos, PT/EN, ecrã inteiro), pausa e créditos.',
      texto: `
<p>O menu principal tem <b>Jogar</b>, <b>Opções</b>, <b>Créditos</b> e <b>Sair</b>, sobre uma cidade à noite com outra cidade de pernas para o ar no céu.</p>
<h3>Opções</h3>
<ul>
  <li><b>Música</b> e <b>Efeitos</b>: volume de cada um.</li>
  <li><b>Língua</b>: Português ou English. Na primeira vez escolhe a língua do sistema.</li>
  <li><b>Ecrã inteiro</b>: sim ou não.</li>
</ul>
<p>As escolhas ficam guardadas para a próxima vez.</p>
<h3>Pausa</h3>
<p><code>Esc</code> ou <code>P</code> durante uma fase: <b>Continuar</b>, <b>Repetir fase</b>, <b>Opções</b> e <b>Menu principal</b>. Em pausa o jogo não aceita outros comandos.</p>`,
    },
    en: {
      titulo: 'Menus and options',
      resumo: 'Main menu, options (music, sound effects, PT/EN, fullscreen), pause and credits.',
      texto: `
<p>The main menu has <b>Play</b>, <b>Options</b>, <b>Credits</b> and <b>Quit</b>, over a city at night with another, upside-down city in the sky.</p>
<h3>Options</h3>
<ul>
  <li><b>Music</b> and <b>Sound effects</b>: volume for each.</li>
  <li><b>Language</b>: Português or English. The first time, it picks the system language.</li>
  <li><b>Fullscreen</b>: on or off.</li>
</ul>
<p>Your choices are saved for next time.</p>
<h3>Pause</h3>
<p><code>Esc</code> or <code>P</code> during a phase: <b>Resume</b>, <b>Restart phase</b>, <b>Options</b> and <b>Main menu</b>. While paused, the game ignores other input.</p>`,
    },
  },
  {
    slug: 'criadores', icone: 'logo', rel: ['real-e-pensamento', 'creditos'],
    pt: {
      titulo: 'Para criadores',
      resumo: 'Como abrir o projeto no Unity, as ferramentas do editor e os geradores de arte e som.',
      texto: `
<h3>Correr o projeto</h3>
<p><b>Requisitos:</b> Unity <code>6000.4.7f1</code> (Universal 2D / URP) e Input System 1.19.</p>
<ol>
  <li>Clona o <a href="https://github.com/yeezy3R/Not-My-Body">repositório</a> e abre a pasta no Unity Hub.</li>
  <li>Cria as cenas com <b>Tools › Not My Body › Build Scenes</b>.</li>
  <li>Abre <code>Assets/Scenes/Menu.unity</code> e carrega em <b>Play</b>.</li>
</ol>
<p>Cenas: <code>Menu</code>, <code>Bus</code>, <code>Bakery</code>, <code>ComingSoon</code> e <code>Credits</code>.</p>
<h3>Ferramentas no editor</h3>
<ul>
  <li><b>Build Scenes</b>: cria todas as cenas.</li>
  <li><b>Refresh Assets</b>: reimporta a arte e o som depois de os gerares de novo.</li>
  <li><b>Auto Play (bot)</b>: um bot joga Autocarro → Padaria → Em breve do início ao fim.</li>
  <li><b>Menu Tour (bot)</b>: um bot percorre menus, opções, PT/EN, créditos, pausa e o final.</li>
</ul>
<h3>Arte e som gerados por código</h3>
<p>Toda a pixel art (59 imagens) e todo o áudio (33 sons e músicas) saem de scripts Python. O resultado é sempre igual.</p>
<pre>python tools/art/generate.py     # Pillow + numpy → Assets/Art/
python tools/audio/generate.py   # numpy          → Assets/Audio/</pre>
<p>O áudio é um pequeno sintetizador chiptune (pulse, triângulo, ruído) com um tracker em texto.</p>
<h3>Estrutura</h3>
<pre>Assets/Scripts/
  Core/     ecrã dividido, controlos, áudio, efeitos, PT/EN
  Phases/   PhaseBase, BusPhase, BakeryPhase
  UI/       menu, opções, pausa, medidor de vergonha, créditos
  Editor/   ferramentas do menu Tools › Not My Body
  Dev/      bot de teste automático
tools/      geradores de arte e som
docs/       design, horário da jam, créditos</pre>`,
    },
    en: {
      titulo: 'For creators',
      resumo: 'How to open the project in Unity, the editor tools and the art and sound generators.',
      texto: `
<h3>Running the project</h3>
<p><b>Requirements:</b> Unity <code>6000.4.7f1</code> (Universal 2D / URP) and Input System 1.19.</p>
<ol>
  <li>Clone the <a href="https://github.com/yeezy3R/Not-My-Body">repository</a> and open the folder in Unity Hub.</li>
  <li>Create the scenes with <b>Tools › Not My Body › Build Scenes</b>.</li>
  <li>Open <code>Assets/Scenes/Menu.unity</code> and press <b>Play</b>.</li>
</ol>
<p>Scenes: <code>Menu</code>, <code>Bus</code>, <code>Bakery</code>, <code>ComingSoon</code> and <code>Credits</code>.</p>
<h3>Editor tools</h3>
<ul>
  <li><b>Build Scenes</b>: creates every scene.</li>
  <li><b>Refresh Assets</b>: reimports art and sound after you regenerate them.</li>
  <li><b>Auto Play (bot)</b>: a bot plays Bus → Bakery → Coming soon from start to finish.</li>
  <li><b>Menu Tour (bot)</b>: a bot walks through menus, options, PT/EN, credits, pause and the ending.</li>
</ul>
<h3>Art and sound made from code</h3>
<p>All the pixel art (59 images) and all the audio (33 sounds and tracks) come out of Python scripts. The result is always the same.</p>
<pre>python tools/art/generate.py     # Pillow + numpy → Assets/Art/
python tools/audio/generate.py   # numpy          → Assets/Audio/</pre>
<p>The audio is a small chiptune synth (pulse, triangle, noise) with a text tracker.</p>
<h3>Structure</h3>
<pre>Assets/Scripts/
  Core/     split screen, controls, audio, effects, PT/EN
  Phases/   PhaseBase, BusPhase, BakeryPhase
  UI/       menu, options, pause, embarrassment meter, credits
  Editor/   Tools › Not My Body menu
  Dev/      automated test bot
tools/      art and sound generators
docs/       design, jam schedule, credits</pre>`,
    },
  },
  {
    slug: 'creditos', icone: 'report_stamp', rel: ['criadores'],
    pt: {
      titulo: 'Créditos',
      resumo: 'Quem fez o jogo e o que foi feito com ajuda de IA.',
      texto: `
<p><b>Not My Body</b> foi feito para a game jam <b>“Up Side Down”</b> (dezembro de 2026), em Unity 6, para Windows e WebGL.</p>
<ul>
  <li><b>Ideia, direção e testes:</b> Diogo Ferreira (<a href="https://github.com/yeezy3R">@yeezy3R</a>).</li>
  <li><b>Programação, pixel art e música chiptune:</b> feitas com a ajuda de IA (Claude), a partir de código.</li>
  <li><b>Fonte da interface:</b> a fonte incluída no Unity.</li>
</ul>
<p>Os detalhes e as licenças estão em <a href="https://github.com/yeezy3R/Not-My-Body/blob/main/docs/creditos.md"><code>docs/creditos.md</code></a>.</p>`,
    },
    en: {
      titulo: 'Credits',
      resumo: 'Who made the game and what was made with AI help.',
      texto: `
<p><b>Not My Body</b> was made for the <b>“Up Side Down”</b> game jam (December 2026), in Unity 6, for Windows and WebGL.</p>
<ul>
  <li><b>Idea, direction and testing:</b> Diogo Ferreira (<a href="https://github.com/yeezy3R">@yeezy3R</a>).</li>
  <li><b>Programming, pixel art and chiptune music:</b> made with the help of AI (Claude), from code.</li>
  <li><b>UI font:</b> the font bundled with Unity.</li>
</ul>
<p>Details and licences are in <a href="https://github.com/yeezy3R/Not-My-Body/blob/main/docs/creditos.md"><code>docs/creditos.md</code></a>.</p>`,
    },
  },
];
