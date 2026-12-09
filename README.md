# Not My Body

> Sempre que adormece, acorda no corpo de outra pessoa… e vive uma vergonha do dia a dia.

Jogo 2D feito em Unity para a game jam **"Up Side Down"**. O jogador controla o **pensamento intrusivo exagerado** do protagonista, num ecrã dividido entre o **real** (contido, cores dessaturadas) e o **pensamento** (cartoon, saturado e exagerado). No fim de cada fase, visto de fora, quase nada aconteceu.

Tom cómico, do género "isto já me aconteceu".

**Joga no itch.io:** https://ribeiro-md.itch.io/not-my-body

## Como se joga

Cada fase segue o mesmo ciclo:

1. Dormir e acordar noutro corpo.
2. Uma situação embaraçosa do dia a dia.
3. O ecrã divide-se: o minijogo acontece no pensamento, e o "eu real" imita em pequeno (um salto vira um pulinho, um choque vira um tropeção).
4. Regresso à realidade, com "Visto de fora: …" e um relatório cómico.

Entre as duas metades há um **medidor de vergonha**. Sobe quando falhas e desce quando acertas. Se encher, repetes a fase.

### Fases

| Fase | Ecrã | Objetivo |
| --- | --- | --- |
| **Autocarro** | cima / baixo (o pensamento está de pernas para o ar) | Chegar ao único lugar livre. Salta os obstáculos e o rolo compressor que anda de uma ponta à outra do autocarro. |
| **Padaria** | esquerda / direita | Deram-te o pão errado e ele virou monstro. Rega-o com a mangueira até murchar e desfaz as migalhas que ele cospe. |
| **Cabeleireiro** | esquerda (pensamento) / direita (real), sem inverter | O corte ficou mal feito e queres o reembolso: luta de palavras contra o cabeleireiro. Clica para atirar palavras, salta e foge das dele. |
| Sala de aula, Apresentação | — | Em breve |

### Controlos

| Ação | Teclado / rato | Comando |
| --- | --- | --- |
| Mover (Autocarro) | A / D ou ← / → | Stick esquerdo |
| Saltar (Autocarro) | Espaço, W ou ↑ | A |
| Regar (Padaria) | Clicar na torneira, depois segurar o botão esquerdo e apontar com o rato | — |
| Andar / saltar (Padaria) | A / D, Espaço | — |
| Pausa | Esc ou P | — |

O jogo tem menu, opções (música, efeitos, língua **PT/EN**, ecrã inteiro), pausa e créditos.

## Correr o projeto

**Requisitos:** Unity **6000.4.7f1** (Universal 2D / URP) e Input System 1.19.

1. Clona o repositório e abre a pasta no Unity Hub.
2. As cenas não estão no repositório. Cria-as com **Tools > Not My Body > Build Scenes**.
3. Abre `Assets/Scenes/Menu.unity` e carrega em **Play**.

Cenas: `Menu`, `Bus`, `Bakery`, `Salon`, `ComingSoon` e `Credits`.

### Ferramentas no editor (`Tools > Not My Body`)

- **Build Scenes**: cria todas as cenas.
- **Refresh Assets**: reimporta a arte e o som depois de os gerares de novo.
- **Auto Play (bot)**: um bot joga Autocarro → Padaria → Em breve do início ao fim.
- **Menu Tour (bot)**: um bot percorre menus, opções, PT/EN, créditos, pausa e o final.

## Arte e som gerados por código

Toda a pixel art e todo o áudio são gerados por scripts Python. O resultado é igual em todas as execuções.

```bash
python tools/art/generate.py     # Python 3.12 + Pillow + numpy → Assets/Art/
python tools/audio/generate.py   # Python 3.12 + numpy        → Assets/Audio/
```

Depois corre **Tools > Not My Body > Refresh Assets** no Unity.

- `tools/art/`: personagens chibi 24x32, cenários 320x180, adereços e UI. Paleta de 32 cores, PPU 16. Ver [`tools/art/README.md`](tools/art/README.md).
- `tools/audio/`: sintetizador chiptune com tracker de texto (pulse, triângulo, ruído) e SFX. Ver [`tools/audio/README.md`](tools/audio/README.md).

## Estrutura

```
Assets/
  Scripts/
    Core/     ecrã dividido, controlos, áudio, efeitos, localização (PT/EN)
    Phases/   PhaseBase, BusPhase, BakeryPhase
    UI/       menu, opções, pausa, medidor de vergonha, créditos, Em breve
    Editor/   ferramentas do menu Tools > Not My Body
    Dev/      bot de teste automático
  Art/  Audio/
tools/        geradores de arte e som (Python)
docs/         design, horário da jam, créditos, notas do projeto
```

## Documentação

- [`docs/design.md`](docs/design.md): design do jogo
- [`docs/jam.md`](docs/jam.md): horário da jam
- [`docs/creditos.md`](docs/creditos.md): créditos e licenças, incluindo o que foi feito com IA
- [`docs/memoria/`](docs/memoria/): estado, estrutura e decisões (pode abrir-se no Obsidian)

## Plataformas

Windows e WebGL, publicado no [itch.io](https://ribeiro-md.itch.io/not-my-body).

## Créditos

Feito por **Diogo Ferreira** ([@yeezy3R](https://github.com/yeezy3R)), **Simão Barreto** e **Daniel Ribeiro**. A arte, o som e o código foram feitos com ajuda de IA. Os detalhes estão em [`docs/creditos.md`](docs/creditos.md).
