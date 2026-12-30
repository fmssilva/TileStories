// The Wall life kit's look: every --ts-mat-life-* token, read once through KitTheme.
// The only place a life number enters a material or a particle system (G6), but the lift (WorldDepth.LifeLiftCm); read each frame a handle plays.
using UnityEngine;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class LifeLook
    {
        public const string Prefix = "--ts-mat-life-";

        public Color Light, Dust, DuskShade, DuskWarm, Crack, Ink, Ground, Paint, Water, Leaf, Sky;
        public float LightPeak, HaloCm, PoolCm, SweepS;
        public float EdgeCm, EdgeLight, EdgeGrain;
        public float Shadow, ShadowCm, Rim;
        public float RevealS, EnterS, Settle, BreathS, Breath, GustS, FlowS, LampStepS;
        public int DustCount, LeafCount, ShardCount;
        public float DustCm;
        public float Colour, Fill, PaintLight, DuskDark, DuskMid, DuskTint, QuakeCm, QuakeHz, CrackS, SwayCm, FlowCm;
        public float JointCm, CrackCm, ChipCm, CrackShare, ShardCm, LeafCm, DriftCm;

        public static LifeLook Read() => new LifeLook
        {
            Light = C("light"), Dust = C("dust"), DuskShade = C("dusk-shade"), DuskWarm = C("dusk-warm"), Crack = C("crack"), Ink = C("ink"), Ground = C("ground"),
            Paint = C("paint"), Water = C("water"), Leaf = C("leaf"), Sky = C("sky"),
            LightPeak = N("light-peak"), HaloCm = N("halo-cm"), PoolCm = N("pool-cm"), SweepS = N("sweep-s"),
            EdgeCm = N("edge-cm"), EdgeLight = N("edge-light"), EdgeGrain = N("edge-grain"),
            Shadow = N("shadow"), ShadowCm = N("shadow-cm"), Rim = N("rim"),
            RevealS = N("reveal-s"), EnterS = N("enter-s"), Settle = N("settle"), BreathS = N("breath-s"), Breath = N("breath"), GustS = N("gust-s"), FlowS = N("flow-s"),
            LampStepS = N("lamp-step-s"),
            DustCount = I("dust-count"), LeafCount = I("leaf-count"), ShardCount = I("shard-count"), DustCm = N("dust-cm"),
            Colour = N("colour"), Fill = N("fill"), DuskDark = N("dusk-dark"), DuskMid = N("dusk-mid"), DuskTint = N("dusk-tint"), QuakeCm = N("quake-cm"), QuakeHz = N("quake-hz"), CrackS = N("crack-s"),
            SwayCm = N("sway-cm"), FlowCm = N("flow-cm"), PaintLight = N("paint-light"),
            JointCm = N("joint-cm"), CrackCm = N("crack-cm"), ChipCm = N("chip-cm"), CrackShare = N("crack-share"), ShardCm = N("shard-cm"), LeafCm = N("leaf-cm"), DriftCm = N("drift-cm"),
        };

        public Color PaintOf(string role) =>
            role == LifeRecipeRule.RiverRole ? Water : role == LifeRecipeRule.Tree ? Leaf : role == LifeRecipeRule.Sky ? Sky : role == Vivid ? Light : Paint;

        public const string Vivid = "vivid";

        private static float N(string name) => KitTheme.Number(Prefix + name);

        private static int I(string name) => Mathf.RoundToInt(N(name));

        private static Color C(string name) => KitTheme.Colour(Prefix + name);
    }
}
