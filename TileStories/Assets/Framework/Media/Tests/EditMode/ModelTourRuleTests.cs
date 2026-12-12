using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The tour of a 3D (MD-332, 351, 470): the author's stops, else the model's points; each a view, a text and a target
    [Category("Media")]
    public class ModelTourRuleTests
    {
        private static MediaModel Lamp() => new MediaModel
        {
            entry_view = new MediaView { has_view = true, yaw = 30f, pitch = 10f, zoom = 1.5f },
            parts = { new MediaPart { id = "shade", text = new List<ScopeCell> { new ScopeCell("en", "Hand-painted glass") } } },
            points = { new MediaPoint { id = "p8c01d2", text = new List<ScopeCell> { new ScopeCell("en", "The maker's mark") } } },
            tour = new MediaTour
            {
                stops =
                {
                    new MediaTourStop { part = "shade" },
                    new MediaTourStop { point = "p8c01d2", view = new MediaView { has_view = true, yaw = 200f, zoom = 2f } },
                },
            },
        };

        [Test]
        public void TheStops_AreTheAuthors_EachWithItsViewTextAndTarget()
        {
            var stops = ModelTourRule.Stops(Lamp(), WordAt.Author);
            Assert.AreEqual(2, stops.Count);
            Assert.AreEqual(("part", "shade", "Hand-painted glass", "shade"), (stops[0].Kind, stops[0].Id, stops[0].Text, stops[0].Target));
            Assert.AreEqual((30f, 10f, 1.5f), (stops[0].View.yaw, stops[0].View.pitch, stops[0].View.zoom), "no view of its own: the entry view");
            Assert.AreEqual(("point", "p8c01d2", "p:p8c01d2"), (stops[1].Kind, stops[1].Id, stops[1].Target));
            Assert.AreEqual((200f, 0f, 2f), (stops[1].View.yaw, stops[1].View.pitch, stops[1].View.zoom), "its own view");
        }

        [Test]
        public void ANumbersOnlyStopView_IsNotItsView_AndAStopThatNamesNothingIsAViewOnly()
        {
            var m = Lamp();
            m.tour.stops[1].view = new MediaView { yaw = 200f };
            m.tour.stops.Add(new MediaTourStop { view = new MediaView { has_view = true, yaw = 0f } });
            var stops = ModelTourRule.Stops(m, WordAt.Author);
            Assert.AreEqual(30f, stops[1].View.yaw, "numbers without the flag: the entry view");
            Assert.AreEqual(("view", "", ""), (stops[2].Kind, stops[2].Id, stops[2].Target));
            Assert.AreEqual(0f, stops[2].View.yaw, "yaw 0 with the flag is the stop's own view");
        }

        [Test]
        public void WithNoStops_TheModelsPoints_AreTheTour_InOrder()
        {
            var m = Lamp();
            m.tour.stops.Clear();
            m.points.Add(new MediaPoint { id = "p2" });
            var stops = ModelTourRule.Stops(m, WordAt.Author);
            CollectionAssert.AreEqual(new[] { "p:p8c01d2", "p:p2" }, new[] { stops[0].Target, stops[1].Target });
            Assert.AreEqual(30f, stops[0].View.yaw, "at the entry view");
            Assert.IsTrue(ModelTourRule.HasTour(m));
        }

        [Test]
        public void NoStopsAndNoPoints_IsNoTour_AndNextNeverLeavesTheList()
        {
            var empty = new MediaModel();
            Assert.IsFalse(ModelTourRule.HasTour(empty));
            Assert.IsFalse(ModelTourRule.HasTour(null));
            Assert.IsEmpty(ModelTourRule.Stops(empty, WordAt.Author));
            Assert.AreEqual(1, ModelTourRule.Next(3, 0, 1));
            Assert.AreEqual(2, ModelTourRule.Next(3, 2, 1), "stops at the last");
            Assert.AreEqual(0, ModelTourRule.Next(3, 0, -1), "stops at the first");
            Assert.AreEqual(0, ModelTourRule.Next(0, 0, 1));
        }

        [Test]
        public void AStopWithNoEntryView_HasNoView_TheFrameworksOwn()
        {
            var m = new MediaModel { points = { new MediaPoint { id = "p1" } } };
            Assert.IsNull(ModelTourRule.Stops(m, WordAt.Author)[0].View);
        }
    }
}
