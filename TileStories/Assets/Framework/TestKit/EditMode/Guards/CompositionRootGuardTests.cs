using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The composition root's hand lists, guarded: AppActions.Build, AppDocumentFamilies.Build, AppSaveSlices.Build, AppMetricEvents.Build,
    // AppOfflineForms.Build, AppUnprompted.Build, AppSpokenLines.Build.
    // AppShell is the one place that names each domain's registration (10-structure 1.4), so a domain that writes its
    // `<Domain>Actions.Register(ActionRegistry)` or `<Domain>Registrations.Register(WallDocumentFamilyRegistry)` must also add its line
    // there. Found by reflection over the shipping runtime assemblies (SourceRoots.RuntimeAssemblies): each such Register is run on an
    // empty registry, and every key it adds must be in the composed one. A domain with no such class passes.
    [Category("TestKit")]
    public class CompositionRootGuardTests
    {
        // Every public static `void Register(<registry>)` of a type whose name ends with the suffix, as (type name, call)
        private static List<(string Owner, Action<T> Register)> Registers<T>(IEnumerable<Assembly> assemblies, string suffix)
        {
            var found = new List<(string, Action<T>)>();
            foreach (var type in assemblies.SelectMany(a => a.GetTypes()).Where(t => t.Name.EndsWith(suffix, StringComparison.Ordinal)))
            {
                var method = type.GetMethod("Register", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(T) }, null);
                if (method != null && method.ReturnType == typeof(void))
                    found.Add((type.Name, (Action<T>)Delegate.CreateDelegate(typeof(Action<T>), method)));
            }
            return found.OrderBy(r => r.Item1, StringComparer.Ordinal).ToList();
        }

        // "<owner>: <key>" for every key a domain's Register adds to a fresh registry that the composed registry lacks
        public static List<string> NotComposed<T>(IEnumerable<(string Owner, Action<T> Register)> registers, Func<T> fresh,
            Func<T, IEnumerable<string>> keys, IEnumerable<string> composed)
        {
            var built = new HashSet<string>(composed);
            var missing = new List<string>();
            foreach (var (owner, register) in registers)
            {
                var registry = fresh();
                register(registry);
                missing.AddRange(keys(registry).Where(k => !built.Contains(k)).Select(k => owner + ": " + k));
            }
            return missing;
        }

        private static IEnumerable<string> ActionKeys(ActionRegistry r) => r.All.Select(d => d.Key);
        private static IEnumerable<string> FamilyIds(WallDocumentFamilyRegistry r) => r.All.Select(f => f.Id);

        [Test]
        public void EveryDomainsActions_AreInAppActionsBuild()
        {
            var assemblies = SourceRoots.RuntimeAssemblies();
            Assert.GreaterOrEqual(assemblies.Count, 8, "precondition: the shipping runtime assemblies were found");
            var registers = Registers<ActionRegistry>(assemblies, "Actions");
            CollectionAssert.Contains(registers.Select(r => r.Owner).ToList(), "CardActions", "precondition: the card's actions were found");
            var missing = NotComposed(registers, () => new ActionRegistry(), ActionKeys, ActionKeys(AppActions.Build()));
            CollectionAssert.IsEmpty(missing, "a domain registers actions AppActions.Build never calls: add its Register line there");
        }

        [Test]
        public void EveryDomainsDocumentFamilies_AreInAppDocumentFamiliesBuild()
        {
            var registers = Registers<WallDocumentFamilyRegistry>(SourceRoots.RuntimeAssemblies(), "Registrations");
            CollectionAssert.IsSubsetOf(new[] { "WallRegistrations", "WallTimeRegistrations", "AppShellRegistrations" }, registers.Select(r => r.Owner).ToList(),
                "precondition: Wall's, WallTime's and AppShell's registrations were found");
            var missing = NotComposed(registers, () => new WallDocumentFamilyRegistry(), FamilyIds, FamilyIds(AppDocumentFamilies.Build()));
            CollectionAssert.IsEmpty(missing, "a domain registers document families AppDocumentFamilies.Build never calls: add its line there");
        }

        private static IEnumerable<string> SliceIds(SaveSliceRegistry r) => r.All.Select(s => s.Id);

        [Test]
        public void EveryDomainsSaveSlices_AreInAppSaveSlicesBuild()
        {
            var registers = Registers<SaveSliceRegistry>(SourceRoots.RuntimeAssemblies(), "Registrations");
            CollectionAssert.IsSubsetOf(new[] { "ServicesRegistrations", "CardRegistrations", "FindRegistrations" }, registers.Select(r => r.Owner).ToList(),
                "precondition: the three owners' registrations were found");
            var missing = NotComposed(registers, () => new SaveSliceRegistry(), SliceIds, SliceIds(AppSaveSlices.Build()));
            CollectionAssert.IsEmpty(missing, "a domain registers a save slice AppSaveSlices.Build never calls: add its Register line there");
        }

        private static IEnumerable<string> EventFeatures(MetricEventList l) => l.All.Select(f => f.Feature);

        [Test]
        public void EveryDomainsMetricEvents_AreInAppMetricEventsBuild()
        {
            var registers = Registers<MetricEventList>(SourceRoots.RuntimeAssemblies(), "Registrations");
            CollectionAssert.IsSubsetOf(new[] { "ServicesRegistrations", "WallRegistrations", "CardRegistrations", "FindRegistrations" },
                registers.Select(r => r.Owner).ToList(), "precondition: the four owners' registrations were found");
            var missing = NotComposed(registers, () => new MetricEventList(), EventFeatures, EventFeatures(AppMetricEvents.Build()));
            CollectionAssert.IsEmpty(missing, "a domain registers metric events AppMetricEvents.Build never calls: add its Register line there");
        }

        private static IEnumerable<string> FormIds(OfflineFormRegistry r) => r.All.Select(f => f.Id);

        [Test]
        public void EveryDomainsOfflineForms_AreInAppOfflineFormsBuild()
        {
            var registers = Registers<OfflineFormRegistry>(SourceRoots.RuntimeAssemblies(), "Registrations");
            CollectionAssert.IsSubsetOf(new[] { "WallRegistrations", "CardRegistrations", "GuideRegistrations", "ServicesRegistrations", "AppShellRegistrations" },
                registers.Select(r => r.Owner).ToList(), "precondition: the five owners' registrations were found");
            var missing = NotComposed(registers, () => new OfflineFormRegistry(), FormIds, FormIds(AppOfflineForms.Build()));
            CollectionAssert.IsEmpty(missing, "a domain registers an offline form AppOfflineForms.Build never calls: add its Register line there");
        }

        [Test]
        public void EveryDomainsSpokenLines_AreInAppSpokenLinesBuild()
        {
            var registers = Registers<SpokenLineRegistry>(SourceRoots.RuntimeAssemblies(), "Registrations");
            CollectionAssert.IsSubsetOf(new[] { "GuideRegistrations", "AppShellRegistrations" }, registers.Select(r => r.Owner).ToList(),
                "precondition: the two owners' registrations were found");
            var missing = NotComposed(registers, () => new SpokenLineRegistry(), r => r.Sources, AppSpokenLines.Build().Sources);
            CollectionAssert.IsEmpty(missing, "a domain registers spoken lines AppSpokenLines.Build never calls: add its Register line there");
        }

        private static IEnumerable<string> ThingIds(UnpromptedRegistry r) => r.All.Select(d => d.Id);

        [Test]
        public void EveryDomainsUnpromptedThings_AreInAppUnpromptedBuild()
        {
            var registers = Registers<UnpromptedRegistry>(SourceRoots.RuntimeAssemblies(), "Registrations");
            CollectionAssert.IsSubsetOf(new[] { "ServicesRegistrations", "AppShellRegistrations" }, registers.Select(r => r.Owner).ToList(),
                "precondition: Services' and AppShell's registrations were found");
            var missing = NotComposed(registers, () => new UnpromptedRegistry(), ThingIds, ThingIds(AppUnprompted.Build()));
            CollectionAssert.IsEmpty(missing, "a domain registers an unprompted thing AppUnprompted.Build never calls: add its Register line there");
        }

        // A handed-in record nobody composes is named; AppShell's own (the consent) is composed
        [Test]
        public void APlantedUnpromptedThingNobodyComposes_Fails()
        {
            var planted = new List<(string, Action<UnpromptedRegistry>)>
            {
                ("AppShellRegistrations", r => AppShellRegistrations.Register(r)),
                ("GeoRegistrations", r => r.Register(new UnpromptedDecl("geo.near", UnpromptedClass.Offer, UnpromptedPace.Own, 1, "A place nearby", "publish.setup", "Geo"))),
            };
            CollectionAssert.AreEqual(new[] { "GeoRegistrations: geo.near" },
                NotComposed(planted, () => new UnpromptedRegistry(), ThingIds, ThingIds(AppUnprompted.Build())));
        }

        // A handed-in form nobody composes is named; the card's own is composed
        [Test]
        public void APlantedOfflineFormNobodyComposes_Fails()
        {
            var planted = new List<(string, Action<OfflineFormRegistry>)>
            {
                ("CardRegistrations", r => TileStories.Card.CardRegistrations.Register(r)),
                ("GeoRegistrations", r => r.Define(new OfflineForm("geo", "The map", "Geo", new[] { "main" }, offline: "The last map seen"))),
            };
            CollectionAssert.AreEqual(new[] { "GeoRegistrations: geo" },
                NotComposed(planted, () => new OfflineFormRegistry(), FormIds, FormIds(AppOfflineForms.Build())));
        }

        private sealed class PlantedRecord { }

        // A handed-in document family nobody composes is named; the app's own (app/profiles.json) is composed
        [Test]
        public void APlantedDocumentFamilyNobodyComposes_Fails()
        {
            var planted = new List<(string, Action<WallDocumentFamilyRegistry>)>
            {
                ("AppShellRegistrations", r => AppShellRegistrations.Register(r)),
                ("StoriesRegistrations", r => r.Add(new WallDocumentFamily<PlantedRecord>("stories", "stories.json", 1, "Stories", WallDocumentScope.Wall))),
            };
            CollectionAssert.AreEqual(new[] { "StoriesRegistrations: stories" },
                NotComposed(planted, () => new WallDocumentFamilyRegistry(), FamilyIds, FamilyIds(AppDocumentFamilies.Build())));
        }

        // A handed-in feature nobody composes is named
        [Test]
        public void APlantedMetricEventNobodyComposes_Fails()
        {
            var planted = new List<(string, Action<MetricEventList>)>
            {
                ("CardRegistrations", l => TileStories.Card.CardRegistrations.Register(l)),
                ("GeoRegistrations", l => l.Register(new MetricEventDecl("geo", new[] { "open" }, "M9", "planted", "Geo"))),
            };
            CollectionAssert.AreEqual(new[] { "GeoRegistrations: geo" },
                NotComposed(planted, () => new MetricEventList(), EventFeatures, EventFeatures(AppMetricEvents.Build())));
        }

        // A handed-in slice nobody composes is named; the card's own is composed
        [Test]
        public void APlantedSaveSliceNobodyComposes_Fails()
        {
            var planted = new List<(string, Action<SaveSliceRegistry>)>
            {
                ("CardRegistrations", r => TileStories.Card.CardRegistrations.Register(r)),
                ("GeoRegistrations", r => r.Register(new SaveSliceDecl("geo", "Geo", new[] { "ts.geo." }))),
            };
            CollectionAssert.AreEqual(new[] { "GeoRegistrations: geo" },
                NotComposed(planted, () => new SaveSliceRegistry(), SliceIds, SliceIds(AppSaveSlices.Build())));
        }

        // The check catches what it is for, on handed-in registrations: an uncomposed action fails; no registration passes
        [Test]
        public void APlantedRegisterNobodyComposes_Fails_AndADomainWithNoneIsFine()
        {
            var planted = new List<(string, Action<ActionRegistry>)>
            {
                ("CardActions", CardRegister),
                ("GeoActions", r => r.Register(new ActionDef("geo_planted", "Planted", "lines", "tap_story"))),
            };
            CollectionAssert.AreEqual(new[] { "GeoActions: geo_planted" },
                NotComposed(planted, () => new ActionRegistry(), ActionKeys, ActionKeys(AppActions.Build())));
            CollectionAssert.IsEmpty(NotComposed(new List<(string, Action<ActionRegistry>)>(), () => new ActionRegistry(), ActionKeys,
                ActionKeys(AppActions.Build())), "a domain with no *Actions class registers nothing");
        }

        private static void CardRegister(ActionRegistry registry) => TileStories.Card.CardActions.Register(registry);

        // A domain's screen sections take their own switch beside the registry (Register(SectionRegistry, Func<bool>)): run with none
        private static List<(string Owner, Action<SectionRegistry> Register)> SectionRegisters()
        {
            var found = new List<(string, Action<SectionRegistry>)>();
            foreach (var type in SourceRoots.RuntimeAssemblies().SelectMany(a => a.GetTypes()).Where(t => t.Name.EndsWith("Registrations", StringComparison.Ordinal)))
            {
                var method = type.GetMethod("Register", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(SectionRegistry), typeof(Func<bool>) }, null);
                if (method != null) found.Add((type.Name, r => method.Invoke(null, new object[] { r, null })));
            }
            return found.OrderBy(r => r.Item1, StringComparer.Ordinal).ToList();
        }

        private static IEnumerable<string> SectionKeys(SectionRegistry r) => r.Hosts.SelectMany(h => r.Of(h).Select(d => h + " › " + d.Key));

        [Test]
        public void EveryDomainsSections_AreInAppScreensBuild_AndAPlantedOneFails()
        {
            var registers = SectionRegisters();
            CollectionAssert.Contains(registers.Select(r => r.Owner).ToList(), "ServicesUiRegistrations", "precondition: Services' Downloads area was found");
            var composed = SectionKeys(AppScreens.Build().Sections).ToList();
            CollectionAssert.IsEmpty(NotComposed(registers, () => new SectionRegistry(), SectionKeys, composed),
                "a domain registers a section AppScreens.Build never calls: add its line there");
            var planted = new List<(string, Action<SectionRegistry>)>
            {
                ("GeoRegistrations", r => r.Register(SectionRegistry.Explore, new SectionDef("near", "Nearby", owner: "Geo"))),
            };
            CollectionAssert.AreEqual(new[] { "GeoRegistrations: explore › near" }, NotComposed(planted, () => new SectionRegistry(), SectionKeys, composed));
        }
    }
}
