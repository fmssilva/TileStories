using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    // Applies the wall's app/policy.json (PolicySettings) to the running app: Without a network's two inputs (A mark only, the slow
    // network's seconds) to the app's network (AppNetwork.Service), the Wi-Fi rule and the offer's switch to the visit pack
    // (AppPacks.Service), each read at each apply; the effect policy to the wall's effect director (EffectDirector.Policy) and its
    // tiers to the phone's tier (AppDevice.UsePolicy). Services cannot read Data: this host turns the
    // record into plain inputs. It reads the record when a scene with a wall loads, and again on each live push from the POI Editor
    // (LivePlayModePolicyApplier).
    public static class AppPolicyHost
    {
        private static PolicySettings _policy = new PolicySettings();

        // The record applied last (a wall without the file: the framework's defaults)
        public static PolicySettings Policy => _policy;

        // Hook the scene's load (AppBoot, before the first scene)
        public static void Boot()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            var session = Object.FindFirstObjectByType<WallSession>();
            if (session != null) session.StartCoroutine(Read(session));
        }

        // Read the wall's app/policy.json through the session, then apply it
        public static IEnumerator Read(WallSession session)
        {
            PolicySettings record = null;
            var read = session.Documents.Read(AppShellRegistrations.Policy, r => record = r);
            while (read.MoveNext()) yield return read.Current;
            Use(record);
        }

        // One record (a scene load, a live push, a test): kept and applied
        public static void Use(PolicySettings policy)
        {
            _policy = policy ?? new PolicySettings();
            Apply();
            var session = Object.FindFirstObjectByType<WallSession>();
            if (session != null) EffectDirector.Of(session).Policy = _policy.effects ?? new EffectPolicy();
        }

        // The record's inputs to the visit pack and the app's network as they are now (also when the network is composed after the record arrived)
        public static void Apply()
        {
            AppDevice.UsePolicy((_policy.effects ?? new EffectPolicy()).tiers);
            var packs = AppPacks.Service;
            if (packs != null)
            {
                var p = _policy.packs ?? new PacksPolicy();
                packs.AnyNetwork = p.wifi == "any";
                packs.OfferOn = p.offer != "never";
            }
            var network = AppNetwork.Service;
            if (network == null) return;
            var offline = _policy.offline ?? new OfflinePolicy();
            network.MarkOnly = offline.notice == "mark";
            network.SlowWaitS = offline.slowWait;
        }

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            _policy = new PolicySettings();
        }
    }
}
