// The Lab's palace tour, its times and Azu's intro lines, for tests.
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Services;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // The Lab's palace tour, its times and Azu's intro lines, for tests.
    // The Lab's palace tour as its Node tests read it (proj_guides/_4.2_TileStories_Lab): the written tour (src/guide/tour.js
    // D.tour.guideSteps, its tags and kinds), its Go to a time (src/world/step-onwall.js: r:r2 c. 1500, r:r4 the 1580s) and Azu's intro
    // lines (src/core/words.js at_in_*). Text is ASCII (code rule): the Portuguese words lose their accents, which no rule here reads.
    public static class LabGuideFixture
    {
        public static List<ScopeCell> T(string en, string pt) => new List<ScopeCell> { new ScopeCell("en", en), new ScopeCell("pt", pt) };

        public static List<ScopeCell> TA(string enExpert, string enFun) => new List<ScopeCell> { new ScopeCell("en|expert", enExpert), new ScopeCell("en|fun", enFun) };

        // D.tour.guideSteps: g5 and g8 from Normal (a Quick visit leaves them out), g7x Deep only; g2 and g6 Requests, g9 a Quiz
        public static List<GuideStep> PalaceSteps() => new List<GuideStep>
        {
            new GuideStep { id = "g0", view = "main", @ref = "hero", act = "teaser", text = TA("The Ribeira Palace: the royal residence for about two and a half centuries, until the earthquake of 1755. Let us go through what is known of it.", "Hi! I'm {name}. Kings and queens lived right here, by the river, for a very long time. Want to see their palace?") },
            new GuideStep { id = "g1", view = "main", @ref = "b:b_facts", act = "show", text = T("It was the royal home for about two hundred and fifty years, until it was lost on the first of November, 1755.", "Foi casa real durante cerca de duzentos e cinquenta anos, ate se perder a um de novembro de 1755.") },
            new GuideStep { id = "g2", view = "main", @ref = "b:b_fun", act = "show", kind = "request", request_act = "tap", request_on = "flip", text = T("Here is something surprising. Tap the card to flip it.", "Aqui esta algo surpreendente. Toque no cartao para o virar.") },
            new GuideStep { id = "g3", view = "story", @ref = "r:r1", act = "open", text = T("Want to see the palace as it really was? Two hundred and fifty years by the river.", "Quer ver o paco como era de verdade? Duzentos e cinquenta anos a beira-rio.") },
            new GuideStep { id = "g4", view = "story", @ref = "r:r2", act = "read", on_wall = "rp2", on_wall_at = "word", on_wall_word = new List<ScopeCell> { new ScopeCell("en|expert", "16"), new ScopeCell("en|fun", "22"), new ScopeCell("pt|expert", "17"), new ScopeCell("pt|fun", "24") } },
            new GuideStep { id = "g5", view = "story", @ref = "r:r5", act = "show", tags = new ShownTags { imp = 5 }, text = T("Inside: a library of some seventy thousand books, the royal archive, a chapel, and next door a brand new opera house.", "La dentro: uma biblioteca com cerca de setenta mil livros, o arquivo real, uma capela e, ao lado, uma opera acabada de construir.") },
            new GuideStep { id = "g6", view = "story", @ref = "r:r6", act = "show", kind = "request", request_act = "drag", request_on = "compare", text = T("Drag across the picture: the palace before 1755, and the square that took its place.", "Arraste sobre a imagem: o palacio antes de 1755 e a praca que ficou no seu lugar.") },
            new GuideStep { id = "g7", view = "story", @ref = "r:r9", act = "read", on_wall = "quake1755", on_wall_at = "end", more = T("The king and his family were at Belem that morning, outside the city, and were spared.", "O rei e a familia estavam em Belem nessa manha, fora da cidade, e escaparam.") },
            new GuideStep { id = "g7x", view = "story", @ref = "r:r9", act = "show", tags = new ShownTags { imp = 8 }, text = T("What was lost with it: the library of some seventy thousand books and the royal archive, burnt in the fire that followed the earthquake.", "O que se perdeu com ele: a biblioteca de cerca de setenta mil livros e o arquivo real, queimados no incendio que se seguiu ao terramoto.") },
            new GuideStep { id = "g8", view = "main", @ref = "b:b_gal", act = "show", tags = new ShownTags { imp = 5 }, text = T("Back on the card, the gallery shows the square through three centuries.", "De volta ao cartao, a galeria mostra a praca ao longo de tres seculos.") },
            new GuideStep { id = "g9", view = "main", @ref = "b:b_quiz", act = "show", kind = "quiz", text = T("Ready for a question? Which king moved the court to the river? Tap your answer.", "Pronto para uma pergunta? Que rei mudou a corte para o rio? Toque na sua resposta.") },
            new GuideStep { id = "g10", view = "main", @ref = "hero", act = "end", text = T("That was the Ribeira Palace. Ask me anything, or explore on your own.", "Este foi o Paco da Ribeira. Pergunte-me o que quiser, ou explore sozinho.") },
        };

        // The palace's Go to a time (atTour("painting").time)
        public static Dictionary<string, string> PalaceTimes() => new Dictionary<string, string> { { "r:r2", "y1500" }, { "r:r4", "y1580" } };

        // The Lab wall's Years axis, the stops the guide reads (time-plan.js D.wall.time; M1's LabWallTimeFixture has the rest)
        public static TimeRule Time()
        {
            ScopeCell N(string en) => new ScopeCell("en", en);
            var years = new TimeAxisDefinition
            {
                id = "years", kind = TimeAxisKinds.Years, home = "c1700",
                stops = new List<TimeStop>
                {
                    new TimeStop { id = "y1147", date = "1147", name = new List<ScopeCell> { N("The castle is taken") } },
                    new TimeStop { id = "y1500", date = "c. 1500", name = new List<ScopeCell> { N("The court moves to the river") } },
                    new TimeStop { id = "y1580", date = "1580s", name = new List<ScopeCell> { N("The Torreao rises") } },
                    new TimeStop { id = "c1700", date = "c. 1700", name = new List<ScopeCell> { N("As painted") } },
                    new TimeStop { id = "quake", date = "1755", name = new List<ScopeCell> { N("The earthquake") } },
                },
            };
            return new TimeRule(new WallTimeDefinition { axes = new List<TimeAxisDefinition> { years } }, 2026);
        }

        private static IntroLine L(string key, string en, string pt) => new IntroLine { Key = key, Text = en, Names = en.Contains("{point}") || pt.Contains("{point}") };

        // Azu's intro lines (words.js at_in_<set>_<n>), English; MaxWords over both languages
        public static Dictionary<string, List<IntroLine>> IntroLines()
        {
            var all = new List<(IntroLine Line, string Pt)>
            {
                (L("at_in_facts_1", "Some facts to keep in mind as we go.", ""), "Alguns factos para ter em mente ao longo da visita."),
                (L("at_in_facts_2", "Here are the main facts, in a few words.", ""), "Aqui ficam os factos principais, em poucas palavras."),
                (L("at_in_facts_3", "A few key facts, the kind I always like to know.", ""), "Alguns factos essenciais, daqueles que gosto sempre de saber."),
                (L("at_in_facts_4", "There are a few things you might like to know about {point}.", ""), "Ha algumas coisas que talvez goste de saber sobre {point}."),
                (L("at_in_facts_5", "Before we go further, a few facts worth knowing.", ""), "Antes de avancarmos, alguns factos que vale a pena saber."),
                (L("at_in_story_1", "Now for the story, and it's a good one.", ""), "E agora, a historia, que vale mesmo a pena."),
                (L("at_in_story_2", "Let's get to know the story of {point}: there's a lot to discover.", ""), "Vamos conhecer a historia de {point}: ha muito para descobrir."),
                (L("at_in_story_3", "Let me tell you its story; it's full of wonderful details.", ""), "Deixe-me contar-lhe a sua historia, cheia de pormenores maravilhosos."),
                (L("at_in_story_4", "Come with me into the story, page by page.", ""), "Venha comigo para dentro da historia, pagina a pagina."),
                (L("at_in_story_5", "This place has a story worth hearing, so let's open it.", ""), "Este lugar tem uma historia que vale a pena ouvir; vamos abri-la."),
                (L("at_in_pics_1", "Here's something I love:", ""), "Aqui esta algo de que gosto muito:"),
                (L("at_in_pics_2", "Look closely at the pictures:", ""), "Repare bem nas imagens:"),
                (L("at_in_pics_3", "One of my favourite views:", ""), "Uma das minhas vistas favoritas:"),
                (L("at_in_pics_4", "The pictures tell it beautifully:", ""), "As imagens contam-no lindamente:"),
                (L("at_in_pics_5", "Let the pictures take you there:", ""), "Deixe-se levar pelas imagens:"),
                (L("at_in_end_1", "Thank you for exploring {point} with me. Curious about anything? Just ask, or find the next point on the wall.", ""), "Foi um prazer explorar {point} consigo. Alguma curiosidade? Pergunte-me, ou procure o proximo ponto na parede."),
                (L("at_in_end_2", "Thank you for your company. Ask me anything you like, or find another point on the wall.", ""), "Foi bom ter a sua companhia. Pergunte-me o que quiser, ou procure outro ponto na parede."),
            };
            var d = new Dictionary<string, List<IntroLine>>();
            foreach (var (line, pt) in all)
            {
                line.Names = line.Text.Contains("{point}") || pt.Contains("{point}");
                line.MaxWords = System.Math.Max(TourIntroRule.IntroWords(line.Text), TourIntroRule.IntroWords(pt));
                string set = line.Key.Split('_')[2];
                if (!d.ContainsKey(set)) d[set] = new List<IntroLine>();
                line.Index = d[set].Count;
                d[set].Add(line);
            }
            return d;
        }

        // The Lab's points with a card (POINTS' order: the painting first), for the intro lines' seed
        public static readonly IReadOnlyList<string> PointsWithCard = new[] { "painting", "torreao", "terreiro", "tagus" };
    }
}
