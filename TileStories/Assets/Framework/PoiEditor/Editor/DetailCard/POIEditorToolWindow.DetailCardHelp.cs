// POIEditorToolWindow.DetailCardHelp.cs
//
// Partial: every text of the Detail Card tab and of Specific Marker > Card Content -- option labels, (i) help
// texts and the Scene / Playmode / Device Test guides. Framework-authored and app-agnostic: they name Editor Tab
// controls, never a project doc, a code file or one wall's own content (_5.1_Editor_Tab.md, "Domain Manual Tests").

using System.Collections.Generic;
using System.Linq;
using TileStories.Card;
using TileStories.Services;

namespace TileStories.Editor
{
    public partial class POIEditorToolWindow
    {
        // Open At labels, in CardOptions.OpenStops order
        private static readonly string[] CardOpenStopLabels = { "Peek (title only)", "Half" };
        // Demo Stop labels, in CardOptions.DemoStops order
        private static readonly string[] CardDemoStopLabels = { "Peek (title only)", "Half", "Full" };

        private const string CardEnabledHelp =
            "Whether tapping a point opens its Detail Card. Off: a tap still selects the point (highlight, zoom), no card opens. " +
            "The settings below are kept while it is off.";

        private const string CardLanguagesHelp =
            "The languages the card is written in, comma-separated language codes (en, pt, es...). Every text of Card Content " +
            "gets one row per language. The FIRST language is the fallback: a text missing in the visitor's language shows the " +
            "first language's text instead (and any language that has text when that is missing too). The card opens in the first " +
            "language; with two or more languages a small language chip beside the close button lets the visitor switch (the card " +
            "remembers the pick on that phone). One language: no chip.";

        private const string CardPreviewLanguageHelp =
            "Developer-only. The language the card opens in while you test, so you can read the other language without tapping the " +
            "language chip. Default: the first language of Languages, which is what a visitor gets. A visitor's own pick on the card " +
            "wins over this. It works in the Editor and in development builds only; a release build ignores it. Changing it clears the " +
            "language saved by earlier taps, so the card shows your pick at once, also while Play runs.";

        private const string CardNoLanguageNote =
            "No language: card texts cannot be written. Add at least one language code in Languages.";

        // {0} = the field's label, {1} = the language code
        private const string PerLanguageAssetRowHelp =
            "The {0} a visitor reading in '{1}' gets: a file recorded or written in that language, inside the Media Folder. Empty: " +
            "the {0} above, the same file for every language.";

        private const string CardMediaFolderHelp =
            "Where this wall's card images and sounds live: a folder inside a Resources folder of the wall, written as the part " +
            "after Resources/ (a framework default suggestion: <WallName>/CardMedia). A card media field stores a path inside it. " +
            "Empty: the wall has no card media yet.";

        private const string CardOpenAtHelp =
            "How far the card opens when a point is tapped. Peek: only the title and the category chip, over the camera view; " +
            "the visitor drags it up for more. Half: the title, the subtitle and the start of the content. A card never opens " +
            "full by itself.";

        private const string CardHalfHeightHelp =
            "The most of the screen height the Half stop may cover (0.25 to 0.40). Keeps the wall visible above the card; " +
            "dragging up again opens it full.";

        private const string CardTopBandHelp =
            "What the card's top row (the close and settings marks, the card's title) sits on once the visitor scrolled past the hero's " +
            "picture. Fade (the default): the card's own colour, solid behind the row, then fading to nothing below it, so the content " +
            "dissolves under the row with no edge. Glass: a dense glass band with a thin line at its foot. Over the hero's picture neither " +
            "shows: the marks sit on the picture.";

        private const string CardFullHeightHelp =
            "How high the card rises at its Full stop. To The Top (the default): up to the top of the screen, below the phone's status bar " +
            "and notch; the card's tinted glass keeps the camera view showing through it. Leave A Camera Strip: it stops short of the top " +
            "and leaves a strip of the live camera view above it. Either way the grabber, a drag down and Back lower the card again.";

        private const string CardTapOutsideHelp =
            "A tap on empty camera space closes the card and clears the selection. A tap on a marker still selects that marker; " +
            "a drag across the view never closes it. The X and a swipe down always close it.";

        private const string CardKeepAudioHelp =
            "For Audio Guide blocks: on, the sound goes on in a small player at the bottom of the wall after the card closes (or " +
            "another point's card opens); a tap on its title shows that card again. Off, the sound stops when its card closes.";

        private const string CardAudioSwitchHelp =
            "What starting an audio does while another one plays (two never play together). Switch To The New One: the playing audio " +
            "fades out over half a second and the new one starts. Queue The New One: the playing audio finishes first, then the queued " +
            "ones play in the order they were asked for.";

