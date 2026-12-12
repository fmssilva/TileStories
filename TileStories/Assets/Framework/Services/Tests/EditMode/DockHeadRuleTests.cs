using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // What the dock's head row holds (DockHeadRule, MD-401)
    [Category("Services")]
    public class DockHeadRuleTests
    {
        [Test]
        public void TheHead_IsFilterRowFromTwoKindsOrOverSixItems_ElseNone()
        {
            Assert.AreEqual(DockHead.None, DockHeadRule.Of(1, 6, false), "one kind, six items: only the handle");
            Assert.AreEqual(DockHead.FilterRow, DockHeadRule.Of(2, 3, false), "two kinds");
            Assert.AreEqual(DockHead.FilterRow, DockHeadRule.Of(1, 7, false), "more than six items");
            Assert.AreEqual(DockHead.None, DockHeadRule.Of(0, 0, false));
        }

        [Test]
        public void WhileThePagePlays_TheHeadIsItsControls_WhateverThePageHolds()
        {
            Assert.AreEqual(DockHead.PageControls, DockHeadRule.Of(1, 1, true));
            Assert.AreEqual(DockHead.PageControls, DockHeadRule.Of(5, 40, true), "they take the filter row's place while they play");
            Assert.AreEqual(DockHead.FilterRow, DockHeadRule.Of(5, 40, false), "and give it back when they stop");
        }
    }
}
