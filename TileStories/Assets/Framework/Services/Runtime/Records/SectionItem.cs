using System;

namespace TileStories.Services
{
    // One item of a host's sections list: its section and On.
    // One item of a host's sections list as the author wrote it (the Lab's {section, on}; App › 1.3.2 Onboarding › Questions, 1.3.3
    // Settings › Areas, 1.3.6 Explore › Sections): the section's key and its On / Off. SERVICES-OWNED like ItemRef (L1, beside it):
    // Services.Ui's SectionRule reads it and the Data documents (L3) hold lists of it, with no new reference.
    [Serializable]
    public class SectionItem
    {
        public string section = "";
        public bool on = true;

        public SectionItem() { }

        public SectionItem(string section, bool on = true)
        {
            this.section = section ?? "";
            this.on = on;
        }
    }
}
