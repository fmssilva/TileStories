using System;
using System.Globalization;
using System.Linq;
using System.Text;

namespace TileStories.Services
{
    // A text folded for matching (the Lab's src/world/find-plan.js foldText, and guide/game-ask.js gaNorm, the same fold): accents off
    // (NFD, the combining marks dropped), lower case, every character that is not a-z or 0-9 a space. "Só mais 30 minutos" ->
    // "so mais 30 minutos". Ask's time parser and the game-ask detection read it; Find's finder will (one fold, not two).
    // SERVICES-OWNED (L1, Services/Runtime/Rules/Words/): the lowest owner of a fold that Find (L7) and Guide (L9) both read.
    public static class TextFoldRule
    {
        public static string Fold(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var d = s.Normalize(NormalizationForm.FormD);
            var b = new StringBuilder(d.Length);
            foreach (char c in d)
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) b.Append(c);
            var low = b.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant();
            var o = new StringBuilder(low.Length);
            foreach (char c in low) o.Append((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') ? c : ' ');
            return o.ToString();
        }

        // Its words, folded, empty ones dropped (Lab findWords)
        public static string[] Words(string s) => Fold(s).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        // The folded words joined by one space, padded (" a b ") for whole-word matching
        public static string Padded(string s) => " " + string.Join(" ", Words(s)) + " ";
    }
}
