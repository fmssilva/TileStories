namespace TileStories.Services
{
    // What the Mini shows, whichever face draws it (App > 1.3.4 Mini, Detail Card > 4.1 Mini player; the Lab's mini-player.js). Pure.
    // One Mini with two faces: the guide's while the guide speaks, else the card's. Row 2 (the caption) shows only while the guide speaks and
    // the visitor's captions are on; the pause shows whenever the guide speaks; X asks "Stop the visit?" only while the guide speaks and
    // the guide's Stop is Ask first.
    public enum MiniFace { None, Card, Guide }

    public static class MiniRule
    {
        public const string StopAsk = "ask", StopToast = "toast";
        public const string ControlsPause = "pause", ControlsPauseStop = "pausestop", ControlsLine = "line";

        public static MiniFace Face(bool guideSpeaks, bool cardWants) => guideSpeaks ? MiniFace.Guide : cardWants ? MiniFace.Card : MiniFace.None;

        public static bool CaptionShows(bool guideSpeaks, bool captionsOn, string caption) => guideSpeaks && captionsOn && !string.IsNullOrEmpty(caption);

        public static bool PauseShown(bool guideSpeaks) => guideSpeaks;

        public static bool CloseAsks(bool guideSpeaks, string stopUndo) => guideSpeaks && stopUndo != StopToast;

        public static bool ImageBoxShows(bool guideSpeaks, bool stepHasMedia) => guideSpeaks && stepHasMedia;

        public static bool StopButtonShown(string controls, bool guideSpeaks) => guideSpeaks && controls == ControlsPauseStop;

        // The Mini takes the action bar's place (the default, and always when the card stands on the wall), unless the option puts it above
        public static bool ReplacesBar(string place, bool cardOnWall) => cardOnWall || place != "above";
    }
}
