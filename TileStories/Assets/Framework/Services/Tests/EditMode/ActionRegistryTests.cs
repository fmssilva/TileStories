using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The one action registry (screen/router.js actionDef / doAction; _6.0 §1 guard ActionRegistryTests: every action registered with
    // an icon and its words): register, find, resolve an unknown key with its reason, offers, label, run, the Editor's choices, the panel an action opens
    [Category("Services")]
    public class ActionRegistryTests
    {
        [Test]
        public void TheLabsElevenActions_RegisteredInOrder_EachWithANameAnIconWordsAndARun()
        {
            var r = LabActionsFixture.Registry();
            Assert.AreEqual("card,tour,guide,ask,save,media,then_now,gallery,model_screen,pano,take", string.Join(",", r.All.Select(a => a.Key)));
            Assert.IsEmpty(r.Problems(), "the guard: every action has its name, icon, words and run");
            Assert.AreEqual("heart", r.Find("save").Icon);
            Assert.IsTrue(r.Find("save").Stays, "Save keeps On tap open");
            Assert.IsFalse(r.Find("card").Stays);
            Assert.IsNull(r.Find("nope"));
        }

        [Test]
        public void Role_TheLabsActionRoles_ByKey_ADeclaredRoleWins_UnknownIsNone()
        {
            var r = LabActionsFixture.Registry();
            Assert.AreEqual("card:Story,tour:Guide,guide:Guide,ask:Guide,save:Save,media:Media,then_now:Media,gallery:Media,model_screen:Media,pano:Media,take:Story",
                string.Join(",", r.All.Select(a => a.Key + ":" + a.Role)));
            foreach (var k in new[] { "quiz", "game", "play" }) Assert.AreEqual(ActionRole.Play, ActionRoles.Of(k), k);
            Assert.AreEqual(ActionRole.Story, ActionRoles.Of("story"));
            Assert.AreEqual(ActionRole.None, new ActionDef("selfie", "Selfie", "camera", "tap_selfie", c => true).Role);
            Assert.AreEqual(ActionRole.Play, new ActionDef("selfie", "Selfie", "camera", "tap_selfie", c => true, role: ActionRole.Play).Role);
            Assert.AreEqual(ActionRole.None, new ActionDef("save", "Save", "heart", "tap_save", c => true, role: ActionRole.None).Role, "an explicit None is kept");
        }

        [Test]
        public void Problems_NameEachActionMissingItsIconWordsOrRun()
        {
            var r = new ActionRegistry();
            r.Register(new ActionDef("quiz", "The owed quiz", "", "wn_quiz", c => true));
            r.Register(new ActionDef("again", "", "replay", "", null));
            var p = r.Problems();
            CollectionAssert.AreEquivalent(new[] { "The owed quiz: no icon", "\"again\": no name for the Editor", "\"again\": no words", "\"again\": nothing to run" }, p);
        }

        [Test]
        public void Register_ATakenKeyOrNoKey_IsAnErrorAtBoot()
        {
            var r = LabActionsFixture.Registry();
            var e = Assert.Throws<ArgumentException>(() => r.Register(new ActionDef("save", "Save (again)", "heart", "tap_save", c => true)));
            StringAssert.Contains("\"save\" is registered twice", e.Message);
            Assert.Throws<ArgumentException>(() => r.Register(new ActionDef("", "No key", "x", "y", c => true)));
            Assert.AreEqual(11, r.All.Count, "nothing half-registered");
        }

        [Test]
        public void Resolve_AnUnknownKey_GivesNoActionAndTheReason()
        {
            var r = LabActionsFixture.Registry();
            Assert.IsNull(r.Resolve("selfie", out var why));
            Assert.AreEqual("\"selfie\" is not an action of the app (no feature registers it)", why);
            Assert.AreEqual("card", r.Resolve("card", out why).Key);
            Assert.AreEqual("", why);
        }

        [Test]
        public void OffersAndRun_ThePlaceDecides_AnUnknownOrUnofferedActionNeverRuns()
        {
            var ran = new List<string>();
            var r = LabActionsFixture.Registry(ran);
            var palace = LabActionsFixture.Place("paco_da_ribeira", "then_now", "gallery");
            var arch = LabActionsFixture.Place("arco");
            Assert.IsTrue(r.Offered("then_now", palace));
            Assert.IsFalse(r.Offered("pano", palace), "no 360 block");
            Assert.IsTrue(r.Offered("media", palace));
            Assert.IsFalse(r.Offered("media", arch), "no medium: no media slot");
            Assert.IsTrue(r.Offered("card", arch), "no offers: always");
            Assert.IsFalse(r.Offered("selfie", palace));
            Assert.IsTrue(r.Run("gallery", palace));
            Assert.IsFalse(r.Run("pano", palace), "not offered: not run");
            Assert.IsFalse(r.Run("selfie", palace));
            Assert.IsFalse(r.Run("take", arch), "not walkable");
            CollectionAssert.AreEqual(new[] { "gallery:paco_da_ribeira" }, ran);
        }

        [Test]
        public void Label_CarriesState_EmptyWhenTheActionHasNone()
        {
            var r = new ActionRegistry();
            r.Register(new ActionDef("cont", "Continue the tour", "tour", "wn_continue", c => true,
                label: c => c.Facts.Select(f => f.Split(':')).Where(f => f[0] == "tour_step").Select(f => "Continue: step " + f[1].Replace("/", " of ")).FirstOrDefault()));
            Assert.AreEqual("Continue: step 5 of 13", ActionRegistry.LabelNow(r.Find("cont"), new ActionContext { Facts = new[] { "tour_step:5/13" } }));
            Assert.AreEqual("", ActionRegistry.LabelNow(r.Find("cont"), new ActionContext()));
            Assert.AreEqual("", ActionRegistry.LabelNow(LabActionsFixture.Registry().Find("card"), null));
        }

        [Test]
        public void Choices_EveryActionThatFitsTheList_InRegistrationOrder()
        {
            var r = LabActionsFixture.Registry();
            r.Register(new ActionDef("selfie", "A selfie with the guide", "camera", "cap_selfie", c => true, scopes: new[] { ActionScope.Keepsake }));
            Assert.AreEqual(11, r.Choices(ActionScope.Place).Count, "On tap: the place's and the unscoped");
            CollectionAssert.AreEqual(new[] { "card", "tour", "guide", "ask", "save", "selfie" }, r.Choices(ActionScope.Keepsake).Select(a => a.Key));
            Assert.IsFalse(r.Find("selfie").Fits(ActionScope.Place));
            Assert.IsTrue(r.Find("card").Fits(ActionScope.Guide), "no scopes: every list");
        }

        [Test]
        public void Opens_TheOverlayItsFeatureDeclares_NoneByDefault()
        {
            var r = LabActionsFixture.Registry();
            r.Register(new ActionDef("panel", "The guide's panel", "sparkles", "main_bar_guide", c => true, opens: "menu"));
            Assert.AreEqual("menu", r.Find("panel").Opens, "the button keeps the action; the action names the panel");
            Assert.AreEqual("", r.Find("card").Opens, "an action that opens no panel");
            Assert.AreEqual("", new ActionDef("x", "X", "x", "x", c => true, opens: null).Opens, "null reads as none");
        }
    }
}
