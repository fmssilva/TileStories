// Partial: Detail Card > Sections, how each OPEN section looks.
// Rows mirror v6's (Start, Divider, Colour, Intensity, Tint Depth, Motion, Replay, Vary); Divider offers the kit's line forms
// (DividerNameRule), Divider Image shows under the Tile line. Each row shows what the card draws; one pick, one Undo step.
using UnityEditor;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor
{
    public partial class POIEditorToolWindow
    {
        internal static readonly string[] CardSectionsRows = { "Start", "Divider", "Colour", "Intensity", "Tint Depth", "Motion", "Replay", "Vary" };
        private readonly TestGuideState _cardSectionsTest = new TestGuideState();

        private void DrawCardSectionsSection()
        {
            var s = _config.card_settings;
            var sections = s.sections ??= new CardSectionSettings();
            if (!SectionStyleRule.IsOpen(s.container))
                EditorGUILayout.HelpBox(CardSectionsCardsNote, MessageType.Info);

            void Popup(string label, string shown, string[] keys, string[] names, string help, System.Action<string> set)
            {
                string picked = DrawPopupField(label, shown, keys, names, help);
                if (picked != shown) set(picked);
            }
            Popup("Start", SectionStyleRule.Start(sections), CardOptions.SectionStarts, CardOptions.SectionStartLabels, CardSectionsStartHelp,
                v => sections.start = v);
            Popup("Divider", SectionStyleRule.Divider(sections), DividerNameRule.SectionForms, DividerNameRule.SectionLabels, CardSectionsDividerHelp,
                v => sections.divider = v);
            if (SectionStyleRule.Divider(sections) == TsDivider.Tiles)
            {
                string path = DrawTextRow("Divider Image", sections.divider_image ?? "", CardSectionsDividerImageHelp, IndentLevel1);
                if (path != (sections.divider_image ?? "")) sections.divider_image = path;
            }
            Popup("Colour", SectionStyleRule.Colour(sections), CardOptions.SectionColours, CardOptions.SectionColourLabels, CardSectionsColourHelp,
                v => sections.colour = v);
            float intensity = SectionStyleRule.Intensity(sections);
            float slid = DrawSliderField("Intensity", intensity, CardSectionSettings.IntensityMin, CardSectionSettings.IntensityMax, CardSectionsIntensityHelp);
            if (!Mathf.Approximately(slid, intensity)) sections.intensity = slid;
            float depth = SectionStyleRule.TintDepth(sections);
            float deep = DrawSliderField("Tint Depth", depth, CardSectionSettings.TintDepthMin, CardSectionSettings.TintDepthMax, CardSectionsTintDepthHelp);
            if (!Mathf.Approximately(deep, depth)) sections.tint_depth = deep;
            Popup("Motion", SectionStyleRule.Motion(sections), CardOptions.SectionMotions, CardOptions.SectionMotionLabels, CardSectionsMotionHelp,
                v => sections.motion = v);
            if (SectionStyleRule.Motion(sections) != CardOptions.SectionMotionStill)
                Popup("Replay", SectionStyleRule.Replay(sections), CardOptions.SectionReplays, CardOptions.SectionReplayLabels, CardSectionsReplayHelp,
                    v => sections.replay = v);
            Popup("Vary", SectionStyleRule.Vary(sections), CardOptions.SectionVaries, CardOptions.SectionVaryLabels, CardSectionsVaryHelp,
                v => sections.vary = v);

            DrawDomainTestSubSection(_cardSectionsTest, CardSectionsSceneTestGuide, CardSectionsPlaymodeTestGuide, CardSectionsDeviceTestGuide, null);
        }

        private void DrawBarGroupSectionStyle(CardNavigationSettings nav, CardNavBarItem item, int row)
        {
            var keys = new string[CardOptions.SectionStarts.Length + 1];
            var labels = new string[keys.Length];
            keys[0] = "";
            int card = System.Array.IndexOf(CardOptions.SectionStarts, SectionStyleRule.Start(_config.card_settings.sections));
            labels[0] = "The Card's (" + CardOptions.SectionStartLabels[Mathf.Max(0, card)] + ")";
            for (int i = 0; i < CardOptions.SectionStarts.Length; i++)
            {
                keys[i + 1] = CardOptions.SectionStarts[i];
                labels[i + 1] = CardOptions.SectionStartLabels[i];
            }
            string shown = System.Array.IndexOf(CardOptions.SectionStarts, item.section_style) >= 0 ? item.section_style : "";
            string picked = DrawPopupField("Section Style", shown, keys, labels, CardNavBarGroupSectionStyleHelp, IndentLevel1);
            if (picked != shown) MaterializeBarItems(nav)[row].section_style = picked;
        }
    }
}
