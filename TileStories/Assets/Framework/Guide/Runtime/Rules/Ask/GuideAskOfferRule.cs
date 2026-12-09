using System.Collections.Generic;

namespace TileStories.Guide
{
    // When the Guide button's question may be offered (DC-48; the id "card.ask" in the unprompted slot, whose pace is the 7.4 offer pace):
    // never while the guide speaks, never with the guide's panel open (or folded into its Mini), only with the card up and a section in
    // view, and never twice in the same section of a visit. The lead-in is the guide's warm line over the question's chip. Pure.
    public static class GuideAskOfferRule
    {
        public const string Id = "card.ask", LeadKey1 = "ask_offer_lead_1", LeadKey2 = "ask_offer_lead_2", NotNowKey = "ask_offer_notnow";

        // The offer folds by itself after this long unanswered (DC-138)
        public const float FoldSeconds = 8f;

        // Why it may not show now ("" it may). offered: the sections of the visit it already showed in
        public static string Why(bool cardUp, bool speaking, bool panelOpen, bool mini, string section, ICollection<string> offered, string memory = null)
        {
            if (!cardUp) return "no card up";
            if (speaking) return "the guide speaks";
            if (panelOpen || mini) return "the guide's panel is open";
            if (string.IsNullOrEmpty(section)) return "no section in view";
            if (offered != null && offered.Contains(memory ?? section)) return "once a section";
            return "";
        }

        // The lead-in's word key: one of the two warm lines, the same one for a section every time
        public static string LeadKey(string section)
        {
            int sum = 0;
            foreach (char c in section ?? "") sum += c;
            return sum % 2 == 0 ? LeadKey1 : LeadKey2;
        }

        // What the slot remembers of a section's offer (the host's once-a-visit memory: a new visit or visitor forgets it)
        public static string Memory(string section) => Id + ":" + section;
    }
}
