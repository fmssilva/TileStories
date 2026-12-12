using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // ShowTargetRegistry.Nearest (U-MD16a; MD-409, 426) on a fake tree: a whole path (Missing ""), the deepest that resolved with the
    // missing segment and the resolver's words, a missing root (Found empty), a relative path with nothing in view (it needs a place),
    // and ShowTarget.Absolute (the same reading Resolve does).
    [Category("Services")]
    public class ShowNearestTests
    {
        // poi:a > b:x > m:0; poi:a has the name "A"
        private sealed class Tree : IShowResolver
        {
            public ShowNode Resolve(ShowNode parent, ShowTarget.Segment s, out string error)
            {
                error = "";
                if (s.Prefix == ShowTarget.Place) return s.Id == "a" ? Node("poi:a", s, "A") : null;
                if (s.Prefix == ShowTarget.Block && parent?.Path == "poi:a" && s.Id == "x") return Node("poi:a/b:x", s, "X");
                if (s.Prefix == ShowTarget.Media && parent?.Path == "poi:a/b:x")
                {
                    if (s.Id == "0") return Node("poi:a/b:x/m:0", s, "Zero");
                    error = "only m:0 here";
                }
                return null;
            }

            public IReadOnlyList<ShowNode> Children(ShowNode node) => Array.Empty<ShowNode>();

            private static ShowNode Node(string path, ShowTarget.Segment s, string name) =>
                new ShowNode { Path = path, Prefix = s.Prefix, Id = s.Id, Name = name };
        }

        private static ShowTargetRegistry Registry()
        {
            var r = new ShowTargetRegistry();
            var tree = new Tree();
            foreach (var p in new[] { ShowTarget.Place, ShowTarget.Block, ShowTarget.Media }) r.Register(p, tree);
            return r;
        }

        [Test]
        public void AWholePath_MissingIsEmpty()
        {
            var n = Registry().Nearest("poi:a/b:x/m:0");
            Assert.IsTrue(n.Whole);
            Assert.AreEqual(("", "", "poi:a/b:x/m:0"), (n.Missing, n.Why, n.Deepest.Path));
        }

        [Test]
        public void APartPath_TheDeepestThatResolved_TheMissingSegment_AndWhy()
        {
            var registry = Registry();
            var n = registry.Nearest("poi:a/b:x/m:7/d:q");
            Assert.IsFalse(n.Whole);
            CollectionAssert.AreEqual(new[] { "poi:a", "poi:a/b:x" }, n.Found.Select(f => f.Path).ToList());
            Assert.AreEqual(("m:7", "only m:0 here"), (n.Missing, n.Why));
            Assert.IsNull(registry.Resolve("poi:a/b:x/m:7/d:q", "", out string error), "Resolve is unchanged: all or nothing");
            Assert.AreEqual(n.Why, error);

            var unknown = registry.Nearest("poi:a/b:gone");
            Assert.AreEqual(("b:gone", "poi:a"), (unknown.Missing, unknown.Deepest.Path));
            StringAssert.Contains("no b:gone in A", unknown.Why);
        }

        [Test]
        public void AMissingRoot_FoundIsEmpty_ARelativePathNeedsAPlace()
        {
            var registry = Registry();
            var root = registry.Nearest("poi:nowhere/b:x");
            Assert.AreEqual(("poi:nowhere", 0), (root.Missing, root.Found.Count));
            Assert.IsNull(root.Deepest);

            var noPlace = registry.Nearest("b:x");
            Assert.AreEqual(0, noPlace.Found.Count);
            StringAssert.Contains("needs a place", noPlace.Why);
            Assert.IsTrue(registry.Nearest("b:x/m:0", "poi:a/b:x").Whole, "read under what is in view");
        }

        [Test]
        public void Absolute_ReadsARelativePathUnderItsRoot()
        {
            Assert.AreEqual("poi:a/m:m_1/d:t", ShowTarget.Absolute("m:m_1/d:t", "poi:a/b:x"));
            Assert.AreEqual("poi:b/m:m_1", ShowTarget.Absolute("poi:b/m:m_1", "poi:a"), "a root stays");
            Assert.AreEqual("m:m_1", ShowTarget.Absolute("m:m_1", ""), "nothing to read it under");
        }
    }
}
