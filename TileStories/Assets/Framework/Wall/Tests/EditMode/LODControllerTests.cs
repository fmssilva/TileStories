// Tier 0 tests for LODController static methods and VisualUnit comparison logic.
// Pure static-class + struct logic: no scene, no MonoBehaviour, no Camera.
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class LODControllerTests
    {
        private List<LodBandEntry> _defaultBands;
        private readonly List<GameObject> _trackedGOs = new();

        [SetUp]
        public void SetUp()
        {
            _defaultBands = LodSettings.DefaultBands();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var go in _trackedGOs)
                if (go) UnityEngine.Object.DestroyImmediate(go);
            _trackedGOs.Clear();
        }

        [Test]
        public void FindBand_NearZeroDistance_ReturnsFirstBand()
        {
            var band = LODController.FindBand(0f, _defaultBands);
            Assert.AreEqual(0, band.Index);
            Assert.AreEqual(2f, band.MaxDistanceM);
            Assert.AreEqual(-1, band.MaxVisibleCount);
        }

        [Test]
        public void FindBand_JustUnderFirstBoundary_ReturnsFirstBand()
        {
            var band = LODController.FindBand(1.999f, _defaultBands);
            Assert.AreEqual(0, band.Index);
        }

        [Test]
        public void FindBand_ExactlyAtFirstBoundary_ReturnsSecondBand()
        {
            var band = LODController.FindBand(2f, _defaultBands);
            Assert.AreEqual(1, band.Index);
            Assert.AreEqual(7f, band.MaxDistanceM);
            Assert.AreEqual(15, band.MaxVisibleCount);
        }

        [Test]
        public void FindBand_ExactlyAtSecondBoundary_ReturnsThirdBand()
        {
            var band = LODController.FindBand(7f, _defaultBands);
            Assert.AreEqual(2, band.Index);
            Assert.AreEqual(9999f, band.MaxDistanceM);
            Assert.AreEqual(5, band.MaxVisibleCount);
        }

        [Test]
        public void FindBand_VeryLargeDistance_ReturnsLastBand()
        {
            var band = LODController.FindBand(9999f, _defaultBands);
            Assert.AreEqual(2, band.Index);
        }

        [Test]
        public void FindBand_EmptyBands_FallsBackToDefaults()
        {
            var band = LODController.FindBand(1f, new List<LodBandEntry>());
            Assert.AreEqual(0, band.Index);
            Assert.AreEqual(-1, band.MaxVisibleCount);
        }

        [Test]
        public void FindBandWithHysteresis_DemotionIsImmediate()
        {
            var prevBand = LODController.FindBand(0f, _defaultBands);
            Assert.AreEqual(0, prevBand.Index);

            var newBand = LODController.FindBandWithHysteresis(2.5f, _defaultBands, prevBand, 0.5f);
            Assert.AreEqual(1, newBand.Index, "Should demote to band 1 immediately at threshold");
        }

        [Test]
        public void FindBandWithHysteresis_StaysWhenWithinMargin()
        {
            var prevBand = new LodBand { Index = 1, MaxDistanceM = 7f, MaxVisibleCount = 15 };

            var newBand = LODController.FindBandWithHysteresis(1.9f, _defaultBands, prevBand, 0.5f);
            Assert.AreEqual(1, newBand.Index, "Should stay at band 1 within hysteresis margin (1.9 + 0.5 = 2.4 > 2.0)");
        }

        [Test]
        public void FindBandWithHysteresis_PromotesWhenBeyondMargin()
        {
            var prevBand = new LodBand { Index = 1, MaxDistanceM = 7f, MaxVisibleCount = 15 };

            var newBand = LODController.FindBandWithHysteresis(1.0f, _defaultBands, prevBand, 0.5f);
            Assert.AreEqual(0, newBand.Index, "Should promote to band 0 when distance is well below threshold + margin");
        }

        [Test]
        public void FindBandWithHysteresis_SameBandNoChange()
        {
            var prevBand = new LodBand { Index = 1, MaxDistanceM = 7f, MaxVisibleCount = 15 };
            var newBand = LODController.FindBandWithHysteresis(4f, _defaultBands, prevBand, 0.5f);
            Assert.AreEqual(1, newBand.Index);
        }

        [Test]
        public void DensityFactor_AtShrinkStart_ReturnsOne()
        {
            float f = LODController.DensityFactor(2f, 2, 5);
            Assert.AreEqual(1.0f, f, 0.001f);
        }

        [Test]
        public void DensityFactor_AtClusterMin_ReturnsFloor()
        {
            float f = LODController.DensityFactor(5f, 2, 5);
            Assert.AreEqual(0.4f, f, 0.001f);
        }

        [Test]
        public void DensityFactor_AtMidpoint_ReturnsHalfway()
        {
            float f = LODController.DensityFactor(3.5f, 2, 5);
            Assert.AreEqual(0.7f, f, 0.001f, "Midpoint of ramp should yield 0.7");
        }

        [Test]
        public void DensityFactor_BelowShrinkStart_ReturnsOne()
        {
            float f = LODController.DensityFactor(0f, 2, 5);
            Assert.AreEqual(1.0f, f, 0.001f);
        }

        [Test]
        public void DensityFactor_AboveClusterMin_CappedAtFloor()
        {
            float f = LODController.DensityFactor(10f, 2, 5);
            Assert.AreEqual(0.4f, f, 0.001f);
        }

        [Test]
        public void DensityFactor_ClusterMinEqualsShrinkStart_NoShrink()
        {
            float f = LODController.DensityFactor(3f, 5, 5);
            Assert.AreEqual(1.0f, f, 0.001f);
        }

        [Test]
        public void ComparePriority_HigherLevelIndex_Loses()
        {
            var a = new VisualUnit { hierarchyLevelIndex = 0, effectiveDistance = 10f };
            var b = new VisualUnit { hierarchyLevelIndex = 2, effectiveDistance = 1f };
            int cmp = LODController.ComparePriority(a, b);
            Assert.Less(cmp, 0, "Level 0 (higher priority) should win despite being farther");
        }

        [Test]
        public void ComparePriority_SameLevel_CloserDistance_Wins()
        {
            var a = new VisualUnit { hierarchyLevelIndex = 1, effectiveDistance = 3f };
            var b = new VisualUnit { hierarchyLevelIndex = 1, effectiveDistance = 10f };
            int cmp = LODController.ComparePriority(a, b);
            Assert.Less(cmp, 0, "Closer marker at same level should win");
        }

        [Test]
        public void ComparePriority_UnknownLevel_FallsBackToDistance()
        {
            var a = new VisualUnit { hierarchyLevelIndex = int.MaxValue, effectiveDistance = 3f };
            var b = new VisualUnit { hierarchyLevelIndex = int.MaxValue, effectiveDistance = 10f };
            int cmp = LODController.ComparePriority(a, b);
            Assert.Less(cmp, 0, "Unknown levels should fall back to distance comparison");
        }

        [Test]
        public void ComparePriority_KnownVsUnknown_KnownWins()
        {
            var a = new VisualUnit { hierarchyLevelIndex = 2, effectiveDistance = 100f };
            var b = new VisualUnit { hierarchyLevelIndex = int.MaxValue, effectiveDistance = 1f };
            int cmp = LODController.ComparePriority(a, b);
            Assert.Less(cmp, 0, "Known hierarchy level should beat unknown level");
        }

        [Test]
        public void ComparePriority_EqualUnits_ReturnsZero()
        {
            var a = new VisualUnit { hierarchyLevelIndex = 3, effectiveDistance = 5f };
            var b = new VisualUnit { hierarchyLevelIndex = 3, effectiveDistance = 5f };
            int cmp = LODController.ComparePriority(a, b);
            Assert.AreEqual(0, cmp);
        }

        [Test]
        public void GetLevelPriority_FallbackPriority_Is1BasedRowOrder()
        {
            var entries = new List<HierarchyLevelEntry>
            {
                new HierarchyLevelEntry { key = "level_1" },
                new HierarchyLevelEntry { key = "level_2" },
                new HierarchyLevelEntry { key = "level_3" },
            };
            var resolver = new MarkerHierarchyResolver(entries);

            Assert.AreEqual(1, resolver.GetLevelPriority("level_1"));
            Assert.AreEqual(2, resolver.GetLevelPriority("level_2"));
            Assert.AreEqual(3, resolver.GetLevelPriority("level_3"));
        }

        [Test]
        public void GetLevelPriority_UnknownKey_ReturnsMaxValue()
        {
            var entries = new List<HierarchyLevelEntry>
            {
                new HierarchyLevelEntry { key = "level_1" },
                new HierarchyLevelEntry { key = "level_2" },
            };
            var resolver = new MarkerHierarchyResolver(entries);

            Assert.AreEqual(int.MaxValue, resolver.GetLevelPriority("unknown_key"));
            Assert.AreEqual(int.MaxValue, resolver.GetLevelPriority(""));
            Assert.AreEqual(int.MaxValue, resolver.GetLevelPriority(null));
        }

        [Test]
        public void GetLevelPriority_ResolverWithNoRows_ReturnsMaxValue()
        {
            var entries = new List<HierarchyLevelEntry>
            {
                new HierarchyLevelEntry { key = "level_1" },
            };
            Assert.AreEqual(1, new MarkerHierarchyResolver(entries).GetLevelPriority("level_1"));

            Assert.AreEqual(int.MaxValue, new MarkerHierarchyResolver(null).GetLevelPriority("level_1"));
        }