        private const string CardAudioAndroidPollHelp =
            "Android only. Unity should tell the app when earbuds connect or disconnect, but on some Android phones it does not, and " +
            "the narration goes silent. On: while audio plays, the app asks the phone every second or two whether Bluetooth earbuds " +
            "are still the output and restarts the narration where it was when they are not. Leave it off unless a device test " +
            "shows the narration stays silent after the earbuds change. Has no effect anywhere else.";

        private const string CardReduceMotionHelp =
            "On: the cards of this wall show still pictures instead of motion the visitor did not ask for -- a header in the Video Loop " +
            "look shows its poster (Picture) and never plays its loop. A video the visitor plays still plays. Off by default. A " +
            "setting the visitor can change themselves is planned; this is the wall's own default.";

        private const string CardPeekNextHelp =
            "For the cards that slide sideways (a Timeline in its horizontal look, a Related carousel). On (the default): at rest the strip " +
            "shows its whole cards and a slice of the next one at the right edge, the usual sign that there is more to swipe to; at the " +
            "end of a swipe the last card is whole. Off: whole cards only, at rest and at the end. A strip whose cards all fit shows no " +
            "slice either way.";

        // Placed Model Control moved here from Navigation (_3.2 audit section 4): it is the AR placement's chip, not a way to move in the card
        private const string CardDefaultModeHelp =
            "The colours the app opens in on this wall: Light (the default) or Dark. Both are measured high-contrast, every text at least " +
            "7:1, for reading outdoors. A visitor can switch at any time with the Aa button in the card's top bar; their own choice is " +
            "remembered on their device and wins over this row (Card Container > Test > Reset Saved Card State clears it). Applies to every " +
            "screen of the app at once, without rebuilding the open card.";

        internal const string CardBlockEmphasisHelp =
            "How this block's frame stands out among the others. Normal (the default): an opaque surface inside a metal rim, with a soft " +
            "shadow in Light. Featured: a deeper shadow and a larger title -- for the one or two blocks the card should push. Quiet: a " +
            "hairline edge only, no rim band or shadow, and a smaller title -- for meta blocks such as Sources. Every block keeps a visible " +
            "edge in every choice.";

        private const string CardPlacedModelControlHelp =
            "What tells a visitor that a model placed in the room with a Place In AR block is standing there. Chip (the default): while " +
            "a model stands, a small chip floats above the card's top-right edge at every height of the card -- even when the card is " +
            "lowered to its title, where the block's own line is out of sight. On the card of the point that placed the model it reads " +
            "Placed by the wall with a Remove button that takes the model away. On another point's card (when Keep Model On Switch " +
            "kept the model) it names that point instead and offers no Remove: only the card that placed the model does, and a tap on " +
            "the chip opens that card. None: no chip; the Place In AR block's own button and line still say it.";

        private const string BlockLibraryHelp =
            "Every block kind this wall can show, wall-wide. Enabled: off hides every block of that kind on every card (Header " +
            "is the card's title and cannot be switched off). Default Variant: the look a block gets when Card Content does not " +
            "pick one. Details: your own note. The (i) of a row explains that kind.";

        private const string CardContentHelp =
            "This point's Detail Card, top to bottom. The card always starts with a Header: with none here, it shows this " +
            "point's name as the title and its Summary as the subtitle. Add a block with Add Block; reorder with the arrows; open " +
            "a row to write its texts, one per language of Detail Card > Card Container > Languages. A row that would not show " +
            "says why under it. Display (every block but the Header): Inline shows the whole block in the card. Expandable shows " +
            "one line instead -- its icon, its Heading (else its first words), its kind of content and its Reading Time -- and the " +
            "block opens in place when the visitor taps it, with a button there that shows it in the full view; nothing of it " +
            "(pictures, sound, a 3D model) is loaded until it is opened, so a long card stays light. A look the card pins under " +
            "the title or in the footer is always shown whole. Takeover (Video, 3D Model, 360 Panorama) shows a teaser that " +
            "opens straight to the full screen.";

        private const string CardStarterHelp =
            "A ready-made set of blocks to start this point's card from, in one click. Each set writes ordinary blocks, each in a " +
            "chosen look, and no content: you then write the texts and pick the pictures and clips in the rows below, which say " +
            "under each block what it still needs before the card shows it. Blocks that read the point itself -- where it is on " +
            "the wall, the points nearby, the button that finds it on the wall -- show at once. Start from scratch is the card " +
            "with no blocks. On a point that already has blocks, the starter asks first and names how many it will replace. One " +
            "Ctrl+Z gives the point back exactly as it was. The button reads the set the blocks still follow (their kinds and " +
            "looks, in order), or Custom once you change them.";

        private const string CardContentVariantHelp =
            "The look of this block. Block Library default: the Default Variant of Detail Card > Block Library.";

