using System;

namespace TileStories.Services
{
    // One item of a host's list as the author wrote it (On tap's buttons, the action bar, the ✦ menu...): the action's key, and the
    // icon and word key over the action's own (empty = the action's), and On/Off. SERVICES-OWNED like ScopeCell (L1, beside
    // it): Services.Ui's ItemListRule reads it and the Data documents (L3) hold lists of it, with no new reference (README question 1).
    [Serializable]
    public class ItemRef
    {
        public string action = "";
        public string icon = "";
        public string word = "";
        public bool on = true;

        public ItemRef() { }

        public ItemRef(string action, string icon = "", string word = "", bool on = true)
        {
            this.action = action ?? "";
            this.icon = icon ?? "";
            this.word = word ?? "";
            this.on = on;
        }
    }
}
