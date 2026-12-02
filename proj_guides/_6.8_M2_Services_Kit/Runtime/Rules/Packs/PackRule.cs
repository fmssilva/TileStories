using System.Collections.Generic;

namespace TileStories.Services
{
    // The visit pack's state on the phone (the Lab's P.packs.full: none, waiting, loading, paused, storage, done; round L2e added paused
    // and storage)
    public enum PackState
    {
        None,
        // waiting for the network the Wi-Fi rule asks for (nothing downloaded yet)
        Waiting,
        Loading,
        Done,
        // the network cut it: paused at its share (PacksSlice.got), it goes on from there, never from 0
        Paused,
        // not enough space on the phone for what is left: Try again
        Storage,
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
    // (app/policy.json's packs: PacksPolicy) are arguments. Round L2e: resume (Addressables' cached bundles, or a UnityWebRequest with a
    // Range header, go on from the share downloaded) and not enough space (the phone's free space under what is left).
    public static class PackRule
    {
        public const string Essential = "essential";
        public const string Full = "full";

        // The Wi-Fi rule: On Wi-Fi only (the default) or On any live network (App > 1.5 > The visit pack downloads)
        public static bool MayLoad(bool anyNetwork, NetState n) => anyNetwork ? NetworkRule.Live(n) : NetworkRule.OnWifi(n);

        // A Showcase record plays from the network under its own rule (Showcase streams); otherwise it shows its still
        public static bool ShowcasePlays(bool anyNetwork, NetState n) => MayLoad(anyNetwork, n);

        // Download asked (Download in Settings, the offer's Download, Try again; the Lab's packLoad): on the phone or already loading
        // stays; not enough free space for what is left: Storage; the network the rule asks for missing: Paused with a share, else
        // Waiting; else it loads now. got: the share downloaded (0..1); freeBytes: the phone's free space (null: not known, plenty)
        public static PackState Ask(PackState s, bool mayLoad, double got = 0, long? freeBytes = null, long fullBytes = 0)
        {
            if (s == PackState.Done || s == PackState.Loading) return s;
            if (freeBytes.HasValue && freeBytes.Value < NeedBytes(fullBytes, got)) return PackState.Storage;
            if (!mayLoad) return got > 0 ? PackState.Paused : PackState.Waiting;
            return PackState.Loading;
        }

        // What is left to download
        public static double NeedBytes(long fullBytes, double got) => fullBytes * (1 - got);

        // The download moved on (Addressables' progress: got the share, 0..1): the network lost pauses it at its share; all of it: Done
        public static PackState Progress(PackState s, double got, bool mayLoad) =>
            s != PackState.Loading ? s : !mayLoad ? PackState.Paused : got >= 1 ? PackState.Done : s;

        // The download ended (Addressables' completion): on the phone, or paused when the network was lost meanwhile
        public static PackState Finished(PackState s, bool mayLoad) => s != PackState.Loading ? s : mayLoad ? PackState.Done : PackState.Paused;

        // The network changed (the Lab's net.changed joiner): a waiting or paused download asks again when the rule allows it (the space
        // checked again); a running one pauses when it no longer does
        public static PackState NetChanged(PackState s, bool mayLoad, double got = 0, long? freeBytes = null, long fullBytes = 0) =>
            (s == PackState.Waiting || s == PackState.Paused) && mayLoad ? Ask(s, true, got, freeBytes, fullBytes) : s == PackState.Loading && !mayLoad ? PackState.Paused : s;

        // Remove: none, and the share back to 0 (PacksSlice.got)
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

        // The visit pack's state in the visitor's words (word keys; pack_paused takes Percent(got), pack_storage NeedBytes and the free
        // space); Settings' button: Download (none), Remove (done), Try again (storage: pack_retry), none while it waits, loads or pauses
        public static string StateWord(PackState s) =>
            s == PackState.Waiting ? "pack_waiting" : s == PackState.Loading ? "pack_loading" : s == PackState.Done ? "pack_done"
            : s == PackState.Paused ? "pack_paused" : s == PackState.Storage ? "pack_storage" : "pack_get";

        public static string ButtonWord(PackState s) =>
            s == PackState.None ? "pack_get_btn" : s == PackState.Done ? "pack_remove" : s == PackState.Storage ? "pack_retry" : "";

        // The share downloaded as a whole percent
        public static int Percent(double got) => (int)System.Math.Floor(got * 100 + 0.5);

        public static PackState Parse(string stored) =>
            stored == "waiting" ? PackState.Waiting : stored == "loading" ? PackState.Loading : stored == "done" ? PackState.Done
            : stored == "paused" ? PackState.Paused : stored == "storage" ? PackState.Storage : PackState.None;

        public static string Name(PackState s) => s.ToString().ToLowerInvariant();
    }
}
