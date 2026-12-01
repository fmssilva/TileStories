using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Android;

namespace TileStories.Services
{
    // The names of the secrets the app keeps on a device
    public static class SecretNames
    {
        // The Anthropic API key Ask uses on the developer's own device (_6.0 section 9): pasted once in a development build's
        // developer settings, never in the build, git or a log; unused until the guide's block
        public const string AskApiKey = "ask_api_key";
    }

    // A small store of secrets by name. A reader never logs a value; Has is what a status line shows.
    public interface ISecretStore
    {
        bool Has(string name);
        // The value, or null when none is stored
        string Get(string name);
        // Keep value under name (replacing one); false when the device refused
        bool Put(string name, string value);
        // Forget name; true when nothing is stored under it afterwards
        bool Remove(string name);
    }

    // Where this device keeps its secrets: Android's keystore on an Android phone, a memory store everywhere else (the Editor never
    // writes a secret to disk or EditorPrefs)
    public static class DeviceSecrets
    {
        // A store for this device; each call is a fresh handle on the same storage
        public static ISecretStore Open() =>
            Application.platform == RuntimePlatform.Android ? new AndroidKeystoreSecretStore() : new MemorySecretStore();
    }

    // Forgets everything with the object: the Editor's and the tests' store
    public sealed class MemorySecretStore : ISecretStore
    {
        private readonly Dictionary<string, string> _values = new Dictionary<string, string>();

        public bool Has(string name) => _values.ContainsKey(name);
        public string Get(string name) => _values.TryGetValue(name, out string v) ? v : null;
        public bool Put(string name, string value) { _values[name] = value; return true; }
        public bool Remove(string name) { _values.Remove(name); return true; }
    }

    // Android: the value is encrypted with an AES-GCM key that never leaves the Android Keystore and kept in the app's private
    // preferences (Plugins/Android/SecureKeyStore.java). Uninstalling the app deletes both.
    public sealed class AndroidKeystoreSecretStore : ISecretStore
    {
        private const string PluginClass = "pt.tilestories.secrets.SecureKeyStore";

        public bool Has(string name) => Call<bool>("has", name);
        public string Get(string name) => Call<string>("get", name);
        public bool Put(string name, string value) => Call<bool>("put", name, value);
        public bool Remove(string name) => Call<bool>("remove", name);

        // One static call on the plugin with the activity as its context
        private static T Call<T>(string method, params object[] args)
        {
            using (var plugin = new AndroidJavaClass(PluginClass))
            {
                var all = new object[args.Length + 1];
                all[0] = AndroidApplication.currentActivity;
                args.CopyTo(all, 1);
                return plugin.CallStatic<T>(method, all);
            }
        }
    }
}
