using System.Collections.Generic;
using System.Linq;
using TileStories;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Services;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // The Lab's guide as its Node tests read it, copied on 2026-12-01 from proj_guides/_4.2_TileStories_Lab: the palace's written
    // tour (src/guide/tour.js D.tour.guideSteps, its tags and kinds), the palace's Go to a time (src/world/step-onwall.js: r:r2 c. 1500,
    // r:r4 the 1580s), Azu's intro lines (src/core/words.js at_in_*), the voice sets of tests/test10l, four rendered lines of
    // voicebench/out/voicesets.js (azure-ryan-duarte: key, text, word times; the structure only, no key file read) and the palace's
    // library (src/guide/ask.js corpus). Text is ASCII (code rule): the Portuguese words lose their accents, which no rule here reads.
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
            LangCell N(string en) => new LangCell { key = "en", value = en };
            var years = new TimeAxisDefinition
            {
                id = "years", kind = TimeAxisKinds.Years, home = "c1700",
                stops = new List<TimeStop>
                {
                    new TimeStop { id = "y1147", date = "1147", name = new List<LangCell> { N("The castle is taken") } },
                    new TimeStop { id = "y1500", date = "c. 1500", name = new List<LangCell> { N("The court moves to the river") } },
                    new TimeStop { id = "y1580", date = "1580s", name = new List<LangCell> { N("The Torreao rises") } },
                    new TimeStop { id = "c1700", date = "c. 1700", name = new List<LangCell> { N("As painted") } },
                    new TimeStop { id = "quake", date = "1755", name = new List<LangCell> { N("The earthquake") } },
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

        // tests/test10l's voice sets
        public static List<VoiceSetInfo> Sets() => new List<VoiceSetInfo>
        {
            new VoiceSetInfo { Id = "azure-ryan-duarte", Provider = "azure", Voices = V("en-GB-RyanNeural", "pt-PT-DuarteNeural"), Lines = 596, Name = "Ryan · Duarte (Azure)" },
            new VoiceSetInfo { Id = "azure-sonia-raquel", Provider = "azure", Voices = V("en-GB-SoniaNeural", "pt-PT-RaquelNeural"), Lines = 596, Name = "Sonia · Raquel (Azure)" },
            new VoiceSetInfo { Id = "eleven-a-b", Provider = "eleven", Voices = V("idEN", "idPT"), Lines = 58, Name = "Bella · Luis (ElevenLabs)" },
            new VoiceSetInfo { Id = "edge-sonia-raquel", Provider = "edge", Voices = V("en-GB-SoniaNeural", "pt-PT-RaquelNeural"), Lines = 59, Private = true, Name = "Sonia · Raquel (Edge, this computer only)" },
            new VoiceSetInfo { Id = "gemini-kore-kore", Provider = "gemini", Voices = V("Kore", "Kore"), Lines = 8, Name = "Kore · Kore (Gemini)" },
        };

        private static Dictionary<string, string> V(string en, string pt) => new Dictionary<string, string> { { "en", en }, { "pt", pt } };

        public static VoiceEnv Env() => new VoiceEnv
        {
            LiveKeys = new HashSet<string> { "azure", "eleven" }, LiveAllowed = true, Sets = Sets(),
            Offered = new List<string> { "azure-ryan-duarte", "azure-sonia-raquel", "device" },
            DeviceVoices = new Dictionary<string, List<string>> { { "en", new List<string> { "Natural EN", "Plain EN" } }, { "pt", new List<string> { "Natural PT" } } },
        };

        // Four rendered lines of azure-ryan-duarte (voicesets.js: key, lang, recipe, text, word times)
        public static VoiceLineEntry Hi() => E("97798edb", "Hi! I'm Azu. Kings and queens lived right here, by the river, for a very long time. Want to see their palace?",
            0.05f, 0.613f, 1.475f, 1.725f, 1.738f, 2.325f, 3.188f, 3.538f, 3.55f, 3.625f, 3.638f, 4.062f, 4.075f, 4.325f, 4.338f, 4.562f, 4.575f, 4.9f, 5.05f, 5.188f, 5.2f,
            5.312f, 5.325f, 5.663f, 5.862f, 5.975f, 5.987f, 6.037f, 6.05f, 6.362f, 6.375f, 6.638f, 6.65f, 7.125f, 7.987f, 8.225f, 8.238f, 8.312f, 8.325f, 8.537f, 8.55f, 8.725f, 8.738f, 9.312f);

        public static VoiceLineEntry RoyalHome() => E("35125365", "It was the royal home for about two hundred and fifty years, until it was lost on the first of November, 1755.",
            0.05f, 0.225f, 0.237f, 0.375f, 0.388f, 0.475f, 0.487f, 0.812f, 0.825f, 1.087f, 1.1f, 1.225f, 1.238f, 1.562f, 1.575f, 1.762f, 1.775f, 2.05f, 2.062f, 2.15f, 2.163f,
            2.488f, 2.5f, 3.013f, 3.212f, 3.438f, 3.45f, 3.525f, 3.538f, 3.675f, 3.688f, 4.037f, 4.05f, 4.125f, 4.138f, 4.2f, 4.213f, 4.55f, 4.562f, 4.65f, 4.662f, 5.2f, 5.425f, 6.85f);

        // A Portuguese line (its accents kept in the key's text: the key hashes UTF-8)
        public static VoiceLineEntry Manuel() => E("ce14583a", "Foi D. Manuel I, por volta de 1500.", 0.05f, 0.237f, 0.3f, 1.163f, 0.3f, 1.163f, 0.3f, 1.163f, 1.337f, 1.438f, 1.475f, 1.738f, 1.775f, 1.825f, 1.837f, 2.55f);

        // A Secret line (recipe "secret"); its plain twin is not rendered in the set
        public static VoiceLineEntry Secret()
        {
            var e = E("09691465", "It is in the square by the river, just above the three walkers.", 0.05f, 0.25f, 0.263f, 0.363f, 0.375f, 0.45f, 0.463f, 0.537f, 0.55f, 0.888f, 0.9f, 1.087f, 1.1f, 1.213f, 1.225f, 1.562f, 1.725f, 1.925f, 1.938f, 2.2f, 2.212f, 2.3f, 2.312f, 2.6f, 2.612f, 3.237f);
            e.recipe = "secret";
            return e;
        }

        private static VoiceLineEntry E(string key, string text, params float[] words) => new VoiceLineEntry { key = key, text = text, words = words.ToList() };

        // The palace's library (ask.js corpus, the Lab's demo point)
        public static List<AskDoc> Library() => new List<AskDoc>
        {
            new AskDoc { Id = "b:b_facts", Title = "Quick facts", Text = "Royal home for about 250 years. Lost 1 November 1755." },
            new AskDoc { Id = "b:b_fun", Title = "Fun fact", Text = "The palace had its own opera house, opened in March 1755. It stood for only seven months." },
            new AskDoc { Id = "b:b_story", Title = "Story preview", Text = "The palace by the river. Kings lived here for two and a half centuries." },
            new AskDoc { Id = "b:b_ba", Title = "Before and after", Text = "A slider compares the palace before 1755 with the square today." },
            new AskDoc { Id = "b:b_gal", Title = "Gallery", Text = "Pictures of the square through three centuries." },
            new AskDoc { Id = "b:b_info", Title = "Practical info", Text = "Where: Praca do Comercio. Today an open square. Metro: Terreiro do Paco." },
        };
    }
}
