using System.Linq;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;

namespace TileStories.Editor
{
    // A wall's symbol libraries' Addressables entries, the Editor side of WallSymbolLibraries.
    // The POI Editor gives a wall's icon or font library its address when it makes or adopts it (group "symbols-<wall id>"), finds a
    // wall's library by that address, and removes the entry when the wall stops using it (the asset stays). Addresses: WallSymbolLibraries.
    public static class WallSymbolAddresses
    {
        public const string GroupPrefix = "symbols-";

        // The asset at an address, or null (no entry, or one of another type)
        public static T Find<T>(string address) where T : UnityEngine.Object
        {
            var settings = AddressableAssetSettingsDefaultObject.Settings;
            if (settings == null || string.IsNullOrEmpty(address)) return null;
            var entry = settings.groups.Where(g => g != null).SelectMany(g => g.entries).FirstOrDefault(e => e.address == address);
            return entry == null ? null : AssetDatabase.LoadAssetAtPath<T>(entry.AssetPath);
        }

        // Give the asset at assetPath the address, in its wall's group (made on first use)
        public static void Assign(string assetPath, string address, string wallId)
        {
            var settings = AddressableAssetSettingsDefaultObject.GetSettings(true);
            string groupName = GroupPrefix + wallId;
            var group = settings.FindGroup(groupName)
                ?? settings.CreateGroup(groupName, false, false, true, null, typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
            var entry = settings.CreateOrMoveEntry(AssetDatabase.AssetPathToGUID(assetPath), group, false, false);
            entry.address = address;
            settings.SetDirty(AddressableAssetSettings.ModificationEvent.EntryModified, entry, true);
            AssetDatabase.SaveAssets();
        }

        // Take the address away (the asset stays where it is)
        public static void Remove(string address)
        {
            var settings = AddressableAssetSettingsDefaultObject.Settings;
            var entry = settings?.groups.Where(g => g != null).SelectMany(g => g.entries).FirstOrDefault(e => e.address == address);
            if (entry == null) return;
            settings.RemoveAssetEntry(entry.guid);
            AssetDatabase.SaveAssets();
        }
    }
}
