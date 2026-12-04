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
        ["menu.quit"] = ("Sair", "Quit"),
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

        // Fase 1: autocarro
        ["bus.name"] = ("Fase 1 · O Autocarro", "Phase 1 · The Bus"),
        ["bus.thought"] = ("Quero que o chão me engula!", "I want the floor to swallow me!"),
        ["bus.ouch"] = ("*tropeça no degrau*", "*trips on the step*"),
        ["bus.hint"] = ("←/→ ou A/D para andar · Espaço para saltar\nO rolo vai e vem: salta-lhe por cima! Chega ao lugar livre.", "←/→ or A/D to move · Space to jump\nThe roller goes back and forth: jump over it! Reach the free seat."),
        ["bus.outside"] = ("Tropeçou num degrau e sentou-se. Quase ninguém reparou.", "Tripped on a step and sat down. Hardly anyone noticed."),
        ["bus.r1"] = ("Vergonha: {0}%", "Embarrassment: {0}%"),
        ["bus.r2"] = ("Passageiros que repararam: 1 (era um bebé)", "Passengers who noticed: 1 (a baby)"),
        ["bus.r3"] = ("Lugar: conquistado", "Seat: conquered"),
        ["bus.r4"] = ("Dignidade: parcialmente recuperada", "Dignity: partially recovered"),

        // Fase 2: padaria
        ["bakery.name"] = ("Fase 2 · A Padaria", "Phase 2 · The Bakery"),
        ["bakery.order"] = ("Queria uma... bola de Berlinda? Berlim! Berlim.", "I'd like a... croissoint? Croissant! Croissant."),
        ["bakery.wrong"] = ("Aqui tem. Uma broa.", "Here you go. Cornbread."),
        ["bakery.thought"] = ("Até o pão se está a rir de mim!", "Even the bread is laughing at me!"),
        ["bakery.hint"] = ("Segura o botão do rato e aponta para regar\nAqui está tudo ao contrário: até a água cai para cima! Murcha o pão monstro!", "Hold the mouse button and aim to spray\nEverything is upside down here: even water falls up! Wilt the monster bread!"),
        ["bakery.tap"] = ("Clica na torneira!", "Click the tap!"),
        ["bakery.fixed"] = ("Ah, era uma bola de Berlim! Leve mais esta, por conta da casa.", "Oh, you meant a croissant! Have this one too, on the house."),
        ["bakery.outside"] = ("Trocou um nome. O padeiro até achou graça.", "Mixed up a name. The baker found it funny."),
        ["bakery.r1"] = ("Vergonha: {0}%", "Embarrassment: {0}%"),
        ["bakery.r2"] = ("Pão: murcho", "Bread: soggy"),
        ["bakery.r3"] = ("Bónus: um bolo grátis", "Bonus: a free pastry"),
        ["bakery.r4"] = ("Dignidade: parcialmente recuperada", "Dignity: partially recovered"),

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
        ["credits.body"] = (
            "Not My Body\nGame jam \"Up Side Down\"\n\nIdeia, direção e testes: Diogo\n\nProgramação, arte em pixel e música chiptune:\ngeradas com a ajuda de IA (Claude), a partir de código\n\nFeito com Unity 6\n\nObrigado por jogares!",
            "Not My Body\nGame jam \"Up Side Down\"\n\nIdea, direction and testing: Diogo\n\nProgramming, pixel art and chiptune music:\nmade with the help of AI (Claude), from code\n\nMade with Unity 6\n\nThanks for playing!"),
    };
}