        private const string CardContentOffNote =
            "The Detail Card is off for this wall (Detail Card > Card Container > Enable Detail Card): this content is kept but not shown.";

        private const string CardSceneTestGuide =
            "Not possible in Scene test: the card is screen-space UI Toolkit, so it draws only in Play Mode (or in Unity's UI Builder for " +
            "the bare layout); the Scene view has no preview of it to keep in sync. Use How to Playmode Test.";

        private const string CardDemoShowHelp =
            "Developer-only. Opens one point's card by itself in Play Mode, at the stop you pick, so a card can be checked without tapping a " +
            "marker: it opens when Play starts, and again whenever you change Demo Point or Demo Stop while Play runs. Off by default. It works " +
            "in the Editor and in development builds only; a release build ignores it. Before a build you want to see normally: untick it, " +
            "then Save All to JSON and Copy to StreamingAssets.";

        private const string CardDemoPoiHelp =
            "The point whose card the demo opens, named as the POI list names it. Empty: the demo opens nothing.";

        private const string CardDemoStopHelp =
            "How far the demo card opens: Peek (title only), Half or Full. Unlike Open At, the demo may open the full card, so a long card can " +
            "be read without dragging.";

        private const string CardDemoNoPointNote =
            "Pick a Demo Point: with none, Show demo card opens nothing.";

        private const string CardGalleryHelp =
            "Opens the card's isolated test scene, the gallery: every block kind, look and content state on a made-up point, with no AR and no " +
            "wall data. In Play Mode use the Left and Right arrow keys to step through the entries and Space to reopen one. Outside Play Mode " +
            "it opens the scene (it asks you to save the open scene first). Developer-only: the gallery is not part of any build.";

        private const string CardPlaymodeTestGuide =
            "SETUP\n" +
            "- Save All to JSON, then Copy to StreamingAssets (Play reads that copy).\n" +
            "- Open the wall scene, press Play. Card edits are live: change a text, add a block or pick another variant here and the open " +
            "card changes in place, keeping its height and its scroll. Ctrl+Z here brings the old card back.\n\n" +
            "DEMO CARD\n" +
            "- Tick Show demo card, pick a Demo Point and a Demo Stop, press Play: that point's card opens by itself at that stop.\n" +
            "- Change Demo Stop while Play runs: the card moves to it. Untick it: the card stays, nothing reopens.\n" +
            "- Open Gallery loads the isolated card scene: every block kind, look and content state, one entry at a time (Left / Right " +
            "arrow keys).\n\n" +
            "CARD CONTAINER\n" +
            "- Tap a marker: the card opens at Open At (Peek: the title and the category chip only).\n" +
            "- Drag the grabber or the title up: Half, never taller than Half Height Max; drag again: full.\n" +
            "- Full Height: at full, To The Top reaches the top of the screen; set Leave A Camera Strip and the open card drops to leave a " +
            "strip of the camera above it, at once. Drag the grabber down or press Back: the card lowers to Half either way.\n" +
            "- Close it three ways: the X; drag it down below the title; tap empty camera space (only while Tap Outside Closes is on).\n" +
            "- Tap another marker while it is open: the card keeps its height and shows the new point.\n" +
            "- Enable Detail Card off: a tap still selects the marker, no card opens.\n" +
            "- Languages: put another language first; the card shows that language (a missing text falls back to the FIRST language, then " +
            "to any language that has text).\n" +
            "- Language chip: with two or more Languages a round chip beside the X names the language a tap switches to; tap it: the " +
            "card shows that language in place, keeping its height and its scroll; tap again: back. Close the card and open another: the " +
            "pick stays. One language: no chip.\n" +
            "- Preview Language (Test, above): pick the other language, the open card switches at once; pick the first one again and " +
            "it is back to what a visitor gets.\n" +
            "- Sources At The End: with a Sources block in the middle of a point's Card Content, the open card shows it last; untick it and " +
            "the card shows it where Card Content puts it, at once.\n" +
            "- Peek Next Card: open a point with a horizontal Timeline or a Related carousel and scroll to it: a slice of the next card shows " +
            "at the right edge; swipe to the end: the last card is whole. Untick it: the strip shows whole cards only, at once.\n" +
            "- Placed Model Control: open a card with a Place In AR block and place its model: the card lowers to its title and a chip " +
            "above its top-right edge reads Placed by the wall with a Remove button. Raise the card: the chip follows it. Click Remove: " +
            "the model goes and so does the chip. With Keep Model On Switch on for that block, place the model and click another " +
            "point's marker: the chip names the first point and has no Remove; click the chip: the first point's card opens, with " +
            "Remove. Set Placed Model Control = None: no chip, live; the block's own button still reads Remove from room.\n\n" +
            "AUDIO\n" +
            "- Tap the play button of an Audio Guide: the sound starts. Drag its bar to move to any point, tap the speed chip to change the " +
            "speed, tap Captions to show the line of the moment. A Hero Chip under the title does the same from the Peek stop.\n" +
            "- Close the card while it plays: with Keep Audio Playing on, a small player stays at the bottom of the wall (tap its button to " +
            "pause, tap its title to show the card again); off, the sound stops with the card.\n" +
            "- Start another point's audio while one plays: Audio Overlap decides. Switch fades the first out and plays the new " +
            "one; Queue lets the first finish (the second block shows Up Next).\n" +
            "- Send the app to the background and back while it plays: it pauses, then goes on from the same place.\n\n" +
            "QUESTIONS AND FEEDBACK\n" +
            "- Answer a Knowledge Check: a right answer shows the confirmation and the explanation; a wrong one shows \"Actually...\", " +
            "the explanation and marks the right choice. Close the card and open it again: the answer is still there and cannot be changed.\n" +
            "- Show After Reading on: the question stays hidden until you have scrolled to the end of the card (or all of it fits on the screen).\n" +
            "- Give a Feedback block a thumb or stars: it shows the vote with a thank-you, once.\n" +
            "- Reset Saved Card State (above) forgets every saved answer, vote, revealed question and Contents tick of this wall on this " +
            "computer: close and reopen the card afterwards to answer again and to see every Contents row unticked.\n" +
            "- Test Runner: EditMode + PlayMode, zero failures.";

