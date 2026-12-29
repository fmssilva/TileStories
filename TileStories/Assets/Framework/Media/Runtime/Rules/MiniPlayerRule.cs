// When the card's Mini shows Média's sound and what its line says.
// pure. (MD-274, 287, 389, 491) The sound shows while no item page is open and the card is not up (closed or minimised); under an open card it plays on with no Mini.
namespace TileStories.Media
{
    public static class MiniPlayerRule
    {
        public static bool MediaShows(bool mediaActive, bool pageOpen, bool cardUp) => mediaActive && !pageOpen && !cardUp;

        public static string MediaLine(int index, int count, float position, string ofFormat)
        {
            string time = Services.AudioTimeRule.Format(position);
            if (count < 2 || index < 0 || index >= count || string.IsNullOrEmpty(ofFormat)) return time;
            return string.Format(ofFormat, index + 1, count) + " \u00b7 " + time;
        }
    }
}
