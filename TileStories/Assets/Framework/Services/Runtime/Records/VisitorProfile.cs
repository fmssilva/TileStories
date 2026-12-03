using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // The visitor's choices, the ONE profile (the Lab's P.profile, core/profile.js): the Editor's scope bar, Settings and Who's
    // exploring show and write these same fields. Plain values only: a resolved value (the mode, Reduce Motion, the text step) is
    // computed by ProfileRule, never stored. Forget puts back ProfileRule.Defaults. Saved on the device (Services/Saves), never in a
    // wall's data.
    //   style     premium | playful                       (design)
    //   mode      light | dark | phone (the phone's own)   (design)
    //   lang      a wall language's code | phone | ""     ("" = no pick: the wall's Opens in decides)
    //   audience  expert | fun                            (content)
    //   length    quick | normal | deep (the Depth; the Lab keys Normal as classic)   (content)
    //   text      phone | s | m | l | xl                  (phone = the phone's own size)
    //   motion    phone | reduced
    // SERVICES-OWNED: ProfileRule reads it.
    [Serializable]
    public class VisitorProfile
    {
        public const string Phone = "phone";

        public string style = "";
        public string mode = Phone;
        public string lang = "";
        public string audience = "";
        public string length = "";
        public string text = Phone;
        public string motion = Phone;
        // The visitor answered Who's exploring (or skipped it)
        public bool asked;
        public List<string> interests = new List<string>();

        public VisitorProfile Copy()
        {
            var copy = (VisitorProfile)MemberwiseClone();
            copy.interests = new List<string>(interests ?? new List<string>());
            return copy;
        }
    }
}