        private const string CardStateResetHelp =
            "The card remembers on this device what a visitor did: the answer to each Knowledge Check question, the vote of each " +
            "Feedback block, the questions that were revealed after reading, the language picked on the card and the blocks a " +
            "Contents block ticked as read. This clears all of it for this wall, on this computer only, so a question can be answered " +
            "again and every Contents row starts unticked; the notice says how many entries went and how many of them were ticks. " +
            "It never changes the config. Close and reopen a card that is open in Play Mode to see the cleared state.";

        // Why one question row of a Knowledge Check is not shown for the look it will be drawn in
        internal static string CardQuestionProblemText(int rowNumber, KnowledgeCheckRule.Problem problem, string variant)
        {
            string row = "Row " + rowNumber + " of Questions is not shown: ";
            bool pictures = variant == BuiltInBlocks.KnowledgeCheckImageChoice;
            switch (problem)
            {
                case KnowledgeCheckRule.Problem.NoQuestion: return row + "its Question is empty.";
                case KnowledgeCheckRule.Problem.NoExplanation:
                    return row + "its Explanation is empty (every question needs one: it is what the visitor reads after answering).";
                case KnowledgeCheckRule.Problem.TooFewOptions:
                    return pictures
                        ? row + "Image Choice needs at least two pictures inside the Media Folder (Picture 1 to Picture 4)."
                        : row + "it needs at least two options with words (Option 1 to Option 4).";
                case KnowledgeCheckRule.Problem.NoCorrect: return row + "no Right Option is picked.";
                case KnowledgeCheckRule.Problem.CorrectIsEmpty:
                    return row + "its Right Option is one this look does not show" + (pictures ? " (a slot with no picture)." : " (an option with no words).");
                default: return row + "it is incomplete.";
            }
        }

        private const string CardDeviceTestGuide =
            "SETUP\n" +
            "- USB or Wi-Fi: adb pair <ip>:<port> + code, then adb connect (or npx adb-qr-connect).\n" +
            "- Save All to JSON, Copy to StreamingAssets, Build And Run.\n" +
            "- Logs: adb logcat -c, then adb logcat -s Unity > __logcat.txt, and read the file.\n\n" +
            "CARD CONTAINER\n" +
            "- Swipe the card up and down with a real finger: it follows the finger, a quick flick goes one stop further.\n" +
            "- The X and the grabber are easy to reach with one thumb; the card clears the home indicator.\n" +
            "- Full Height To The Top: at full the card's top sits just under the status bar and the notch, nothing of it hidden; the " +
            "grabber still takes a thumb.\n" +
            "- Read the title and the chip outdoors in bright light.\n" +
            "- Placed Model Control: place a model at a real wall and lower the card to its title. Read the chip over the camera image " +
            "against a bright patch of the wall (a white tile, a window) and against a dark one: its words and its edge stay readable " +
            "on both, and Remove reaches with a thumb.\n\n" +
            "AUDIO\n" +
            "- Play an Audio Guide with Bluetooth earbuds on, then switch them off and on again while it plays: the narration must go on " +
            "from the same place. If it stays silent, tick Android Earbud Check and test again.\n" +
            "- Take a phone call or lock the phone while it plays: it pauses and goes on from the same place afterwards.";

        private const string BlockLibrarySceneTestGuide =
            "Not possible in Scene test: blocks only draw on the card in Play Mode. Use How to Playmode Test.";

