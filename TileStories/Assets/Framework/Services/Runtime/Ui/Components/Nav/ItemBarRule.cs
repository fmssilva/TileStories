namespace TileStories.Services
{
    // The item bar's arithmetic, pure: the thumbs shown, the current one, "n of N".
    // The bar counts the list the page opened with (filtered: "2 of 5"); the thumbs that fit are a window kept round the current item
    // (centred, pressed against either end); a step is clamped at both ends, never wraps.
    public static class ItemBarRule
    {
        public readonly struct Bar
        {
            public readonly int First, Count, Current, Position, Total;

            public Bar(int first, int count, int current, int total)
            {
                First = first;
                Count = count;
                Current = current;
                Total = total;
                Position = current >= 0 ? current + 1 : 0;
            }
        }

        public static Bar Of(int listCount, int current, int thumbsThatFit)
        {
            if (listCount <= 0) return new Bar(0, 0, -1, 0);
            int at = current < 0 ? 0 : current >= listCount ? listCount - 1 : current;
            int count = thumbsThatFit <= 0 ? 0 : thumbsThatFit > listCount ? listCount : thumbsThatFit;
            int first = at - count / 2;
            if (first > listCount - count) first = listCount - count;
            if (first < 0) first = 0;
            return new Bar(first, count, at, listCount);
        }

        public static int Next(int current, int count, int step)
        {
            if (count <= 0) return -1;
            int to = current + step;
            return to < 0 ? 0 : to >= count ? count - 1 : to;
        }

        public static int Position(int index, int count) => index >= 0 && index < count ? index + 1 : 0;
    }
}
