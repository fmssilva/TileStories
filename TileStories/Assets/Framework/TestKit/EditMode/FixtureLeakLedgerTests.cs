using NUnit.Framework;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // The leak guard's ledger: who left what, and when it is judged.
    [Category("TestKit")]
    [Category("Core")]
    public class FixtureLeakLedgerTests
    {
        [Test]
        public void APlantedLeak_FailsTheNextFixture_NamingTheOneThatLeftIt()
        {
            var ledger = new FixtureLeakLedger();
            ledger.Baseline(new[] { 1, 2 });
            Assert.IsNull(ledger.Left(new[] { 1, 2 }).by, "the first fixture: nobody before it");
            ledger.Finished("Ns.AFixture", new[] { 1, 2, 7 });
            var (by, left) = ledger.Left(new[] { 1, 2, 7 });
            Assert.AreEqual("Ns.AFixture", by);
            CollectionAssert.AreEqual(new[] { 7 }, left, "the planted object, nothing of the run's first state");
            CollectionAssert.IsEmpty(ledger.Left(new[] { 1, 2, 7 }).left, "named once");
        }

        [Test]
        public void AOneTimeTearDownLeak_IsBlamedOnItsOwnFixture()
        {
            var ledger = new FixtureLeakLedger();
            ledger.Baseline(new[] { 1 });
            ledger.Finished("Ns.AFixture", new[] { 1 });
            Assert.IsEmpty(ledger.Left(new[] { 1 }).left, "A's tests left nothing");
            ledger.Finished("Ns.BFixture", new[] { 1, 9 });
            var (by, left) = ledger.Left(new[] { 1, 9, 12 });
            Assert.AreEqual("Ns.BFixture", by, "made in B's one-time tear-down: B's, not the next one's");
            CollectionAssert.AreEqual(new[] { 9 }, left, "12 is the next fixture's own set-up: never counted");
        }

        [Test]
        public void AParameterisedFixture_IsKeyedWithItsArguments()
        {
            var ledger = new FixtureLeakLedger();
            ledger.Baseline(new int[0]);
            ledger.Finished("Ns.PageTests(\"en\",\"light\")", new[] { 4 });
            Assert.AreEqual("Ns.PageTests(\"en\",\"light\")", ledger.Left(new[] { 4 }).by);
        }
    }
}
