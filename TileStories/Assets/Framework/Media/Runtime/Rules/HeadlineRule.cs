// The panel's headline (eyebrow › title › body): a caption of two or more sentences gives its first as the title, the rest as the body;
// one sentence (or a first part under 3 words, like «c. 1750») stays the body and the title falls back to the item's name.
namespace TileStories.Media
{
    public static class HeadlineRule
    {
        public static (string Title, string Body) Split(string caption, string name)
        {
            string text = (caption ?? "").Trim();
            for (int i = 0; i < text.Length - 1; i++)
            {
                char c = text[i];
                if ((c == '.' || c == '!' || c == '?') && text[i + 1] == ' ')
                {
                    string head = text.Substring(0, c == '.' ? i : i + 1).Trim(), rest = text.Substring(i + 1).Trim();
                    if (rest != "" && head.Split(' ').Length >= 3) return (head, rest);
                }
            }
            return ((name ?? "").Trim(), text);
        }
    }
}
