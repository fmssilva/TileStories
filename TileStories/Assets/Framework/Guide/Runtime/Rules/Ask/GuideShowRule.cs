namespace TileStories.Guide
{
    // Where the guide's panel stands while the guide shows a block of the card (DC-77, DC-85): open, folded into the guide's Mini, closed.
    // 7.1 The guide's panel > Show while talking: Mini (the default) folds the panel into the guide's Mini at a show, so the card shows the
    // block lit; Stay leaves the panel as it is. The end of the guide's words leaves the Mini where it is (never a jump back to the chat);
    // Up on the Mini opens the conversation again; Down closes the panel; the card leaving Half and Full closes both.
    public static class GuideShowRule
    {
        public enum Shows { Closed, Panel, Mini }

        public enum Moment { Show, SpeechEnded, Up, Down, CardLeft }

        public static Shows Next(Shows now, Moment moment, string setting)
        {
            switch (moment)
            {
                case Moment.Show: return setting == Data.AskOptions.ShowStay ? now : Shows.Mini;
                case Moment.Up: return now == Shows.Mini ? Shows.Panel : now;
                case Moment.Down:
                case Moment.CardLeft: return Shows.Closed;
                default: return now;
            }
        }

        // The Mini's eyebrow: "Showing you" while the guide says the words of a show, and after them while the Mini stays
        public static bool Showing(Shows now) => now == Shows.Mini;
    }
}
