using System.Linq;
using NUnit.Framework;
using TileStories.WallTime;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // The Automatic proposals and their acceptance (TimeProposalRule). Ports tests/test14f.js [proposals].
    [Category("WallTime")]
    public class WallTimeProposalRuleTests
    {
        private TimeRule _time;
        private TimeAxisDefinition _years;

        [SetUp]
        public void Build()
        {
            _time = LabWallTimeFixture.Rule();
            _years = _time.Axis(LabWallTimeFixture.YearsId);
        }

        private string[] Proposals() =>
            TimeProposalRule.Proposals(_time, _years, LabWallTimeFixture.ProposalPlaces(), null, LabWallTimeFixture.Media(), LabWallTimeFixture.Languages)
                .Select(p => p.Id + "|" + p.From).ToArray();

        // Lab test14f [proposals] from the places' Built years and the pictures: 1300 (the convent), 1590 (the Twin-tower church),
        // 1662 (the painting); 1520 is c. 1500's, 1687 c. 1700's. The Lab's expectation predates the Tinoco plan's record
        // (depicts 1650, added in The map, part 3), which the rule rightly proposes: test14f's check is red in the Lab today for
        // that reason alone (PORT_MAP.md). Ported with the current media
        [Test]
        public void Proposals_FromBuiltYearsAndPictures_NeverNearAStop()
        {
            CollectionAssert.AreEqual(new[] { "p1300|built", "p1590|built", "p1650|media", "p1662|media" }, Proposals());
        }

        // Lab test14f [proposals] a hidden proposal stays out
        [Test]
        public void HiddenProposal_StaysOut()
        {
            _time.Definition.hidden.Add("p1590");
            CollectionAssert.DoesNotContain(Proposals(), "p1590|built");
            Assert.AreEqual(3, Proposals().Length);
        }

        // Lab test14f [proposals] Accept puts 1590 in time order (after the 1580s, before c. 1700) and it is no longer proposed
        [Test]
        public void Accept_PutsTheStopInTimeOrder_AndItIsNoLongerProposed()
        {
            var p1590 = TimeProposalRule.Proposals(_time, _years, LabWallTimeFixture.ProposalPlaces(), null, LabWallTimeFixture.Media(), LabWallTimeFixture.Languages)
                .Single(p => p.Id == "p1590");
            string id = TimeProposalRule.Accept(_time, _years, p1590);
            Assert.AreEqual("y1590", id);
            CollectionAssert.AreEqual(new[] { "y1147", "y1500", "y1580", "y1590", "c1700", "quake", "rebuild", "today" }, _years.stops.Select(s => s.id));
            var accepted = TimeRule.Stop(_years, id);
            Assert.AreEqual((3, "built:twin_tower_church"), (accepted.imp, accepted.from));
            CollectionAssert.DoesNotContain(Proposals().Select(x => x.Split('|')[0]), "p1590");
        }
    }
}