        private const string BlockLibraryPlaymodeTestGuide =
            "SETUP\n" +
            "- Save All to JSON, then Copy to StreamingAssets; open the wall scene, press Play.\n\n" +
            "BLOCK LIBRARY\n" +
            "- Untick Enabled for a kind a point uses (Specific Marker > Card Content): that block is gone from every card.\n" +
            "- Pick another Default Variant: every block of that kind set to Block Library default takes it.\n" +
            "- Specific Marker > Card Content says under a row why that block would not show.";

        private const string BlockLibraryDeviceTestGuide =
            "Nothing device-specific: the library only decides which blocks draw. Check it on a device with the Card Container guide.";

        private const string CardTextsHelp =
            "The card's own words that no block holds: button names, small headings, hints. Each row is one text, named by " +
            "its framework wording; under it, one field per language of Card Container > Languages. Type your wall's wording " +
            "to replace the framework's; leave a field empty to keep the framework's. The (i) of a row says where the card " +
            "shows it. A wall app that ships its own block kinds may add words of its own: they are listed below the " +
            "framework's, under the app's name, and work the same way (your field first, then the app's wording, then the " +
            "framework's).";

        private const string CardTextsMissingNote =
            "The framework's card texts were not found in the project. Reimport the framework (the card still works, but its " +
            "buttons and small headings would have no words).";

        private const string CardTextsSceneTestGuide =
            "Not possible in Scene test: the card is screen-space UI and only draws in Play Mode. Use How to Playmode Test.";

        private const string CardTextsPlaymodeTestGuide =
            "SETUP\n" +
            "- Save All to JSON, then Copy to StreamingAssets; open the wall scene, press Play. Card Texts edits are live: the open card " +
            "changes as you type.\n\n" +
            "CARD TEXTS\n" +
            "- Type your own wording for Close in the first language; tap a marker; point at the round close button: its " +
            "name is your wording.\n" +
            "- Empty the field again: the framework's wording is back.\n" +
            "- Put another language first in Card Container > Languages: every card text is in that language.";

        private const string CardTextsDeviceTestGuide =
            "Nothing device-specific: the texts are the same on every device. Check them on a device with the Card Container guide.";

        private const string CardGlossaryHelp =
            "Words a visitor can tap in a card text to read what they mean. A card text links a word by writing it between " +
            "double brackets, [[keep]]; to show other words for the same entry write [[shown words|keep]]. Term: the word " +
            "written between the brackets (capital letters do not matter). Definition: one text per language of Card Container " +
            "> Languages. A linked word with no row here shows as plain text, and Card Content warns under its block.";

        private const string CardGlossaryDefinitionHelp =
            "What the visitor reads when they tap the word: one or two short sentences.";

        private const string CardGlossarySceneTestGuide =
            "Not possible in Scene test: the card is screen-space UI and only draws in Play Mode. Use How to Playmode Test.";

        private const string CardGlossaryPlaymodeTestGuide =
            "SETUP\n" +
            "- Add a term here, write [[the term]] in a Rich Text block of a point (Specific Marker > Card Content).\n" +
            "- Save All to JSON, then Copy to StreamingAssets; open the wall scene, press Play.\n\n" +
            "GLOSSARY\n" +
            "- Tap the point's marker, drag the card up to full: the word is underlined.\n" +
            "- Tap the word: its definition opens under the paragraph. Tap the word again (or the definition): it closes.\n" +
            "- Delete the term here, save, copy, Play again: the word is plain text and cannot be tapped.";

        private const string CardGlossaryDeviceTestGuide =
            "SETUP\n" +
            "- Save All to JSON, Copy to StreamingAssets, Build And Run.\n\n" +
            "GLOSSARY\n" +
            "- Tap a linked word with a real finger: the definition opens; a slow drag across the text scrolls the card instead.";

        // _3.1 step 13
        private const string CardDefaultMediaLibraryHelp =
            "This wall's own default media library, if it has one: a CardMediaLibrary asset (Create > TileStories > Card Media " +
            "Library) placed inside a Resources folder of the wall, written as the part after Resources/ (a framework default " +
            "suggestion: <WallName>/CardMediaLibrary). Every Asset field's 'Pick default...' offers this wall's own entries " +
            "first, then the Framework's below. Empty: only the Framework's defaults are offered.";

        private const string CardDefaultMediaTableHelp =
            "The Framework's own default media, shipped with every wall: generated pictures, two short audio clips and one " +
            "short video, made only by the framework's own scripts (no licence question). Any Asset field in Card Content can " +
            "pick one of these by its key through 'Pick default...' instead of a file of your own -- useful as a placeholder, " +
            "a poster, or a quick way to try a new wall before its own media is ready.";

        private static string CardDefaultMediaRowHelp(CardMediaLibrary.Entry entry) =>
            "Kind: " + entry.kind + ".\n\n" + (string.IsNullOrWhiteSpace(entry.note) ? "" : entry.note);

