using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // One feature's form without a network (the Lab's offlineFormDef record): its id, its name in the Editor's words, its owner, the
    // screens it shows on (main, explore, card, you, album, ask, settings, start), and the form it takes on mobile data, on a slow
    // network and offline (in the Editor's words; "" on a network: it works as usual)
    public sealed class OfflineForm
    {
        public readonly string Id;
        public readonly string Name;
        public readonly string Owner;
        public readonly IReadOnlyList<string> Screens;
        public readonly string Mobile;
        public readonly string Slow;
        public readonly string Offline;

        public OfflineForm(string id, string name, string owner, IReadOnlyList<string> screens, string mobile = "", string slow = "", string offline = "")
        {
            Id = id ?? "";
            Name = name ?? "";
            Owner = owner ?? "";
            Screens = screens ?? Array.Empty<string>();
            Mobile = mobile ?? "";
            Slow = slow ?? "";
            Offline = offline ?? "";
        }

        public string On(NetState n) => n == NetState.Mobile ? Mobile : n == NetState.Slow ? Slow : n == NetState.Offline ? Offline : "";
    }

    // The offline forms registry (the Lab's services/offline.js OFFLINE_FORMS, offlineFormDef, offlineForm, offlineFormsOn; round L2c):
    // each domain's Host registers its own form at boot, so a new feature that needs the network lists its form here with no change to
    // the network's code. App > 1.5 > Without a network shows one read-only row per form. An instance composed at boot.
    public sealed class OfflineFormRegistry
    {
        private readonly List<OfflineForm> forms = new List<OfflineForm>();

        public IReadOnlyList<OfflineForm> All => forms;

        // A second record with the same id replaces the first and moves to the end (the Lab's filter, then push)
        public void Define(OfflineForm form)
        {
            if (form == null || form.Id == "") throw new ArgumentException("an offline form needs an id");
            forms.RemoveAll(f => f.Id == form.Id);
            forms.Add(form);
        }

        public OfflineForm Of(string id) => forms.FirstOrDefault(f => f.Id == id);

        // The forms a screen shows (the console's net_forms walks each screen offline)
        public IReadOnlyList<OfflineForm> On(string screen) => forms.Where(f => f.Screens.Contains(screen)).ToList();
    }

    // The rule a feature asks (the Lab's netForm): its form on this network, "" when it works as usual (an unknown feature too)
    public static class OfflineRule
    {
        public static string Form(OfflineFormRegistry registry, string id, NetState n) => registry?.Of(id)?.On(n) ?? "";
    }
}
