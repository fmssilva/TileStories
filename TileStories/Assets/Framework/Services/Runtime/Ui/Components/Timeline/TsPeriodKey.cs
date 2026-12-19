// The period key: the one raised date key, worn by the sub-row's period keys and the period head's key (AT-261).
// Level 3 (KIT-U3): it wears its pick (--ts-el-period-key, the chosen one --ts-el-period-key-on).
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public static class TsPeriodKey
    {
        public const string Block = "ts-period-key";
        public const string OnClass = Block + "--on";
        public const string Pick = ButtonStateRule.PickPrefix + "period-key", OnPick = Pick + "-on";

        public static T Wear<T>(T key, bool on = false) where T : VisualElement
        {
            key.AddToClassList(Block);
            key.EnableInClassList(OnClass, on);
            void Show() => ButtonStates.Wear(key, key, key.ClassListContains(OnClass) ? OnPick : Pick, null, null, LineMark.None, "s");
            ButtonStates.Hook(key, Show);
            Show();
            return key;
        }
    }
}
