using System.Collections.Generic;
using System.Linq;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The Lab's own media records the tests read (core/media.js D.media, test12s): twenty of them, their kinds, reviews, tiers, how
    // they were made, their rights, evidence, stills, code twins and credits as the Lab holds them. Test data only: never a wall's.
    internal static class LabMediaFixture
    {
        public static readonly WallPlane Plane = new WallPlane(640, 441.5f);

        public const string PhotoCredit = "Vitor Oliveira, CC BY-SA 2.0";

        public static List<ScopeCell> T(string en, string pt) => new List<ScopeCell> { new ScopeCell("en", en), new ScopeCell("pt", pt) };

        public static MediaRecord Rec(string id, string kind, string name = null)
        {
            return new MediaRecord { id = id, kind = kind, name = name ?? id, review = MediaVocabulary.Approved, tier = MediaVocabulary.TierFull };
        }

        private static MediaRecord Photo(MediaRecord r, string how)
        {
            r.input_rights = MediaVocabulary.RightsPrototype;
            r.make.how = how;
            r.make.inputs.Add("media:wall_source_commons");
            r.credit = T("TileStories · photo: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons", "TileStories · foto: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons");
            return r;
        }

        private static MediaRecord Recon(MediaRecord r, string sure, string how)
        {
            r.evidence = new MediaEvidence { kind = MediaVocabulary.EvidenceReconstruction, sure = sure, how = T(how, how) };
            return r;
        }

        private static MediaRecord Box(MediaRecord r, bool frame0, params float[] box)
        {
            r.fits = new MediaFits { wall = "lisbon_1755", box = box.ToList(), frame0 = frame0 };
            return r;
        }

        public static List<MediaRecord> Records()
        {
            var list = new List<MediaRecord>();
            MediaRecord Add(MediaRecord r) { list.Add(r); return r; }

            var hero = Add(Rec("paco_hero", "picture", "Terreiro do Paço in 1662"));
            hero.tier = MediaVocabulary.TierEssential; hero.size = 48698; hero.input_rights = "pd"; hero.licence = "Public domain";
            hero.credit = T("Dirk Stoop, c. 1662", "Dirk Stoop, c. 1662");
            hero.evidence.how = T("A painting made in 1662.", "Uma pintura de 1662.");

            var g2 = Add(Rec("paco_gallery_2", "picture", "Ruins of the Ópera do Tejo, 1757"));
            g2.size = 112843; g2.input_rights = "pd"; g2.credit = T("Jacques Philippe Le Bas, 1757", "Jacques Philippe Le Bas, 1757");

            var before = Recon(Add(Rec("paco_before_1755", "picture", "The square before the 1755 earthquake")), "medium", "An anonymous view of the square.");
            before.tier = MediaVocabulary.TierEssential; before.size = 87337; before.input_rights = "pd"; before.credit = T("Anonymous", "Anónimo");

            var scene = Recon(Add(Rec("scene_quake1755", "scene", "The earthquake of 1755 (a scene on the wall)")), "medium", "A reconstruction of the morning.");
            scene.make.how = "code"; scene.input_rights = "own"; scene.moves = true; scene.still = "media:paco_gallery_2"; scene.credit = T("TileStories", "TileStories");

            var arch = Recon(Add(Rec("azulejo_arch", "model", "Azulejo arch (a stand-in)")), "low", "A stand-in for the lost palace.");
            arch.tier = MediaVocabulary.TierShowcase; arch.size = 15476; arch.moves = true; arch.still = "media:azulejo_arch_still"; arch.credit = T("TileStories", "TileStories");
            var archStill = Recon(Add(Rec("azulejo_arch_still", "picture", "Azulejo arch · its still")), "low", "A still of the arch.");
            archStill.tier = MediaVocabulary.TierShowcase; archStill.size = 30096; archStill.credit = T("TileStories", "TileStories");

            var belem = Add(Rec("wall_belem", "stand", "Belém tile wall (the camera's stand-in)"));
            belem.tier = MediaVocabulary.TierNone; belem.size = 785425;

            var voice = Add(Rec("voice_azure_sonia_raquel", "voice", "Sonia · Raquel (Azure)"));
            voice.tier = MediaVocabulary.TierEssential; voice.size = 48088560; voice.input_rights = "own";
            voice.make = new MediaMake { how = "generate", tool = "Azure Speech, the set's two neural voices", prompt = "each line of the guide, as written", when = "2026-11" };
            voice.credit = T("Voices: Microsoft Azure", "Vozes: Microsoft Azure");

            var rumble = Add(Rec("sfx_quake_rumble", "sound", "Sound · The rumble (8 s)"));
            rumble.size = 129192; rumble.input_rights = "own";
            rumble.make = new MediaMake { how = "generate", tool = "ElevenLabs Sound Effects", model = "eleven_text_to_sound_v3", when = "2026-11" };
            rumble.credit = T("Sound effects: ElevenLabs", "Efeitos sonoros: ElevenLabs");

            var source = Add(Rec("wall_source_commons", "picture", "The Grande Panorama de Lisboa, high resolution (the generation source)"));
            source.tier = MediaVocabulary.TierNone; source.input_rights = MediaVocabulary.RightsPrototype;
            source.credit = T("Photo: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons", "Foto: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons");

            var video = Recon(Box(Photo(Add(Rec("h2_fall_video", "video", "The roofline falls (Blender, a stacked-alpha video, 3.3 s)")), "blender"), false, 341, 287.5f, 431, 377.5f), "medium", "The roofline falling.");
            video.role = "effect"; video.review = MediaVocabulary.Draft; video.moves = true; video.still = "media:h2_fall_still"; video.fallback = "scene:quake1755.fall";
            var glb = Recon(Box(Photo(Add(Rec("h2_fall_glb", "model", "The roofline falls (Blender, a GLB with its clip)")), "blender"), false, 341, 287.5f, 431, 377.5f), "medium", "The roofline falling.");
            glb.role = "effect"; glb.moves = true; glb.still = "media:h2_fall_still";
            Recon(Photo(Add(Rec("h2_fall_still", "picture", "The roofline fallen (H2's still: the shards at rest)")), "blender"), "medium", "The roofline after its fall.");

            var layers = Box(Photo(Add(Rec("h3_palace_layers", "layers", "The palace front in four depth layers")), "code"), true, 280, 100, 500, 441.5f);
            layers.role = "layer";
            var carriage = Box(Photo(Add(Rec("h3_carriage_cycle", "sprite", "The carriage's cycle (4 frames, a sprite sheet)")), "code"), true, 22.25f, 332.75f, 63.25f, 352);
            carriage.role = "cutout"; carriage.moves = true; carriage.still = "media:h3_carriage_still"; carriage.fallback = "look:wl_carriage";
            Photo(Add(Rec("h3_carriage_still", "picture", "The carriage at rest (H3's still: its cut-out)")), "code");

            var quay = Box(Photo(Add(Rec("h4_quay_living", "video", "The quay, living (Gemini Omni, a draft)")), "generate"), true, 190, 380, 400, 441.5f);
            quay.role = "living"; quay.review = MediaVocabulary.Draft; quay.moves = true; quay.still = "media:h4_quay_still"; quay.fallback = "look:wl_flow_river";
            quay.make.tool = "Gemini API"; quay.make.model = "gemini-omni-1.2-flash";
            quay.credit = T("Animated with Gemini · photo: Vitor Oliveira, CC BY-SA 2.0", "Animado com Gemini · foto: Vitor Oliveira, CC BY-SA 2.0");
            var quayStill = Photo(Add(Rec("h4_quay_still", "picture", "The quay at rest (H4's still: frame 0, the wall)")), "code");
            quayStill.review = MediaVocabulary.Draft;

            var panel = Recon(Add(Rec("s11_s2_panel", "picture", "S2's panel: the ship and the two ravens (an AI draft, take 1)")), "low", "The legend drawn as a tile picture.");
            panel.role = MediaVocabulary.RolePanel; panel.review = MediaVocabulary.Draft; panel.input_rights = MediaVocabulary.RightsPrototype;
            panel.make = new MediaMake { how = "generate", tool = "Gemini API", model = "gemini-nano-banana-2.1", inputs = new List<string> { "media:wall_source_commons" } };
            panel.credit = T("Drawn for you by the app · Google Gemini (AI), a draft", "Desenhado para si pela app · Google Gemini (IA), rascunho");

            var cracks = Recon(Box(Add(Rec("h2c_cracks", "picture", "The quake's cracks (a crack mask and its reveal map)")), false, 0, 0, 640, 441.5f), "low", "The cracks drawn along the joints.");
            cracks.role = "mask"; cracks.moves = true; cracks.still = "media:h2c_cracks"; cracks.fallback = "scene:quake1755.cracks";
            cracks.make.how = "code"; cracks.input_rights = "own"; cracks.credit = T("TileStories", "TileStories");

            var today = Add(Rec("h7_act4_today", "picture", "Today's river front (a photo from the Tagus)"));
            today.role = "keyframe"; today.review = MediaVocabulary.Draft; today.make.how = "stock"; today.input_rights = "open"; today.licence = "CC BY 4.0";
            today.depicts = "2025"; today.evidence = new MediaEvidence { kind = "photo", sure = "high", how = T("A photo from the Tagus, 4 June 2025.", "Uma fotografia tirada do Tejo.") };
            today.credit = T("Photo: Jakub Hałun, CC BY 4.0, via Wikimedia Commons", "Foto: Jakub Hałun, CC BY 4.0, via Wikimedia Commons");
            return list;
        }

        public static MediaRecord Get(List<MediaRecord> records, string id) => records.First(r => r.id == id);
    }
}
