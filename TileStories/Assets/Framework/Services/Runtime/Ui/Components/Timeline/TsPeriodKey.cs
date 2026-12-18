// The period key: the one raised date key, worn by the sub-row's period keys and the period head's key (AT-261).
using System.Linq;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public static class TsPeriodKey
    {
        public const string Block = "ts-period-key";
        public const string OnClass = Block + "--on";

        public static T Wear<T>(T key) where T : VisualElement
        {
            key.AddToClassList(Block);
            if (!key.Children().OfType<TsRoughFrame>().Any()) key.Insert(0, TsParts.Frame());
            if (!key.Children().OfType<TsVolume>().Any()) key.Insert(0, new TsVolume { name = "volume" });
            return key;
        }
    }
}
