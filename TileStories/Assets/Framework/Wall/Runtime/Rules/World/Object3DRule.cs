// How a 3D model stands in the world.
// U-MD-3D-WORLD (§19b 3D row; the pose half of the card's ArPlacementRule merged here): a model's size is its record's real size (its largest side, model.size_m; 0 = its own units are metres), a height or a number of marker diameters (the card's place_in_ar); its face on the wall is its bounds' back side (+z, into the wall); the «3D object» class keeps it 20-60 % of the short side while it floats; it turns to the viewer within the class cap and spins once a lap (--ts-duration-model-lap) while floating untouched.
// Pure: Object3DContent and WorldPiece ask it; the turn the visitor gives (Handle) is free, never capped (ForModel).
using System;
using UnityEngine;

namespace TileStories.Wall
{
    public enum ModelSizeKind { Largest, Height, Markers }

    public readonly struct ModelSize
    {
        public readonly ModelSizeKind Kind;
        public readonly float Value;

        public ModelSize(ModelSizeKind kind, float value) => (Kind, Value) = (kind, value);

        public static ModelSize Largest(float m) => new(ModelSizeKind.Largest, m);
        public static ModelSize Height(float m) => new(ModelSizeKind.Height, m);
        public static ModelSize Markers(float multiple) => new(ModelSizeKind.Markers, multiple);
    }

    public static class Object3DRule
    {
        public const string LapToken = "--ts-duration-model-lap";
        public const float MinSideM = 0.001f;

        public static float Scale(ModelSize size, Bounds box, float markerM = 0f)
        {
            float largest = Mathf.Max(MinSideM, Mathf.Max(box.size.x, Mathf.Max(box.size.y, box.size.z)));
            float height = Mathf.Max(MinSideM, box.size.y);
            switch (size.Kind)
            {
                case ModelSizeKind.Height: return size.Value > 0f ? size.Value / height : 1f;
                case ModelSizeKind.Markers: return size.Value > 0f && markerM > 0f ? size.Value * markerM / height : 1f;
                default: return size.Value > 0f ? size.Value / largest : 1f;
            }
        }

        public static Vector2 Face(Bounds box, float scale) => new(box.size.x * scale, box.size.y * scale);

        public static Vector3 FaceCentre(Bounds box) => new(box.center.x, box.center.y, box.max.z);

        public static double ClassScale(double longPt, double shortSidePt, WorldClassEntry cls)
        {
            if (cls == null || longPt <= 1e-6 || shortSidePt <= 0) return 1;
            return WorldSizeRule.Limit(cls, longPt, shortSidePt) / longPt;
        }

        public static float ViewYaw(Vector3 eyeInFace, double capDeg)
        {
            if (eyeInFace.x * eyeInFace.x + eyeInFace.z * eyeInFace.z < 1e-8f) return 0f;
            double yaw = -Math.Atan2(eyeInFace.x, -eyeInFace.z) * 180 / Math.PI;
            double cap = double.IsNaN(capDeg) || capDeg < 0 ? 0 : capDeg;
            return (float)Math.Max(-cap, Math.Min(cap, yaw));
        }

        public static float SpinDeg(double seconds, double lapS) => lapS > 0 ? (float)(seconds / lapS * 360.0 % 360.0) : 0f;

        public static bool Spins(bool floating, bool handled, bool motion) => floating && !handled && motion;
    }
}