        private const string CardDefaultMediaSceneTestGuide =
            "Not possible in Scene test: the card is screen-space UI and only draws in Play Mode. Use How to Playmode Test.";

        private const string CardDefaultMediaPlaymodeTestGuide =
            "SETUP\n" +
            "- Open Specific Marker > Card Content on a point, open a block with a Picture / Audio / Video field.\n\n" +
            "DEFAULT MEDIA\n" +
            "- Click 'Pick default...' on the field: a picker lists this wall's own default library (if one is set here) then " +
            "the Framework's, each row a preview and its key.\n" +
            "- Pick a row: the field shows the key under it ('Default: <key>') and previews the picked asset. 'Clear default' " +
            "removes it.\n" +
            "- Save All to JSON, Copy to StreamingAssets, open the wall scene, press Play: the block shows the picked default.\n" +
            "- Rename or remove the entry in the library asset (or type an unknown key by hand in the saved config) and reopen " +
            "the row: a warning names the missing key.";

        private const string CardDefaultMediaDeviceTestGuide =
            "SETUP\n" +
            "- Save All to JSON, Copy to StreamingAssets, Build And Run.\n\n" +
            "DEFAULT MEDIA\n" +
            "- Open a point whose card uses a default picture, audio clip or video: it shows exactly as it did in Play Mode.";

        // A Color field holds text that is not a colour the card accepts
        internal static string CardColorInvalidText(string fieldLabel, string typed) =>
            fieldLabel + " '" + typed.Trim() + "' is not a colour: write it as #RRGGBB (for example #1F3F8F), or pick it. " +
            "Until then the card leaves this row out.";

        // A Url field holds text that is not a link the card opens (WebLinkRule)
        internal static string CardUrlInvalidText(string fieldLabel, string typed) =>
            fieldLabel + " '" + typed.Trim() + "' is not a web link the card opens: write the whole address, starting with https:// " +
            "(for example https://maps.example.org/place). Until then the card shows no button for it.";

        // A Time field holds text TimeCodeRule cannot read
        internal static string CardTimeInvalidText(string fieldLabel, string typed) =>
            fieldLabel + " '" + typed.Trim() + "' is not a time: write minutes:seconds (1:30), hours:minutes:seconds (1:02:03) or seconds (90). " +
            "Until then the card leaves this row out.";

        // A Compare Points block names its own point in Compare With
        internal const string CardCompareWithItselfNote =
            "Compare With is this point itself: the card shows the same condition twice. Pick another point.";

        // The card offers one action in more than one place (RepeatedActionRule): the action, how many times, and every offer by what the
        // Editor shows (the kind, its look, the button's own words), never a block key
        internal static string CardRepeatedActionText(RepeatedActionRule.Repeat repeat, string targetName = "")
        {
            var offers = new List<string>();
            foreach (var offer in repeat.Offers) offers.Add(CardOfferName(offer));
            // - an Open Block repeat is about ONE target (two buttons to different blocks are no repeat): say which
            string what = "\"" + CardActionName(repeat.Action) + "\"" + (targetName.Length > 0 ? " to " + targetName : "");
            return "This card offers " + what + " " + repeat.Offers.Count + " times: " + string.Join("; ", offers) +
                   ". Keep the one that suits the card and delete the others.";
        }

        // Why a BlockRef field's pick leads nowhere (BlockRefRule.Check), naming the block it points at as Card Content does
        internal static string CardBlockRefProblemText(string label, BlockRefRule.Problem problem, string targetName) => problem switch
        {
            BlockRefRule.Problem.Blank => label + ": no block is picked, so the card leaves this jump out. Pick the block it should open.",
            BlockRefRule.Problem.Itself => label + " points at this same block, so the card leaves this jump out. Pick another block.",
            BlockRefRule.Problem.Missing => label + " points at a block this card no longer has (shown as \"" + BlockRefMissingLabel +
                "\"), so the card leaves this jump out. Pick another block.",
            BlockRefRule.Problem.NotShown => label + " points at " + targetName + ", which the card does not show (its own row says why), so the " +
                "card leaves this jump out. Fix that block or pick another one.",
            BlockRefRule.Problem.NotInScroll => label + " points at " + targetName + ", which the card shows outside the part that scrolls (the " +
                "title, or a look pinned under the title or to the bottom), so the card leaves this jump out. Pick a block of the scrolling part.",
            BlockRefRule.Problem.WaitsForReading => label + " points at " + targetName + ", which waits for Show After Reading: the jump is left " +
                "out until the visitor has read the card to its end and opens it again.",
            _ => "",
        };

