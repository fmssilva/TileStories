using System;

namespace TileStories.Services
{
    // One language's text of a localized field
    [Serializable]
    public class LocalizedEntry
    {
        public string lang;
        public string value;
    }
}
