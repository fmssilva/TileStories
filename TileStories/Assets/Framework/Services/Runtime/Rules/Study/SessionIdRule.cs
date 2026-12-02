using System;
using System.Linq;
using System.Text;

namespace TileStories.Services
{
    // The session id (_6.0 §4.2 M2a: short and readable; in Help and about, the dev panel, every event and each paper form): six letters
    // and digits from an alphabet with no look-alikes (no I, L, O, 0, 1), shown as K7M-3PQ. A new one at the consent's Yes and at every
    // New visitor / Forget. The committed Lab's session is "s-" + the time in base 36 (feedback/feedback.js fbStart): not readable aloud,
    // so the kit follows the plan (README part 5, decided while porting). Pure: the random source is an argument.
    public static class SessionIdRule
    {
        public const string Alphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";
        public const int Length = 6;

        // random: 0 <= x < 1 (tests pass their own)
        public static string New(Func<double> random)
        {
            var s = new StringBuilder();
            for (int i = 0; i < Length; i++)
                s.Append(Alphabet[(int)Math.Floor(random() * Alphabet.Length) % Alphabet.Length]);
            return s.ToString(0, 3) + "-" + s.ToString(3, 3);
        }

        public static bool IsValid(string id) =>
            id != null && id.Length == Length + 1 && id[3] == '-' && id.Where((c, i) => i != 3).All(c => Alphabet.IndexOf(c) >= 0);

        // An id as a person types or reads it ("k7m 3pq", "K7M3PQ") in its one form, or "" when it is not one (M13 deletes a session
        // by id; the dev panel finds a file by it)
        public static string Normalize(string typed)
        {
            var s = new string((typed ?? "").Where(char.IsLetterOrDigit).Select(char.ToUpperInvariant).ToArray());
            if (s.Length != Length) return "";
            string id = s.Substring(0, 3) + "-" + s.Substring(3);
            return IsValid(id) ? id : "";
        }

        // The app's version as people read it, in Help and about and in every event's app field: "0.99 (212)" (Application.version +
        // the build number)
        public static string AppStamp(string version, int build) => (version ?? "") + " (" + build + ")";
    }
}
