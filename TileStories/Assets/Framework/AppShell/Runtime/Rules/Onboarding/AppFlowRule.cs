using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.AppShell
{
    // Choose's questions as sections of the onboarding host (the Lab's screen/choose.js sectionDef("onboarding", ...), audiences.js's "aud"):
    // each says when Choose asks it (its Where to ask) and its options come from the profile's dimensions (the styles, the audiences, the
    // depths) or the wall (its interests). Registered by AppShell at boot; the facts are read at each ask.
    public sealed class OnboardingFacts
    {
        public OnboardingSettings Settings = new OnboardingSettings();
        // Who's exploring answered (P.profile.asked)
        public bool Asked;
        // the wall has interests to pick (wallInterests().length > 0)
        public bool WallHasInterests;
        // how many languages the wall has (the Language question is asked when there are two or more: langCodes().length > 1)
        public int Languages = 2;
    }

    public static class OnboardingQuestions
    {
        public const string Style = "style", Mode = "mode", Text = "text", Audience = "aud", Lang = "lang", Length = "length", Interests = "interests";
        // the two pages of Choose's default layout (round L3g), in order, and the page a question without one sits on
        public const string LookPage = "look", VisitPage = "visit";
        public static readonly string[] Pages = { LookPage, VisitPage };
        public const string AtStart = "start", OnCard = "card", InTour = "tour", Never = "never";

        // The seven questions, in the Lab's registration order (style, length, interests, aud, then L3g's mode, text, lang); each one's page
        // is its own (look: the look, light or dark, the text size; visit: the rest)
        public static void Register(SectionRegistry r, Func<OnboardingFacts> facts)
        {
            r.Register(SectionRegistry.Onboarding, new SectionDef(Style, "Pick a look", "Premium or Playful, the page restyling as it is picked",
                sw: () => facts().Settings.askStyle, owner: "AppShell", page: LookPage));
            r.Register(SectionRegistry.Onboarding, new SectionDef(Length, "How long", "Quick, Normal or Deep, with their minutes",
                offers: c => facts().Settings.askLength == AtStart, owner: "AppShell", page: VisitPage));
            r.Register(SectionRegistry.Onboarding, new SectionDef(Interests, "Interests", "Anything you love? The wall's interests as chips",
                offers: c => facts().Settings.askInterests == AtStart && facts().WallHasInterests, owner: "AppShell", page: VisitPage));
            r.Register(SectionRegistry.Onboarding, new SectionDef(Audience, "Who's exploring", "Expert or Fun, asked here when Where to ask is At the app's start",
                node: "app.screens.start-and-first-run", offers: c => facts().Settings.askAudience == AtStart && (c.All || !facts().Asked), owner: "AppShell", page: VisitPage));
            r.Register(SectionRegistry.Onboarding, new SectionDef(Mode, "Light or dark", "Light or Dark, the page changing as it is picked (the phone's own until then)",
                sw: () => facts().Settings.askMode, owner: "AppShell", page: LookPage));
            r.Register(SectionRegistry.Onboarding, new SectionDef(Text, "Text size", "S, M, L or XL, every word on the page at that size at once",
                sw: () => facts().Settings.askText, owner: "AppShell", page: LookPage));
            r.Register(SectionRegistry.Onboarding, new SectionDef(Lang, "Language", "The app's language (and the guide's voice), when the wall has more than one",
                sw: () => facts().Settings.askLang, offers: c => facts().Languages > 1, owner: "AppShell", page: VisitPage));
        }

        // The page a question sits on in the two-page layout (the Lab's chsPageOf: none declared is the visit's)
        public static string PageOf(SectionRegistry r, string question)
        {
            string p = r?.Find(SectionRegistry.Onboarding, question)?.Page;
            return string.IsNullOrEmpty(p) ? VisitPage : p;
        }

        // A question's options from the profile's dimensions (the styles, the audiences, the depths) and the wall's interests
        public static IReadOnlyList<string> Options(string question, ScopeDimensions dims, IReadOnlyList<string> wallInterests) =>
            question == Style ? dims.Options(ScopeDimension.Theme) : question == Audience ? dims.Options(ScopeDimension.Audience) :
            question == Length ? dims.Options(ScopeDimension.Length) :
            question == Interests ? wallInterests ?? Array.Empty<string>() : (IReadOnlyList<string>)Array.Empty<string>();
    }

    // Choose (the Lab's chooseQs, chooseRun): the questions it asks now in the author's order, and the run's entries for it: the look and
    // the visit pages ("pg_choose:@look", "pg_choose:@visit": layout "two", the default; one left is the one page), one page
    // ("pg_choose"), one question a page ("pg_choose:<question>", layout "each" with two or more), or none (no question: Choose is left out)
    public static class ChooseRule
    {
        public const string Page = "pg_choose";

        public static List<string> Questions(OnboardingSettings o, SectionRegistry r, bool all = false) =>
            SectionRule.Shown(o?.questions, r, SectionRegistry.Onboarding, new SectionContext { All = all });

        public static List<string> Run(OnboardingSettings o, SectionRegistry r, bool all = false)
        {
            var q = Questions(o, r, all);
            if (q.Count == 0) return new List<string>();
            if (o.layout == "each" && q.Count > 1) return q.Select(k => Page + ":" + k).ToList();
            if (o.layout == "two")
            {
                var pages = OnboardingQuestions.Pages.Where(p => OnPage(q, r, p).Count > 0).ToList();
                if (pages.Count > 1) return pages.Select(p => Page + ":@" + p).ToList();
            }
            return new List<string> { Page };
        }

        // The questions of one page, in the author's order (the Lab's chsOnPage)
        public static List<string> OnPage(IEnumerable<string> questions, SectionRegistry r, string page) =>
            questions.Where(k => OnboardingQuestions.PageOf(r, k) == page).ToList();

        // The questions a run entry asks: "pg_choose:@look" its page's, "pg_choose:<question>" that one, "pg_choose" all (the Lab's chooseDone)
        public static List<string> Asked(OnboardingSettings o, SectionRegistry r, string question) =>
            question == "" ? Questions(o, r) : question[0] == '@' ? OnPage(Questions(o, r), r, question.Substring(1)) : new List<string> { question };
    }

    // Explore's sections for an audience (the Lab's XP_ORDER and D.app.explore.sections, a list per audience: Fun plays first)
    public static class ExploreSections
    {
        public static List<SectionItem> Defaults(string audience) =>
            (audience == "fun" ? new[] { "mine", "place", "stories", "games", "moments", "tour" } : new[] { "mine", "place", "stories", "tour", "games", "moments" })
            .Select(k => new SectionItem(k)).ToList();

        // The audience's own list; none written: its default (an unknown audience: Expert's, as the Lab's XP_ORDER[a] || expert)
        public static List<SectionItem> For(ExploreScreenSettings e, string audience) =>
            e?.sections.FirstOrDefault(c => c.key == audience)?.items ?? Defaults(audience);
    }

    // One first page as the guide's catalog has it (the Lab's guidance/catalog.js First pages: pg_hello, pg_choose, pg_camera, pg_wall)
    public sealed class FirstPage
    {
        public readonly string Id, Page;
        public readonly bool On;

        public FirstPage(string id, string page, bool on = true)
        {
            Id = id ?? "";
            Page = page ?? "";
            On = on;
        }
    }

    // The first pages running (the Lab's G.gd.pages): the run's entries, the one showing, the how (an authored button's "Next, and How to use
    // the card"), Skip, Azu's welcome's answer ("guided" | "own" | ""), the wait under the consent's page, the camera page's own step
    // ("" its panel, "prompt" the phone's request, "refused", "settings": the phone's Settings), and Choose's questions at the start
    public sealed class FirstPagesRun
    {
        public List<string> Run = new List<string>();
        public int I;
        public bool How, Skipped, Preview, Wait;
        public string Cam = "", Entry = "";
        public List<string> Questions = new List<string>();
    }

    // The guide's memory of the first pages (GuidanceMemory's pages; the Lab's P.gdVisitor.pages): seen at which visit, how they ended, the
    // answer to Azu's welcome (read once by the wall's welcome: EntryUsed), Continue without camera (kept for a later launch: Lab L3h F21)
    public sealed class PagesMemory
    {
        public int Visit;
        public bool How, Skipped, EntryUsed, CamLater;
        public string Entry = "";
    }

    // The visitor's memory this flow reads (the guide's: visits and pages; Remember across visits Off starts each launch afresh)
    public sealed class VisitorMemory
    {
        public int Visits;
        public PagesMemory Pages;
    }

    // Everything the app's launch and first pages decide by (the host builds it at boot from the Data records, Guide's catalog, the device)
    public sealed class AppFlowConfig
    {
        public StartScreenSettings Start = new StartScreenSettings();
        public OnboardingSettings Onboarding = new OnboardingSettings();
        // App › 1.3.4 › Main AR screen: Without the camera (noCam: the wall's photo or Explore)
        public MainScreenSettings Main = new MainScreenSettings();
        public bool PagesOn = true;
        // round L3g: the choices first, Azu's welcome after them, the camera's panel last (on the wall's photo)
        public List<FirstPage> Pages = new List<FirstPage>
        {
            new FirstPage("pg_choose", "choose"), new FirstPage("pg_hello", "hello"), new FirstPage("pg_camera", "camera"), new FirstPage("pg_wall", "wall"),
        };
        public bool MetricsOn = true;
        public bool Remember = true;
        public string DefaultAudience = "expert", DefaultLength = "normal";
        // the device can show the wall: a camera, and AR (or a phone without AR whose App › Main AR says "flat")
        public bool CameraHardware = true;
        // a phone without AR (the wall's AR session host: the tracker says so, or the dev stand-in); App › Main AR's noAR picks its home
        public bool NoAr;
        public ScreenRegistry Screens;
        public OverlayRegistry Overlays;
        public SectionRegistry Sections;
    }

    // The app's state across the launch and the first pages
    public sealed class AppFlowState
    {
        public RouterState Router = new RouterState();
        public FirstPagesRun Pages;
        public CameraPermission Camera = CameraPermission.Allowed;
        // Continue without camera on its panel: the wall's photo, the camera asked later (this session; the phone's permission is still Ask)
        public bool CamLater;
        public bool Asked;
        public string Audience = "expert", Length = "normal";
        // the consent's answer ("" not yet, "yes", "no": ConsentRule's) and its page showing (the first step after Start; the first page waits under it)
        public string Consent = "";
        public bool ConsentShowing;
        public VisitorMemory Visitor = new VisitorMemory();
        // Start (no button since L3g): StartTimer = its hold is running, StartHeld = the hold passed, StartReady = the launch is ready (the
        // first scene, the wall's records, the theme); it hands over when both are done. StartFirst: a first run (the pages follow)
        public bool StartFirst = true, StartTimer, StartHeld, StartReady, StartNext;
        // what happened (start.shown, start.done, consent, how, ar.start: the host's events), cleared by the host
        public List<string> Events = new List<string>();
        public List<RouterChange> Changes = new List<RouterChange>();
    }

    // The launch and the first pages (the Lab's guidance/service.js gdLaunch, gdPagesRun ... gdPagesDone, screen/start.js, the consent's
    // gate in feedback.js; _3.8 §6; round L3g, the entry rethought): pure, one call per thing the visitor or the phone does.
    //   - Launch: the app opening. A first run (memory without the pages, or Remember across visits Off) asks the audience again and runs
    //     the pages after Start; a later launch shows Start and then the wall. Start has no button: a title moment that holds at least
    //     its Hold and until the launch is ready, then hands over by itself (Hold and Ready, whichever is later). Nothing of the screen
    //     resumes: Start hands over to the home (the wall; Explore only with the camera not on and Without the camera = Explore).
    //   - Start hands over: the home; the consent's page first when it is due (metrics on, never answered: once); the first page is
    //     already under it and waits until ConsentAnswered. The pages: Choose's entries (the look, the visit), Azu's welcome, the camera.
    //   - Skip is on Choose's pages only: their defaults stand and it jumps to the first page that is not Choose's (Azu's welcome, never
    //     past it). The camera's panel: Turn on the camera (the phone's request), or Continue without camera (the wall's photo); refused:
    //     Continue with the photo (or Explore), or Open Settings.
    //   - The pages end on the wall: the memory (the visit, the answer to Azu's welcome, Skip); then the wall's welcome reads the entry once.
    public static class AppFlowRule
    {
        // The camera is not on yet: refused, or Continue without camera (round L3g)
        public static bool CameraNotOn(AppFlowState s) => s.Camera == CameraPermission.Denied || s.CamLater;

        // The wall (the camera's picture, or the wall's photo under a mark) is home: Explore only when the camera is not on and App › Main AR
        // says Explore, or on a phone without AR when A phone without AR says Explore (the Lab's cameraOn)
        public static bool CameraOn(AppFlowState s, AppFlowConfig c) =>
            c.CameraHardware && !(c.NoAr && c.Main.noAR == "explore") && !(CameraNotOn(s) && c.Main.noCam == "explore");

        // The AR session runs: the camera on and allowed, on a phone with AR (the wall's photo with the mark otherwise: the Lab's "nocam"
        // state; the flat wall on a phone without AR: the Lab's arOn)
        public static bool ArOn(AppFlowState s, AppFlowConfig c) => CameraOn(s, c) && !c.NoAr && s.Camera == CameraPermission.Allowed;

        // The flat wall shows: a phone without AR whose App › Main AR says The flat wall (the Lab's LAB.noAR with noAR "flat")
        public static bool FlatWall(AppFlowConfig c) => c.NoAr && c.Main.noAR != "explore";

        public static string CameraWord(CameraPermission p) => p == CameraPermission.Ask ? "ask" : p == CameraPermission.Allowed ? "allowed" : "denied";

        // The consent is due (ConsentRule.Due's gate: the metrics on, never answered)
        public static bool ConsentDue(AppFlowState s, AppFlowConfig c) => c.MetricsOn && s.Consent == "";

        // phone: the camera permission the phone holds (Unity reads it at launch); none given, a first run starts at Ask (the Lab's new
        // install) and a later launch keeps the last answer
        public static void Launch(AppFlowState s, AppFlowConfig c, bool later, CameraPermission? phone = null)
        {
            if (s.Pages != null) PagesEnd(s, c, false);
            foreach (string o in new[] { "settings", "contents", "menu", "ask" })
                if (c.Overlays?.Find(o) != null) RouterRule.SetOverlay(s.Router, o, false, c.Overlays, s.Changes);
            bool keep = later && c.Remember;
            if (keep) s.Visitor.Visits++;
            else s.Visitor = new VisitorMemory { Visits = 1 };
            bool first = s.Visitor.Pages == null;
            if (!later)
            {
                s.Camera = CameraPermission.Ask;
                s.CamLater = false;
            }
            if (phone.HasValue) s.Camera = phone.Value;
            // (Lab L3h F21) a later launch keeps Continue without camera: the wall's photo and its mark, no panel
            if (later && s.Visitor.Pages != null && s.Visitor.Pages.CamLater && s.Camera != CameraPermission.Allowed) s.CamLater = true;
            if (first)
            {
                s.Asked = false;
                s.Audience = c.DefaultAudience;
                s.Length = c.DefaultLength;
            }
            if (c.Start.on)
            {
                s.StartNext = first;
                s.StartFirst = first;
                s.StartHeld = false;
                s.StartReady = false;
                s.StartTimer = true;
                s.Changes.AddRange(RouterRule.CloseAll(s.Router, c.Overlays));
                s.Changes.AddRange(RouterRule.Go(s.Router, RouterRule.Start, c.Screens, RouterRule.Closed, true));
                s.Events.Add("start.shown");
                return;
            }
            // Start Off: straight to the home (the wall's photo with the camera not on, Explore when Without the camera says so: README §9.5 F16)
            s.Changes.AddRange(RouterRule.Go(s.Router, RouterRule.Home(CameraOn(s, c)), c.Screens, RouterRule.Closed, true));
            if (first) PagesStart(s, c, PagesRun(s, c));
        }

        // Start's hold ended (the host's timer, c.Start.hold seconds): it hands over once the launch is ready too
        public static void Hold(AppFlowState s, AppFlowConfig c)
        {
            if (!s.StartTimer) return;
            s.StartTimer = false;
            s.StartHeld = true;
            HandOver(s, c);
        }

        // The launch is ready (the first scene, the wall's records and the theme loaded): it hands over once the hold has passed too
        public static void Ready(AppFlowState s, AppFlowConfig c)
        {
            s.StartReady = true;
            HandOver(s, c);
        }

        private static void HandOver(AppFlowState s, AppFlowConfig c)
        {
            if (s.Router.View == RouterRule.Start && s.StartHeld && s.StartReady) StartGo(s, c);
        }

        // Start hands over (the Lab's startGo; called by Hold and Ready when both are done): the home, the consent's page when due, the pages
        public static void StartGo(AppFlowState s, AppFlowConfig c)
        {
            s.StartTimer = false;
            bool next = s.StartNext;
            s.StartNext = false;
            s.Changes.AddRange(RouterRule.Go(s.Router, RouterRule.Home(CameraOn(s, c)), c.Screens, RouterRule.Closed, true));
            s.Events.Add("start.done");
            if (ConsentDue(s, c))
            {
                s.ConsentShowing = true;
                s.Events.Add("consent");
            }
            if (next) PagesStart(s, c, PagesRun(s, c));
        }

        // The consent answered (its steps are ConsentFlowRule's): "yes" or "no"; the page closes and the first page that waited under it comes in
        public static void ConsentAnswered(AppFlowState s, string answer)
        {
            s.Consent = answer ?? "";
            s.ConsentShowing = false;
            if (s.Pages != null) s.Pages.Wait = false;
        }

        // The run (the Lab's gdPagesRun): the group's On pages in order (Choose's entries, the camera only while not allowed), and the
        // camera's own request when its page is Off or the group is
        public static List<string> PagesRun(AppFlowState s, AppFlowConfig c)
        {
            bool need = s.Camera != CameraPermission.Allowed;
            var run = new List<string>();
            if (c.PagesOn)
                foreach (var p in c.Pages)
                {
                    if (!p.On || p.Page == "wall") continue;
                    if (p.Page == "choose") { run.AddRange(ChooseRule.Run(c.Onboarding, c.Sections)); continue; }
                    if (p.Page == "camera" && !need) continue;
                    run.Add(p.Id);
                }
            if (need && !run.Contains("pg_camera")) run.Add("pg_camera:direct");
            return run;
        }

        // The page showing now: its run entry, its page kind, whether it is the camera's request alone, Choose's one question ("" all;
        // "@look" | "@visit" a page's questions)
        public static (string Id, string Page, bool Direct, string Question) PageNow(AppFlowState s, AppFlowConfig c)
        {
            var r = s.Pages;
            if (r == null) return ("", "", false, "");
            string id = r.I < r.Run.Count ? r.Run[r.I] : "";
            string bare = id.Split(':')[0];
            string page = c.Pages.FirstOrDefault(p => p.Id == bare)?.Page ?? "";
            return (id, page, id.EndsWith(":direct", StringComparison.Ordinal), id.StartsWith(ChooseRule.Page + ":", StringComparison.Ordinal) ? id.Split(':')[1] : "");
        }

        public static void PagesStart(AppFlowState s, AppFlowConfig c, List<string> run, int i = 0, string cam = "", bool preview = false)
        {
            if (run.Count == 0)
            {
                PagesDone(s, c, new FirstPagesRun());
                return;
            }
            s.Pages = new FirstPagesRun { Run = run, I = i, Cam = cam ?? "", Preview = preview, Questions = ChooseRule.Questions(c.Onboarding, c.Sections, preview) };
            if (run[i].EndsWith(":direct", StringComparison.Ordinal)) s.Pages.Cam = "prompt";
            // the first page waits under the consent's page and comes in at its answer (an Editor's demo never waits)
            s.Pages.Wait = !preview && s.ConsentShowing;
        }

        // Let's go (how: an authored button's "Next, and How to use the card"): a Choose page that asked Who's exploring answers it; the
        // next page, or the end on the wall
        public static void Next(AppFlowState s, AppFlowConfig c, bool how = false)
        {
            var r = s.Pages;
            if (r == null) return;
            if (how) r.How = true;
            var n = PageNow(s, c);
            if (n.Page == "choose" && ChooseRule.Asked(c.Onboarding, c.Sections, n.Question).Contains(OnboardingQuestions.Audience))
                s.Asked = true;
            r.I++;
            r.Cam = "";
            if (r.I >= r.Run.Count) { PagesEnd(s, c, true); return; }
            if (r.Run[r.I].EndsWith(":direct", StringComparison.Ordinal)) r.Cam = "prompt";
        }

        // A pick on Choose (the same profile field as Settings and the scope bar): Who's exploring picked answers it
        public static void Pick(AppFlowState s, string question, string value)
        {
            if (question == "audience") { s.Asked = true; s.Audience = value; }
            else if (question == "length") s.Length = value;
        }

        // Azu's welcome answered: Guide me ("guided") or On my own ("own"); the next page. The wall's welcome takes the answer (TakeEntry)
        public static void Entry(AppFlowState s, AppFlowConfig c, string way)
        {
            if (s.Pages == null) return;
            s.Pages.Entry = way ?? "";
            Next(s, c);
        }

        private static bool IsChoose(string id) => id.StartsWith(ChooseRule.Page, StringComparison.Ordinal);

        // Skip (on Choose's pages only: the welcome and the camera have none): the choices' defaults stand (an unanswered Who's exploring is
        // the default audience) and the run goes on at the first page that is not Choose's, never past Azu's welcome. Where only Choose's
        // pages remain it is the rest of the intro: the camera's own request still comes
        public static void Skip(AppFlowState s, AppFlowConfig c)
        {
            var r = s.Pages;
            if (r == null) return;
            var n = PageNow(s, c);
            r.Skipped = true;
            bool audAtStart = c.Onboarding.askAudience == OnboardingQuestions.AtStart && !s.Asked && r.Questions.Contains(OnboardingQuestions.Audience);
            int j = r.Run.Skip(r.I).Select(IsChoose).ToList().IndexOf(false);
            if (IsChoose(n.Id) && j > 0)
            {
                if (audAtStart) s.Asked = true;
                r.I += j;
                r.Cam = r.Run[r.I].EndsWith(":direct", StringComparison.Ordinal) ? "prompt" : "";
                return;
            }
            if (audAtStart && r.Run.Skip(r.I).Any(IsChoose)) s.Asked = true;
            if (s.Camera != CameraPermission.Allowed)
            {
                string cid = n.Id.StartsWith("pg_camera", StringComparison.Ordinal) ? n.Id : "pg_camera:direct";
                r.Run = r.Run.Take(r.I).Concat(new[] { cid }).ToList();
                r.I = r.Run.Count - 1;
                r.Cam = "prompt";
                return;
            }
            PagesEnd(s, c, true);
        }

        // The wall's quiet mark "The wall in a photo - Turn on the camera" (the Lab's world/ar-states.js state nocam): the wall's screen, no
        // page and no consent over it, a camera the phone has that is not on (Continue without camera, refused, or not asked yet)
        public static bool NoCamMark(AppFlowState s, AppFlowConfig c) =>
            s.Pages == null && !s.ConsentShowing && s.Router.View == RouterRule.Main && s.Camera != CameraPermission.Allowed && c.CameraHardware;

        // The camera page's main button: the phone's own request
        public static void CamAsk(AppFlowState s) { if (s.Pages != null) s.Pages.Cam = "prompt"; }

        // The phone's request answered: allowed goes on and the AR session starts (the host's "ar.start": Finding the wall, then Wall found);
        // refused shows the panel's refusal (Continue with the photo, Open Settings)
        public static void CamAnswer(AppFlowState s, AppFlowConfig c, bool allowed)
        {
            if (s.Pages == null) return;
            s.Camera = allowed ? CameraPermission.Allowed : CameraPermission.Denied;
            if (allowed)
            {
                CamOn(s);
                Next(s, c);
                s.Events.Add("ar.start");
                return;
            }
            s.Pages.Cam = "refused";
        }

        // Continue without camera (the panel's second button): the wall's photo, the camera asked later (the wall's mark, Explore's first row)
        public static void CamLater(AppFlowState s, AppFlowConfig c)
        {
            if (s.Pages == null) return;
            s.CamLater = true;
            bool preview = s.Pages.Preview;
            Next(s, c);
            // (Lab L3h F19) Without the camera = Explore: the run ends on Explore, as Continue with the photo does
            if (c.Main.noCam == "explore" && s.Pages == null && !preview)
                s.Changes.AddRange(RouterRule.Go(s.Router, RouterRule.Explore, c.Screens, RouterRule.Closed, true));
        }

        // The camera on: Continue without camera forgotten, here and in the visitor's memory
        private static void CamOn(AppFlowState s)
        {
            s.CamLater = false;
            if (s.Visitor.Pages != null) s.Visitor.Pages.CamLater = false;
        }

        // The camera's panel again (the wall's mark Turn on the camera, Explore's row): over the wall, as on the first run, the camera asked again
        public static void CamAgain(AppFlowState s, AppFlowConfig c)
        {
            s.CamLater = false;
            if (s.Camera != CameraPermission.Allowed) s.Camera = CameraPermission.Ask;
            s.Changes.AddRange(RouterRule.CloseAll(s.Router, c.Overlays));
            s.Changes.AddRange(RouterRule.Go(s.Router, RouterRule.Main, c.Screens, RouterRule.Closed, true));
            bool on = c.Pages.FirstOrDefault(p => p.Id == "pg_camera")?.On ?? false;
            PagesStart(s, c, new List<string> { on ? "pg_camera" : "pg_camera:direct" });
        }

        // Refused: Open Settings (the phone's Settings for this app)
        public static void CamSettings(AppFlowState s) { if (s.Pages != null) s.Pages.Cam = "settings"; }

        // (the stand-in of the phone's own switch in its Settings; on a phone the permission changes there)
        public static void CamSwitch(AppFlowState s)
        {
            if (s.Pages == null) return;
            s.Camera = s.Camera == CameraPermission.Allowed ? CameraPermission.Denied : CameraPermission.Allowed;
        }

        // Back from the phone's Settings: allowed goes on and the AR session starts (Lab L3h F18), else the refusal again
        public static void CamBack(AppFlowState s, AppFlowConfig c)
        {
            if (s.Pages == null) return;
            if (s.Camera == CameraPermission.Allowed)
            {
                CamOn(s);
                Next(s, c);
                s.Events.Add("ar.start");
                return;
            }
            s.Pages.Cam = "refused";
        }

        // Try again: the phone's request once more (no longer on the panel since L3g; the phone's own prompt may still be asked again)
        public static void CamRetry(AppFlowState s) { if (s.Pages != null) s.Pages.Cam = "prompt"; }

        // Refused, Continue with the photo: the pages end on the wall's photo, or on Explore when App › Main AR › Without the camera says so
        public static void CamOffGo(AppFlowState s, AppFlowConfig c)
        {
            if (s.Pages == null) return;
            bool preview = s.Pages.Preview;
            PagesEnd(s, c, !preview);
            s.Changes.AddRange(RouterRule.Go(s.Router, c.Main.noCam == "explore" ? RouterRule.Explore : RouterRule.Main, c.Screens, RouterRule.Closed, true));
        }

        // Settings › Help and about › See the welcome again: the first pages again, as on a first run (the camera allowed stays allowed)
        public static void Again(AppFlowState s, AppFlowConfig c)
        {
            s.Asked = false;
            PagesStart(s, c, PagesRun(s, c));
        }

        // The run ends: on the wall (done: remembered), or closed by a new launch (nothing remembered)
        public static void PagesEnd(AppFlowState s, AppFlowConfig c, bool done)
        {
            var r = s.Pages;
            if (r == null) return;
            s.Pages = null;
            if (!done || r.Preview) return;
            PagesDone(s, c, r);
        }

        private static void PagesDone(AppFlowState s, AppFlowConfig c, FirstPagesRun r)
        {
            // (Lab L3h F20) a run of the camera's panel alone keeps the earlier answers; (F21) Continue without camera is remembered
            var o = s.Visitor.Pages ?? new PagesMemory();
            bool keepEntry = string.IsNullOrEmpty(r.Entry);
            s.Visitor.Pages = new PagesMemory
            {
                Visit = s.Visitor.Visits, How = r.How || o.How, Skipped = r.Skipped || o.Skipped,
                Entry = keepEntry ? o.Entry : r.Entry, EntryUsed = keepEntry && o.EntryUsed, CamLater = s.CamLater,
            };
            if (c.Onboarding.askAudience == OnboardingQuestions.AtStart && !s.Asked) s.Asked = true;
            if (r.How) s.Events.Add("how");
        }

        // The answer to Azu's welcome, taken once by this visit's wall welcome (the Lab's wlEntry): "guided" | "own" | "" (none, taken, or an
        // earlier visit's). The host asks only when the welcome is not the "soon" one
        public static string TakeEntry(VisitorMemory v)
        {
            var m = v?.Pages;
            if (m == null || m.Entry == "" || m.EntryUsed || m.Visit != v.Visits) return "";
            m.EntryUsed = true;
            return m.Entry;
        }

        // The wall's welcome with the answer: Guide me starts the tour (when the wall has a route), On my own is Just look around (no second
        // question); "" = the welcome's usual doors (the Lab's wlDoorsShow)
        public static string WelcomeDoor(string entry, bool hasRoute) => entry == "guided" && hasRoute ? "tour" : entry == "own" ? "look" : "";
    }
}
