// Print walk (Explicit): each Back and a jump mid-glide.
// Full vs Reduced in 2 looks, to TestEvidence/rounds/U-CL-CARD-MOTION/.
using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;
using TileStories.Card;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    public partial class PoiCardNavSceneTests
    {
        private const string MotionRound = "U-CL-CARD-MOTION";

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_CardMotion_EachBack_AndAJumpMidGlide_FullAndReduced()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                try
                {
                    foreach (var (style, mode) in TwoLooks)
                    {
                        string look = PickLook(style, mode);
                        VisitorMotion.Full();
                        yield return CardTestInput.Settle(0.3f);
                        var router = ScreenRouter.Current;
                        yield return Open(Lamp, SheetStopRule.Stop.Full);
                        Sheet.OpenFullView(Nav.Model.Sections[0].Targets[0]);
                        yield return CardTestInput.Settle(0.8f);
                        yield return RoundPrint(MotionRound, "back0_fullview_" + look);
                        foreach (string after in new[] { "back1_full", "back2_half", "back3_peek", "back4_closed" })
                        {
                            router.Back();
                            yield return CardTestInput.Settle(0.8f);
                            yield return RoundPrint(MotionRound, after + "_" + look);
                        }

                        foreach (bool reduced in new[] { false, true })
                        {
                            if (reduced) VisitorMotion.Reduced();
                            else VisitorMotion.Full();
                            yield return CardTestInput.Settle(0.3f);
                            yield return Open(Lamp, SheetStopRule.Stop.Full);
                            double now = 0;
                            var driver = UiEffects.Driver;
                            UiEffects.Driver = new UiEffectDriver(() => now);
                            try
                            {
                                Assert.IsTrue(Nav.JumpTo(Nav.Model.Sections.Count - 2, Element));
                                now = Nav.Duration * 0.4;
                                for (int frame = 0; frame < 5; frame++) yield return null;
                                yield return RoundPrint(MotionRound, "jump_mid_" + (reduced ? "reduced_" : "full_") + look);
                                now = Nav.Duration * 3;
                                yield return Landed();
                            }
                            finally { UiEffects.Driver = driver; }
                            SelectionEventBus.Clear();
                            yield return CardTestInput.Settle(0.6f);
                        }
                    }
                }
                finally { PickLook("premium", "light"); }
            }
        }
    }
}
