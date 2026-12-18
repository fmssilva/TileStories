// The mascot's one reader: who it is for each audience, its name, its face picture, its still poses and its 3D model.
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    // One mascot of the framework's stock (the Lab's mascot/models.js AZ3D_MODELS): its id, its name in the Editor, the USS class that
    // draws its face picture (Mascots.uss), its 3D model's file and the poses it has a still picture of (Mascots.uss,
    // ts-mascot--<id>--<pose>: DC-107, DC-198)
    public sealed class Mascot
    {
        public readonly string Id;
        public readonly string EditorName;
        public readonly string FaceClass;
        public readonly string Model;
        public readonly IReadOnlyList<string> Stills;

        public Mascot(string id, string editorName, string model, params string[] stills)
        {
            Id = id;
            EditorName = editorName;
            FaceClass = MascotProfile.FacePrefix + id;
            Model = model;
            Stills = stills;
        }
    }

    // DC-62, DC-73: every button, face, figure and balloon reads the mascot here, never a picture of its own, so changing the mascot
    // changes it everywhere. The mascot for an audience: the visitor's own pick when the wall lets visitors change it and the pick is in
    // the stock, else the audience's (7.1.1 Who and look > Character; until that row lands every audience meets the stock's first).
    // Its visitor name is the word mascot_called (one per language and audience). Its face is a class: Dress puts it on an element.
    public static class MascotProfile
    {
        public const string FacePrefix = "ts-mascot--";
        public const string FaceBlock = "ts-mascot";
        // The visitor's own pick, in the guide save slice (GuideRegistrations.GuidePrefix)
        public const string VisitorPickKey = GuideRegistrations.GuidePrefix + "mascot";

        public static readonly IReadOnlyList<Mascot> Stock = new[]
        {
            new Mascot("explorer", "The explorer", "explorer.glb", MascotContract.Idle, MascotContract.Point, MascotContract.Look),
        };

        public static Mascot Default => Stock[0];

        // Every kit avatar wears the current mascot's face (AT-262): TsAvatarButton asks this at birth
#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
#endif
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void DressKitAvatars() => TsAvatarButton.DressFace = face => Dress(face);

        public static Mascot Find(string id) => Stock.FirstOrDefault(m => m.Id == id);

        // The mascot an audience meets: the visitor's pick (when visitors may change it and it is in the stock), else the audience's own
        public static Mascot For(string audience, string visitorPick = "", bool visitorMayChange = true) => Pick(Stock, visitorPick, visitorMayChange);

        // From a stock (its first = the audience's until 7.1.1): the visitor's pick when allowed and in it, else the first
        public static Mascot Pick(IReadOnlyList<Mascot> stock, string visitorPick, bool visitorMayChange)
        {
            var own = visitorMayChange ? stock.FirstOrDefault(m => m.Id == visitorPick) : null;
            return own ?? stock[0];
        }

        // The mascot on this phone now: the visitor's options and their pick (before the app composed its store: none)
        public static Mascot Current
        {
            get
            {
                string pick = DeviceStateStore.App != null && DeviceStateStore.Current.TryGet(VisitorPickKey, out var v) ? v : "";
                return For(AppProfile.Service?.Resolved.Options.Audience ?? "", pick);
            }
        }

        // Its visitor name in a language and an audience (the words table the caller holds: the wall's over the app's)
        public static string Name(WordTable words, string lang, string audience = "") => words?.Get(CardStrings.Keys.MascotCalled, lang, audience) ?? "";

        // Draw a mascot's face on an element: its face class on, every other mascot's off
        public static void Dress(VisualElement face, Mascot mascot = null)
        {
            mascot ??= Current;
            face.AddToClassList(FaceBlock);
            foreach (var m in Stock)
            {
                face.EnableInClassList(m.FaceClass, m == mascot);
                foreach (string still in m.Stills) face.RemoveFromClassList(StillClass(m, still));
            }
        }

        // Draw a mascot's still picture of a pose (DC-198): the pose's still, else its fallback's (MascotContract), else its face;
        // `entry` is the app's catalog line for the mascot (guide.json mascot.catalog[]), null = the same-name rule. Returns what plays.
        public static PoseSource Dress(VisualElement figure, string pose, Mascot mascot = null, MascotPoses entry = null)
        {
            mascot ??= Current;
            Dress(figure, mascot);
            var played = Sources(mascot, entry).Still(pose);
            if (played.Picture != "") figure.AddToClassList(played.Picture);
            return played;
        }

        // A mascot's sources: its catalog line (the app's guide.json, null = none) and its model (null = none yet: stills only)
        public static MascotSources Sources(Mascot mascot = null, MascotPoses entry = null, MascotModel model = null) =>
            new MascotSources(mascot ?? Current, entry, model);

        // A mascot's catalog line in the app's guide settings (null = none: the same-name rule)
        public static MascotPoses Entry(MascotSettings settings, Mascot mascot = null)
        {
            string id = (mascot ?? Current).Id;
            return settings?.catalog?.FirstOrDefault(e => e != null && e.id == id);
        }

        // The current mascot's source for a pose (its still picture class, or the fallback's)
        public static PoseSource Pose(string pose, MascotPoses entry = null) => Sources(Current, entry).Still(pose);

        // A still picture's USS class in Mascots.uss
        public static string StillClass(Mascot mascot, string pose) => mascot.FaceClass + "--" + pose;
    }
}
