using System.Linq;
using NUnit.Framework;
using TileStories.Services;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Editor.Tests
{
    // AT-261: the big kit components are built from the base ones.
    // TsSurface, TsPanel, TsIconButton, TsAvatarButton, TsHalo, TsBadge, the one period key.
    [Category("Services")]
    public class KitCompositionTests
    {
        [Test]
        public void TheNavBar_ChosenDiscAndLitDisc_AreIconButtons()
        {
            var bar = new TsNavBar();
            Assert.IsInstanceOf<TsIconButton>(bar.Disc, "the chosen disc is a kit icon button");
            Assert.IsInstanceOf<TsIconButton>(bar.Hi, "the lit disc is a kit icon button");
            Assert.AreSame(bar.Hi, bar.HiFace.parent, "the lit face is the button's own disc");
            Assert.IsTrue(bar.HiFace.ClassListContains(TsIconButton.Block + "__disc"));
            Assert.IsTrue(bar.DiscIcon.parent.ClassListContains(TsIconButton.Block + "__disc"), "the chosen glyph sits in the button's disc");
            Assert.AreSame(bar.DiscFrame, bar.DiscIcon.parent.Children().OfType<TsRoughFrame>().FirstOrDefault(), "the hand ring is the button's own");
        }

        [Test]
        public void TheTopBar_TopBandAndPinnedGround_AreLevel1Surfaces_NoCapsule_NoOwnGlow()
        {
            var top = new TsTopBar(null, null, null);
            Assert.IsTrue(top.ClassListContains(TsSurface.Block + "--off"), "a plain row paints no face of its own");
            Assert.IsNotNull(top.Q(className: TsTopBar.TopBandClass), "the top band is a child");
            Assert.IsTrue(top.Q(className: TsTopBar.TopBandClass).ClassListContains(TsSurface.TopClass), "it wears level 1's top band");
            top.Form = TsTopBar.Pinned;
            Assert.AreEqual("sheet", TsSurface.KindOf(top), "the pinned ground = the surface's sheet kind");
            Assert.IsFalse(top.ClassListContains(TsSurface.Block + "--off"));
            Assert.IsEmpty(top.Query(className: null).ToList().Where(e => e.GetClasses().Any(c => c.Contains("glow"))).ToList(), "no own disc glow");
        }

        [Test]
        public void TheItemBar_FrameIsAPanel_ThumbsAreMediaThumbs_MarkIsABadge()
        {
            var item = new TsItemBar();
            Assert.IsInstanceOf<TsPanel>(item.Bar, "the frame is a kit panel");
            Assert.AreEqual("glass", TsSurface.KindOf(item.Bar), "in the bar face: a panel in its default, the one glass");
            item.Show(new[] { new TsItemBar.Thumb(null, "2"), new TsItemBar.Thumb(null, "") }, 0);
            var make = typeof(TsItemBar).GetMethod("MakeThumb", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            for (int i = 0; i < 2; i++) item.Strip.Add((VisualElement)make.Invoke(item, new object[] { i }));
            var pictures = item.Strip.Query(className: TsItemBar.Block + "__picture").ToList();
            Assert.AreEqual(2, pictures.Count, "precondition: two thumbs");
            Assert.IsTrue(pictures.All(p => p.ClassListContains("ts-thumb")), "each picture is a TsMediaFrame thumb");
            Assert.AreEqual(1, item.Strip.Query<TsBadge>().ToList().Count, "the mark is a kit badge");
        }

        [Test]
        public void TheChoice_IconDiscIsAnIconButton_OrTheGuidesAvatar()
        {
            var choice = new TsChoice();
            var opt = choice.AddOption("On my own", "", "pin");
            var icon = opt.Q(className: TsChoice.Block + "__icon");
            Assert.IsInstanceOf<TsIconButton>(icon, "the icon disc is a kit icon button");
            Assert.AreEqual(PickingMode.Ignore, icon.pickingMode, "inert: the option takes the tap");
            var guide = choice.AddOption("Guide me", "", "spark", true);
            Assert.IsInstanceOf<TsAvatarButton>(guide.Q(className: TsChoice.Block + "__icon"), "a face = the Guide's avatar disc");
        }

        [Test]
        public void TheShowFrame_CloseIsAnIconButton()
        {
            var frame = new TsShowFrame();
            Assert.IsInstanceOf<TsIconButton>(frame.CloseButton, "the close is a kit icon button");
            Assert.AreSame(((TsIconButton)frame.CloseButton).DiscFace, frame.CloseDisc, "its disc is the button's own");
        }

        [Test]
        public void TheVoiceRecorder_PlatesAreSurfaces_GlowIsAHalo()
        {
            var rec = new TsVoiceRecorder();
            foreach (var plate in new[] { rec.Plate, rec.Pill, rec.Lock })
                Assert.AreEqual("stack", TsSurface.KindOf(plate), plate.name + ": the stack surface");
            Assert.IsNotNull(rec.Q<TsHalo>("glow"), "the voice glow is a kit halo");
        }

        [Test]
        public void TheSubRow_PlatesAreSurfaces_AndItsKeysAreThePeriodHeadsKey()
        {
            var row = new SubRowView();
            Assert.IsTrue(ComponentPicks.IsPick(ComponentPicks.SubRowBody) && ComponentPicks.IsPick(ComponentPicks.SubRowWell) && ComponentPicks.IsPick(ComponentPicks.SubRowDay), "the three plates are level-4 picks");
            Assert.AreEqual("", TsSurface.KindOf(row.Q(className: SubRowView.Block + "__row")), "the row plate: no legacy kind");
            Assert.AreEqual("", TsSurface.KindOf(row.Periods), "the period well: no legacy kind");
            row.AddInner("1700s");
            var key = row.AddPeriodKey("1700");
            var head = new TsPeriodHead("1700", "Baroque", "3");
            Assert.IsTrue(key.ClassListContains(TsPeriodKey.Block), "the row's key is the one period key");
            Assert.IsTrue(head.Key.ClassListContains(TsPeriodKey.Block), "the head's key is the same part");
        }

        [Test]
        public void TheDots_PillIsTheLevelOneGlass()
        {
            var dots = new TsDots(4, 0) { Pill = true };
            Assert.AreEqual(SurfaceDepth.Raised, TsSurface.DepthOf(dots), "U-KIT-FIX-D: the pill wears the level-1 glass (raised n1), its face drawn in every look");
            Assert.AreEqual("", TsSurface.KindOf(dots), "no old hand surface (its Playful brush drew no face)");
            dots.Pill = false;
            Assert.IsFalse(TsSurface.Worn(dots), "no pill: no face");
        }

        [Test]
        public void TheProgressTrack_IsAWell()
        {
            var root = new VisualElement();
            foreach (string c in new[] { ThemeController.AppClass, "ts-theme-default", "ts-mode-light", "ts-style-glass" }) root.AddToClassList(c);
            var bar = new TsProgress();
            root.Add(bar);
            bar.Value = 0.4f;
            var track = bar.Q(className: "ts-progress__track");
            Assert.AreEqual(SurfaceDepth.Sunk, TsSurface.DepthOf(track), "the track is the sunk well (--ts-el-progress-track)");
        }
    }
}