        // One offer as the developer finds it in Card Content: "Actions (sticky_cta, pinned to the footer) saying \"See it\""
        private static string CardOfferName(RepeatedActionRule.Offer offer)
        {
            string name = offer.Definition.DisplayName + " (" + offer.Variant + (offer.Pinned ? ", pinned to the footer" : "") + ")";
            return offer.Words.Length > 0 ? name + " saying \"" + offer.Words + "\"" : name;
        }

        // An action as the Actions block's Action row names it
        private static string CardActionName(string action)
        {
            var field = BuiltInBlocks.Actions.Field(BuiltInBlocks.ActionsItemsField)?.ItemFields?.FirstOrDefault(f => f.Key == BuiltInBlocks.ActionsActionField);
            int at = field?.Options == null ? -1 : field.Options.ToList().IndexOf(action);
            return at >= 0 && field.OptionLabels != null ? field.OptionLabels[at] : action;
        }

        // A Poll block holds more options with words than it shows
        internal static string CardPollExtraOptionsText(int hidden) =>
            "A poll shows at most " + PollRule.MaxOptions + " options: the last " + hidden + (hidden == 1 ? " option is" : " options are") + " not shown. Delete " +
            (hidden == 1 ? "it" : "them") + " or merge options.";

        // A Dialogue block has rows that will not show, listed by their row number in the Lines table
        internal static string CardDialogueEmptyRowsText(IReadOnlyList<int> rows) =>
            "Not shown: " + (rows.Count == 1 ? "line " : "lines ") + string.Join(", ", rows) + " (a row with no words in Line).";

        // A Dialogue block holds a Reply whose Choice has no words, so the visitor can never pick it: the row (its number in the Lines table), the
        // reply and the Choice to write. Choice n shows only once Choice n-1 has words, so when an earlier Choice is empty too the text names THAT
        // Choice first, a field the developer can see
        internal static string CardDialogueHiddenReplyText(DialogueRule.HiddenReply reply)
        {
            string head = "Line " + reply.Row + ": Reply " + reply.Slot + " has text but Choice " + reply.Slot + " is empty: ";
            return reply.FillSlot == reply.Slot
                ? head + "fill Choice " + reply.Slot + " to see it."
                : head + "fill Choice " + reply.FillSlot + " first (Choice " + reply.Slot + " shows once the choice before it has words), then Choice " +
                  reply.Slot + " to see it.";
        }

        // A block with Show After Reading on is not the last content block of the card
        internal const string CardShowAfterReadingMidCardNote =
            "Show After Reading is on, but this block is not the last one before Sources: it appears when the visitor reaches the end of the card, " +
            "so here it would appear above them, where nobody is looking, and push the blocks below it down. Move it to the end of the card " +
            "(only Sources may follow it), or turn Show After Reading off.";

        // An Actions block in the Sticky look holds more buttons than the one it shows
        internal static string CardStickyExtraButtonsText(int hidden) =>
            "Sticky shows only the first button: the other " + hidden + (hidden == 1 ? " row is" : " rows are") +
            " not shown. Pick Circles or Pill Row to show every button.";

        // A block text links a word the Glossary does not have
        internal static string CardGlossaryMissingText(IReadOnlyList<string> terms) =>
            "Not in the Glossary (Detail Card > Glossary), shown as plain text: " + string.Join(", ", terms) + ".";

        // Why a block of Card Content would not show (BlockStackBuilder's reason), in the Editor's words. `field` is the
        // field the reason names (MissingRequired, NoCompleteRow): the words follow its type.
        internal static string CardBlockSkipText(BlockStackBuilder.SkipReason reason, BlockFieldDefinition field, string notForThisPointNote = null) => reason switch
        {
            BlockStackBuilder.SkipReason.NotForThisPoint => "Not shown: " + (notForThisPointNote ?? "this kind has nothing to show for this point."),
            BlockStackBuilder.SkipReason.UnknownKind => "Not shown: no block kind of this name is registered.",
            BlockStackBuilder.SkipReason.KindDisabled => "Not shown: this kind is switched off in Detail Card > Block Library.",
            BlockStackBuilder.SkipReason.MissingRequired => "Not shown: " + CardEmptyFieldText(field) + ".",
            BlockStackBuilder.SkipReason.NoCompleteRow => "Not shown: " + CardNoCompleteRowText(field) + ".",
            BlockStackBuilder.SkipReason.InvalidMedia => "Not shown: " + CardMediaProblemText(field?.Label ?? "the picture", field?.Media ?? MediaKind.Image, MediaPathProblem.None) + ".",
            BlockStackBuilder.SkipReason.ExtraHeader => "Not shown: a card has one Header; the first one is used.",
            _ => "Not shown.",
        };

