namespace TileStories.Media
{
    // One file a place's card shows as one of its media (MD-302, 363): its stored path and its record kind (picture · video · audio ·
    // model · panorama). Card hands them (CardMediaFilesRule), the place's source matches each to its record.
    public readonly struct MediaFile
    {
        public readonly string File;
        public readonly string Kind;

        public MediaFile(string file, string kind)
        {
            File = file ?? "";
            Kind = kind ?? "";
        }
    }
}
