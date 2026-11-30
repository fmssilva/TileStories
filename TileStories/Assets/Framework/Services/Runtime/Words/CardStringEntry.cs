using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // One card UI text in every language it is written in, by its framework key (CardStrings.Keys)
    [Serializable]
    public class CardStringEntry
    {
        public string key;
        public List<LocalizedEntry> text = new();
    }
}
