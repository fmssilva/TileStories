using System;

namespace TileStories.Data
{
    // App > 1.5 Policy: Apps/<Wall>/Data/app/policy.json (the family app.policy, AppShellRegistrations.Policy): one record, a field per
    // part (the family writes the header; a fresh record writes nothing).
    [Serializable]
    public class PolicySettings
    {
        public PacksPolicy packs = new PacksPolicy();
        public OfflinePolicy offline = new OfflinePolicy();
        // App > 1.5 > What plays at once and Performance's frame guard, the tiers, Wall Life's kinds (EffectPolicy, Wall's records)
        public EffectPolicy effects = new EffectPolicy();
    }

    // App > 1.5 Policy > Packs and downloads, and Library > 5.5 Offered before the visit (app/policy.json's packs; the Lab's
    // D.app.packs, services/packs.js). The host turns it into PackRule's plain inputs (anyNetwork = wifi == "any", offerOn = offer != "never").
    [Serializable]
    public class PacksPolicy
    {
        // Essential's and the visit pack's budgets in MB (5.5's meter warns past one, never blocks)
        public float essential = 60;
        public float full = 250;
        // the visit pack downloads: "wifi" (On Wi-Fi only) | "any" (On any network, after the visitor's tap)
        public string wifi = "wifi";
        // Showcase streams: "wifi" | "any"
        public string stream = "wifi";
        // the offer before the visit: "wifi" (On Wi-Fi, once) | "never"
        public string offer = "wifi";
    }

    // App > 1.5 Policy > Without a network (app/policy.json's offline; the Lab's D.app.offline, services/network.js)
    [Serializable]
    public class OfflinePolicy
    {
        // Tell the visitor: "banner" (Banner, then a mark) | "mark" (A mark only)
        public string notice = "banner";
        // A slow network waits (seconds, 3-15)
        public float slowWait = 6;
    }
}
