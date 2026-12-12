using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TileStories.Editor
{
    // The nodes of a 3D model by name, for the parts' node picker (MD-48, 332): every Transform below the model's root as a path of names,
    // root to leaf ("Lamp/Shade/Bulb"), in the hierarchy's order. A path is what MediaPart.nodes holds and PartsOverlayRule.PartOf reads.
    public static class ModelNodes
    {
        // A test's model for a record's file (null answers: the real loader)
        internal static Func<string, GameObject> LoaderForTest;

        public static List<string> Names(GameObject model)
        {
            var names = new List<string>();
            if (model != null) Walk(model.transform, model.name, names);
            return names;
        }

        // The node paths of a record's file through the wall's media source, or null when the file is not in the project
        public static List<string> OfFile(string file, string resourcesRoot)
        {
            if (string.IsNullOrWhiteSpace(file)) return null;
            if (LoaderForTest != null)
            {
                var test = LoaderForTest(file);
                return test == null ? null : Names(test);
            }
            var source = new TileStories.Services.ResourcesMediaSource(resourcesRoot);
            var model = source.Load<GameObject>(file);
            if (model == null) return null;
            var list = Names(model);
            source.Release(file);
            return list;
        }

        private static void Walk(Transform t, string path, List<string> into)
        {
            into.Add(path);
            foreach (Transform child in t) Walk(child, path + "/" + child.name, into);
        }
    }
}
