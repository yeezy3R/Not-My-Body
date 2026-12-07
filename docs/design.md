# Not My Body — design (game jam "Up Side Down")

**Frase-núcleo:** sempre que adormece, acorda no corpo de outra pessoa e vive uma vergonha do dia a dia;
o jogador controla o pensamento intrusivo exagerado, num ecrã dividido entre o real (contido) e o
pensamento (cartoon). No fim, visto de fora, quase nada aconteceu.

Tom: cómico, "isto já me aconteceu". Pensamentos são exageros de cartoon, nunca morte nem autoagressão.

## Ciclo de cada fase
Dormir → acordar noutro corpo (mãos que não são as dele) → situação → balão do pensamento → ecrã divide-se →
minijogo no pensamento (o "eu real" imita em pequeno: salto = pulinho, dano = tropeção) → regresso à realidade →
"Visto de fora: …" → relatório cómico → dormir.
**Medidor de vergonha** entre as metades: sobe ao falhar, desce ao acertar. Cheio = repete a fase.

## MVP (48 h)
1. **Autocarro** (completo e polido). Ecrã cima/baixo: em baixo o real; em cima o pensamento com a câmara
   rodada 180°. Esquerda/direita seguem o ecrã; o salto vai para o meio do ecrã. Um rolo compressor vem de trás;
   **vai até ao fim do autocarro e volta ao início, sem parar**; é preciso saltar-lhe por cima (mudado a pedido do Diogo, 2026-12-04). Obstáculos no chão obrigam a saltar. Objetivo: o único lugar livre.
   - Vergonha: tropeçar num obstáculo +12%, rolo +25%, saltar limpo um obstáculo −5%.
2. **Padaria**. Ecrã esquerda/direita: à esquerda o real a corar com a fila; à direita, normal (sem inverter, pedido do Diogo 2026-12-04), o pão errado vira monstro.
   Clicar na torneira, pegar na mangueira e segurar o rato para atirar água até o pão murchar.
   O monstro cospe migalhas: a água desfaz-nas; se acertam, +10%. Acertar o monstro baixa a vergonha.
   No fim, o padeiro troca o pão e dá um extra.
3. **Cabeleireiro** (pedido do Diogo, 2026-12-04). Real: entra, pergunta "Já é a minha vez?" - "Não." (dano: o corpo
   fica vermelho um instante + som curto). Espera, é chamado, senta-se e escolhe o corte (mullet ou risca ao meio).
   Uma nuvem tapa o corte (suspense, tesouradas); o cabelo aparece mal feito; pede o reembolso.
   Ecrã lado a lado, **sem inverter** (escolha do Diogo): à esquerda o pensamento (boss fight), à direita o real.
   Luta de palavras: clicar atira palavras para onde está o rato; o cabeleireiro defende-se com palavras (anulam-se
   ao chocar) e ataca com palavras baixas (saltar), altas (ficar no chão) e, a meio da vida, chuva (fugir).
   Vida 100 para os dois: palavra do herói -10, do cabeleireiro -8. Vida 0 = repete a luta (salta a história).
   No fim recebe o reembolso, mas sai triste, com o cabelo na mesma.
4. **Parque** (pedido do Simão, 2026-12-06; design em `docs/superpowers/specs/2026-12-06-fase4-parque-design.md`).
   Real: a correr no parque, salta para uma poça de lama e fica todo sujo. Ecrã cima/baixo com o **pensamento em baixo**:
   o parque vira maratona e toda a gente o persegue. Corrida automática; Espaço salta (arbustos, bancos, bebedouros),
   S desliza (ramos baixos, pássaros), Shift dá um impulso com stamina (barra no canto inferior esquerdo).
   A multidão corre à mesma velocidade e só se aproxima quando ele tropeça; o medidor mostra a distância (cheio = apanhado:
   saltam-lhe todos para cima). Ganha ao entrar no carro (arco da meta atrás do carro).
5. Sala de aula e Apresentação: ecrã **"Em breve"** (imagem + frase cada).
5. Menu, opções (música, efeitos, língua PT/EN, controlos da fase atual), pausa (Esc) e créditos.
5. Fim da demo: mensagem final "Nem tudo corre como queremos…".

## Controlos
- Autocarro: A/D ou ←/→ (segundo o ecrã), Espaço/W/↑ salta. Comando: stick + A.
- Padaria: rato: clicar na torneira, segurar o botão esquerdo para regar, apontar com o rato.
- Esc/P: pausa.

## Estilo
Pixel art, personagens chibi 24x32 originais (gerador próprio em `tools/`), cenas vistas de lado, PPU 16.
Real: cores dessaturadas. Pensamento: saturado e exagerado. Som retro e chiptune (uma faixa por fase + jingles).

## Técnico
Unity 6000.4.7f1, Universal 2D. Duas câmaras com viewport (`SplitScreen`), mundos separados em Y.
Cenas: `Menu`, `Bus`, `Bakery`, `ComingSoon`, `Credits`. Windows + WebGL (itch.io).
