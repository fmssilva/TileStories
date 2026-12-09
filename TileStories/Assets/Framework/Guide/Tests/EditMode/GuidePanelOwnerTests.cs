// The guide's panel has one owner: the Guide registers its action and its overlay, AppShell neither.
using System.Linq;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // DC-74: the guide's panel (overlay "menu") and its action left AppShell for the Guide. Each registration is read alone, then composed.
    [Category("Guide")]
    public class GuidePanelOwnerTests
    {
        [Test]
        public void TheGuidesPanel_ItsActionAndOverlay_RegisteredOnlyByTheGuide()
        {
            var shellActions = new ActionRegistry();
            AppShellActions.Register(shellActions);
            Assert.IsNull(shellActions.Find(GuideActions.Panel), "AppShell registers no guide's panel action");
            var guideActions = new ActionRegistry();
            GuideActions.Register(guideActions);
            var action = guideActions.Find(GuideActions.Panel);
            Assert.IsNotNull(action, "the Guide registers it");
            Assert.AreEqual(GuideActions.Panel, action.Opens, "the action opens the Guide's panel");

            var shellOverlays = new OverlayRegistry();
            AppShellRegistrations.Register(shellOverlays);
            Assert.IsFalse(shellOverlays.Has(GuideActions.Panel), "AppShell registers no guide's panel overlay");
            var guideOverlays = new OverlayRegistry();
            GuideRegistrations.Register(guideOverlays);
            var panel = guideOverlays.Find(GuideActions.Panel);
            Assert.AreEqual("Guide", panel.Owner);
            Assert.IsTrue(panel.Cta, "the guide's panel is lit (DC-41, DC-55)");
            Assert.AreEqual(OverlayPresentation.Floating, panel.Presentation(ScreenFormats.PhonePortrait), "it grows from its button");
            Assert.IsFalse(panel.HidesChrome, "the bar stays under it");
        }

        [Test]
        public void TheComposedApp_HasTheGuidesPanelOnce_OwnedByTheGuide()
        {
            Assert.AreEqual(1, AppActions.Build().All.Count(a => a.Key == GuideActions.Panel));
            var overlays = AppScreens.Build().Overlays;
            Assert.AreEqual(1, overlays.All.Count(o => o.Key == GuideActions.Panel));
            Assert.AreEqual("Guide", overlays.Find(GuideActions.Panel).Owner);
        }
    }
}
