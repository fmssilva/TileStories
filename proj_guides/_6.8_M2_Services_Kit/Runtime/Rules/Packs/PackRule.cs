using System.Collections.Generic;

namespace TileStories.Services
{
    // The visit pack's state on the phone (the Lab's P.packs.full: none, waiting, loading, done)
    public enum PackState
    {
        None,
        // waiting for the network the Wi-Fi rule asks for
        Waiting,
        Loading,
        Done,
    }

    // A tier past its budget (5.5's meter warns, never blocks)
    public readonly struct PackOver
    {
        public readonly string Tier;
        public readonly long Size;
        public readonly long Budget;

        public PackOver(string tier, long size, long budget)
        {
            Tier = tier;
            Size = size;
            Budget = budget;
        }
    }

    // Packs and the Wi-Fi rule (the Lab's services/packs.js packMayLoad, packLoad, packRemove, the net.changed joiner, packOver,
    // packState, packOfferDue; M2, 2026-12-01). Three tiers: Essential comes with the app, Full is the visit pack (offered before the
    // visit), Showcase streams. For the January tests every tier is installed in the app (_6.0 §9); the download runs on the installed
    // groups until PUB's first remote download (Addressables.DownloadDependenciesAsync). Pure: the network, the sizes and the policy
    // (app/policy.json's packs: PacksPolicy) are arguments.
    public static class PackRule
    {
        public const string Essential = "essential";
        public const string Full = "full";

        // The Wi-Fi rule: On Wi-Fi only (the default) or On any live network (App > 1.5 > The visit pack downloads)
        public static bool MayLoad(bool anyNetwork, NetState n) => anyNetwork ? NetworkRule.Live(n) : NetworkRule.OnWifi(n);

        // A Showcase record plays from the network under its own rule (Showcase streams); otherwise it shows its still
        public static bool ShowcasePlays(bool anyNetwork, NetState n) => MayLoad(anyNetwork, n);

        // Download asked (Download in Settings, or the offer's Download): on the phone or already loading stays; else it loads now or
        // waits for the network the rule asks for
        public static PackState Ask(PackState s, bool mayLoad) =>
            s == PackState.Done || s == PackState.Loading ? s : mayLoad ? PackState.Loading : PackState.Waiting;

        // The download ended (Addressables' completion): on the phone, or waiting when the network was lost meanwhile
        public static PackState Finished(PackState s, bool mayLoad) => s != PackState.Loading ? s : mayLoad ? PackState.Done : PackState.Waiting;

        // The network changed: a waiting download starts when the rule allows it; a running one waits when it no longer does
        public static PackState NetChanged(PackState s, bool mayLoad) =>
            s == PackState.Waiting && mayLoad ? Ask(s, true) : s == PackState.Loading && !mayLoad ? PackState.Waiting : s;

        public static PackState Remove(PackState s) => PackState.None;

        // Each tier past its budget (MB in the policy, bytes in the sizes; a budget of 0 is none)
        public static List<PackOver> Over(long essentialBytes, long fullBytes, double essentialMb, double fullMb)
        {
            var r = new List<PackOver>();
            void Check(string tier, long size, double mb)
            {
                long b = (long)(mb * 1024 * 1024);
                if (b > 0 && size > b) r.Add(new PackOver(tier, size, b));
            }
            Check(Essential, essentialBytes, essentialMb);
            Check(Full, fullBytes, fullMb);
            return r;
        }

        // The offer before the visit (Library > 5.5): once, after the consent, on Wi-Fi, while the pack is not on the phone and the
        // consent is not showing; "never" switches it off (Settings > Downloads still has it). Through the unprompted manager when it lands
        public static bool OfferDue(bool offerOn, bool offered, PackState full, NetState n, bool consentShowing) =>
            offerOn && !offered && full == PackState.None && NetworkRule.OnWifi(n) && !consentShowing;

        // The visit pack's state in the visitor's words (word keys)
        public static string StateWord(PackState s) =>
            s == PackState.Waiting ? "pack_waiting" : s == PackState.Loading ? "pack_loading" : s == PackState.Done ? "pack_done" : "pack_get";

        public static PackState Parse(string stored) =>
            stored == "waiting" ? PackState.Waiting : stored == "loading" ? PackState.Loading : stored == "done" ? PackState.Done : PackState.None;

        public static string Name(PackState s) => s.ToString().ToLowerInvariant();
    }
}
