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
        ["about.title"] = ("Mais dos criadores", "More from the creators"),
        ["about.github"] = ("GitHub", "GitHub"),
        ["about.portfolio"] = ("Portefólio", "Portfolio"),
        ["menu.tagline"] = ("Por fora, nada. Por dentro, tudo de pernas para o ar.", "Outside, nothing. Inside, everything upside down."),
        ["opt.title"] = ("Opções", "Options"),
        ["opt.music"] = ("Música", "Music"),
        ["opt.sfx"] = ("Efeitos", "Sound effects"),
        ["opt.lang"] = ("Língua: Português", "Language: English"),
        ["opt.fullscreen"] = ("Ecrã inteiro", "Fullscreen"),
        ["opt.on"] = ("Sim", "On"),
        ["opt.off"] = ("Não", "Off"),
        ["ui.back"] = ("Voltar", "Back"),
        ["ui.continue"] = ("Continuar", "Continue"),
        ["ui.skip"] = ("Clica ou carrega em Espaço", "Click or press Space"),
        ["ui.pressContinue"] = ("Carrega em Espaço para continuar", "Press Space to continue"),
        ["pause.title"] = ("Pausa", "Paused"),
        ["pause.resume"] = ("Continuar", "Resume"),
        ["pause.restart"] = ("Repetir fase", "Restart phase"),
        ["pause.menu"] = ("Menu principal", "Main menu"),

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
        ["bus.hint"] = ("Setas ou A/D para andar · Espaço para saltar\nO rolo vai e vem: salta-lhe por cima! Chega ao lugar livre.", "Arrows or A/D to move · Space to jump\nThe roller goes back and forth: jump over it! Reach the free seat."),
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
        ["bakery.hint"] = ("Segura o rato e aponta para regar · A/D anda, Espaço salta\nMurcha o pão monstro!", "Hold the mouse and aim to spray · A/D walk, Space jumps\nWilt the monster bread!"),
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
        ["salon.hint"] = ("A/D para andar · Espaço para saltar · Clica para atirar palavras\nSalta as palavras baixas, fica no chão nas altas, foge das que caem!", "A/D to move · Space to jump · Click to throw words\nJump the low words, stay down for the high ones, dodge the falling ones!"),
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
        ["salon.r4"] = ("Cabelo: vai crescer... um dia", "Hair: it'll grow... someday"),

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