        private static string CardEmptyFieldText(BlockFieldDefinition field)
        {
            string label = field?.Label ?? "a required field";
            return field?.Type switch
            {
                BlockFieldType.LocalizedText or BlockFieldType.LocalizedLongText => label + " is empty in every language",
                BlockFieldType.Items => label + " has no rows",
                BlockFieldType.Choice or BlockFieldType.PoiRef or BlockFieldType.BlockRef => label + " is not picked",
                BlockFieldType.Color => label + " is not a colour written as #RRGGBB",
                BlockFieldType.Time => label + " is not a time written as 1:30",
                _ => label + " is empty",
            };
        }

        // "no row of Swatches is complete: each needs Name and Colour (a colour written as #RRGGBB)"
        private static string CardNoCompleteRowText(BlockFieldDefinition field)
        {
            var needed = new List<string>();
            bool colour = false, picture = false, time = false;
            foreach (var sub in field?.ItemFields ?? System.Array.Empty<BlockFieldDefinition>())
            {
                if (!sub.Required) continue;
                needed.Add(sub.Label);
                colour |= sub.Type == BlockFieldType.Color;
                picture |= sub.Type == BlockFieldType.Asset;
                time |= sub.Type == BlockFieldType.Time;
            }
            return "no row of " + (field?.Label ?? "the list") + " is complete: each needs " + string.Join(" and ", needed)
                   + (colour ? " (a colour written as #RRGGBB)" : "") + (picture ? " (a picture from the Media Folder)" : "")
                   + (time ? " (a time written as 1:30)" : "");
        }

        // What is wrong with a picture field, for the warning under it and the "Not shown" line. `problem` None = say
        // what the field takes (the builder's reason carries no detail).
        internal static string CardMediaProblemText(string label, MediaKind kind, MediaPathProblem problem)
        {
            string types = string.Join(" / ", MediaPathRule.ExtensionsOf(kind)).Replace(".", "").ToUpperInvariant();
            string noun = CardMediaNoun(kind);
            // - the acronym's first letter decides the article: "an MP3", "a PNG", "a VTT"
            string article = "AEFHILMNORSX".IndexOf(types.Length > 0 ? types[0] : ' ') >= 0 ? "an " : "a ";
            return problem switch
            {
                MediaPathProblem.OutsideFolder => label + " is outside the wall's Media Folder (Detail Card > Card Container): the app cannot load it. Move the file into that folder and pick it again",
                MediaPathProblem.WrongType => label + " is not " + (noun == "picture" ? "a picture" : article + noun) + " the card can use (" + types + ")",
                MediaPathProblem.Empty => label + " is empty",
                _ => label + " must be " + article + types + " " + noun + " inside the wall's Media Folder (Detail Card > Card Container)",
            };
        }

        // What the Editor calls a file of this media kind
        internal static string CardMediaNoun(MediaKind kind) => kind switch
        {
            MediaKind.Audio => "audio file",
            MediaKind.Captions => "captions file",
            MediaKind.Video => "video file",
            MediaKind.Model => "3D model",
            MediaKind.Panorama => "360 picture",
            _ => "picture",
        };

        // A header picture look that lacks what it needs (Picture; Split Then Now: both pictures)
        internal static string CardHeaderNeedsPictureText(string variant) => variant == BuiltInBlocks.HeaderVideoLoop
            ? "The " + variant + " look needs a Loop Clip (an MP4 or WEBM inside the Media Folder): until then the card shows the text-only look."
            : "The " + variant + " look needs " + (variant == BuiltInBlocks.HeaderSplitThenNow ? "Picture and Second Picture" : "Picture") +
              " (pictures inside the Media Folder): until then the card shows the text-only look.";

        // _3.3 P4.4b part 2: a hero title that wraps to 3 or more lines on a phone (HeroTitleFitRule, measured in the real display face)
        internal static string CardHeroTitleLinesText(string language, string title, int lines) =>
            "Title (" + language + ") \"" + title + "\" takes " + lines + " lines in the card's picture on a phone: its words push the picture up and out of view. "
            + "Shorten it to two lines (the Subtitle can carry the rest).";

        // A picture path that is fine by the rule but has no file behind it (deleted or renamed after it was picked)
        internal static string CardMediaMissingText(string label, string path, MediaKind kind = MediaKind.Image) => kind == MediaKind.Image
            ? label + ": no picture \"" + path + "\" in the Media Folder any more. The card shows its \"picture unavailable\" frame until another is picked."
            : label + ": no " + CardMediaNoun(kind) + " \"" + path + "\" in the Media Folder any more. The card shows it as unavailable until another is picked.";

        // _3.1 step 13: the picked default key no longer exists in either default media library (renamed, or the wall's
        // own library no longer has it and the Framework's never did)
        internal static string CardUnknownDefaultKeyText(string label, string key) =>
            label + ": the default key \"" + key + "\" is not in the wall's own default library nor the Framework's. The card shows it as unavailable until another is picked.";
    }
}
