using System;
using System.Collections.Generic;
using UnityEngine;

// Textos do jogo em PT e EN num só sítio. Uso: Loc.T("menu.play") ou Loc.T("report.shame", 12).
public static class Loc
{
    public enum Lang { PT, EN }

    public static event Action Changed;

    public static Lang Current
    {
        get => (Lang)PlayerPrefs.GetInt("lang", Application.systemLanguage == SystemLanguage.Portuguese ? 0 : 1);
        set
        {
            PlayerPrefs.SetInt("lang", (int)value);
            Changed?.Invoke();
        }
    }

    public static string T(string key, params object[] args)
    {
        if (!Table.TryGetValue(key, out var pair)) return key;
        string s = Current == Lang.PT ? pair.pt : pair.en;
        return args.Length > 0 ? string.Format(s, args) : s;
    }

    private static readonly Dictionary<string, (string pt, string en)> Table = new()
    {
        // Menu e opções
        ["menu.play"] = ("Jogar", "Play"),
        ["menu.options"] = ("Opções", "Options"),
        ["menu.credits"] = ("Créditos", "Credits"),
        ["menu.about"] = ("Sobre nós", "About us"),
        ["menu.chapters"] = ("Capítulos", "Chapters"),
        ["chapters.title"] = ("Capítulos", "Chapters"),
        ["about.title"] = ("Mais dos criadores", "More from the creators"),
        ["about.github"] = ("GitHub", "GitHub"),
        ["about.portfolio"] = ("Portefólio", "Portfolio"),
        ["menu.tagline"] = ("Por fora, nada. Por dentro, tudo de pernas para o ar.", "Outside, nothing. Inside, everything upside down."),
        ["opt.title"] = ("Opções", "Options"),
        ["opt.music"] = ("Música", "Music"),
        ["opt.sfx"] = ("Efeitos", "Sound effects"),
        ["opt.lang"] = ("Língua: Português", "Language: English"),
        ["opt.controls"] = ("Controlos", "Controls"),
        ["ui.back"] = ("Voltar", "Back"),
        ["ui.continue"] = ("Continuar", "Continue"),
        ["ui.skip"] = ("Clica ou carrega em Espaço", "Click or press Space"),
        ["ui.pressContinue"] = ("Carrega em Espaço para continuar", "Press Space to continue"),
        ["pause.title"] = ("Pausa", "Paused"),
        ["pause.resume"] = ("Continuar", "Resume"),
        ["pause.restart"] = ("Repetir fase", "Restart phase"),
        ["pause.menu"] = ("Menu principal", "Main menu"),
        ["ctl.title"] = ("Controlos", "Controls"),
        ["ctl.general"] = ("Geral", "General"),
        ["ctl.menuNote"] = ("Abre isto durante uma fase para veres os controlos dela.", "Open this during a phase to see its controls."),
        ["ctl.h.keys"] = ("Teclado e rato", "Keyboard and mouse"),
        ["ctl.h.pad"] = ("Comando", "Gamepad"),
        ["ctl.h.action"] = ("Ação", "Action"),
        ["ctl.k.pause"] = ("Esc / P", "Esc / P"),
        ["ctl.p.pause"] = ("Start", "Start"),
        ["ctl.a.pause"] = ("Pausa", "Pause"),
        ["ctl.k.next"] = ("Espaço / Enter / clique", "Space / Enter / click"),
        ["ctl.a.next"] = ("Avançar o texto", "Next text"),
        ["ctl.k.move"] = ("A D / setas", "A D / arrows"),
        ["ctl.p.move"] = ("Manípulo / cruz", "Stick / D-pad"),
        ["ctl.a.move"] = ("Andar", "Walk"),
        ["ctl.k.jump"] = ("Espaço / W / seta cima", "Space / W / up arrow"),
        ["ctl.p.jump"] = ("A", "A"),
        ["ctl.a.jump"] = ("Saltar", "Jump"),
        ["ctl.k.click"] = ("Clique", "Click"),
        ["ctl.p.none"] = ("-", "-"),
        ["ctl.a.tap"] = ("Abrir a torneira", "Open the tap"),
        ["ctl.k.hold"] = ("Segurar o clique", "Hold click"),
        ["ctl.p.spray"] = ("RT", "RT"),
        ["ctl.a.spray"] = ("Regar (aponta o rato)", "Spray (aim with mouse)"),
        ["ctl.a.throw"] = ("Atirar uma palavra", "Throw a word"),
        ["ctl.k.e"] = ("E", "E"),
        ["ctl.p.grab"] = ("X", "X"),
        ["ctl.a.grab"] = ("Pegar no boné", "Grab the cap"),
        ["ctl.k.auto"] = ("(sozinho)", "(automatic)"),
        ["ctl.a.auto"] = ("Corre sempre", "Always running"),
        ["ctl.k.slide"] = ("S / seta baixo", "S / down arrow"),
        ["ctl.p.slide"] = ("B / cruz baixo", "B / D-pad down"),
        ["ctl.a.slide"] = ("Deslizar", "Slide"),
        ["ctl.k.sprint"] = ("Shift", "Shift"),
        ["ctl.p.sprint"] = ("RB", "RB"),
        ["ctl.a.sprint"] = ("Correr mais (gasta stamina)", "Sprint (uses stamina)"),
        ["ctl.k.cough"] = ("Espaço", "Space"),
        ["ctl.a.cough"] = ("Conter a tosse (seta no vermelho)", "Hold the cough (arrow on red)"),

        // Ciclo comum
        ["cycle.hands"] = ("Estas mãos... não são minhas.", "These hands... aren't mine."),
        ["cycle.fail"] = ("A vergonha ganhou. Outra vez!", "Embarrassment won. Again!"),
        ["cycle.shame"] = ("Vergonha", "Embarrassment"),
        ["cycle.outside"] = ("Visto de fora:", "Seen from outside:"),
        ["cycle.report"] = ("Relatório do dia", "Daily report"),
        ["cycle.sleep"] = ("E de repente... sono.", "And suddenly... sleepy."),

        // Introdução: chega da escola e adormece
        ["intro.home"] = ("Fim das aulas. Finalmente em casa.", "School's out. Home at last."),
        ["intro.tired"] = ("Que dia... Estou morto de cansaço.", "What a day... I'm dead tired."),
        ["intro.nap"] = ("Só vou fechar os olhos um bocadinho...", "I'll just close my eyes for a bit..."),
        ["intro.next"] = ("Mas não foi aqui que acordou...", "But that's not where they woke up..."),

        // Fase 1: autocarro
        ["bus.name"] = ("Fase 1 · O Autocarro", "Phase 1 · The Bus"),
        ["bus.thought"] = ("Quero que o chão me engula!", "I want the floor to swallow me!"),
        ["bus.ouch"] = ("*tropeça no degrau*", "*trips on the step*"),
        ["bus.outside"] = ("Tropeçou num degrau e sentou-se. Quase ninguém reparou.", "Tripped on a step and sat down. Hardly anyone noticed."),
        ["bus.r1"] = ("Vergonha: {0}%", "Embarrassment: {0}%"),
        // Quanto mais vergonha, mais gente reparou (BusPhase.NoticedLine).
        ["bus.r2"] = ("Passageiros que repararam: 1 (era um bebé)", "Passengers who noticed: 1 (a baby)"),
        ["bus.r2.few"] = ("Passageiros que repararam: {0} (fingiram que não)", "Passengers who noticed: {0} (pretended they didn't)"),
        ["bus.r2.many"] = ("Passageiros que repararam: {0} (um filmou)", "Passengers who noticed: {0} (one filmed it)"),
        ["bus.r2.all"] = ("Passageiros que repararam: todos os {0} (e o motorista)", "Passengers who noticed: all {0} (and the driver)"),
        ["bus.r3"] = ("Lugar: conquistado", "Seat: conquered"),
        ["bus.r4"] = ("Dignidade: parcialmente recuperada", "Dignity: partially recovered"),

        // Fase 2: padaria
        ["bakery.name"] = ("Fase 2 · A Padaria", "Phase 2 · The Bakery"),
        ["bakery.order"] = ("Queria uma... bola de Berlinda? Berlim! Berlim.", "I'd like a... croissoint? Croissant! Croissant."),
        ["bakery.wrong"] = ("Aqui tem. Uma broa.", "Here you go. Cornbread."),
        ["bakery.thought"] = ("Até o pão se está a rir de mim!", "Even the bread is laughing at me!"),
        ["bakery.tap"] = ("Clica na torneira!", "Click the tap!"),
        ["bakery.fixed"] = ("Ah, era uma bola de Berlim! Leve mais esta, por conta da casa.", "Oh, you meant a croissant! Have this one too, on the house."),
        ["bakery.outside"] = ("Trocou um nome. O padeiro até achou graça.", "Mixed up a name. The baker found it funny."),
        ["bakery.r1"] = ("Vergonha: {0}%", "Embarrassment: {0}%"),
        ["bakery.r2"] = ("Pão: murcho", "Bread: soggy"),
        ["bakery.r3"] = ("Bónus: um bolo grátis", "Bonus: a free pastry"),
        ["bakery.r4"] = ("Dignidade: parcialmente recuperada", "Dignity: partially recovered"),

        // Fase 3: cabeleireiro
        ["salon.name"] = ("Fase 3 · O Cabeleireiro", "Phase 3 · The Hair Salon"),
        ["salon.ask"] = ("Olá! Já é a minha vez?", "Hi! Is it my turn yet?"),
        ["salon.no"] = ("Não.", "No."),
        ["salon.wait"] = ("*espera... e espera...*", "*waits... and waits...*"),
        ["salon.call"] = ("Próximo! Pode sentar-se.", "Next! Take a seat."),
        ["salon.choose"] = ("Que corte vai ser?", "Which haircut will it be?"),
        ["salon.mullet"] = ("Mullet", "Mullet"),
        ["salon.middle"] = ("Risca ao meio", "Middle part"),
        ["salon.done"] = ("Pronto! Ficou um espetáculo.", "Done! It looks amazing."),
        ["salon.refund"] = ("Não gostei nada disto. Quero o reembolso!", "I don't like this at all. I want a refund!"),
        ["salon.never"] = ("Reembolso? Mas está perfeito!", "A refund? But it's perfect!"),
        ["salon.thought"] = ("O cabelo ficou de pernas para o ar. Isto agora é pessoal.", "My hair is upside down. Now it's personal."),
        ["salon.you"] = ("TU", "YOU"),
        ["salon.boss"] = ("CABELEIREIRO", "BARBER"),
        ["salon.hw1"] = ("Está torto!", "It's crooked!"),
        ["salon.hw2"] = ("Reembolso!", "Refund!"),
        ["salon.hw3"] = ("Isto não é o que pedi!", "That's not what I asked for!"),
        ["salon.hw4"] = ("Livro de reclamações!", "Complaints book!"),
        ["salon.hw5"] = ("Tem um buraco!", "There's a hole!"),
        ["salon.hw6"] = ("Quero o meu dinheiro!", "I want my money!"),
        ["salon.bw1"] = ("Está na moda!", "It's trendy!"),
        ["salon.bw2"] = ("Sem reembolsos!", "No refunds!"),
        ["salon.bw3"] = ("Fica-lhe bem!", "It suits you!"),
        ["salon.bw4"] = ("Isso cresce!", "It'll grow back!"),
        ["salon.bw5"] = ("É o estilo!", "It's the style!"),
        ["salon.bw6"] = ("Arte não se devolve!", "Art is non-refundable!"),
        // Chuva: palavras curtas, para caberem em colunas com espaço para fugir.
        ["salon.rain1"] = ("Não!", "No!"),
        ["salon.rain2"] = ("Nunca!", "Never!"),
        ["salon.rain3"] = ("Moda!", "Trendy!"),
        ["salon.give"] = ("Pronto, pronto! Toma lá!", "Fine, fine! Take it!"),
        ["salon.paid"] = ("Aqui tem o seu dinheiro. O cabelo... fica.", "Here's your money. The hair... stays."),
        ["salon.sad"] = ("*sai com o dinheiro... e com o cabelo*", "*leaves with the money... and the hair*"),
        ["salon.outside"] = ("Por dentro, uma guerra. Por fora: pediu o reembolso com educação. O cabelo ficou igual.", "Inside, a war. Outside: politely asked for a refund. The hair stayed the same."),
        ["salon.r1"] = ("Corte: {0} (mal feito)", "Haircut: {0} (botched)"),
        ["salon.r2"] = ("Vida que sobrou: {0}/100", "Health left: {0}/100"),
        ["salon.r3"] = ("Reembolso: 100%", "Refund: 100%"),
        ["salon.cap"] = ("Pelo menos ninguém vê o cabelo.", "At least nobody can see the hair."),
        ["salon.r4cap"] = ("Cabelo: escondido debaixo de um boné", "Hair: hidden under a cap"),
        ["salon.r4"] = ("Cabelo: vai crescer... um dia", "Hair: it'll grow... someday"),

        // Fase 4: parque
        ["park.name"] = ("Fase 4 · O Parque", "Phase 4 · The Park"),
        ["park.splash"] = ("*SPLASH*", "*SPLASH*"),
        ["park.thought"] = ("Toda a gente viu. Vêm atrás de mim!", "Everyone saw. They're coming for me!"),
        ["park.hint"] = ("Shift: correr · S: deslizar", "Shift: sprint · S: slide"),
        ["park.outside"] = ("Pisou uma poça e foi para o carro. Ninguém correu atrás dele.", "Stepped in a puddle and went to the car. Nobody chased him."),
        ["park.r1"] = ("Vergonha (pior momento): {0}%", "Embarrassment (worst moment): {0}%"),
        ["park.r2"] = ("Lama: até às orelhas", "Mud: up to the ears"),
        ["park.r3"] = ("Perseguidores reais: 0 (um cão, talvez)", "Actual chasers: 0 (a dog, maybe)"),
        ["park.r4"] = ("Carro: precisa de ser lavado", "Car: needs a wash"),

        // Fase 5: a Sala de Espera
        ["wait.name"] = ("Fase 5 · A Sala de Espera", "Phase 5 · The Waiting Room"),
        ["wait.cough"] = ("Cof... cof... COF!", "Cough... cough... COUGH!"),
        ["wait.thought"] = ("Não tussas. Não tussas. Estão todos a ouvir...", "Don't cough. Don't cough. Everyone can hear..."),
        ["wait.cof"] = ("COF!", "COUGH!"),
        ["wait.cofSmall"] = ("cof", "cough"),
        ["wait.shh"] = ("Shh!", "Shh!"),
        ["wait.key"] = ("ESPAÇO", "SPACE"),
        ["wait.ticket"] = ("A tua senha: {0} · Agora: {1}", "Your ticket: {0} · Now: {1}"),
        ["wait.next"] = ("Senha {0}, por favor!", "Ticket {0}, please!"),
        ["wait.outside"] = ("Tossiu três vezes numa sala de espera. Ninguém se lembra.", "Coughed three times in a waiting room. Nobody remembers."),
        ["wait.r1"] = ("Vergonha: {0}%", "Embarrassment: {0}%"),
        ["wait.r2"] = ("Tosses: {0} (engolidas: {1})", "Coughs: {0} (swallowed: {1})"),
        ["wait.r3"] = ("Pessoas a olhar: {0} (zangadas: {1})", "People staring: {0} (angry: {1})"),
        ["wait.r3.none"] = ("Pessoas zangadas: 0 (milagre)", "Angry people: 0 (a miracle)"),
        ["wait.r4"] = ("Diagnóstico: constipação. E vergonha.", "Diagnosis: a cold. And embarrassment."),

        // Em breve e fim
        ["soon.title"] = ("Em breve", "Coming soon"),
        ["soon.salon"] = ("Cabeleireiro: pediste \"só as pontinhas\".", "Hair salon: you asked for \"just a trim\"."),
        ["soon.class"] = ("Sala de aula: a mão no ar, e a professora não te vê.", "Classroom: hand up, and the teacher can't see you."),
        ["soon.presentation"] = ("Apresentação: esqueceste-te de tudo. Tudo.", "Presentation: you forgot everything. Everything."),
        ["end.wake"] = ("Acordou. E as mãos... são finalmente as suas.", "Woke up. And the hands... are finally their own."),
        ["end.message"] = ("Nem tudo corre como queremos.\nPor dentro, tudo de pernas para o ar. Por fora, quase nada.\nRespira, ri-te de ti e continua.", "Not everything goes the way we want.\nInside, everything upside down. Outside, almost nothing.\nBreathe, laugh at yourself and keep going."),
        ["end.thanks"] = ("Obrigado por jogares!", "Thanks for playing!"),

        // Créditos
        ["credits.title"] = ("Créditos", "Credits"),
        ["credits.jam"] = ("Feito para a game jam \"Up Side Down\"", "Made for the \"Up Side Down\" game jam"),
        ["credits.team"] = ("EQUIPA", "TEAM"),
        ["credits.made"] = ("Feito com Unity 6 · arte e som gerados por código", "Made with Unity 6 · art and sound generated by code"),
        ["credits.thanks"] = ("Obrigado por jogares!", "Thanks for playing!"),
    };
}
