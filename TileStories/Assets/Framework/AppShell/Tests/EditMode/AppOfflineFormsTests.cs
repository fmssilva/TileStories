using System.Linq;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Every feature's form without a network, registered by its owner and composed by AppShell (AppOfflineForms.Build): the eight
    // equal the Lab's records (id, name, screens, the three forms), each owned by its Unity domain; OfflineRule reads the composed one.
    [Category("AppShell")]
    public class AppOfflineFormsTests
    {
        [Test]
        public void TheComposedEight_EqualTheLabsRecords_EachOwnedByItsDomain()
        {
            var composed = AppOfflineForms.Build().All.OrderBy(f => f.Id).ToList();
            var lab = LabDeviceStateFixture.OfflineForms.OrderBy(f => f.Id).ToList();
            Assert.AreEqual(8, lab.Count, "precondition: the Lab's eight records");
            Assert.AreEqual(lab.Select(f => f.Id), composed.Select(f => f.Id), "the eight, by id");
            for (int i = 0; i < lab.Count; i++)
            {
                var l = lab[i];
                var u = composed[i];
                Assert.AreEqual((l.Name, string.Join(",", l.Screens), l.Mobile, l.Slow, l.Offline),
                    (u.Name, string.Join(",", u.Screens), u.Mobile, u.Slow, u.Offline), l.Id + ": the Lab's words and screens");
            }
            Assert.AreEqual("Guide Card Services Services Guide Guide Wall AppShell",
                string.Join(" ", composed.Select(f => f.Owner)), "ask links pack send tour voice wall you: each owned by its domain");
        }

        [Test]
        public void TheOneRead_IsOfflineRuleOverTheComposedRegistry_OnTheAppsNetwork()
        {
            var forms = AppOfflineForms.Current;
            var network = AppNetwork.Service;
            try
            {
                AppOfflineForms.Compose();
                AppNetwork.Service = new NetworkService(() => 0);
                Assert.AreEqual("The words shown, silent (a recorded clip still plays)", AppOfflineForms.Form("voice"), "the voice's offline form: L2e's, never the phone's voice");
                Assert.AreEqual("", AppOfflineForms.Form("wall"), "the wall works the same offline");
                AppNetwork.Service = new NetworkService(() => 2);
                Assert.AreEqual("", AppOfflineForms.Form("ask"), "on Wi-Fi everything works as usual");
            }
            finally
            {
                AppOfflineForms.Current = forms;
                AppNetwork.Service = network;
            }
        }
    }
}