private static LodSettings MakeSettings(
            string mode,
            int shrinkStart = 2,
            int clusterMin = 5,
            bool safetyEnabled = true,
            float safetyMultiplier = 2f)
        {
            return new LodSettings
            {
                density_response_mode = mode,
                shrink_start_neighbor_count = shrinkStart,
                cluster_min_count = clusterMin,
                density_safety_escalation_enabled = safetyEnabled,
                density_safety_escalation_multiplier = safetyMultiplier,
            };
        }

        private static VisualUnit MakeUnit(string id, int neighbors, int hierarchyLevel = 0, float distance = 1f)
        {
            return new VisualUnit
            {
                poiId = id,
                marker = null,
                isVisible = true,
                neighborCount = neighbors,
                hierarchyLevelIndex = hierarchyLevel,
                effectiveDistance = distance,
                band = new LodBand { Index = 0, MaxDistanceM = 2f, MaxVisibleCount = -1 },
            };
        }

        [Test]
        public void Target_None_AlwaysNormal()
        {
            var s = MakeSettings("none");
            Assert.AreEqual(DensityState.Normal, LODController.ComputeTargetDensityState(100, s, 2, 5));
        }

        [Test]
        public void Target_SelectHide_HidesExactlyWhatTheSelectionDropped()
        {
            var s = MakeSettings("select_hide");
            Assert.AreEqual(DensityState.Normal, LODController.ComputeTargetDensityState(9, s, 2, 5, selectedToHide: false));
            Assert.AreEqual(DensityState.Clustered, LODController.ComputeTargetDensityState(5, s, 2, 5, selectedToHide: true));
        }

        private static List<VisualUnit> Crowd(int count, Vector2 at, string prefix)
        {
            var list = new List<VisualUnit>();
            for (int i = 0; i < count; i++)
            {
                var u = MakeUnit(prefix + i, count - 1, hierarchyLevel: i);
                u.screenPosition = at + new Vector2(i, 0f);
                list.Add(u);
            }
            return list;
        }

        [Test]
        public void SelectAndHide_KeepsTheMostImportantMarkersOfACrowd_AndLeavesADistantCrowdAlone()
        {
            var crowd = Crowd(8, new Vector2(100f, 100f), "a");
            var other = Crowd(3, new Vector2(900f, 900f), "b");
            var all = crowd.Concat(other).ToList();
            all.Sort(LODController.ComparePriority);

            var hidden = LODController.SelectAndHide(all, radiusPx: 40f, crowdedAt: 5);

            for (int i = 0; i < 5; i++) Assert.IsFalse(hidden.Contains(crowd[i]), "level " + i + " is among the 5 most important: kept");
            for (int i = 5; i < 8; i++) Assert.IsTrue(hidden.Contains(crowd[i]), "level " + i + " is less important: hidden");
            Assert.IsTrue(other.All(u => !hidden.Contains(u)), "a small crowd elsewhere on screen is untouched");
        }

        [Test]
        public void SelectAndHide_ReversedInput_StillKeepsByPriority_OnceSorted()
        {
            var crowd = Crowd(7, Vector2.zero, "c");
            var shuffled = new List<VisualUnit>(crowd);
            shuffled.Reverse();
            shuffled.Sort(LODController.ComparePriority);
            var hidden = LODController.SelectAndHide(shuffled, 40f, 3);
            CollectionAssert.AreEquivalent(crowd.Skip(3), hidden, "only the 3 most important survive a Crowded At of 3");
        }

        [Test]
        public void Target_ShrinkAndFade_RampsNeverClusters()
        {
            var s = MakeSettings("shrink_and_fade");
            Assert.AreEqual(DensityState.Normal, LODController.ComputeTargetDensityState(1, s, 2, 5));
            Assert.AreEqual(DensityState.Shrinking, LODController.ComputeTargetDensityState(2, s, 2, 5));
            Assert.AreEqual(DensityState.Shrinking, LODController.ComputeTargetDensityState(5, s, 2, 5));
            Assert.AreEqual(DensityState.Shrinking, LODController.ComputeTargetDensityState(9, s, 2, 5));
        }

        [Test]
        public void Target_Hybrid_ShrikThenEscalate()
        {
            var s = MakeSettings("hybrid");
            Assert.AreEqual(DensityState.Normal, LODController.ComputeTargetDensityState(1, s, 2, 5));
            Assert.AreEqual(DensityState.Shrinking, LODController.ComputeTargetDensityState(2, s, 2, 5));
            Assert.AreEqual(DensityState.Shrinking, LODController.ComputeTargetDensityState(4, s, 2, 5));
            Assert.AreEqual(DensityState.Clustered, LODController.ComputeTargetDensityState(5, s, 2, 5));
        }

        [Test]
        public void Target_UnknownMode_FallsBackToNormal()
        {
            var s = MakeSettings("bogus");
            Assert.AreEqual(DensityState.Normal, LODController.ComputeTargetDensityState(9, s, 2, 5));
        }

        [Test]
        public void SafetyNet_ShrinkAndFade_AtThresholdNoFire_JustOverFires()
        {
            var s = MakeSettings("shrink_and_fade", safetyMultiplier: 2f);
            Assert.AreEqual(DensityState.Shrinking, LODController.ComputeTargetDensityState(10, s, 2, 5));
            Assert.AreEqual(DensityState.Clustered, LODController.ComputeTargetDensityState(11, s, 2, 5));
        }

        [Test]
        public void SafetyNet_Hybrid_NotApplied()
        {
            var s = MakeSettings("hybrid", safetyMultiplier: 2f);
            Assert.AreEqual(DensityState.Shrinking, LODController.ComputeTargetDensityState(3, s, 2, 5));
            Assert.AreEqual(DensityState.Clustered, LODController.ComputeTargetDensityState(11, s, 2, 5));
        }

        [Test]
        public void SafetyNet_Disabled_NoOverride()
        {
            var s = MakeSettings("shrink_and_fade", safetyEnabled: false);
            Assert.AreEqual(DensityState.Shrinking, LODController.ComputeTargetDensityState(999, s, 2, 5));
        }

        [Test]
        public void Hysteresis_ChangesOnlyAfterTwoAgreeingCycles()
        {
            var hys = new Dictionary<string, DensityHysteresisState>();
            Assert.AreEqual(DensityState.Normal, LODController.CommitDensityState("p1", DensityState.Clustered, hys));
            Assert.AreEqual(DensityState.Clustered, LODController.CommitDensityState("p1", DensityState.Clustered, hys));
        }

        [Test]
        public void Hysteresis_SingleContraryCycleCancelsPending()
        {
            var hys = new Dictionary<string, DensityHysteresisState>();
            LODController.CommitDensityState("p1", DensityState.Clustered, hys);
            var c = LODController.CommitDensityState("p1", DensityState.Normal, hys);
            Assert.AreEqual(DensityState.Normal, c);
            Assert.AreEqual(DensityState.Normal, hys["p1"].pending);
                        Assert.AreEqual(0, hys["p1"].pendingCycles);
        }

        [Test]
        public void Strategy_ShrinkAndFade_RampScale()
        {
            var s = MakeSettings("shrink_and_fade");
            var hys = new Dictionary<string, DensityHysteresisState>();
            var u = MakeUnit("p1", 3);
            LODController.ApplyDensityStrategy(new List<VisualUnit> { u }, s, hys);
            Assert.AreEqual(1f, u.shrinkScale, 0.001f);
            Assert.IsTrue(u.isVisible);
            LODController.ApplyDensityStrategy(new List<VisualUnit> { u }, s, hys);
            Assert.AreEqual(0.8f, u.shrinkScale, 0.001f);
            Assert.IsTrue(u.isVisible, "shrink_and_fade never hides");
        }

        [Test]
        public void Strategy_ShrinkAndFade_FloorAtClusterMin()
        {
            var s = MakeSettings("shrink_and_fade");
            var hys = new Dictionary<string, DensityHysteresisState>();
            var u = MakeUnit("p1", 5);
            for (int i = 0; i < 2; i++) LODController.ApplyDensityStrategy(new List<VisualUnit> { u }, s, hys);
            Assert.AreEqual(0.4f, u.shrinkScale, 0.001f, "floor at cluster_min");
            Assert.IsTrue(u.isVisible);
        }

        [Test]
        public void Strategy_SelectHide_HidesTheLeastImportantOfACrowd_AfterTwoAgreeingCycles()
        {
            var s = MakeSettings("select_hide");
            s.density_radius_px = 40f;
            var hys = new Dictionary<string, DensityHysteresisState>();

            List<VisualUnit> Cycle()
            {
                var crowd = Crowd(7, new Vector2(300f, 300f), "p");
                LODController.ApplyDensityStrategy(crowd, s, hys);
                return crowd;
            }

            Assert.IsTrue(Cycle().All(u => u.isVisible), "provisional: nothing hidden on the first cycle");
            var committed = Cycle();
            for (int i = 0; i < 5; i++) Assert.IsTrue(committed[i].isVisible, "level " + i + " stays");
            for (int i = 5; i < 7; i++) Assert.IsFalse(committed[i].isVisible, "level " + i + " hidden once committed");
            Assert.IsTrue(committed.All(u => Mathf.Approximately(u.shrinkScale, 1f)), "Select & Hide never shrinks");
        }

        [Test]
        public void Strategy_Hybrid_ShrinkingThenEscalateToCluster()
        {
            var s = MakeSettings("hybrid");
            var hys = new Dictionary<string, DensityHysteresisState>();
            var u = MakeUnit("p1", 3);
            for (int i = 0; i < 2; i++) LODController.ApplyDensityStrategy(new List<VisualUnit> { u }, s, hys);
            Assert.AreEqual(0.8f, u.shrinkScale, 0.001f);
            Assert.IsTrue(u.isVisible);

            u.neighborCount = 6;
            LODController.ApplyDensityStrategy(new List<VisualUnit> { u }, s, hys);
            Assert.AreEqual(DensityState.Shrinking, hys["p1"].committed, "no commit on first agreement");
            Assert.IsTrue(u.isVisible, "still visible until clustered commits");
            LODController.ApplyDensityStrategy(new List<VisualUnit> { u }, s, hys);
            Assert.AreEqual(DensityState.Clustered, hys["p1"].committed);
            Assert.IsFalse(u.isVisible, "clustered members hidden (Phase 2 renders aggregate)");
        }

        [Test]
        public void Strategy_SafetyNet_OverridesShrinkAtHighDensity()
        {
            var s = MakeSettings("shrink_and_fade", safetyMultiplier: 2f);
            var hys = new Dictionary<string, DensityHysteresisState>();
            var u = MakeUnit("p1", 11);
            for (int i = 0; i < 2; i++) LODController.ApplyDensityStrategy(new List<VisualUnit> { u }, s, hys);
            Assert.IsFalse(u.isVisible, "safety net overrode shrink -> cluster -> hidden");
        }

        [Test]
        public void Strategy_None_NeverMutatesVisibilityOrScale()
        {
            var s = MakeSettings("none");
            var hys = new Dictionary<string, DensityHysteresisState>();
            var u = MakeUnit("p1", 100);
            for (int i = 0; i < 2; i++)
                LODController.ApplyDensityStrategy(new List<VisualUnit> { u }, s, hys);
            Assert.IsTrue(u.isVisible);
            Assert.AreEqual(1f, u.shrinkScale, 0.001f);
        }

        [Test]
        public void IsDensityConfigValid_Valid_ReturnsTrue()
        {
            Assert.IsTrue(LODController.IsDensityConfigValid(MakeSettings("hybrid")));
        }

        [Test]
        public void IsDensityConfigValid_EqualOrReversed_ReturnsFalse()
        {
            Assert.IsFalse(LODController.IsDensityConfigValid(MakeSettings("hybrid", shrinkStart: 5, clusterMin: 5)));
            Assert.IsFalse(LODController.IsDensityConfigValid(MakeSettings("hybrid", shrinkStart: 6, clusterMin: 5)));
            Assert.IsFalse(LODController.IsDensityConfigValid(MakeSettings("hybrid", shrinkStart: 2, clusterMin: 1)));
        }

        private static MarkerView MakeBareMarker(string poiId, Vector3 position)
        {
            var go = new GameObject("MarkerViewTest", typeof(MarkerView));
            var pv = go.GetComponent<MarkerView>();
            var backing = typeof(MarkerView).GetField("<PoiId>k__BackingField",
                BindingFlags.NonPublic | BindingFlags.Instance);
            backing?.SetValue(pv, poiId);
            go.transform.position = position;
            return pv;
        }

        [Test]
        public void BuildPassthroughVisualUnits_EmptyList_ReturnsEmpty()
        {
            var result = LODController.BuildPassthroughVisualUnits(new List<MarkerView>());
            Assert.AreEqual(0, result.Count);
        }

        [Test]
        public void BuildPassthroughVisualUnits_NullMarkers_Skipped()
        {
            var markers = new List<MarkerView> { null, null };
            var result = LODController.BuildPassthroughVisualUnits(markers);
            Assert.AreEqual(0, result.Count);
        }

        [Test]
        public void BuildPassthroughVisualUnits_AllUnitsVisible()
        {
            var m1 = MakeBareMarker("p1", Vector3.zero);
            var m2 = MakeBareMarker("p2", Vector3.forward);
            var result = LODController.BuildPassthroughVisualUnits(new List<MarkerView> { m1, m2 });
            Assert.AreEqual(2, result.Count);
            Assert.IsTrue(result[0].isVisible);
            Assert.IsTrue(result[1].isVisible);
        }

        [Test]
        public void BuildPassthroughVisualUnits_WorldPositionFromTransform()
        {
            var m1 = MakeBareMarker("p1", new Vector3(1, 2, 3));
            var m2 = MakeBareMarker("p2", new Vector3(4, 5, 6));
            var result = LODController.BuildPassthroughVisualUnits(new List<MarkerView> { m1, m2 });
            Assert.AreEqual(new Vector3(1, 2, 3), result[0].worldPosition);
            Assert.AreEqual(new Vector3(4, 5, 6), result[1].worldPosition);
        }

        [Test]
        public void BuildPassthroughVisualUnits_UnknownKey_HierarchyLevelIndexIsMaxValue()
        {
            var m = MakeBareMarker("p1", Vector3.zero);
            var result = LODController.BuildPassthroughVisualUnits(new List<MarkerView> { m });
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(int.MaxValue, result[0].hierarchyLevelIndex);
        }

        [Test]
        public void BuildPassthroughVisualUnits_PoiIdPreserved()
        {
            var m = MakeBareMarker("hero_poi", Vector3.zero);
            var result = LODController.BuildPassthroughVisualUnits(new List<MarkerView> { m });
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("hero_poi", result[0].poiId);
        }

        [Test]
        public void BuildPassthroughVisualUnits_MarkerReferencePreserved()
        {
            var m = MakeBareMarker("p1", Vector3.zero);
            var result = LODController.BuildPassthroughVisualUnits(new List<MarkerView> { m });
            Assert.AreSame(m, result[0].marker);
        }

        private static readonly System.Reflection.BindingFlags InstanceFlags =
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;

        private static LODController MakePipelineController(Vector3 cameraPosition, List<GameObject> tracked)
        {
            var camGO = new GameObject("PipelineTestCam", typeof(Camera));
            camGO.transform.position = cameraPosition;
            tracked.Add(camGO);
            var rig = new GameObject("PipelineControllerRig");
            tracked.Add(rig);
            var controller = rig.AddComponent<LODController>();
            var settings = new LodSettings { enabled = true };
            typeof(LODController)
                .GetField("_settings", InstanceFlags)?
                .SetValue(controller, settings);
            typeof(LODController)
                .GetField("_camera", InstanceFlags)?
                .SetValue(controller, camGO.GetComponent<Camera>());
            return controller;
        }

        [Test]
        public void ShallowGrazingAngle_TrueDistanceDrivesThinning_NotScreenCloseness()
        {
            var tracked = new List<GameObject>();
            var markers = new List<MarkerView>();
            for (int k = 0; k < 10; k++)
                markers.Add(MakeBareMarker($"shallow_{k}", new Vector3(0f, 0f, k * 0.5f)));
            tracked.AddRange(markers.Select(m => m.gameObject));

            try
            {
                var camPos = new Vector3(0.3f, 0.3f, -1f);
                var controller = MakePipelineController(camPos, tracked);
                controller.transform.rotation = Quaternion.LookRotation(new Vector3(-0.3f, -0.3f, 1f));

                var distances = controller.ComputeEffectiveDistances(markers);

                for (int k = 1; k < 10; k++)
                {
                    Assert.Greater(distances[$"shallow_{k}"], distances[$"shallow_{k - 1}"],
                        $"marker {k} must be truly farther than marker {k - 1} despite the grazing angle");
                    Assert.AreEqual(
                        Vector3.Distance(camPos, markers[k].transform.position), distances[$"shallow_{k}"], 0.001f,
                        "effective distance must equal real 3D distance ");
                }

                var bands = controller.AssignBands(distances);
                Assert.Less(bands[$"shallow_0"].Index, bands[$"shallow_9"].Index,
                    "far marker must be thinned into a farther band than the near one -- not treated as uniformly close");
            }
            finally
            {
                foreach (var go in tracked)
                    if (go) UnityEngine.Object.DestroyImmediate(go);
            }
        }

    }
}
