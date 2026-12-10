namespace TileStories.Guide
{
    // Where the line being said lights (DC-199, the conflicts matrix row «Leitura acesa × legendas × bolha»): the text in view, one
    // place at a time. The open chat first (its bubble; the bubble never lights outside the chat), then the block being read when it
    // is in view, else the captions when they are on, else nowhere. The AppShell root asks it and attaches TsReadAlong there.
    public static class ReadAlongPlaceRule
    {
        public enum Place { None, Block, Captions, Bubble }

        public static Place Where(bool blockInView, bool captionsOn, bool chatOpen)
        {
            if (chatOpen) return Place.Bubble;
            if (blockInView) return Place.Block;
            return captionsOn ? Place.Captions : Place.None;
        }
    }
}
