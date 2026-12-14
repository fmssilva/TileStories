using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.WallTime;
using TileStories.Services;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // The Lab wall's time, places, pictures and looks, as the Lab's Node tests read them (tests/test14f, 14h, 14n, 14p, 14t load
    // core/*.js, world/places.js and world/time-plan.js and test against D.wall.time, D.wall.pois, D.media, D.effects.looks). Copied
    // from the Lab on 2026-11-30 (its src/ at commit 6bff721). Text is ASCII (code rule): the Portuguese words lose their accents
    // here, which no rule reads. NowYear is the test's, never the machine's clock.
    public static class LabWallTimeFixture
    {
        public const int NowYear = 2026;
        public static readonly string[] Languages = { "en", "pt" };

        // The Lab's axis ids (the rules find the axes by kind; a test names them by these)
        public const string YearsId = "years";
        public const string DayId = "day";

        // Lisbon, the Lab wall's site (Lab SUN_RULES.lisbon; in Unity geo.json's site)
        public const double SiteLatitude = 38.7077;
        public const double SiteLongitude = -9.1365;

        public static List<ScopeCell> T(string en, string pt) =>
            new List<ScopeCell> { new ScopeCell { key = "en", value = en }, new ScopeCell { key = "pt", value = pt } };

        // A name as time.json v2 holds it: one word, a cell per language and audience; Fun's own words where the Lab wrote them
        public static List<ScopeCell> Named(List<ScopeCell> name, List<ScopeCell> fun)
        {
            var output = new List<ScopeCell>();
            foreach (var lang in Languages)
            {
                string expert = name.First(c => c.key == lang).value;
                string own = fun?.FirstOrDefault(c => c.key == lang)?.value;
                output.Add(new ScopeCell(lang + "|expert", expert));
                output.Add(new ScopeCell(lang + "|fun", string.IsNullOrEmpty(own) ? expert : own));
            }
            return output;
        }

        // The sun's phase of a Lab day stop (time.json v2's TimeStop.sun)
        private static string SunOf(string id) =>
            id == "dawn" ? TimeSunPhases.Dawn : id == "morning" ? TimeSunPhases.Day : id == "dusk" ? TimeSunPhases.Dusk : id == "night" ? TimeSunPhases.Night : "";

        // D.wall.time (src/world/time-plan.js; its loupe from time-play-plan.js; date_offers from TIME_OFFERS.dates)
        public static WallTimeDefinition Definition()
        {
            var years = new TimeAxisDefinition
            {
                id = "years", kind = TimeAxisKinds.Years, name = T("Through the years", "Ao longo dos anos"), home = "c1700", scale = "sequential",
                stops = new List<TimeStop>
                {
                    Stop("y1147", "1147", T("The castle is taken", "O castelo e conquistado"), T("Long, long ago", "Ha muito, muito tempo"), 1, pic: "tower"),
                    Stop("y1500", "c. 1500", T("The court moves to the river", "A corte muda-se para o rio"), null, 2, pic: "crown"),
                    Stop("y1580", "1580s", T("The Torreao rises", "Ergue-se o Torreao"), null, 2, pic: "tower"),
                    Stop("c1700", "c. 1700", T("As painted", "Como foi pintada"), T("Long ago", "Ha muito tempo"), 1, pic: "frame"),
                    Stop("quake", "1755", T("The earthquake", "O terramoto"), T("The big shake", "O grande abanao"), 1, scene: "quake1755", pic: "crack"),
                    Stop("rebuild", "1758", T("The rebuilding", "A reconstrucao"), T("Built again", "Construida de novo"), 2, pic: "grid"),
                    Stop("today", "today", T("Today", "Hoje"), null, 1, pic: "camera"),
                },
                highlights = new List<TimeHighlight>
                {
                    new TimeHighlight
                    {
                        id = "hl_quake", name = Named(T("The earthquake", "O terramoto"), T("The big shake", "O grande abanao")),
                        span = new List<string> { "1755", "1755" }, scene = "quake1755",
                        zoom = new TimeZoom
                        {
                            from = "1 Nov 1755, 09:00", to = "2 Nov 1755", unit = "hours",
                            stops = new List<TimeZoomStop>
                            {
                                Zoom("z_morning", T("09:30", "09:30"), T("1 November 1755", "1 de novembro de 1755"), T("All Saints' morning", "Manha de Todos os Santos"), T("A quiet morning", "Uma manha calma"), "before", "c1700", 9.5, life: "on"),
                                Zoom("z_shock", T("09:40", "09:40"), T("1 November 1755", "1 de novembro de 1755"), T("The ground shakes", "A terra treme"), T("The big shake!", "O grande abanao!"), "cracks", "quake", 9.667),
                                Zoom("z_wave", T("10:20", "10:20"), T("1 November 1755", "1 de novembro de 1755"), T("The river draws back, then rises", "O rio recua e depois sobe"), T("The river jumps up", "O rio salta"), "river", "quake", 10.333),
                                Zoom("z_fire", T("Noon", "Meio-dia"), T("1 November 1755", "1 de novembro de 1755"), T("Fires spread through the city", "Os incendios espalham-se pela cidade"), T("Fires everywhere", "Fogo por todo o lado"), "ash", "quake", 12, pic: "media:lebas_patriarchal_tower"),
                                Zoom("z_after", T("2 Nov", "2 nov."), T("2 November 1755", "2 de novembro de 1755"), T("The day after", "O dia seguinte"), T("The next day", "No dia a seguir"), "ash", "quake", 33, pic: "media:lebas_patriarchal_square"),
                            }
                        }
                    }
                }
            };
            var day = new TimeAxisDefinition
            {
                id = "day", kind = TimeAxisKinds.Day, name = T("The day", "O dia"), home = "morning", cyclic = true,
                real_hour = TimeAxisKinds.RealHourOffer, hours = new VenueHours { open = "10:00", close = "18:00" },
                stops = new List<TimeStop>
                {
                    Stop("dawn", "", T("Dawn", "Amanhecer"), T("Wake the city", "Acordar a cidade"), 2, look: "tod_dawn", bell: T("Prime", "Prima")),
                    Stop("morning", "", T("Morning", "Manha"), T("Daytime", "Dia"), 1, bell: T("Terce", "Terca")),
                    Stop("dusk", "", T("Dusk", "Entardecer"), T("Evening", "Fim do dia"), 1, look: "tod_dusk", moment: "dusk", bell: T("Vespers", "Vesperas")),
                    Stop("night", "", T("Night", "Noite"), T("Put the city to bed", "Por a cidade a dormir"), 1, look: "tod_night", bell: T("Compline", "Completas")),
                }
            };
            return new WallTimeDefinition
            {
                axes = new List<TimeAxisDefinition> { years, day },
                loupe = new TimeLoupeSettings { on = true, stop = "today", look = "clear", calm = false },
                hidden = new List<string>(),
                rules = new WallTimeRules { home_min = 30, one_control = true },
                date_offers = new List<TimeDateOffer> { new TimeDateOffer { md = "11-01", stop = "quake", aud = new List<string> { "expert" }, solemn = true, line = "tm_offer_1nov" } }
            };
        }

        public static TimeRule Rule() => new TimeRule(Definition(), NowYear, Eras());

        // The Lab's five eras (src/card/terms.js er_*): from inclusive, to exclusive, an open end ""; only Manueline has a short form
        public static List<TermEntry> Eras() => new List<TermEntry>
        {
            Era("er_medieval", "Medieval", "Medieval", "", "", "1495"),
            Era("er_manueline", "Manueline", "Manuelino", "Manu.", "1495", "1580"),
            Era("er_philippine", "Philippine", "Filipino", "", "1580", "1640"),
            Era("er_baroque", "Baroque", "Barroco", "", "1640", "1755"),
            Era("er_pombaline", "Pombaline", "Pombalino", "", "1755", ""),
        };

        public static TermEntry Era(string key, string en, string pt, string shortName, string from, string to) =>
            new TermEntry { key = key, kind = TermKinds.Era, name = T(en, pt), @short = shortName == "" ? new List<ScopeCell>() : T(shortName, shortName), from = from, to = to };

        // D.wall.pois's time facts (src/world/places.js): Built, Lost (none of its own), Today, condition on the five-step scale
        // (intact, altered, damaged, ruin, lost), and the wall position test14t boxes
        public sealed class LabPlace
        {
            public string Id;
            public List<ScopeCell> Name;
            public int[] Built;
            public string Today;
            public int Condition;
            public double X;
            public double Y;

            public PlaceTimeFacts Facts => new PlaceTimeFacts(Id, Built, null, Today, Condition, Condition < 0 ? 0 : 5);
        }

        public static readonly LabPlace[] Places =
        {
            new LabPlace { Id = "twin_tower_church", Name = T("The Twin-tower church", "A Igreja das duas torres"), Built = new[] { 1590 }, Today = "gone", Condition = 4, X = 536, Y = 300 },
            new LabPlace { Id = "domed_church", Name = T("The Domed church", "A Igreja da cupula"), Built = new[] { 1700 }, Today = "standing", Condition = 2, X = 579, Y = 124 },
            new LabPlace { Id = "arched_gate", Name = T("The Arched gate", "A Porta em arco"), Built = new[] { 1520 }, Today = "gone", Condition = 0, X = 267, Y = 356 },
            new LabPlace { Id = "castle_hill", Name = T("Castle Hill", "A Colina do Castelo"), Built = new[] { 1147 }, Today = "standing", Condition = 2, X = 252, Y = 178 },
            new LabPlace { Id = "hilltop_convent", Name = T("The Hilltop convent", "O Convento no alto"), Built = new[] { 1300 }, Today = "", Condition = -1, X = 149, Y = 139 },
            new LabPlace { Id = "arcaded_house", Name = T("The Arcaded house", "A Casa com arcadas"), Built = new int[0], Today = "", Condition = -1, X = 160, Y = 361 },
            new LabPlace { Id = "ribeira_palace", Name = T("The Ribeira Palace", "O Paco da Ribeira"), Built = new[] { 1500, 1580 }, Today = "gone", Condition = 4, X = 395, Y = 357 },
        };

        public static PlaceTimeFacts Place(string id) => Places.Single(p => p.Id == id).Facts;
        public static List<PlaceTimeFacts> PlaceFacts() => Places.Select(p => p.Facts).ToList();
        public static List<ProposalPlace> ProposalPlaces() => Places.Select(p => new ProposalPlace(p.Id, p.Name, p.Built)).ToList();

        // D.media's pictures and every record with a Depicts (core/media.js): id, kind, name, caption (en), credit (en), depicts
        public static List<DepictsSource> Media() => new List<DepictsSource>
        {
            new DepictsSource("paco_hero", "picture", "Terreiro do Paco in 1662", "The Terreiro do Paco in 1662", "Dirk Stoop, c. 1662", ""),
            new DepictsSource("paco_gallery_1", "picture", "Royal procession, 23 April 1662", "A painting of the square with the palace and its corner tower by the river", "Anonymous, 1662", ""),
            new DepictsSource("paco_gallery_2", "picture", "Ruins of the Opera do Tejo, 1757", "An engraving of the ruins the earthquake left", "Jacques Philippe Le Bas, 1757", ""),
            new DepictsSource("paco_gallery_3", "picture", "The palace front and garden, 1687", "A drawing of fireworks over a garden laid out on the square", "Joao dos Reis, 1687", ""),
            new DepictsSource("paco_before_1755", "picture", "The square before the 1755 earthquake", "The palace as it looked before 1755", "Anonymous", ""),
            new DepictsSource("azulejo_arch_still", "picture", "Azulejo arch - its still", "The azulejo arch, the 3D model's still", "TileStories", ""),
            new DepictsSource("h4_quay_still", "picture", "The quay at rest (H4's still: frame 0, the wall)", "", "TileStories - photo: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons", ""),
            new DepictsSource("h6_door_cover", "picture", "The church door's cover patch (plain wall, a draft: take 3)", "", "Restored with Gemini - photo: Vitor Oliveira, CC BY-SA 2.0", ""),
            new DepictsSource("h6_palace_colour", "picture", "The palace in colour (a reconstruction, a draft: take 2)", "", "Repainted with Gemini - after Dirk Stoop, c. 1662 - photo: Vitor Oliveira, CC BY-SA 2.0", ""),
            new DepictsSource("h7_act3_ai_take1", "picture", "The rebuilt Pombaline square (an AI draft, take 1)", "", "Image: Google Gemini (AI), draft - photo: Vitor Oliveira, CC BY-SA 2.0", ""),
            new DepictsSource("t3_night", "picture", "The palace at night (an AI draft, take 1)", "", "Image: Google Gemini (AI), draft - photo: Vitor Oliveira, CC BY-SA 2.0", "c. 1700"),
            new DepictsSource("s11_s2_panel", "picture", "S2's panel: the ship and the two ravens (an AI draft, take 1)", "", "Drawn for you by the app - Google Gemini (AI), a draft", ""),
            new DepictsSource("s11_s3_panel", "picture", "S3's panel: the opera house by the river (an AI draft, take 1)", "", "Drawn for you by the app - Google Gemini (AI), a draft", "1755"),
            new DepictsSource("s11_s2_arms", "picture", "Lisbon's arms, the ship and the ravens (a 19th-century print, recoloured by code)", "", "Lisbon's arms, from the Archivo historico (19th century). Public domain, via Wikimedia Commons", ""),
            new DepictsSource("lebas_patriarchal_tower", "picture", "The Patriarchal tower in ruins (Le Bas, 1757)", "The Patriarchal tower in ruins, engraved in 1757", "Jacques-Philippe Le Bas, 1757. Public domain, via Wikimedia Commons", "1755"),
            new DepictsSource("lebas_patriarchal_square", "picture", "The Patriarchal square in ruins (Le Bas, 1757)", "The Patriarchal square in ruins, engraved in 1757", "Jacques-Philippe Le Bas, 1757. Public domain, via Wikimedia Commons", "1755"),
            new DepictsSource("s11_s3_ruins", "picture", "The ruins of the opera (Le Bas, 1757, recoloured by code)", "", "Jacques-Philippe Le Bas, 1757. Public domain, via Wikimedia Commons", "1757"),
            new DepictsSource("h7_act3_vista", "picture", "The rebuilt square, after an old painting (recoloured by code, a draft)", "", "Unknown author, 18th century. Public domain, via Wikimedia Commons", ""),
            new DepictsSource("h7_act4_today", "picture", "Today's river front (a photo from the Tagus)", "", "Photo: Jakub Halun, CC BY 4.0, via Wikimedia Commons", "2025"),
            new DepictsSource("h2c_cracks", "picture", "The quake's cracks (a crack mask and its reveal map)", "", "TileStories", ""),
            new DepictsSource("h2_fall_still", "picture", "The roofline fallen (H2's still: the shards at rest)", "The palace's roofline fallen, its tiles on the street", "TileStories - photo: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons", ""),
            new DepictsSource("h3_carriage_still", "picture", "The carriage at rest (H3's still: its cut-out)", "A carriage on the quay, from the panel", "TileStories - photo: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons", ""),
            new DepictsSource("wall_source_commons", "picture", "The Grande Panorama de Lisboa, high resolution (the generation source)", "", "Photo: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons", ""),
            new DepictsSource("tinoco_1650", "picture", "Tinoco's plan of Lisbon, 1650 (the 1853 lithograph, its west part, the ink alone)", "", "Plan: Joao Nunes Tinoco, 1650 (copy of 1853), Biblioteca Nacional de Portugal", "1650"),
            new DepictsSource("h8_city3d", "picture", "Today's city from the painter's eye (a Blender draft from the buildings' footprints, take 2)", "", "City in 3D: (c) OpenStreetMap contributors, heights estimated", "today"),
        };

        public static DepictsSource MediaRecord(string id) => Media().Single(r => r.Id == id);

        // The cards' Before and After blocks with a labelled After (the palace's card, D.poi.card's b_ba)
        public static List<BeforeAfterLabel> TodayLabels() => new List<BeforeAfterLabel>
        {
            new BeforeAfterLabel("the card of the Ribeira Palace", "b_ba", "media:h7_act4_today", T("Today", "Hoje"))
        };

        // The time-of-day looks (core/effects.js D.effects.looks tod_dawn, tod_dusk, tod_night: grade and floor)
        public static readonly DayLookGrade Dawn = new DayLookGrade("screen", new double[] { 176, 196, 236 }, 0.46, null);
        public static readonly DayLookGrade Dusk = new DayLookGrade("screen", new double[] { 255, 150, 72 }, 0.62, null);
        public static readonly DayLookGrade Night = new DayLookGrade("multiply", new double[] { 58, 78, 140 }, 0.82, new double[] { 24, 44, 104 });

        // Uses' Whens: the palace in depth rp4, the lanterns on the ships ow_lanterns, the carriage ow4 (world/places.js, wall-life.js)
        public static List<TimeTag> PalaceInDepthWhen() => new List<TimeTag> { new TimeTag { axis = "years", to = "1755" } };
        public static List<TimeTag> LanternsWhen() => new List<TimeTag>
        {
            new TimeTag { axis = "years", to = "1755" },
            new TimeTag { axis = "day", stops = new List<string> { "dusk", "night" } }
        };
        public static List<TimeTag> CarriageWhen() => new List<TimeTag> { new TimeTag { axis = "years", to = "1755" } };

        // A day in 1700's day (time-play-plan.js D.wall.moments day1700.day)
        public static List<DayShowShare> DayIn1700() => new List<DayShowShare>
        {
            new DayShowShare("dawn", 0, 0), new DayShowShare("morning", 42, 50), new DayShowShare("dusk", 74, 96), new DayShowShare("night", 92, null)
        };

        // The stops whose scene acts paint a region (the quake's own act, the rebuilding's and today's: Lab loupePatched)
        public static readonly string[] PatchedStops = { "quake", "rebuild", "today" };

        // A reading of the given positions, no zoom
        public static TimePoint At(double years, double day = 1, ZoomPosition? zoom = null) =>
            new TimePoint(new Dictionary<string, double> { ["years"] = years, ["day"] = day }, zoom);

        // A fixed clock for TimeState
        public static DateTime Clock() => new DateTime(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc);

        private static TimeStop Stop(string id, string date, List<ScopeCell> name, List<ScopeCell> fun, int imp, string scene = "", string pic = "",
            string look = "", string moment = "", List<ScopeCell> bell = null) =>
            new TimeStop { id = id, date = date, name = Named(name, fun), imp = imp, scene = scene, pic = pic, look = look, moment = moment, bell = bell ?? new List<ScopeCell>(),
                sun = date == "" ? SunOf(id) : "" };

        private static TimeZoomStop Zoom(string id, List<ScopeCell> at, List<ScopeCell> day, List<ScopeCell> name, List<ScopeCell> fun, string still, string act, double h,
            string life = "", string pic = "") =>
            new TimeZoomStop { id = id, at = at, day = day, name = Named(name, fun), still = still, act = act, h = h, has_h = true, life = life, pic = pic };
    }
}
