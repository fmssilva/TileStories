// The kit's icons by function: drawing, family, state pair, frames, mood.
// A page asks for a function (TsIcons.Map), never a drawing (U-ICONS-1); old names resolve through Aliases or as themselves (saved files keep drawing), a name nothing draws warns once; line symbols come from Symbols; a wall never changes a function's icon.
// Checked pairs (IconPair): Action shows the NEXT action (playing → pause), State the CURRENT state (checked = on: muted → mute), Toggle the same drawing bold.
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    public enum IconPair { None, Action, Toggle, State }

    public sealed class IconFunction
    {
        public string Id, Drawing, Family, Meaning, PairDrawing, PlayfulDrawing, Mood = "", SharesWith = "";
        public IconPair Pair;
        public AnimatedIcon? Frames;
        public bool Proposed, NoFill;
    }

    public static class TsIcons
    {
        public const string Model3d = "model_3d", View360 = "view_360", BeforeAfter = "before_after", Media = "media", Gallery = "gallery",
            Animate = "animate", Compose = "compose", OnTheWall = "on_the_wall", ToScreen = "to_screen", FullScreen = "full_screen", Fit = "fit",
            Points = "points", GuidedTour = "guided_tour", SeeThrough = "see_through", TurnPhone = "turn_phone", Play = "play", Cc = "cc",
            Video = "video", About = "about", Story = "story", Guide = "guide", Listen = "listen", Games = "games", Visit = "visit",
            Community = "community", Sources = "sources", Search = "search", Send = "send", Filter = "filter", Order = "order", Map = "map",
            Explore = "explore", History = "history", Back = "back", Close = "close", Minimise = "minimise", Save = "save", Share = "share",
            Download = "download", Cloud = "cloud", Ar = "ar", You = "you", Settings = "settings", Language = "language", TextSize = "text_size",
            Mode = "mode", Sound = "sound", Offline = "offline", Warning = "warning", Error = "error", Info = "info",
            ArSearching = "ar_searching", ArPoint = "ar_point", ArFound = "ar_found", ArLimited = "ar_limited", ArRelocalising = "ar_relocalising",
            ArLost = "ar_lost", Scale = "scale", Move = "move", Reset = "reset", Undo = "undo",
            Check = "check", Up = "up", Down = "down", Forward = "forward", More = "more", Add = "add", Mic = "mic", Trash = "trash",
            Lock = "lock", Spark = "spark", Sparkles = "sparkles", Pause = "pause", Stop = "stop", Prev = "prev", Next = "next",
            Back10 = "back10", Fwd10 = "fwd10", Compare = "compare", Arrow = "arrow", CameraOff = "camera_off", Camera = "camera", TurnModel = "turn_model", Style = "style",
            Flip = "flip", ThumbUp = "thumb_up", ThumbDown = "thumb_down", Rating = "rating", Quote = "quote", Read = "read",
            Time = "time", Accessibility = "accessibility", Tickets = "tickets", Light = "light", JumpTo = "jump_to", Grid = "grid",
            Timeline = "timeline", Chat = "chat", Chart = "chart", Film = "film", Magic = "magic", Phone = "phone", Royal = "royal", Motion = "motion";

        public const string MediaFamily = "media", ArFamily = "ar", Guides = "guides", AboutFamily = "about", Stories = "stories", Cta = "cta",
            PlayFamily = "play", Nav = "nav", VisitFamily = "visit", CommunityFamily = "community", MoodFamily = "mood", App = "app", Meta = "meta";

        public const string MoodWarn = "warn", MoodOffline = "offline", MoodError = "error";

        public static readonly IReadOnlyList<IconFunction> All = new List<IconFunction>
        {
            F(Model3d, "model3d", MediaFamily, "3D model"),
            F(View360, "view360", MediaFamily, "360 view"),
            F(BeforeAfter, "beforeAfter", MediaFamily, "Before and after"),
            F(Media, "image", MediaFamily, "Media"),
            F(Gallery, "gallery", MediaFamily, "Gallery"),
            F(Animate, "animate", MediaFamily, "Animate", frames: AnimatedIconRule.Animate),
            F(Compose, "compose", MediaFamily, "Compose", frames: AnimatedIconRule.Compose),
            F(OnTheWall, "onWall", ArFamily, "On the wall", IconPair.Action, "toScreen", frames: AnimatedIconRule.OnTheWall),
            F(ToScreen, "toScreen", ArFamily, "To the screen"),
            F(FullScreen, "expand", MediaFamily, "Full screen", IconPair.Action, "collapse"),
            F(Fit, "fit", MediaFamily, "Fit", noFill: true),
            F(Points, "points", MediaFamily, "Points", noFill: true),
            F(GuidedTour, "tour", Guides, "Guided tour"),
            F(SeeThrough, "eye", MediaFamily, "See through"),
            F(TurnPhone, "turnPhone", ArFamily, "Turn the phone"),
            F(Play, "play", MediaFamily, "Play", IconPair.Action, "pause"),
            F(Cc, "cc", MediaFamily, "Captions", IconPair.Toggle),
            F(Video, "video", MediaFamily, "Video"),
            F(About, "info", AboutFamily, "About"),
            F(Story, "storyBookStars", Stories, "Story"),
            F(Guide, "guideStar", Cta, "Guide"),
            F(Listen, "headphones", Guides, "Listen"),
            F(Games, "knight", PlayFamily, "Games"),
            F(Visit, "pin", VisitFamily, "Visit"),
            F(Community, "people", CommunityFamily, "Community"),
            F(Sources, "sources", Meta, "Sources"),
            F(Search, "search", Nav, "Search"),
            F(Send, "send", Cta, "Send"),
            F(Filter, "filters", Nav, "Filter"),
            F(Order, "sort", Stories, "Order"),
            F(Map, "map", VisitFamily, "Map"),
            F(Explore, "binoculars", Nav, "Explore"),
            F(History, "history", Nav, "History"),
            F(Back, "back", Nav, "Back"),
            F(Close, "close", Nav, "Close"),
            F(Minimise, "down", Nav, "Minimise", shares: Down),
            F(Save, "heart", CommunityFamily, "Save"),
            F(Share, "share", CommunityFamily, "Share"),
            F(Download, "download", App, "Download"),
            F(Cloud, "cloud", App, "Cloud content"),
            F(Ar, "arLetters", ArFamily, "AR"),
            F(You, "user", App, "You"),
            F(Settings, "gear", App, "Settings"),
            F(Language, "language", App, "Language"),
            F(TextSize, "textSize", App, "Text size"),
            F(Mode, "moon", App, "Light or dark", IconPair.Action, "sun"),
            F(Sound, "sound", MediaFamily, "Sound", IconPair.State, "mute"),
            F(Offline, "offline", MoodFamily, "Offline", mood: MoodOffline),
            F(Warning, "warning", MoodFamily, "Warning", mood: MoodWarn),
            F(Error, "error", MoodFamily, "Error", mood: MoodError),
            F(Info, "info", Nav, "Information", shares: About),
            F(ArSearching, "arSearching", ArFamily, "AR searching", frames: AnimatedIconRule.Searching),
            F(ArPoint, "arWall", ArFamily, "AR point at the wall"),
            F(ArFound, "arFound", ArFamily, "AR wall found"),
            F(ArLimited, "arLimited", ArFamily, "AR limited", mood: MoodWarn),
            F(ArRelocalising, "arRelocal", ArFamily, "AR finding the wall again"),
            F(ArLost, "arLost", ArFamily, "AR lost", mood: MoodError),
            F(Scale, "scale", ArFamily, "Scale"),
            F(Move, "move", ArFamily, "Move"),
            F(Reset, "again", ArFamily, "Reset"),
            F(Undo, "undo", Nav, "Undo"),
            F(Check, "check", Nav, "Done"),
            F(Up, "up", Nav, "Up"),
            F(Down, "down", Nav, "Down"),
            F(Forward, "chev", Nav, "Forward"),
            F(More, "more", Nav, "More"),
            F(Add, "add", Nav, "Add"),
            F(Mic, "mic", App, "Speak"),
            F(Trash, "trash", App, "Delete"),
            F(Lock, "lock", App, "Locked"),
            F(Spark, "spark", Cta, "The guide's spark"),
            F(Sparkles, "sparkles", Cta, "Something new"),
            F(Pause, "pause", MediaFamily, "Pause"),
            F(Stop, "stop", MediaFamily, "Stop"),
            F(Prev, "prev", MediaFamily, "Previous"),
            F(Next, "next", MediaFamily, "Next"),
            F(Back10, "back10", MediaFamily, "Back 10 seconds"),
            F(Fwd10, "fwd10", MediaFamily, "Forward 10 seconds"),
            F(Compare, "compare", MediaFamily, "Compare"),
            F(Arrow, "arrow", Nav, "This way"),
            F(CameraOff, "cameraOff", App, "Camera off"),
            F(Camera, "camera", App, "Camera"),
            F(TurnModel, "turn3d", MediaFamily, "Turn the model"),
            F(Style, "sparkle", MediaFamily, "Style"),
            F(Flip, "turn", Nav, "Turn over"),
            F(ThumbUp, "thumbUp", CommunityFamily, "I like it"),
            F(ThumbDown, "thumbDown", CommunityFamily, "I don't like it"),
            F(Rating, "star", CommunityFamily, "Rating"),
            F(Quote, "quote", Stories, "Quote"),
            F(Read, "lines", AboutFamily, "Read"),
            F(Time, "clock", VisitFamily, "Opening hours"),
            F(Accessibility, "access", VisitFamily, "Getting in"),
            F(Tickets, "ticket", VisitFamily, "Tickets"),
            F(Light, "sun", VisitFamily, "Best light"),
            F(JumpTo, "jumpTo", Nav, "Go to"),
            F(Grid, "grid", Nav, "Grid"),
            F(Timeline, "timeline", Stories, "Timeline"),
            F(Chat, "chat", CommunityFamily, "Conversation"),
            F(Chart, "chart", AboutFamily, "Figures"),
            F(Film, "film", MediaFamily, "Film"),
            F(Magic, "wand", App, "Magic touch"),
            F(Phone, "phone", ArFamily, "Your phone"),
            F(Royal, "crown", Stories, "Kings and queens"),
            F(Motion, "motion", App, "Motion"),
        };

        public static readonly IReadOnlyDictionary<string, string> Aliases = new Dictionary<string, string>
        {
            ["onWall"] = OnTheWall, ["toScreen"] = ToScreen, ["expand"] = FullScreen, ["model3d"] = Model3d, ["panorama"] = View360,
            ["eye"] = SeeThrough, ["turnPhone"] = TurnPhone, ["tour"] = GuidedTour, ["image"] = Media, ["headphones"] = Listen,
            ["user"] = You, ["gear"] = Settings, ["heart"] = Save, ["sliders"] = Filter, ["sort"] = Order, ["chev"] = Forward, ["pin"] = Visit,
            ["die"] = Games, ["people"] = Community, ["cameraOff"] = CameraOff, ["scan"] = ArSearching, ["compass"] = View360,
            ["turn3d"] = TurnModel, ["storyBook"] = Story, ["arCube"] = Ar,
        };

        public static readonly IReadOnlyList<string> Symbols = new[]
        {
            "access", "anchor", "azulejo", "bookOpen", "bridge", "church", "clock", "crack", "crown", "expert", "flag", "gone", "home",
            "key", "landmark", "list", "music", "question", "route", "ruins", "ship", "sparkle", "star", "sun", "ticket", "tilde", "tower",
            "tree", "water",
        };

        private static readonly Dictionary<string, IconFunction> ById = All.ToDictionary(f => f.Id);
        private static readonly HashSet<string> SymbolSet = new(Symbols);

        private static IconFunction F(string id, string drawing, string family, string meaning, IconPair pair = IconPair.None, string pairDrawing = null,
            AnimatedIcon? frames = null, string mood = "", string playful = null, string shares = "", bool proposed = false, bool noFill = false) =>
            new IconFunction
            {
                Id = id, Drawing = drawing, Family = family, Meaning = meaning, Pair = pair, PairDrawing = pair == IconPair.Toggle ? drawing : pairDrawing,
                Frames = frames, Mood = mood, PlayfulDrawing = playful, SharesWith = shares, Proposed = proposed, NoFill = noFill,
            };

        public static bool IsFunction(string id) => id != null && ById.ContainsKey(id);

        public static bool IsSymbol(string name) => name != null && SymbolSet.Contains(name);

        public static IconFunction Of(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            if (ById.TryGetValue(name, out var f)) return f;
            return !SymbolSet.Contains(name) && Aliases.TryGetValue(name, out var id) ? ById[id] : null;
        }

        public static string FunctionOf(string name) => Of(name)?.Id ?? "";

        public static string Drawing(string name, bool playful = false, bool on = false)
        {
            if (string.IsNullOrEmpty(name)) return "";
            var f = Of(name);
            if (f == null) return UiIcons.Has(name) ? name : Unknown(name);
            if (on && f.PairDrawing != null) return f.PairDrawing;
            return playful && f.PlayfulDrawing != null ? f.PlayfulDrawing : f.Drawing;
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private static readonly HashSet<string> Warned = new();
#endif

        private static string Unknown(string name)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (Warned.Add(name)) UnityEngine.Debug.LogWarning("TsIcons: '" + name + "' is no icon function, alias, symbol or drawing; it draws nothing.");
#endif
            return "";
        }

        public static string Svg(string drawing)
        {
            string svg = UiIcons.Of(drawing);
            if (svg.Length > 0 || string.IsNullOrEmpty(drawing)) return svg;
            var f = All.FirstOrDefault(x => x.Drawing == drawing && x.Frames.HasValue);
            return f == null ? "" : UiIcons.Of(UiIcons.FrameKey(drawing, f.Frames.Value.Rest));
        }

        public static bool Resolves(string name) => Svg(Drawing(name)).Length > 0;

        public static AnimatedIcon? FramesOf(string name) => Of(name)?.Frames;

        public static bool IsLitByDefault(string name) => FunctionOf(name) == OnTheWall;

        public static bool IsPlayback(string name) => FunctionOf(name) is Play or Pause;
    }
}
