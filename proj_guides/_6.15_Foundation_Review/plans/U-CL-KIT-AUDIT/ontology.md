# U-CL KIT-AUDIT · Ontology of the App tab (AT-261)
Every element and sub-element of the App-tab kit (token family, kit type, kind/variant, part, demo page) and every named part of the final mockups (`v12_mock.html?final=1`, `v11_mock.html`), one section each.
- Image 1 = the mockup crop, image 2 = the Unity crop; each is one row of the 4 looks: Premium light · Premium dark · Playful light · Playful dark. Grey box = «no mockup» or «not in Unity».
- Verdicts: **✓ igual** · **≠ corrigir** (what, which owner) · **apagar** (0 clients, no mockup) · 🔴 **Decisão:** (options; waits for the developer).
- Lists and images are made by script: `ontology_code.py` + `ontology_mock.py` → `ontology.json`; `crop_mock.py`, `crop_unity.py` (Unity prints with element rects: `DemoPagesGalleryTests.Prints_KitAudit`), `make_sheets.py`; `coverage.py` proves every element has a section, 2 images and a verdict.
- Sizes and spacing are not targets (AT-260). Token values: `parity_after.tsv` (every row equal, seen-equal `=s`, decided `=d` with its ID, `size`, `no-mock` or `retired` → kept token).

# surfaces+tokens

## type:TsBackdrop · TsBackdrop
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsBackdrop.cs:13` · clients: 15 · class
![mock](crops/sheets/type_TsBackdrop_mock.png) ![unity](crops/sheets/type_TsBackdrop_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsBackdrop/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsBackdrop.cs:15` · const = "ts-backdrop"
![mock](crops/sheets/type_TsBackdrop_mock.png) ![unity](crops/sheets/type_TsBackdrop_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsBackdrop/const:Start · Start
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsBackdrop.cs:16` · const = "start"
![mock](crops/sheets/type_TsBackdrop_mock.png) ![unity](crops/sheets/type_TsBackdrop_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsBackdrop/const:Figure · Figure
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsBackdrop.cs:16` · const = "figure"
![mock](crops/sheets/type_TsBackdrop_mock.png) ![unity](crops/sheets/type_TsBackdrop_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsBackdrop/const:Words · Words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsBackdrop.cs:16` · const = "words"
![mock](crops/sheets/type_TsBackdrop_mock.png) ![unity](crops/sheets/type_TsBackdrop_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsBackdrop/const:Panel · Panel
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsBackdrop.cs:16` · const = "panel"
![mock](crops/sheets/type_TsBackdrop_mock.png) ![unity](crops/sheets/type_TsBackdrop_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsBackdrop/const:FarClass · FarClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsBackdrop.cs:17` · const = Block + "__pic--far"
![mock](crops/sheets/type_TsBackdrop_mock.png) ![unity](crops/sheets/type_TsBackdrop_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsBackdrop/part:Veil · Veil
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsBackdrop.cs:25` · part
![mock](crops/sheets/type_TsBackdrop_mock.png) ![unity](crops/sheets/type_TsBackdrop_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsDialog · TsDialog
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsDialog.cs:10` · clients: 0 · class
![mock](crops/sheets/type_TsDialog_mock.png) ![unity](crops/sheets/type_TsDialog_unity.png)
Verdict: apagar — TsDialog family: 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only ComponentGalleryPages.cs:508 and ComponentKitViewTests), mock DOM v11/v12 has no dialog, no kept element needs it (A.2 unused type)

### type:TsDialog/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsDialog.cs:13` · const = "ts-dialog"
![mock](crops/sheets/type_TsDialog_mock.png) ![unity](crops/sheets/type_TsDialog_unity.png)
Verdict: apagar — TsDialog family: 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only ComponentGalleryPages.cs:508 and ComponentKitViewTests), mock DOM v11/v12 has no dialog, no kept element needs it (A.2 unused type)

### type:TsDialog/variant:Stacked · Stacked
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsDialog.cs:48` · variant
![mock](crops/sheets/type_TsDialog_mock.png) ![unity](crops/sheets/type_TsDialog_unity.png)
Verdict: apagar — TsDialog family: 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only ComponentGalleryPages.cs:508 and ComponentKitViewTests), mock DOM v11/v12 has no dialog, no kept element needs it (A.2 unused type)

## type:TsFade · TsFade
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsFade.cs:16` · clients: 3 · class
![mock](crops/sheets/type_TsFade_mock.png) ![unity](crops/sheets/type_TsFade_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsFade/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsFade.cs:19` · const = "ts-fade"
![mock](crops/sheets/type_TsFade_mock.png) ![unity](crops/sheets/type_TsFade_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsFade/const:StopsProperty · StopsProperty
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsFade.cs:20` · const = "--fade-stops"
![mock](crops/sheets/type_TsFade_mock.png) ![unity](crops/sheets/type_TsFade_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsFade/const:ColourProperty · ColourProperty
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsFade.cs:20` · const = "--fade-colour"
![mock](crops/sheets/type_TsFade_mock.png) ![unity](crops/sheets/type_TsFade_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsGlint · TsGlint
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsGlint.cs:8` · clients: 5 · class
![mock](crops/sheets/type_TsGlint_mock.png) ![unity](crops/sheets/type_TsGlint_unity.png)
Verdict: ✓ igual

### type:TsGlint/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsGlint.cs:11` · const = "ts-glint"
![mock](crops/sheets/type_TsGlint_mock.png) ![unity](crops/sheets/type_TsGlint_unity.png)
Verdict: ✓ igual

## type:TsGrabber · TsGrabber
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsGrabber.cs:11` · clients: 3 · class
![mock](crops/sheets/type_TsGrabber_mock.png) ![unity](crops/sheets/type_TsGrabber_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsGrabber/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsGrabber.cs:14` · const = "ts-grabber"
![mock](crops/sheets/type_TsGrabber_mock.png) ![unity](crops/sheets/type_TsGrabber_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsGrabber/part:Bar · Bar
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsGrabber.cs:31` · part
![mock](crops/sheets/type_TsGrabber_mock.png) ![unity](crops/sheets/type_TsGrabber_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsGrabber/variant:Tap · Tap
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsGrabber.cs:33` · variant
![mock](crops/sheets/type_TsGrabber_mock.png) ![unity](crops/sheets/type_TsGrabber_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsHills · TsHills
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHills.cs:9` · clients: 1 · class
![mock](crops/sheets/type_TsHills_mock.png) ![unity](crops/sheets/type_TsHills_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsHills/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHills.cs:11` · const = "ts-hills"
![mock](crops/sheets/type_TsHills_mock.png) ![unity](crops/sheets/type_TsHills_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsHills/const:HillClass · HillClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHills.cs:11` · const = "ts-hill"
![mock](crops/sheets/type_TsHills_mock.png) ![unity](crops/sheets/type_TsHills_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsHills/const:HillsToken · HillsToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHills.cs:12` · const = "--ts-hills"
![mock](crops/sheets/type_TsHills_mock.png) ![unity](crops/sheets/type_TsHills_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsHills/part:Back · Back
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHills.cs:14` · part
![mock](crops/sheets/type_TsHills_mock.png) ![unity](crops/sheets/type_TsHills_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsHills/part:Front · Front
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHills.cs:15` · part
![mock](crops/sheets/type_TsHills_mock.png) ![unity](crops/sheets/type_TsHills_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsLight · TsLight
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:20` · clients: 46 · class
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/const:GlassMaterialPath · GlassMaterialPath
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:22` · const = "TileStories/Ui/Light/SectionGlass"
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/const:SweepMaterialPath · SweepMaterialPath
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:23` · const = "TileStories/Ui/Light/RimSweep"
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/const:SweepArcToken · SweepArcToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:25` · const = "--ts-rim-sweep-arc"
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/const:RimBandToken · RimBandToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:27` · const = "--ts-rim-band"
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/variant:Clock · Clock
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:102` · variant
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/const:LiveLight1 · LiveLight1
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:237` · const = "--ts-live-light-1"
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/const:LiveLight2 · LiveLight2
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:237` · const = "--ts-live-light-2"
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/const:LiveLight3 · LiveLight3
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:237` · const = "--ts-live-light-3"
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/const:CometToken · CometToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:239` · const = "--ts-wall-mark"
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/const:CometWidthToken · CometWidthToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:239` · const = "--ts-live-comet-width"
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/const:CometReachToken · CometReachToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:239` · const = "--ts-live-comet-reach"
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/const:LiveClass · LiveClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:240` · const = "ts-live"
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/const:LightsClass · LightsClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:240` · const = "ts-live__lights"
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/const:RimClass · RimClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:240` · const = "ts-live__rim"
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/const:StarClass · StarClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:240` · const = "ts-live__star"
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/const:StarInkToken · StarInkToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:244` · const = "--ts-live-star"
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/variant:Reduced · Reduced
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:247` · variant
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/variant:Saving · Saving
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:248` · variant
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/part:LiveLayer.Lights · LiveLayer.Lights
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:269` · part
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/part:LiveLayer.Rim · LiveLayer.Rim
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:270` · part
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/part:LiveLayer.Star · LiveLayer.Star
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:271` · part
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/variant:LiveLayer.Mood · LiveLayer.Mood
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:272` · variant
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/variant:LiveLayer.Level · LiveLayer.Level
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:273` · variant
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/variant:LiveLayer.ShowAt · LiveLayer.ShowAt
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:274` · variant
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

### type:TsLight/variant:LiveLayer.Paused · LiveLayer.Paused
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLight.cs:276` · variant
![mock](crops/sheets/type_TsLight_mock.png) ![unity](crops/sheets/type_TsLight_unity.png)
Verdict: ✓ igual

## type:TsLiveGround · TsLiveGround
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLiveGround.cs:10` · clients: 2 · class
![mock](crops/sheets/type_TsLiveGround_mock.png) ![unity](crops/sheets/type_TsLiveGround_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsLiveGround/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLiveGround.cs:12` · const = "ts-live-ground"
![mock](crops/sheets/type_TsLiveGround_mock.png) ![unity](crops/sheets/type_TsLiveGround_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsLiveGround/const:BlobClass · BlobClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLiveGround.cs:12` · const = Block + "__blob"
![mock](crops/sheets/type_TsLiveGround_mock.png) ![unity](crops/sheets/type_TsLiveGround_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsLiveGround/const:FrostClass · FrostClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Light/TsLiveGround.cs:12` · const = Block + "__frost"
![mock](crops/sheets/type_TsLiveGround_mock.png) ![unity](crops/sheets/type_TsLiveGround_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsLoader · TsLoader
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsLoader.cs:9` · clients: 0 · class
![mock](crops/sheets/type_TsLoader_mock.png) ![unity](crops/sheets/type_TsLoader_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: internal base of TsTiles/TsSkeleton; plan C2 beat helper

### type:TsLoader/const:BeatToken · BeatToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsLoader.cs:11` · const = "--ts-duration-slower"
![mock](crops/sheets/type_TsLoader_mock.png) ![unity](crops/sheets/type_TsLoader_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsMark · TsMark
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsMark.cs:6` · clients: 3 · class
![mock](crops/sheets/type_TsMark_mock.png) ![unity](crops/sheets/type_TsMark_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMark/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsMark.cs:9` · const = "ts-mark"
![mock](crops/sheets/type_TsMark_mock.png) ![unity](crops/sheets/type_TsMark_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMark/part:Text · Text
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsMark.cs:22` · part
![mock](crops/sheets/type_TsMark_mock.png) ![unity](crops/sheets/type_TsMark_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsMaterial · TsMaterial
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsMaterial.cs:11` · clients: 7 · class
![mock](crops/sheets/type_TsMaterial_mock.png) ![unity](crops/sheets/type_TsMaterial_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMaterial/const:Kinds · Kinds
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsMaterial.cs:13` · const = { "balloon", "frame" }
![mock](crops/sheets/type_TsMaterial_mock.png) ![unity](crops/sheets/type_TsMaterial_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMaterial/const:Prefix · Prefix
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsMaterial.cs:14` · const = "ts-mat-"
![mock](crops/sheets/type_TsMaterial_mock.png) ![unity](crops/sheets/type_TsMaterial_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMaterial/const:TapeClass · TapeClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsMaterial.cs:18` · const = "ts-mat-tape"
![mock](crops/sheets/type_TsMaterial_mock.png) ![unity](crops/sheets/type_TsMaterial_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsPanel · TsPanel
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanel.cs:14` · clients: 33 · class
![mock](crops/sheets/type_TsPanel_mock.png) ![unity](crops/sheets/type_TsPanel_unity.png)
Verdict: ✓ igual

### type:TsPanel/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanel.cs:17` · const = "ts-panel"
![mock](crops/sheets/type_TsPanel_mock.png) ![unity](crops/sheets/type_TsPanel_unity.png)
Verdict: ✓ igual

### type:TsPanel/const:Kinds · Kinds
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanel.cs:18` · const = TsSurface.Kinds
![mock](crops/sheets/type_TsPanel_mock.png) ![unity](crops/sheets/type_TsPanel_unity.png)
Verdict: ✓ igual

### type:TsPanel/const:Sizes · Sizes
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanel.cs:19` · const = { "s", "m", "l" }
![mock](crops/sheets/type_TsPanel_mock.png) ![unity](crops/sheets/type_TsPanel_unity.png)
Verdict: ✓ igual

### type:TsPanel/variant:Kind · Kind
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanel.cs:33` · variant
![mock](crops/sheets/type_TsPanel_mock.png) ![unity](crops/sheets/type_TsPanel_unity.png)
Verdict: ✓ igual

### type:TsPanel/variant:Size · Size
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanel.cs:36` · variant
![mock](crops/sheets/type_TsPanel_mock.png) ![unity](crops/sheets/type_TsPanel_unity.png)
Verdict: ✓ igual

### type:TsPanel/variant:Cta · Cta
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanel.cs:44` · variant
![mock](crops/sheets/type_TsPanel_mock.png) ![unity](crops/sheets/type_TsPanel_unity.png)
Verdict: ✓ igual

### type:TsPanel/variant:Live · Live
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanel.cs:70` · variant
![mock](crops/sheets/type_TsPanel_mock.png) ![unity](crops/sheets/type_TsPanel_unity.png)
Verdict: ✓ igual

### type:TsPanel/part:LiveLayer · LiveLayer
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanel.cs:82` · part
![mock](crops/sheets/type_TsPanel_mock.png) ![unity](crops/sheets/type_TsPanel_unity.png)
Verdict: ✓ igual

### type:TsPanel/part:Head · Head
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanel.cs:95` · part
![mock](crops/sheets/type_TsPanel_mock.png) ![unity](crops/sheets/type_TsPanel_unity.png)
Verdict: ✓ igual

## type:TsParts · TsParts
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/TsParts.cs:10` · clients: 2 · class
![mock](crops/sheets/type_TsParts_mock.png) ![unity](crops/sheets/type_TsParts_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsParts/const:FrameClass · FrameClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/TsParts.cs:12` · const = "ts-frame"
![mock](crops/sheets/type_TsParts_mock.png) ![unity](crops/sheets/type_TsParts_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsParts/const:RingClass · RingClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/TsParts.cs:13` · const = "ts-ring"
![mock](crops/sheets/type_TsParts_mock.png) ![unity](crops/sheets/type_TsParts_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsParts/const:PressedClass · PressedClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/TsParts.cs:14` · const = "ts--pressed"
![mock](crops/sheets/type_TsParts_mock.png) ![unity](crops/sheets/type_TsParts_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsParts/const:FocusClass · FocusClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/TsParts.cs:15` · const = "ts--focus"
![mock](crops/sheets/type_TsParts_mock.png) ![unity](crops/sheets/type_TsParts_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsParts/const:KeyFocusClass · KeyFocusClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/TsParts.cs:15` · const = "ts--key-focus"
![mock](crops/sheets/type_TsParts_mock.png) ![unity](crops/sheets/type_TsParts_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsParts/const:ContractNames · ContractNames
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/TsParts.cs:22` · const = { "--hand", "--vol", "--wave-rest", "--icon-stroke", "--fade-", "--masked-motif", "--stamp-tilt", "--type-caps", "--chevron-", "--itembar-", "--timeline-", "--demo-arc-", "--panelbar-", "--navbar-hi-grow", "--loader-beat", }
![mock](crops/sheets/type_TsParts_mock.png) ![unity](crops/sheets/type_TsParts_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsRing · TsRing
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/TsRing.cs:11` · clients: 1 · class
![mock](crops/sheets/type_TsRing_mock.png) ![unity](crops/sheets/type_TsRing_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsRoughFrame · TsRoughFrame
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsRoughFrame.cs:9` · clients: 6 · class
![mock](crops/sheets/type_TsRoughFrame_mock.png) ![unity](crops/sheets/type_TsRoughFrame_unity.png)
Verdict: ✓ igual

### type:TsRoughFrame/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsRoughFrame.cs:12` · const = "ts-rough-frame"
![mock](crops/sheets/type_TsRoughFrame_mock.png) ![unity](crops/sheets/type_TsRoughFrame_unity.png)
Verdict: ✓ igual

### type:TsRoughFrame/const:Sides · Sides
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsRoughFrame.cs:13` · const = { "bottom", "top", "left", "right" }
![mock](crops/sheets/type_TsRoughFrame_mock.png) ![unity](crops/sheets/type_TsRoughFrame_unity.png)
Verdict: ✓ igual

### type:TsRoughFrame/part:Comet · Comet
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsRoughFrame.cs:60` · part
![mock](crops/sheets/type_TsRoughFrame_mock.png) ![unity](crops/sheets/type_TsRoughFrame_unity.png)
Verdict: ✓ igual

### type:TsRoughFrame/variant:CometAt · CometAt
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsRoughFrame.cs:61` · variant
![mock](crops/sheets/type_TsRoughFrame_mock.png) ![unity](crops/sheets/type_TsRoughFrame_unity.png)
Verdict: ✓ igual

### type:TsRoughFrame/variant:Seed · Seed
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsRoughFrame.cs:72` · variant
![mock](crops/sheets/type_TsRoughFrame_mock.png) ![unity](crops/sheets/type_TsRoughFrame_unity.png)
Verdict: ✓ igual

### type:TsRoughFrame/variant:FaceOverride · FaceOverride
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsRoughFrame.cs:73` · variant
![mock](crops/sheets/type_TsRoughFrame_mock.png) ![unity](crops/sheets/type_TsRoughFrame_unity.png)
Verdict: ✓ igual

### type:TsRoughFrame/variant:TailAt · TailAt
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsRoughFrame.cs:75` · variant
![mock](crops/sheets/type_TsRoughFrame_mock.png) ![unity](crops/sheets/type_TsRoughFrame_unity.png)
Verdict: ✓ igual

### type:TsRoughFrame/variant:Tail · Tail
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsRoughFrame.cs:76` · variant
![mock](crops/sheets/type_TsRoughFrame_mock.png) ![unity](crops/sheets/type_TsRoughFrame_unity.png)
Verdict: ✓ igual

### type:TsRoughFrame/variant:TailSide · TailSide
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsRoughFrame.cs:77` · variant
![mock](crops/sheets/type_TsRoughFrame_mock.png) ![unity](crops/sheets/type_TsRoughFrame_unity.png)
Verdict: ✓ igual

### type:TsRoughFrame/const:SeedSkip · SeedSkip
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsRoughFrame.cs:221` · const = "ts-seed-skip"
![mock](crops/sheets/type_TsRoughFrame_mock.png) ![unity](crops/sheets/type_TsRoughFrame_unity.png)
Verdict: ✓ igual

### type:TsRoughFrame/const:CtaLineToken · CtaLineToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsRoughFrame.cs:237` · const = "--ts-cta-line"
![mock](crops/sheets/type_TsRoughFrame_mock.png) ![unity](crops/sheets/type_TsRoughFrame_unity.png)
Verdict: ✓ igual

## type:TsScreen · TsScreen
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScreen.cs:16` · clients: 12 · class
![mock](crops/sheets/type_TsScreen_mock.png) ![unity](crops/sheets/type_TsScreen_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsScreen/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScreen.cs:19` · const = "ts-screen"
![mock](crops/sheets/type_TsScreen_mock.png) ![unity](crops/sheets/type_TsScreen_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsScreen/const:PageForm · PageForm
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScreen.cs:20` · const = "page"
![mock](crops/sheets/type_TsScreen_mock.png) ![unity](crops/sheets/type_TsScreen_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsScreen/const:PaperForm · PaperForm
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScreen.cs:20` · const = "paper"
![mock](crops/sheets/type_TsScreen_mock.png) ![unity](crops/sheets/type_TsScreen_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsScreen/const:SheetForm · SheetForm
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScreen.cs:20` · const = "sheet"
![mock](crops/sheets/type_TsScreen_mock.png) ![unity](crops/sheets/type_TsScreen_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsScreen/const:OverForm · OverForm
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScreen.cs:20` · const = "over"
![mock](crops/sheets/type_TsScreen_mock.png) ![unity](crops/sheets/type_TsScreen_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsScreen/const:Forms · Forms
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScreen.cs:21` · const = { PageForm, PaperForm, SheetForm, OverForm }
![mock](crops/sheets/type_TsScreen_mock.png) ![unity](crops/sheets/type_TsScreen_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsScreen/const:GroundToken · GroundToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScreen.cs:22` · const = "--ts-page-ground"
![mock](crops/sheets/type_TsScreen_mock.png) ![unity](crops/sheets/type_TsScreen_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsScreen/variant:ScreenForm · ScreenForm
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScreen.cs:52` · variant
![mock](crops/sheets/type_TsScreen_mock.png) ![unity](crops/sheets/type_TsScreen_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsScreen/variant:Backdrop · Backdrop
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScreen.cs:55` · variant
![mock](crops/sheets/type_TsScreen_mock.png) ![unity](crops/sheets/type_TsScreen_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsScreen/part:Safe · Safe
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScreen.cs:67` · part
![mock](crops/sheets/type_TsScreen_mock.png) ![unity](crops/sheets/type_TsScreen_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsScreen/part:PageHead · PageHead
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScreen.cs:81` · part
![mock](crops/sheets/type_TsScreen_mock.png) ![unity](crops/sheets/type_TsScreen_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsScreen/part:PageBody · PageBody
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScreen.cs:82` · part
![mock](crops/sheets/type_TsScreen_mock.png) ![unity](crops/sheets/type_TsScreen_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsScreen/part:PageFoot · PageFoot
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScreen.cs:83` · part
![mock](crops/sheets/type_TsScreen_mock.png) ![unity](crops/sheets/type_TsScreen_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsScreen/variant:Dock · Dock
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScreen.cs:86` · variant
![mock](crops/sheets/type_TsScreen_mock.png) ![unity](crops/sheets/type_TsScreen_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsScreen/variant:DockAboveFoot · DockAboveFoot
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScreen.cs:99` · variant
![mock](crops/sheets/type_TsScreen_mock.png) ![unity](crops/sheets/type_TsScreen_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsScroll · TsScroll
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScroll.cs:16` · clients: 9 · class
![mock](crops/sheets/type_TsScroll_mock.png) ![unity](crops/sheets/type_TsScroll_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsScroll/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScroll.cs:19` · const = "ts-scroll"
![mock](crops/sheets/type_TsScroll_mock.png) ![unity](crops/sheets/type_TsScroll_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsScroll/const:CentreClass · CentreClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScroll.cs:20` · const = Block + "--centre"
![mock](crops/sheets/type_TsScroll_mock.png) ![unity](crops/sheets/type_TsScroll_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsScroll/const:FadeStripToken · FadeStripToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScroll.cs:21` · const = "--ts-fade-strip"
![mock](crops/sheets/type_TsScroll_mock.png) ![unity](crops/sheets/type_TsScroll_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsScroll/enum:Mask · Mask
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScroll.cs:22` · enum (Off, Cut, Edges)
![mock](crops/sheets/type_TsScroll_mock.png) ![unity](crops/sheets/type_TsScroll_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsScroll/variant:FillPage · FillPage
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsScroll.cs:42` · variant
![mock](crops/sheets/type_TsScroll_mock.png) ![unity](crops/sheets/type_TsScroll_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsSheet · TsSheet
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSheet.cs:21` · clients: 13 · class
![mock](crops/sheets/type_TsSheet_mock.png) ![unity](crops/sheets/type_TsSheet_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsSheet/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSheet.cs:24` · const = "ts-sheet"
![mock](crops/sheets/type_TsSheet_mock.png) ![unity](crops/sheets/type_TsSheet_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsSheet/const:Stops · Stops
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSheet.cs:25` · const = { "peek", "half", "full" }
![mock](crops/sheets/type_TsSheet_mock.png) ![unity](crops/sheets/type_TsSheet_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsSheet/const:DockClass · DockClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSheet.cs:26` · const = Block + "--dock"
![mock](crops/sheets/type_TsSheet_mock.png) ![unity](crops/sheets/type_TsSheet_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsSheet/const:DraggingClass · DraggingClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSheet.cs:26` · const = Block + "--dragging"
![mock](crops/sheets/type_TsSheet_mock.png) ![unity](crops/sheets/type_TsSheet_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsSheet/const:RowClass · RowClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSheet.cs:27` · const = Block + "__row"
![mock](crops/sheets/type_TsSheet_mock.png) ![unity](crops/sheets/type_TsSheet_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsSheet/const:RowOnClass · RowOnClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSheet.cs:27` · const = Block + "__row-layer--on"
![mock](crops/sheets/type_TsSheet_mock.png) ![unity](crops/sheets/type_TsSheet_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsSheet/const:EdgeClass · EdgeClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSheet.cs:27` · const = Block + "__edge"
![mock](crops/sheets/type_TsSheet_mock.png) ![unity](crops/sheets/type_TsSheet_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsSheet/const:NoRowClass · NoRowClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSheet.cs:28` · const = Block + "--no-row"
![mock](crops/sheets/type_TsSheet_mock.png) ![unity](crops/sheets/type_TsSheet_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsSheet/const:GapClass · GapClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSheet.cs:28` · const = Block + "__gap"
![mock](crops/sheets/type_TsSheet_mock.png) ![unity](crops/sheets/type_TsSheet_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsSheet/variant:Head · Head
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSheet.cs:173` · variant
![mock](crops/sheets/type_TsSheet_mock.png) ![unity](crops/sheets/type_TsSheet_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsSheet/variant:Progress · Progress
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSheet.cs:194` · variant
![mock](crops/sheets/type_TsSheet_mock.png) ![unity](crops/sheets/type_TsSheet_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsSheet/variant:BlockKey · BlockKey
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSheet.cs:206` · variant
![mock](crops/sheets/type_TsSheet_mock.png) ![unity](crops/sheets/type_TsSheet_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsSheet/variant:BlockCm · BlockCm
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSheet.cs:217` · variant
![mock](crops/sheets/type_TsSheet_mock.png) ![unity](crops/sheets/type_TsSheet_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsSpinner · TsSpinner
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsSpinner.cs:10` · clients: 0 · class
![mock](crops/sheets/type_TsSpinner_mock.png) ![unity](crops/sheets/type_TsSpinner_unity.png)
Verdict: 🔴 Decisão: TsSpinner has 0 clients but TsField.cs:32 holds one (loading state). A) delete it with TsField State loading (plan A.2 unused variants; recommended) B) keep as the one loader for TsField loading

### type:TsSpinner/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsSpinner.cs:13` · const = "ts-spinner"
![mock](crops/sheets/type_TsSpinner_mock.png) ![unity](crops/sheets/type_TsSpinner_unity.png)
Verdict: 🔴 Decisão: TsSpinner has 0 clients but TsField.cs:32 holds one (loading state). A) delete it with TsField State loading (plan A.2 unused variants; recommended) B) keep as the one loader for TsField loading

### type:TsSpinner/const:TurnClass · TurnClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsSpinner.cs:14` · const = Block + "--turn"
![mock](crops/sheets/type_TsSpinner_mock.png) ![unity](crops/sheets/type_TsSpinner_unity.png)
Verdict: 🔴 Decisão: TsSpinner has 0 clients but TsField.cs:32 holds one (loading state). A) delete it with TsField State loading (plan A.2 unused variants; recommended) B) keep as the one loader for TsField loading

## type:TsSurface · TsSurface
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSurface.cs:10` · clients: 25 · class
![mock](crops/sheets/type_TsSurface_mock.png) ![unity](crops/sheets/type_TsSurface_unity.png)
Verdict: ✓ igual

### type:TsSurface/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSurface.cs:12` · const = "ts-surface"
![mock](crops/sheets/type_TsSurface_mock.png) ![unity](crops/sheets/type_TsSurface_unity.png)
Verdict: ✓ igual

### type:TsSurface/const:Kinds · Kinds
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSurface.cs:13` · const = { "glass", "solid", "ink", "raised", "stage", "plate", "card", "nested" }
![mock](crops/sheets/type_TsSurface_mock.png) ![unity](crops/sheets/type_TsSurface_unity.png)
Verdict: ✓ igual

### type:TsSurface/const:Sizes · Sizes
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSurface.cs:14` · const = { "s", "m", "l" }
![mock](crops/sheets/type_TsSurface_mock.png) ![unity](crops/sheets/type_TsSurface_unity.png)
Verdict: ✓ igual

### type:TsSurface/const:HandClass · HandClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSurface.cs:15` · const = Block + "--hand"
![mock](crops/sheets/type_TsSurface_mock.png) ![unity](crops/sheets/type_TsSurface_unity.png)
Verdict: ✓ igual

### type:TsSurface/const:OpenTopClass · OpenTopClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSurface.cs:15` · const = Block + "--open-top"
![mock](crops/sheets/type_TsSurface_mock.png) ![unity](crops/sheets/type_TsSurface_unity.png)
Verdict: ✓ igual

### type:TsSurface/const:OverContentClass · OverContentClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSurface.cs:16` · const = "ts-over-content"
![mock](crops/sheets/type_TsSurface_mock.png) ![unity](crops/sheets/type_TsSurface_unity.png)
Verdict: ✓ igual

### type:TsSurface/const:OverWorldClass · OverWorldClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSurface.cs:17` · const = "ts-over-world"
![mock](crops/sheets/type_TsSurface_mock.png) ![unity](crops/sheets/type_TsSurface_unity.png)
Verdict: ✓ igual

### type:TsSurface/const:StripClass · StripClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSurface.cs:18` · const = Block + "--strip"
![mock](crops/sheets/type_TsSurface_mock.png) ![unity](crops/sheets/type_TsSurface_unity.png)
Verdict: ✓ igual

### type:TsSurface/const:StripTopClass · StripTopClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSurface.cs:18` · const = Block + "--strip-top"
![mock](crops/sheets/type_TsSurface_mock.png) ![unity](crops/sheets/type_TsSurface_unity.png)
Verdict: ✓ igual

### type:TsSurface/const:RuleClass · RuleClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsSurface.cs:18` · const = Block + "__rule"
![mock](crops/sheets/type_TsSurface_mock.png) ![unity](crops/sheets/type_TsSurface_unity.png)
Verdict: ✓ igual

## type:TsText · TsText
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs:21` · clients: 131 · class
![mock](crops/sheets/type_TsText_mock.png) ![unity](crops/sheets/type_TsText_unity.png)
Verdict: ✓ igual

### type:TsText/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs:24` · const = "ts-type"
![mock](crops/sheets/type_TsText_mock.png) ![unity](crops/sheets/type_TsText_unity.png)
Verdict: ✓ igual

### type:TsText/const:Roles · Roles
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs:25` · const = { "display-xl", "display", "title", "heading", "body", "open", "label", "lead", "chip", "caption", "small", "tab", "eyebrow", "stat", "ornament", "key" }
![mock](crops/sheets/type_TsText_mock.png) ![unity](crops/sheets/type_TsText_unity.png)
Verdict: ✓ igual

### type:TsText/const:Weights · Weights
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs:26` · const = { "role", "bold", "regular" }
![mock](crops/sheets/type_TsText_mock.png) ![unity](crops/sheets/type_TsText_unity.png)
Verdict: ✓ igual

### type:TsText/const:Aligns · Aligns
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs:27` · const = { "", "start", "center", "end" }
![mock](crops/sheets/type_TsText_mock.png) ![unity](crops/sheets/type_TsText_unity.png)
Verdict: ✓ igual

### type:TsText/const:Ons · Ons
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs:28` · const = { "", "scrim", "picture" }
![mock](crops/sheets/type_TsText_mock.png) ![unity](crops/sheets/type_TsText_unity.png)
Verdict: ✓ igual

### type:TsText/const:CapsClass · CapsClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs:30` · const = Block + "--caps"
![mock](crops/sheets/type_TsText_mock.png) ![unity](crops/sheets/type_TsText_unity.png)
Verdict: ✓ igual

### type:TsText/const:FlushClass · FlushClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs:31` · const = Block + "--flush"
![mock](crops/sheets/type_TsText_mock.png) ![unity](crops/sheets/type_TsText_unity.png)
Verdict: ✓ igual

### type:TsText/const:LeadRuleClass · LeadRuleClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs:32` · const = Block + "--lead-rule"
![mock](crops/sheets/type_TsText_mock.png) ![unity](crops/sheets/type_TsText_unity.png)
Verdict: ✓ igual

### type:TsText/const:WallDotToken · WallDotToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs:34` · const = "--ts-wall-mark"
![mock](crops/sheets/type_TsText_mock.png) ![unity](crops/sheets/type_TsText_unity.png)
Verdict: ✓ igual

### type:TsText/const:GoldClass · GoldClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs:45` · const = Block + "--gold"
![mock](crops/sheets/type_TsText_mock.png) ![unity](crops/sheets/type_TsText_unity.png)
Verdict: ✓ igual

### type:TsText/variant:Words · Words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs:111` · variant
![mock](crops/sheets/type_TsText_mock.png) ![unity](crops/sheets/type_TsText_unity.png)
Verdict: ✓ igual

### type:TsText/variant:Role · Role
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs:118` · variant
![mock](crops/sheets/type_TsText_mock.png) ![unity](crops/sheets/type_TsText_unity.png)
Verdict: ✓ igual

### type:TsText/variant:Weight · Weight
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs:128` · variant
![mock](crops/sheets/type_TsText_mock.png) ![unity](crops/sheets/type_TsText_unity.png)
Verdict: ✓ igual

### type:TsText/variant:Align · Align
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs:143` · variant
![mock](crops/sheets/type_TsText_mock.png) ![unity](crops/sheets/type_TsText_unity.png)
Verdict: ✓ igual

### type:TsText/variant:On · On
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs:151` · variant
![mock](crops/sheets/type_TsText_mock.png) ![unity](crops/sheets/type_TsText_unity.png)
Verdict: ✓ igual

### type:TsText/const:RuleLengthToken · RuleLengthToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs:161` · const = "--ts-space-5"
![mock](crops/sheets/type_TsText_mock.png) ![unity](crops/sheets/type_TsText_unity.png)
Verdict: ✓ igual

### type:TsText/const:RuleWidthToken · RuleWidthToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs:161` · const = "--ts-chosen-border"
![mock](crops/sheets/type_TsText_mock.png) ![unity](crops/sheets/type_TsText_unity.png)
Verdict: ✓ igual

### type:TsText/const:RuleInkToken · RuleInkToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs:161` · const = "--ts-accent"
![mock](crops/sheets/type_TsText_mock.png) ![unity](crops/sheets/type_TsText_unity.png)
Verdict: ✓ igual

### type:TsText/variant:LeadRule · LeadRule
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs:163` · variant
![mock](crops/sheets/type_TsText_mock.png) ![unity](crops/sheets/type_TsText_unity.png)
Verdict: ✓ igual

### type:TsText/variant:WallDot · WallDot
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs:194` · variant
![mock](crops/sheets/type_TsText_mock.png) ![unity](crops/sheets/type_TsText_unity.png)
Verdict: ✓ igual

### type:TsText/variant:text · text
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsText.cs:219` · variant
![mock](crops/sheets/type_TsText_mock.png) ![unity](crops/sheets/type_TsText_unity.png)
Verdict: ✓ igual

## type:TsTextPanel · TsTextPanel
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsTextPanel.cs:8` · clients: 0 · class
![mock](crops/sheets/type_TsTextPanel_mock.png) ![unity](crops/sheets/type_TsTextPanel_unity.png)
Verdict: ✓ igual
Nota: keep-list K1 (item text panel, V12 cycle 3)

### type:TsTextPanel/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsTextPanel.cs:10` · const = "ts-textpanel"
![mock](crops/sheets/type_TsTextPanel_mock.png) ![unity](crops/sheets/type_TsTextPanel_unity.png)
Verdict: ✓ igual
Nota: keep-list K1 (item text panel, V12 cycle 3)

### type:TsTextPanel/part:Grabber · Grabber
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsTextPanel.cs:26` · part
![mock](crops/sheets/type_TsTextPanel_mock.png) ![unity](crops/sheets/type_TsTextPanel_unity.png)
Verdict: ✓ igual
Nota: keep-list K1 (item text panel, V12 cycle 3)

### type:TsTextPanel/part:Eyebrow · Eyebrow
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsTextPanel.cs:27` · part
![mock](crops/sheets/type_TsTextPanel_mock.png) ![unity](crops/sheets/type_TsTextPanel_unity.png)
Verdict: ✓ igual
Nota: keep-list K1 (item text panel, V12 cycle 3)

### type:TsTextPanel/part:Title · Title
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsTextPanel.cs:28` · part
![mock](crops/sheets/type_TsTextPanel_mock.png) ![unity](crops/sheets/type_TsTextPanel_unity.png)
Verdict: ✓ igual
Nota: keep-list K1 (item text panel, V12 cycle 3)

### type:TsTextPanel/part:Body · Body
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsTextPanel.cs:29` · part
![mock](crops/sheets/type_TsTextPanel_mock.png) ![unity](crops/sheets/type_TsTextPanel_unity.png)
Verdict: ✓ igual
Nota: keep-list K1 (item text panel, V12 cycle 3)

### type:TsTextPanel/part:Chevron · Chevron
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsTextPanel.cs:30` · part
![mock](crops/sheets/type_TsTextPanel_mock.png) ![unity](crops/sheets/type_TsTextPanel_unity.png)
Verdict: ✓ igual
Nota: keep-list K1 (item text panel, V12 cycle 3)

## type:TsVeil · TsVeil
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsVeil.cs:11` · clients: 2 · class
![mock](crops/sheets/type_TsVeil_mock.png) ![unity](crops/sheets/type_TsVeil_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsVeil/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsVeil.cs:14` · const = "ts-veil"
![mock](crops/sheets/type_TsVeil_mock.png) ![unity](crops/sheets/type_TsVeil_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsVeil/const:Forms · Forms
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsVeil.cs:15` · const = { "glass", "scrim" }
![mock](crops/sheets/type_TsVeil_mock.png) ![unity](crops/sheets/type_TsVeil_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsVeil/variant:Form · Form
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsVeil.cs:27` · variant
![mock](crops/sheets/type_TsVeil_mock.png) ![unity](crops/sheets/type_TsVeil_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsVolume · TsVolume
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsVolume.cs:9` · clients: 5 · class
![mock](crops/sheets/type_TsVolume_mock.png) ![unity](crops/sheets/type_TsVolume_unity.png)
Verdict: ✓ igual

### type:TsVolume/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsVolume.cs:12` · const = "ts-volume"
![mock](crops/sheets/type_TsVolume_mock.png) ![unity](crops/sheets/type_TsVolume_unity.png)
Verdict: ✓ igual

### type:TsVolume/const:Chosen · Chosen
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsVolume.cs:13` · const = "chosen"
![mock](crops/sheets/type_TsVolume_mock.png) ![unity](crops/sheets/type_TsVolume_unity.png)
Verdict: ✓ igual

## uss:ts-backdrop · ts-backdrop
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:252` · clients: 2
![mock](crops/sheets/uss_ts-backdrop_mock.png) ![unity](crops/sheets/uss_ts-backdrop_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-backdrop--figure · ts-backdrop--figure
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:263` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-backdrop--figure_mock.png) ![unity](crops/sheets/uss_ts-backdrop--figure_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-backdrop--words · ts-backdrop--words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:263` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-backdrop--words_mock.png) ![unity](crops/sheets/uss_ts-backdrop--words_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-backdrop__pic · ts-backdrop__pic
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:253` · clients: 0 · part
![mock](crops/sheets/uss_ts-backdrop__pic_mock.png) ![unity](crops/sheets/uss_ts-backdrop__pic_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-backdrop__pic--far · ts-backdrop__pic--far
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:258` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-backdrop__pic--far_mock.png) ![unity](crops/sheets/uss_ts-backdrop__pic--far_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-backdrop__veil · ts-backdrop__veil
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:259` · clients: 0 · part
![mock](crops/sheets/uss_ts-backdrop__veil_mock.png) ![unity](crops/sheets/uss_ts-backdrop__veil_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-celebrate · ts-celebrate
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Components.uss:38` · clients: 0
![mock](crops/sheets/uss_ts-celebrate_mock.png) ![unity](crops/sheets/uss_ts-celebrate_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-celebrate__chip · ts-celebrate__chip
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Components.uss:39` · clients: 0 · part
![mock](crops/sheets/uss_ts-celebrate__chip_mock.png) ![unity](crops/sheets/uss_ts-celebrate__chip_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-celebrate__stamp · ts-celebrate__stamp
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Components.uss:40` · clients: 0 · part
![mock](crops/sheets/uss_ts-celebrate__stamp_mock.png) ![unity](crops/sheets/uss_ts-celebrate__stamp_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-dialog · ts-dialog
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:200` · clients: 0
![mock](crops/sheets/uss_ts-dialog_mock.png) ![unity](crops/sheets/uss_ts-dialog_unity.png)
Verdict: apagar — TsDialog family: 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only ComponentGalleryPages.cs:508 and ComponentKitViewTests), mock DOM v11/v12 has no dialog, no kept element needs it (A.2 unused type)

### uss:ts-dialog--stacked · ts-dialog--stacked
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:210` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-dialog--stacked_mock.png) ![unity](crops/sheets/uss_ts-dialog--stacked_unity.png)
Verdict: apagar — TsDialog family: 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only ComponentGalleryPages.cs:508 and ComponentKitViewTests), mock DOM v11/v12 has no dialog, no kept element needs it (A.2 unused type)

### uss:ts-dialog__actions · ts-dialog__actions
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:208` · clients: 0 · part
![mock](crops/sheets/uss_ts-dialog__actions_mock.png) ![unity](crops/sheets/uss_ts-dialog__actions_unity.png)
Verdict: apagar — TsDialog family: 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only ComponentGalleryPages.cs:508 and ComponentKitViewTests), mock DOM v11/v12 has no dialog, no kept element needs it (A.2 unused type)

### uss:ts-dialog__body · ts-dialog__body
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:207` · clients: 0 · part
![mock](crops/sheets/uss_ts-dialog__body_mock.png) ![unity](crops/sheets/uss_ts-dialog__body_unity.png)
Verdict: apagar — TsDialog family: 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only ComponentGalleryPages.cs:508 and ComponentKitViewTests), mock DOM v11/v12 has no dialog, no kept element needs it (A.2 unused type)

### uss:ts-dialog__scrim · ts-dialog__scrim
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:199` · clients: 0 · part
![mock](crops/sheets/uss_ts-dialog__scrim_mock.png) ![unity](crops/sheets/uss_ts-dialog__scrim_unity.png)
Verdict: apagar — TsDialog family: 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only ComponentGalleryPages.cs:508 and ComponentKitViewTests), mock DOM v11/v12 has no dialog, no kept element needs it (A.2 unused type)

### uss:ts-dialog__title · ts-dialog__title
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:206` · clients: 0 · part
![mock](crops/sheets/uss_ts-dialog__title_mock.png) ![unity](crops/sheets/uss_ts-dialog__title_unity.png)
Verdict: apagar — TsDialog family: 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only ComponentGalleryPages.cs:508 and ComponentKitViewTests), mock DOM v11/v12 has no dialog, no kept element needs it (A.2 unused type)

## uss:ts-fade · ts-fade
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:249` · clients: 3
![mock](crops/sheets/uss_ts-fade_mock.png) ![unity](crops/sheets/uss_ts-fade_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-fmt-phone-l · ts-fmt-phone-l
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:266` · clients: 35
![mock](crops/sheets/uss_ts-fmt-phone-l_mock.png) ![unity](crops/sheets/uss_ts-fmt-phone-l_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-fmt-tablet-l · ts-fmt-tablet-l
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:275` · clients: 19
![mock](crops/sheets/uss_ts-fmt-tablet-l_mock.png) ![unity](crops/sheets/uss_ts-fmt-tablet-l_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-fmt-tablet-p · ts-fmt-tablet-p
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:278` · clients: 5
![mock](crops/sheets/uss_ts-fmt-tablet-p_mock.png) ![unity](crops/sheets/uss_ts-fmt-tablet-p_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-frame · ts-frame
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Balloon/Balloon.uss:11` · clients: 4
![mock](crops/sheets/uss_ts-frame_mock.png) ![unity](crops/sheets/uss_ts-frame_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-glass-vol · ts-glass-vol
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:318` · clients: 2
![mock](crops/sheets/uss_ts-glass-vol_mock.png) ![unity](crops/sheets/uss_ts-glass-vol_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-glint · ts-glint
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:364` · clients: 0
![mock](crops/sheets/uss_ts-glint_mock.png) ![unity](crops/sheets/uss_ts-glint_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-grabber · ts-grabber
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:140` · clients: 1
![mock](crops/sheets/uss_ts-grabber_mock.png) ![unity](crops/sheets/uss_ts-grabber_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-grabber__bar · ts-grabber__bar
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:141` · clients: 0 · part
![mock](crops/sheets/uss_ts-grabber__bar_mock.png) ![unity](crops/sheets/uss_ts-grabber__bar_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-hill · ts-hill
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:215` · clients: 2
![mock](crops/sheets/uss_ts-hill_mock.png) ![unity](crops/sheets/uss_ts-hill_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-hill--back · ts-hill--back
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:223` · clients: 1 · modifier
![mock](crops/sheets/uss_ts-hill--back_mock.png) ![unity](crops/sheets/uss_ts-hill--back_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-hills · ts-hills
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:214` · clients: 5
![mock](crops/sheets/uss_ts-hills_mock.png) ![unity](crops/sheets/uss_ts-hills_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-live-ground · ts-live-ground
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:103` · clients: 0
![mock](crops/sheets/uss_ts-live-ground_mock.png) ![unity](crops/sheets/uss_ts-live-ground_unity.png)
Verdict: ✓ igual

### uss:ts-live-ground__frost · ts-live-ground__frost
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:104` · clients: 0 · part
![mock](crops/sheets/uss_ts-live-ground__frost_mock.png) ![unity](crops/sheets/uss_ts-live-ground__frost_unity.png)
Verdict: ✓ igual

## uss:ts-mark · ts-mark
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:155` · clients: 0
![mock](crops/sheets/uss_ts-mark_mock.png) ![unity](crops/sheets/uss_ts-mark_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-mark__words · ts-mark__words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:158` · clients: 0 · part
![mock](crops/sheets/uss_ts-mark__words_mock.png) ![unity](crops/sheets/uss_ts-mark__words_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-mat-frame · ts-mat-frame
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Materials.uss:13` · clients: 0
![mock](crops/sheets/uss_ts-mat-frame_mock.png) ![unity](crops/sheets/uss_ts-mat-frame_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-mat-tape · ts-mat-tape
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Materials.uss:41` · clients: 0
![mock](crops/sheets/uss_ts-mat-tape_mock.png) ![unity](crops/sheets/uss_ts-mat-tape_unity.png)
Verdict: ✓ igual

## uss:ts-mode-light · ts-mode-light
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:232` · clients: 3
![mock](crops/sheets/uss_ts-mode-light_mock.png) ![unity](crops/sheets/uss_ts-mode-light_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-over-content · ts-over-content
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:284` · clients: 0
![mock](crops/sheets/uss_ts-over-content_mock.png) ![unity](crops/sheets/uss_ts-over-content_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-panel · ts-panel
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:25` · clients: 3
![mock](crops/sheets/uss_ts-panel_mock.png) ![unity](crops/sheets/uss_ts-panel_unity.png)
Verdict: ✓ igual

### uss:ts-panel--head · ts-panel--head
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:73` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-panel--head_mock.png) ![unity](crops/sheets/uss_ts-panel--head_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-panel--nested · ts-panel--nested
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:25` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-panel--nested_mock.png) ![unity](crops/sheets/uss_ts-panel--nested_unity.png)
Verdict: apagar — duplicate of surface kind «nested» (kept, used by TsChoice); TsPanel.Nested 0 clients, only 4 demo uses; mock nested face is drawn by the kind

### uss:ts-panel--raised · ts-panel--raised
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:68` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-panel--raised_mock.png) ![unity](crops/sheets/uss_ts-panel--raised_unity.png)
Verdict: ✓ igual
Nota: = the mock .well.deep (well face =d); rename to well is structure (A.2)

### uss:ts-panel--size-l · ts-panel--size-l
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:67` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-panel--size-l_mock.png) ![unity](crops/sheets/uss_ts-panel--size-l_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-panel--size-s · ts-panel--size-s
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:66` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-panel--size-s_mock.png) ![unity](crops/sheets/uss_ts-panel--size-s_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-panel__head · ts-panel__head
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:74` · clients: 1 · part
![mock](crops/sheets/uss_ts-panel__head_mock.png) ![unity](crops/sheets/uss_ts-panel__head_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-screen · ts-screen
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:259` · clients: 1
![mock](crops/sheets/uss_ts-screen_mock.png) ![unity](crops/sheets/uss_ts-screen_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-screen--page · ts-screen--page
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:260` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-screen--page_mock.png) ![unity](crops/sheets/uss_ts-screen--page_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-screen--paper · ts-screen--paper
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:261` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-screen--paper_mock.png) ![unity](crops/sheets/uss_ts-screen--paper_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-screen__body · ts-screen__body
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:264` · clients: 0 · part
![mock](crops/sheets/uss_ts-screen__body_mock.png) ![unity](crops/sheets/uss_ts-screen__body_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-screen__foot · ts-screen__foot
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:263` · clients: 0 · part
![mock](crops/sheets/uss_ts-screen__foot_mock.png) ![unity](crops/sheets/uss_ts-screen__foot_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-screen__head · ts-screen__head
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:263` · clients: 0 · part
![mock](crops/sheets/uss_ts-screen__head_mock.png) ![unity](crops/sheets/uss_ts-screen__head_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-screen__safe · ts-screen__safe
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:262` · clients: 0 · part
![mock](crops/sheets/uss_ts-screen__safe_mock.png) ![unity](crops/sheets/uss_ts-screen__safe_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-scroll · ts-scroll
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:269` · clients: 2
![mock](crops/sheets/uss_ts-scroll_mock.png) ![unity](crops/sheets/uss_ts-scroll_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-scroll--centre · ts-scroll--centre
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:269` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-scroll--centre_mock.png) ![unity](crops/sheets/uss_ts-scroll--centre_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-sheet · ts-sheet
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:88` · clients: 2
![mock](crops/sheets/uss_ts-sheet_mock.png) ![unity](crops/sheets/uss_ts-sheet_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-sheet--dock · ts-sheet--dock
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:231` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-sheet--dock_mock.png) ![unity](crops/sheets/uss_ts-sheet--dock_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-sheet--dragging · ts-sheet--dragging
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:232` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-sheet--dragging_mock.png) ![unity](crops/sheets/uss_ts-sheet--dragging_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-sheet--fit · ts-sheet--fit
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:133` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-sheet--fit_mock.png) ![unity](crops/sheets/uss_ts-sheet--fit_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-sheet--full · ts-sheet--full
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:131` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-sheet--full_mock.png) ![unity](crops/sheets/uss_ts-sheet--full_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-sheet--grabber-off · ts-sheet--grabber-off
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:136` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-sheet--grabber-off_mock.png) ![unity](crops/sheets/uss_ts-sheet--grabber-off_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-sheet--half · ts-sheet--half
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:130` · clients: 2 · modifier
![mock](crops/sheets/uss_ts-sheet--half_mock.png) ![unity](crops/sheets/uss_ts-sheet--half_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-sheet--head-off · ts-sheet--head-off
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:138` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-sheet--head-off_mock.png) ![unity](crops/sheets/uss_ts-sheet--head-off_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-sheet--no-row · ts-sheet--no-row
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:238` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-sheet--no-row_mock.png) ![unity](crops/sheets/uss_ts-sheet--no-row_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-sheet--peek · ts-sheet--peek
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:132` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-sheet--peek_mock.png) ![unity](crops/sheets/uss_ts-sheet--peek_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-sheet--side · ts-sheet--side
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:135` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-sheet--side_mock.png) ![unity](crops/sheets/uss_ts-sheet--side_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-sheet--stacked · ts-sheet--stacked
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:129` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-sheet--stacked_mock.png) ![unity](crops/sheets/uss_ts-sheet--stacked_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-sheet__body · ts-sheet__body
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:132` · clients: 0 · part
![mock](crops/sheets/uss_ts-sheet__body_mock.png) ![unity](crops/sheets/uss_ts-sheet__body_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-sheet__dim · ts-sheet__dim
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:110` · clients: 0 · part
![mock](crops/sheets/uss_ts-sheet__dim_mock.png) ![unity](crops/sheets/uss_ts-sheet__dim_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-sheet__dim--on · ts-sheet__dim--on
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:111` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-sheet__dim--on_mock.png) ![unity](crops/sheets/uss_ts-sheet__dim--on_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-sheet__edge · ts-sheet__edge
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:245` · clients: 0 · part
![mock](crops/sheets/uss_ts-sheet__edge_mock.png) ![unity](crops/sheets/uss_ts-sheet__edge_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-sheet__gap · ts-sheet__gap
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:237` · clients: 0 · part
![mock](crops/sheets/uss_ts-sheet__gap_mock.png) ![unity](crops/sheets/uss_ts-sheet__gap_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-sheet__grab · ts-sheet__grab
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:137` · clients: 1 · part
![mock](crops/sheets/uss_ts-sheet__grab_mock.png) ![unity](crops/sheets/uss_ts-sheet__grab_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-sheet__head · ts-sheet__head
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:138` · clients: 0 · part
![mock](crops/sheets/uss_ts-sheet__head_mock.png) ![unity](crops/sheets/uss_ts-sheet__head_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-sheet__layer · ts-sheet__layer
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:109` · clients: 0 · part
![mock](crops/sheets/uss_ts-sheet__layer_mock.png) ![unity](crops/sheets/uss_ts-sheet__layer_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-sheet__row · ts-sheet__row
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:239` · clients: 0 · part
![mock](crops/sheets/uss_ts-sheet__row_mock.png) ![unity](crops/sheets/uss_ts-sheet__row_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-sheet__row-layer · ts-sheet__row-layer
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:254` · clients: 0 · part
![mock](crops/sheets/uss_ts-sheet__row-layer_mock.png) ![unity](crops/sheets/uss_ts-sheet__row-layer_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-sheet__row-layer--on · ts-sheet__row-layer--on
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:243` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-sheet__row-layer--on_mock.png) ![unity](crops/sheets/uss_ts-sheet__row-layer--on_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-spinner · ts-spinner
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:110` · clients: 0
![mock](crops/sheets/uss_ts-spinner_mock.png) ![unity](crops/sheets/uss_ts-spinner_unity.png)
Verdict: 🔴 Decisão: TsSpinner has 0 clients but TsField.cs:32 holds one (loading state). A) delete it with TsField State loading (plan A.2 unused variants; recommended) B) keep as the one loader for TsField loading

### uss:ts-spinner--turn · ts-spinner--turn
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:123` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-spinner--turn_mock.png) ![unity](crops/sheets/uss_ts-spinner--turn_unity.png)
Verdict: 🔴 Decisão: TsSpinner has 0 clients but TsField.cs:32 holds one (loading state). A) delete it with TsField State loading (plan A.2 unused variants; recommended) B) keep as the one loader for TsField loading

## uss:ts-style-glass · ts-style-glass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:59` · clients: 3
![mock](crops/sheets/uss_ts-style-glass_mock.png) ![unity](crops/sheets/uss_ts-style-glass_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-surface · ts-surface
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss:79` · clients: 2
![mock](crops/sheets/uss_ts-surface_mock.png) ![unity](crops/sheets/uss_ts-surface_unity.png)
Verdict: ✓ igual

### uss:ts-surface--card · ts-surface--card
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:28` · clients: 1 · modifier
![mock](crops/sheets/uss_ts-surface--card_mock.png) ![unity](crops/sheets/uss_ts-surface--card_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-surface--glass · ts-surface--glass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:18` · clients: 2 · modifier
![mock](crops/sheets/uss_ts-surface--glass_mock.png) ![unity](crops/sheets/uss_ts-surface--glass_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-surface--hand · ts-surface--hand
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:44` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-surface--hand_mock.png) ![unity](crops/sheets/uss_ts-surface--hand_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-surface--ink · ts-surface--ink
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:22` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-surface--ink_mock.png) ![unity](crops/sheets/uss_ts-surface--ink_unity.png)
Verdict: 🔴 Decisão: surface kind «ink» has 0 clients (only ComponentGalleryPages.cs:181 demo), no mock draws it by name. A) delete (recommended: no client, no mock) B) keep as the dark hero face on pictures

### uss:ts-surface--nested · ts-surface--nested
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:30` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-surface--nested_mock.png) ![unity](crops/sheets/uss_ts-surface--nested_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-surface--off · ts-surface--off
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:41` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-surface--off_mock.png) ![unity](crops/sheets/uss_ts-surface--off_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-surface--open-top · ts-surface--open-top
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:32` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-surface--open-top_mock.png) ![unity](crops/sheets/uss_ts-surface--open-top_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-surface--plate · ts-surface--plate
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:21` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-surface--plate_mock.png) ![unity](crops/sheets/uss_ts-surface--plate_unity.png)
Verdict: apagar — plate = panel (AT-222): Surfaces.uss:21 same face as glass-panel; 0 clients, only demo pages (ComponentGalleryDemoPages.cs:156, V11Page.cs:35) which re-point to glass; no mock draws a «plate» kind

### uss:ts-surface--raised · ts-surface--raised
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:26` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-surface--raised_mock.png) ![unity](crops/sheets/uss_ts-surface--raised_unity.png)
Verdict: ✓ igual
Nota: = the mock .well.deep (well face =d); rename to well is structure (A.2)

### uss:ts-surface--size-l · ts-surface--size-l
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:17` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-surface--size-l_mock.png) ![unity](crops/sheets/uss_ts-surface--size-l_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-surface--size-s · ts-surface--size-s
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:16` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-surface--size-s_mock.png) ![unity](crops/sheets/uss_ts-surface--size-s_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-surface--solid · ts-surface--solid
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:88` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-surface--solid_mock.png) ![unity](crops/sheets/uss_ts-surface--solid_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-surface--stage · ts-surface--stage
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:19` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-surface--stage_mock.png) ![unity](crops/sheets/uss_ts-surface--stage_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-surface--strip · ts-surface--strip
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:35` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-surface--strip_mock.png) ![unity](crops/sheets/uss_ts-surface--strip_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-surface--strip-top · ts-surface--strip-top
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:37` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-surface--strip-top_mock.png) ![unity](crops/sheets/uss_ts-surface--strip-top_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-surface__rule · ts-surface__rule
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:38` · clients: 0 · part
![mock](crops/sheets/uss_ts-surface__rule_mock.png) ![unity](crops/sheets/uss_ts-surface__rule_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-textpanel · ts-textpanel
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:288` · clients: 0
![mock](crops/sheets/uss_ts-textpanel_mock.png) ![unity](crops/sheets/uss_ts-textpanel_unity.png)
Verdict: ✓ igual
Nota: keep-list K1 (item text panel, V12 cycle 3)

### uss:ts-textpanel__body · ts-textpanel__body
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:293` · clients: 0 · part
![mock](crops/sheets/uss_ts-textpanel__body_mock.png) ![unity](crops/sheets/uss_ts-textpanel__body_unity.png)
Verdict: ✓ igual
Nota: keep-list K1 (item text panel, V12 cycle 3)

### uss:ts-textpanel__chevron · ts-textpanel__chevron
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:290` · clients: 0 · part
![mock](crops/sheets/uss_ts-textpanel__chevron_mock.png) ![unity](crops/sheets/uss_ts-textpanel__chevron_unity.png)
Verdict: ✓ igual
Nota: keep-list K1 (item text panel, V12 cycle 3)

### uss:ts-textpanel__eyebrow · ts-textpanel__eyebrow
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:291` · clients: 0 · part
![mock](crops/sheets/uss_ts-textpanel__eyebrow_mock.png) ![unity](crops/sheets/uss_ts-textpanel__eyebrow_unity.png)
Verdict: ✓ igual
Nota: keep-list K1 (item text panel, V12 cycle 3)

### uss:ts-textpanel__grabber · ts-textpanel__grabber
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:289` · clients: 0 · part
![mock](crops/sheets/uss_ts-textpanel__grabber_mock.png) ![unity](crops/sheets/uss_ts-textpanel__grabber_unity.png)
Verdict: ✓ igual
Nota: keep-list K1 (item text panel, V12 cycle 3)

### uss:ts-textpanel__title · ts-textpanel__title
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:291` · clients: 0 · part
![mock](crops/sheets/uss_ts-textpanel__title_mock.png) ![unity](crops/sheets/uss_ts-textpanel__title_unity.png)
Verdict: ✓ igual
Nota: keep-list K1 (item text panel, V12 cycle 3)

## uss:ts-touch-tape · ts-touch-tape
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Materials.uss:53` · clients: 0
![mock](crops/sheets/uss_ts-touch-tape_mock.png) ![unity](crops/sheets/uss_ts-touch-tape_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-type · ts-type
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:49` · clients: 13
![mock](crops/sheets/uss_ts-type_mock.png) ![unity](crops/sheets/uss_ts-type_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--align-center · ts-type--align-center
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:41` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--align-center_mock.png) ![unity](crops/sheets/uss_ts-type--align-center_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--align-end · ts-type--align-end
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:42` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--align-end_mock.png) ![unity](crops/sheets/uss_ts-type--align-end_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--align-start · ts-type--align-start
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:40` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--align-start_mock.png) ![unity](crops/sheets/uss_ts-type--align-start_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--body · ts-type--body
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:13` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--body_mock.png) ![unity](crops/sheets/uss_ts-type--body_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--caps · ts-type--caps
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:56` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--caps_mock.png) ![unity](crops/sheets/uss_ts-type--caps_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--caption · ts-type--caption
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:24` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--caption_mock.png) ![unity](crops/sheets/uss_ts-type--caption_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--chip · ts-type--chip
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:18` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--chip_mock.png) ![unity](crops/sheets/uss_ts-type--chip_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--display · ts-type--display
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:10` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--display_mock.png) ![unity](crops/sheets/uss_ts-type--display_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--display-xl · ts-type--display-xl
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:9` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--display-xl_mock.png) ![unity](crops/sheets/uss_ts-type--display-xl_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--ellipsis · ts-type--ellipsis
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:36` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--ellipsis_mock.png) ![unity](crops/sheets/uss_ts-type--ellipsis_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--eyebrow · ts-type--eyebrow
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:24` · clients: 4 · modifier
![mock](crops/sheets/uss_ts-type--eyebrow_mock.png) ![unity](crops/sheets/uss_ts-type--eyebrow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--flush · ts-type--flush
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:8` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--flush_mock.png) ![unity](crops/sheets/uss_ts-type--flush_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--gold · ts-type--gold
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:54` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--gold_mock.png) ![unity](crops/sheets/uss_ts-type--gold_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--heading · ts-type--heading
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:12` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--heading_mock.png) ![unity](crops/sheets/uss_ts-type--heading_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--italic · ts-type--italic
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:34` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--italic_mock.png) ![unity](crops/sheets/uss_ts-type--italic_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--key · ts-type--key
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:26` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--key_mock.png) ![unity](crops/sheets/uss_ts-type--key_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--label · ts-type--label
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:15` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--label_mock.png) ![unity](crops/sheets/uss_ts-type--label_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--lead · ts-type--lead
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:17` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--lead_mock.png) ![unity](crops/sheets/uss_ts-type--lead_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--lead-rule · ts-type--lead-rule
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:39` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--lead-rule_mock.png) ![unity](crops/sheets/uss_ts-type--lead-rule_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--on-picture · ts-type--on-picture
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:45` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--on-picture_mock.png) ![unity](crops/sheets/uss_ts-type--on-picture_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--on-scrim · ts-type--on-scrim
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:43` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--on-scrim_mock.png) ![unity](crops/sheets/uss_ts-type--on-scrim_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--open · ts-type--open
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:14` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--open_mock.png) ![unity](crops/sheets/uss_ts-type--open_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--ornament · ts-type--ornament
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:29` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--ornament_mock.png) ![unity](crops/sheets/uss_ts-type--ornament_unity.png)
Verdict: 🔴 Decisão: role has 0 client uses and no mock draws it, but ScreenFormatRule.cs:122 lists «stat» in the Editor format table. A) delete the role and its size token (recommended) B) keep until the Editor table drops it

### uss:ts-type--small · ts-type--small
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:22` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--small_mock.png) ![unity](crops/sheets/uss_ts-type--small_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--stat · ts-type--stat
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:28` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--stat_mock.png) ![unity](crops/sheets/uss_ts-type--stat_unity.png)
Verdict: 🔴 Decisão: role has 0 client uses and no mock draws it, but ScreenFormatRule.cs:122 lists «stat» in the Editor format table. A) delete the role and its size token (recommended) B) keep until the Editor table drops it

### uss:ts-type--tab · ts-type--tab
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:24` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--tab_mock.png) ![unity](crops/sheets/uss_ts-type--tab_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--title · ts-type--title
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:11` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--title_mock.png) ![unity](crops/sheets/uss_ts-type--title_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--weight-bold · ts-type--weight-bold
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:32` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--weight-bold_mock.png) ![unity](crops/sheets/uss_ts-type--weight-bold_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-type--weight-regular · ts-type--weight-regular
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:33` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-type--weight-regular_mock.png) ![unity](crops/sheets/uss_ts-type--weight-regular_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-veil · ts-veil
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:195` · clients: 1
![mock](crops/sheets/uss_ts-veil_mock.png) ![unity](crops/sheets/uss_ts-veil_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-veil--scrim · ts-veil--scrim
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:196` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-veil--scrim_mock.png) ![unity](crops/sheets/uss_ts-veil--scrim_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-volume · ts-volume
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:318` · clients: 2
![mock](crops/sheets/uss_ts-volume_mock.png) ![unity](crops/sheets/uss_ts-volume_unity.png)
Verdict: ✓ igual

## tok:--ts-accent-* · --ts-accent-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1235` · clients: 108 · 5 names, e.g. --ts-accent, --ts-accent-text, --ts-accent-shine
![mock](crops/sheets/tok_--ts-accent-_mock.png) ![unity](crops/sheets/tok_--ts-accent-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-action-* · --ts-action-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1408` · clients: 0 · 1 names, e.g. --ts-action-button
![mock](crops/sheets/tok_--ts-action-_mock.png) ![unity](crops/sheets/tok_--ts-action-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-alpha-* · --ts-alpha-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:757` · clients: 2 · 1 names, e.g. --ts-alpha-faint
![mock](crops/sheets/tok_--ts-alpha-_mock.png) ![unity](crops/sheets/tok_--ts-alpha-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-app-* · --ts-app-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1392` · clients: 0 · 3 names, e.g. --ts-app-glass, --ts-app-glass-edge, --ts-app-glass-blur
![mock](crops/sheets/tok_--ts-app-_mock.png) ![unity](crops/sheets/tok_--ts-app-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row; app-glass retired AT-261 → glass-bar

## tok:--ts-arch-* · --ts-arch-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:742` · clients: 0 · 1 names, e.g. --ts-arch-rise
![mock](crops/sheets/tok_--ts-arch-_mock.png) ![unity](crops/sheets/tok_--ts-arch-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-audio-* · --ts-audio-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:2576` · clients: 16 · 1 names, e.g. --ts-audio-glyph
![mock](crops/sheets/tok_--ts-audio-_mock.png) ![unity](crops/sheets/tok_--ts-audio-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-aurora-* · --ts-aurora-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1416` · clients: 0 · 2 names, e.g. --ts-aurora-light, --ts-aurora-light-2
![mock](crops/sheets/tok_--ts-aurora-_mock.png) ![unity](crops/sheets/tok_--ts-aurora-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: 0 uses outside Theme (grep Assets); Editor row / Lab-parity token, not dead

## tok:--ts-backdrop-* · --ts-backdrop-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:856` · clients: 0 · 1 names, e.g. --ts-backdrop-far-scale
![mock](crops/sheets/tok_--ts-backdrop-_mock.png) ![unity](crops/sheets/tok_--ts-backdrop-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-bar-* · --ts-bar-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1201` · clients: 15 · 2 names, e.g. --ts-bar, --ts-bar-height
![mock](crops/sheets/tok_--ts-bar-_mock.png) ![unity](crops/sheets/tok_--ts-bar-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-best-* · --ts-best-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:226` · clients: 1 · 1 names, e.g. --ts-best-of-height
![mock](crops/sheets/tok_--ts-best-_mock.png) ![unity](crops/sheets/tok_--ts-best-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-bg-* · --ts-bg-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1173` · clients: 9 · 1 names, e.g. --ts-bg
![mock](crops/sheets/tok_--ts-bg-_mock.png) ![unity](crops/sheets/tok_--ts-bg-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-block-* · --ts-block-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:151` · clients: 6 · 1 names, e.g. --ts-block-gap
![mock](crops/sheets/tok_--ts-block-_mock.png) ![unity](crops/sheets/tok_--ts-block-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-c3-* · --ts-c3-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:2928` · clients: 0 · 1 names, e.g. --ts-c3-ring
![mock](crops/sheets/tok_--ts-c3-_mock.png) ![unity](crops/sheets/tok_--ts-c3-_unity.png)
Verdict: apagar — study/dead tokens: 0 uses in client or kit USS (only Dev C3 study / ThemeTableImport), no mock value, A.1 + C1.3 dead kind

## tok:--ts-card-* · --ts-card-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:2595` · clients: 0 · 1 names, e.g. --ts-card-gutter
![mock](crops/sheets/tok_--ts-card-_mock.png) ![unity](crops/sheets/tok_--ts-card-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: 0 uses outside Theme (grep Assets); Editor row / Lab-parity token, not dead

## tok:--ts-choice-* · --ts-choice-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:600` · clients: 12 · 3 names, e.g. --ts-choice-disc, --ts-choice-border, --ts-choice-picture
![mock](crops/sheets/tok_--ts-choice-_mock.png) ![unity](crops/sheets/tok_--ts-choice-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-chrome-* · --ts-chrome-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1207` · clients: 4 · 5 names, e.g. --ts-chrome-glass, --ts-chrome-band, --ts-chrome-glass-hero
![mock](crops/sheets/tok_--ts-chrome-_mock.png) ![unity](crops/sheets/tok_--ts-chrome-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row; chrome-glass/-band retired AT-261

## tok:--ts-clear-* · --ts-clear-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1356` · clients: 51 · 1 names, e.g. --ts-clear
![mock](crops/sheets/tok_--ts-clear-_mock.png) ![unity](crops/sheets/tok_--ts-clear-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-contact-* · --ts-contact-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:748` · clients: 0 · 1 names, e.g. --ts-contact-shadow
![mock](crops/sheets/tok_--ts-contact-_mock.png) ![unity](crops/sheets/tok_--ts-contact-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: 0 uses outside Theme (grep Assets); Editor row / Lab-parity token, not dead

## tok:--ts-correct-* · --ts-correct-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1349` · clients: 4 · 2 names, e.g. --ts-correct, --ts-correct-fill
![mock](crops/sheets/tok_--ts-correct-_mock.png) ![unity](crops/sheets/tok_--ts-correct-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-danger-* · --ts-danger-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1456` · clients: 0 · 1 names, e.g. --ts-danger
![mock](crops/sheets/tok_--ts-danger-_mock.png) ![unity](crops/sheets/tok_--ts-danger-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-depth-* · --ts-depth-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:745` · clients: 0 · 1 names, e.g. --ts-depth-label
![mock](crops/sheets/tok_--ts-depth-_mock.png) ![unity](crops/sheets/tok_--ts-depth-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: 0 uses outside Theme (grep Assets); Editor row / Lab-parity token, not dead

## tok:--ts-display-* · --ts-display-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:162` · clients: 0 · 1 names, e.g. --ts-display-size
![mock](crops/sheets/tok_--ts-display-_mock.png) ![unity](crops/sheets/tok_--ts-display-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-dock-* · --ts-dock-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:325` · clients: 0 · 4 names, e.g. --ts-dock-grab-zone, --ts-dock-head-gap, --ts-dock-grabber-height
![mock](crops/sheets/tok_--ts-dock-_mock.png) ![unity](crops/sheets/tok_--ts-dock-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-dot-* · --ts-dot-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:854` · clients: 8 · 12 names, e.g. --ts-dot-beat-scale, --ts-dot-look, --ts-dot-lost
![mock](crops/sheets/tok_--ts-dot-_mock.png) ![unity](crops/sheets/tok_--ts-dot-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-drawer-* · --ts-drawer-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:2594` · clients: 5 · 1 names, e.g. --ts-drawer-max-width
![mock](crops/sheets/tok_--ts-drawer-_mock.png) ![unity](crops/sheets/tok_--ts-drawer-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-duration-* · --ts-duration-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1084` · clients: 33 · 46 names, e.g. --ts-duration, --ts-duration-fast, --ts-duration-slow
![mock](crops/sheets/tok_--ts-duration-_mock.png) ![unity](crops/sheets/tok_--ts-duration-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-ease-* · --ts-ease-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1157` · clients: 14 · 7 names, e.g. --ts-ease, --ts-ease-emphasis, --ts-ease-emphasis-out
![mock](crops/sheets/tok_--ts-ease-_mock.png) ![unity](crops/sheets/tok_--ts-ease-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-elevation-* · --ts-elevation-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1249` · clients: 2 · 3 names, e.g. --ts-elevation-1, --ts-elevation-2, --ts-elevation-3
![mock](crops/sheets/tok_--ts-elevation-_mock.png) ![unity](crops/sheets/tok_--ts-elevation-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-entry-* · --ts-entry-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:4093` · clients: 24 · 10 names, e.g. --ts-entry-title, --ts-entry-display, --ts-entry-lede
![mock](crops/sheets/tok_--ts-entry-_mock.png) ![unity](crops/sheets/tok_--ts-entry-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-era-* · --ts-era-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:698` · clients: 0 · 4 names, e.g. --ts-era-key-gap, --ts-era-key-gap-back, --ts-era-key-height
![mock](crops/sheets/tok_--ts-era-_mock.png) ![unity](crops/sheets/tok_--ts-era-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-fade-* · --ts-fade-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:511` · clients: 0 · 1 names, e.g. --ts-fade-strip
![mock](crops/sheets/tok_--ts-fade-_mock.png) ![unity](crops/sheets/tok_--ts-fade-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-family-* · --ts-family-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1270` · clients: 6 · 77 names, e.g. --ts-family-meta, --ts-family-about, --ts-family-media
![mock](crops/sheets/tok_--ts-family-_mock.png) ![unity](crops/sheets/tok_--ts-family-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-fmt-* · --ts-fmt-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:4045` · clients: 30 · 9 names, e.g. --ts-fmt-column, --ts-fmt-side-sheet, --ts-fmt-bar-max
![mock](crops/sheets/tok_--ts-fmt-_mock.png) ![unity](crops/sheets/tok_--ts-fmt-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-focus-* · --ts-focus-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:2571` · clients: 0 · 2 names, e.g. --ts-focus-width, --ts-focus-gap
![mock](crops/sheets/tok_--ts-focus-_mock.png) ![unity](crops/sheets/tok_--ts-focus-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-font-* · --ts-font-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:2613` · clients: 4 · 6 names, e.g. --ts-font-body, --ts-font-body-halo, --ts-font-body-medium
![mock](crops/sheets/tok_--ts-font-_mock.png) ![unity](crops/sheets/tok_--ts-font-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-frame-* · --ts-frame-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1555` · clients: 28 · 2 names, e.g. --ts-frame-under, --ts-frame-close
![mock](crops/sheets/tok_--ts-frame-_mock.png) ![unity](crops/sheets/tok_--ts-frame-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-glass-* · --ts-glass-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1228` · clients: 34 · 25 names, e.g. --ts-glass-ground, --ts-glass-edge, --ts-glass-hi
![mock](crops/sheets/tok_--ts-glass-_mock.png) ![unity](crops/sheets/tok_--ts-glass-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row; over/tab/read/firm/narrow/plate retired → panel/disc/bar (decided)

## tok:--ts-glint-* · --ts-glint-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:2662` · clients: 0 · 13 names, e.g. --ts-glint, --ts-glint-halo, --ts-glint-stroke
![mock](crops/sheets/tok_--ts-glint-_mock.png) ![unity](crops/sheets/tok_--ts-glint-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-glow-* · --ts-glow-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:2682` · clients: 1 · 14 names, e.g. --ts-glow-ring-w, --ts-glow-ring-a, --ts-glow-halo-a
![mock](crops/sheets/tok_--ts-glow-_mock.png) ![unity](crops/sheets/tok_--ts-glow-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-gold-* · --ts-gold-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:2646` · clients: 2 · 1 names, e.g. --ts-gold-ink
![mock](crops/sheets/tok_--ts-gold-_mock.png) ![unity](crops/sheets/tok_--ts-gold-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-gone-* · --ts-gone-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:763` · clients: 0 · 1 names, e.g. --ts-gone-dot
![mock](crops/sheets/tok_--ts-gone-_mock.png) ![unity](crops/sheets/tok_--ts-gone-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-grabber-* · --ts-grabber-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:2598` · clients: 0 · 2 names, e.g. --ts-grabber-width, --ts-grabber-height
![mock](crops/sheets/tok_--ts-grabber-_mock.png) ![unity](crops/sheets/tok_--ts-grabber-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-hair-* · --ts-hair-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1246` · clients: 8 · 1 names, e.g. --ts-hair
![mock](crops/sheets/tok_--ts-hair-_mock.png) ![unity](crops/sheets/tok_--ts-hair-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-hand-* · --ts-hand-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:240` · clients: 0 · 15 names, e.g. --ts-hand-normal, --ts-hand-nested, --ts-hand-bold
![mock](crops/sheets/tok_--ts-hand-_mock.png) ![unity](crops/sheets/tok_--ts-hand-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-handle-* · --ts-handle-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:2593` · clients: 1 · 1 names, e.g. --ts-handle-height
![mock](crops/sheets/tok_--ts-handle-_mock.png) ![unity](crops/sheets/tok_--ts-handle-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-head-* · --ts-head-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:630` · clients: 0 · 3 names, e.g. --ts-head-bar-radius, --ts-head-bar-inset-x, --ts-head-bar-inset-y
![mock](crops/sheets/tok_--ts-head-_mock.png) ![unity](crops/sheets/tok_--ts-head-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-hero-* · --ts-hero-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1195` · clients: 20 · 2 names, e.g. --ts-hero-glow, --ts-hero-eyebrow-size
![mock](crops/sheets/tok_--ts-hero-_mock.png) ![unity](crops/sheets/tok_--ts-hero-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-highlight-* · --ts-highlight-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1415` · clients: 0 · 1 names, e.g. --ts-highlight
![mock](crops/sheets/tok_--ts-highlight-_mock.png) ![unity](crops/sheets/tok_--ts-highlight-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: 0 uses outside Theme (grep Assets); Editor row / Lab-parity token, not dead

## tok:--ts-hills-* · --ts-hills-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:750` · clients: 0 · 1 names, e.g. --ts-hills
![mock](crops/sheets/tok_--ts-hills-_mock.png) ![unity](crops/sheets/tok_--ts-hills-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-icon-* · --ts-icon-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:156` · clients: 30 · 6 names, e.g. --ts-icon-button-main, --ts-icon-button-m, --ts-icon-button-l
![mock](crops/sheets/tok_--ts-icon-_mock.png) ![unity](crops/sheets/tok_--ts-icon-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-illustration-* · --ts-illustration-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:281` · clients: 0 · 19 names, e.g. --ts-illustration-tile, --ts-illustration-gap, --ts-illustration-grid
![mock](crops/sheets/tok_--ts-illustration-_mock.png) ![unity](crops/sheets/tok_--ts-illustration-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-ink-* · --ts-ink-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1230` · clients: 217 · 3 names, e.g. --ts-ink, --ts-ink-2, --ts-ink-3
![mock](crops/sheets/tok_--ts-ink-_mock.png) ![unity](crops/sheets/tok_--ts-ink-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-label-* · --ts-label-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:167` · clients: 0 · 2 names, e.g. --ts-label-min, --ts-label-shadow
![mock](crops/sheets/tok_--ts-label-_mock.png) ![unity](crops/sheets/tok_--ts-label-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: 0 uses outside Theme (grep Assets); Editor row / Lab-parity token, not dead

## tok:--ts-lean-* · --ts-lean-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:746` · clients: 2 · 2 names, e.g. --ts-lean, --ts-lean-max
![mock](crops/sheets/tok_--ts-lean-_mock.png) ![unity](crops/sheets/tok_--ts-lean-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-light-* · --ts-light-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:423` · clients: 0 · 2 names, e.g. --ts-light-star, --ts-light-birth-share
![mock](crops/sheets/tok_--ts-light-_mock.png) ![unity](crops/sheets/tok_--ts-light-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-line-* · --ts-line-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:120` · clients: 94 · 2 names, e.g. --ts-line-width, --ts-line
![mock](crops/sheets/tok_--ts-line-_mock.png) ![unity](crops/sheets/tok_--ts-line-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-link-* · --ts-link-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:110` · clients: 1 · 1 names, e.g. --ts-link-line
![mock](crops/sheets/tok_--ts-link-_mock.png) ![unity](crops/sheets/tok_--ts-link-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-lip-* · --ts-lip-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:163` · clients: 3 · 3 names, e.g. --ts-lip-s, --ts-lip-m, --ts-lip-l
![mock](crops/sheets/tok_--ts-lip-_mock.png) ![unity](crops/sheets/tok_--ts-lip-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-locate-* · --ts-locate-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1307` · clients: 0 · 17 names, e.g. --ts-locate-teal-hi, --ts-locate-teal-lo, --ts-locate-teal-rim
![mock](crops/sheets/tok_--ts-locate-_mock.png) ![unity](crops/sheets/tok_--ts-locate-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: 0 uses outside Theme (grep Assets); Editor row / Lab-parity token, not dead

## tok:--ts-map-* · --ts-map-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1262` · clients: 0 · 6 names, e.g. --ts-map-ink, --ts-map-glow, --ts-map-water
![mock](crops/sheets/tok_--ts-map-_mock.png) ![unity](crops/sheets/tok_--ts-map-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: 0 uses outside Theme (grep Assets); Editor row / Lab-parity token, not dead

## tok:--ts-mat-* · --ts-mat-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1463` · clients: 2 · 18 names, e.g. --ts-mat-brass-gold, --ts-mat-balloon, --ts-mat-balloon-2
![mock](crops/sheets/tok_--ts-mat-_mock.png) ![unity](crops/sheets/tok_--ts-mat-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-nested-* · --ts-nested-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:2931` · clients: 0 · 1 names, e.g. --ts-nested-line
![mock](crops/sheets/tok_--ts-nested-_mock.png) ![unity](crops/sheets/tok_--ts-nested-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-notify-* · --ts-notify-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1406` · clients: 0 · 1 names, e.g. --ts-notify
![mock](crops/sheets/tok_--ts-notify-_mock.png) ![unity](crops/sheets/tok_--ts-notify-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-on-* · --ts-on-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1190` · clients: 33 · 13 names, e.g. --ts-on-scrim, --ts-on-scrim-2, --ts-on-scrim-3
![mock](crops/sheets/tok_--ts-on-_mock.png) ![unity](crops/sheets/tok_--ts-on-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-open-* · --ts-open-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:2596` · clients: 37 · 2 names, e.g. --ts-open-eyebrow-tracking, --ts-open-eyebrow
![mock](crops/sheets/tok_--ts-open-_mock.png) ![unity](crops/sheets/tok_--ts-open-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-outline-* · --ts-outline-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:160` · clients: 23 · 3 names, e.g. --ts-outline-width, --ts-outline, --ts-outline-on-media
![mock](crops/sheets/tok_--ts-outline-_mock.png) ![unity](crops/sheets/tok_--ts-outline-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-pal-* · --ts-pal-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:6` · clients: 0 · 55 names, e.g. --ts-pal-glass-blue-650, --ts-pal-glass-stone-50, --ts-pal-glass-green-300
![mock](crops/sheets/tok_--ts-pal-_mock.png) ![unity](crops/sheets/tok_--ts-pal-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-panel-* · --ts-panel-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1404` · clients: 2 · 1 names, e.g. --ts-panel
![mock](crops/sheets/tok_--ts-panel-_mock.png) ![unity](crops/sheets/tok_--ts-panel-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-panelbar-* · --ts-panelbar-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:831` · clients: 0 · 1 names, e.g. --ts-panelbar-fade-from
![mock](crops/sheets/tok_--ts-panelbar-_mock.png) ![unity](crops/sheets/tok_--ts-panelbar-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-path-* · --ts-path-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:507` · clients: 0 · 3 names, e.g. --ts-path-fade-width, --ts-path-bottom-room, --ts-path-ink
![mock](crops/sheets/tok_--ts-path-_mock.png) ![unity](crops/sheets/tok_--ts-path-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-picture-* · --ts-picture-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1418` · clients: 2 · 1 names, e.g. --ts-picture-dim
![mock](crops/sheets/tok_--ts-picture-_mock.png) ![unity](crops/sheets/tok_--ts-picture-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-pill-* · --ts-pill-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:2563` · clients: 23 · 2 names, e.g. --ts-pill-radius, --ts-pill-min-width
![mock](crops/sheets/tok_--ts-pill-_mock.png) ![unity](crops/sheets/tok_--ts-pill-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-point-* · --ts-point-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:311` · clients: 0 · 7 names, e.g. --ts-point-marker, --ts-point-marker-radius, --ts-point-marker-ring
![mock](crops/sheets/tok_--ts-point-_mock.png) ![unity](crops/sheets/tok_--ts-point-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-pointer-* · --ts-pointer-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1044` · clients: 0 · 2 names, e.g. --ts-pointer-odd-tilt, --ts-pointer-even-tilt
![mock](crops/sheets/tok_--ts-pointer-_mock.png) ![unity](crops/sheets/tok_--ts-pointer-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-positive-* · --ts-positive-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1452` · clients: 2 · 1 names, e.g. --ts-positive
![mock](crops/sheets/tok_--ts-positive-_mock.png) ![unity](crops/sheets/tok_--ts-positive-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-press-* · --ts-press-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:761` · clients: 0 · 6 names, e.g. --ts-press-opacity, --ts-press-scale, --ts-press-scale-avatar
![mock](crops/sheets/tok_--ts-press-_mock.png) ![unity](crops/sheets/tok_--ts-press-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-radius-* · --ts-radius-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:138` · clients: 122 · 6 names, e.g. --ts-radius-s, --ts-radius-m, --ts-radius-l
![mock](crops/sheets/tok_--ts-radius-_mock.png) ![unity](crops/sheets/tok_--ts-radius-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-recorder-* · --ts-recorder-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:441` · clients: 0 · 5 names, e.g. --ts-recorder-blur, --ts-recorder-glow-size, --ts-recorder-glow-quiet
![mock](crops/sheets/tok_--ts-recorder-_mock.png) ![unity](crops/sheets/tok_--ts-recorder-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-result-* · --ts-result-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1352` · clients: 1 · 1 names, e.g. --ts-result-fill
![mock](crops/sheets/tok_--ts-result-_mock.png) ![unity](crops/sheets/tok_--ts-result-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-rim-* · --ts-rim-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1428` · clients: 8 · 3 names, e.g. --ts-rim-on-media, --ts-rim-band, --ts-rim-sweep-arc
![mock](crops/sheets/tok_--ts-rim-_mock.png) ![unity](crops/sheets/tok_--ts-rim-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-role-* · --ts-role-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1022` · clients: 2 · 27 names, e.g. --ts-role-hue-guide, --ts-role-hue-story, --ts-role-hue-media
![mock](crops/sheets/tok_--ts-role-_mock.png) ![unity](crops/sheets/tok_--ts-role-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-scrim-* · --ts-scrim-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:743` · clients: 4 · 5 names, e.g. --ts-scrim-start, --ts-scrim-alpha, --ts-scrim
![mock](crops/sheets/tok_--ts-scrim-_mock.png) ![unity](crops/sheets/tok_--ts-scrim-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-scroll-* · --ts-scroll-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:66` · clients: 0 · 33 names, e.g. --ts-scroll-wood-light, --ts-scroll-wood-mid, --ts-scroll-wood-deep
![mock](crops/sheets/tok_--ts-scroll-_mock.png) ![unity](crops/sheets/tok_--ts-scroll-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-scrub-* · --ts-scrub-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:245` · clients: 0 · 2 names, e.g. --ts-scrub-band, --ts-scrub-clear
![mock](crops/sheets/tok_--ts-scrub-_mock.png) ![unity](crops/sheets/tok_--ts-scrub-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-section-* · --ts-section-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1341` · clients: 6 · 1 names, e.g. --ts-section-neutral
![mock](crops/sheets/tok_--ts-section-_mock.png) ![unity](crops/sheets/tok_--ts-section-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-shadow-* · --ts-shadow-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1414` · clients: 0 · 1 names, e.g. --ts-shadow-hard
![mock](crops/sheets/tok_--ts-shadow-_mock.png) ![unity](crops/sheets/tok_--ts-shadow-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-sheet-* · --ts-sheet-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1305` · clients: 22 · 1 names, e.g. --ts-sheet-open
![mock](crops/sheets/tok_--ts-sheet-_mock.png) ![unity](crops/sheets/tok_--ts-sheet-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-shine-* · --ts-shine-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:2842` · clients: 0 · 2 names, e.g. --ts-shine, --ts-shine-disc
![mock](crops/sheets/tok_--ts-shine-_mock.png) ![unity](crops/sheets/tok_--ts-shine-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-size-* · --ts-size-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:122` · clients: 171 · 22 names, e.g. --ts-size-body, --ts-size-body-open, --ts-size-title
![mock](crops/sheets/tok_--ts-size-_mock.png) ![unity](crops/sheets/tok_--ts-size-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-space-* · --ts-space-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:144` · clients: 727 · 6 names, e.g. --ts-space-1, --ts-space-2, --ts-space-3
![mock](crops/sheets/tok_--ts-space-_mock.png) ![unity](crops/sheets/tok_--ts-space-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-spring-* · --ts-spring-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:754` · clients: 0 · 3 names, e.g. --ts-spring-snappy, --ts-spring-gentle, --ts-spring-damping
![mock](crops/sheets/tok_--ts-spring-_mock.png) ![unity](crops/sheets/tok_--ts-spring-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: 0 uses outside Theme (grep Assets); Editor row / Lab-parity token, not dead

## tok:--ts-stack-* · --ts-stack-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:2669` · clients: 0 · 4 names, e.g. --ts-stack-1-face, --ts-stack-2-face, --ts-stack-2-accent
![mock](crops/sheets/tok_--ts-stack-_mock.png) ![unity](crops/sheets/tok_--ts-stack-_unity.png)
Verdict: apagar — study/dead tokens: 0 uses in client or kit USS (only Dev C3 study / ThemeTableImport), no mock value, A.1 + C1.3 dead kind

## tok:--ts-stagger-* · --ts-stagger-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1102` · clients: 1 · 1 names, e.g. --ts-stagger
![mock](crops/sheets/tok_--ts-stagger-_mock.png) ![unity](crops/sheets/tok_--ts-stagger-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-state-* · --ts-state-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:994` · clients: 0 · 5 names, e.g. --ts-state-strong-saturation, --ts-state-strong-lightness, --ts-state-light-saturation
![mock](crops/sheets/tok_--ts-state-_mock.png) ![unity](crops/sheets/tok_--ts-state-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-surface-* · --ts-surface-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1175` · clients: 81 · 2 names, e.g. --ts-surface, --ts-surface-2
![mock](crops/sheets/tok_--ts-surface-_mock.png) ![unity](crops/sheets/tok_--ts-surface-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-system-* · --ts-system-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1446` · clients: 0 · 7 names, e.g. --ts-system-bg, --ts-system-ink, --ts-system-ink-2
![mock](crops/sheets/tok_--ts-system-_mock.png) ![unity](crops/sheets/tok_--ts-system-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-tab-* · --ts-tab-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:166` · clients: 3 · 2 names, e.g. --ts-tab-rise, --ts-tab-underline
![mock](crops/sheets/tok_--ts-tab-_mock.png) ![unity](crops/sheets/tok_--ts-tab-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-tag-* · --ts-tag-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1409` · clients: 0 · 1 names, e.g. --ts-tag
![mock](crops/sheets/tok_--ts-tag-_mock.png) ![unity](crops/sheets/tok_--ts-tag-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-tap-* · --ts-tap-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:152` · clients: 0 · 2 names, e.g. --ts-tap-slop, --ts-tap-picture
![mock](crops/sheets/tok_--ts-tap-_mock.png) ![unity](crops/sheets/tok_--ts-tap-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-tape-* · --ts-tape-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:858` · clients: 0 · 1 names, e.g. --ts-tape-stretch
![mock](crops/sheets/tok_--ts-tape-_mock.png) ![unity](crops/sheets/tok_--ts-tape-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-text-* · --ts-text-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:371` · clients: 19 · 5 names, e.g. --ts-text-halo-drop, --ts-text-halo-blur, --ts-text-halo-close-width
![mock](crops/sheets/tok_--ts-text-_mock.png) ![unity](crops/sheets/tok_--ts-text-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-textpanel-* · --ts-textpanel-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:702` · clients: 0 · 7 names, e.g. --ts-textpanel-pad-top, --ts-textpanel-pad-x, --ts-textpanel-chevron-top
![mock](crops/sheets/tok_--ts-textpanel-_mock.png) ![unity](crops/sheets/tok_--ts-textpanel-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-thumb-* · --ts-thumb-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:2590` · clients: 2 · 1 names, e.g. --ts-thumb-size
![mock](crops/sheets/tok_--ts-thumb-_mock.png) ![unity](crops/sheets/tok_--ts-thumb-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-tilt-* · --ts-tilt-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:351` · clients: 0 · 9 names, e.g. --ts-tilt-celebrate, --ts-tilt-frame, --ts-tilt-tape
![mock](crops/sheets/tok_--ts-tilt-_mock.png) ![unity](crops/sheets/tok_--ts-tilt-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-time-* · --ts-time-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1260` · clients: 1 · 2 names, e.g. --ts-time-highlight, --ts-time-highlight-text
![mock](crops/sheets/tok_--ts-time-_mock.png) ![unity](crops/sheets/tok_--ts-time-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-timeline-* · --ts-timeline-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:333` · clients: 0 · 12 names, e.g. --ts-timeline-now, --ts-timeline-cell, --ts-timeline-rail
![mock](crops/sheets/tok_--ts-timeline-_mock.png) ![unity](crops/sheets/tok_--ts-timeline-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-tint-* · --ts-tint-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1164` · clients: 0 · 6 names, e.g. --ts-tint-faint, --ts-tint-wash, --ts-tint-ring
![mock](crops/sheets/tok_--ts-tint-_mock.png) ![unity](crops/sheets/tok_--ts-tint-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-tonal-* · --ts-tonal-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1405` · clients: 4 · 1 names, e.g. --ts-tonal
![mock](crops/sheets/tok_--ts-tonal-_mock.png) ![unity](crops/sheets/tok_--ts-tonal-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-top-* · --ts-top-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1204` · clients: 0 · 2 names, e.g. --ts-top-shade, --ts-top-fade
![mock](crops/sheets/tok_--ts-top-_mock.png) ![unity](crops/sheets/tok_--ts-top-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-touch-* · --ts-touch-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:150` · clients: 62 · 1 names, e.g. --ts-touch-target
![mock](crops/sheets/tok_--ts-touch-_mock.png) ![unity](crops/sheets/tok_--ts-touch-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-veil-* · --ts-veil-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1541` · clients: 0 · 2 names, e.g. --ts-veil-glass, --ts-veil
![mock](crops/sheets/tok_--ts-veil-_mock.png) ![unity](crops/sheets/tok_--ts-veil-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-video-* · --ts-video-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1354` · clients: 16 · 1 names, e.g. --ts-video-letterbox
![mock](crops/sheets/tok_--ts-video-_mock.png) ![unity](crops/sheets/tok_--ts-video-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-wall-* · --ts-wall-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1410` · clients: 12 · 6 names, e.g. --ts-wall-label, --ts-wall-label-ink, --ts-wall-mark
![mock](crops/sheets/tok_--ts-wall-_mock.png) ![unity](crops/sheets/tok_--ts-wall-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-warning-* · --ts-warning-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1454` · clients: 0 · 1 names, e.g. --ts-warning
![mock](crops/sheets/tok_--ts-warning-_mock.png) ![unity](crops/sheets/tok_--ts-warning-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: 0 uses outside Theme (grep Assets); Editor row / Lab-parity token, not dead

## tok:--ts-wobble-* · --ts-wobble-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:749` · clients: 0 · 2 names, e.g. --ts-wobble, --ts-wobble-round
![mock](crops/sheets/tok_--ts-wobble-_mock.png) ![unity](crops/sheets/tok_--ts-wobble-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-world-* · --ts-world-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:2657` · clients: 0 · 1 names, e.g. --ts-world-edge
![mock](crops/sheets/tok_--ts-world-_mock.png) ![unity](crops/sheets/tok_--ts-world-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row; world-volume/-drop retired (dead kind)

## tok:--ts-wow-* · --ts-wow-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:228` · clients: 1 · 1 names, e.g. --ts-wow-height
![mock](crops/sheets/tok_--ts-wow-_mock.png) ![unity](crops/sheets/tok_--ts-wow-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## tok:--ts-wrong-* · --ts-wrong-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1350` · clients: 4 · 2 names, e.g. --ts-wrong, --ts-wrong-fill
![mock](crops/sheets/tok_--ts-wrong-_mock.png) ![unity](crops/sheets/tok_--ts-wrong-_unity.png)
Verdict: ✓ igual
Nota: parity_after: no ≠ row

## page:Kit · Kit
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryHarness.cs:30: [SerializeField] private Page page = Page.Kit;
![mock](crops/sheets/page_Kit_mock.png) ![unity](crops/sheets/page_Kit_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: catalogue page

## page:Sheet · Sheet
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return ComponentGallerySheet.Build(backdrop)
![mock](crops/sheets/page_Sheet_mock.png) ![unity](crops/sheets/page_Sheet_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: catalogue page

## page:Globals · Globals
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return Globals(backdrop)
![mock](crops/sheets/page_Globals_mock.png) ![unity](crops/sheets/page_Globals_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: catalogue page

## page:DemoGallery · DemoGallery
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return ComponentGalleryDemoPages.Gallery(backdrop
![mock](crops/sheets/page_DemoGallery_mock.png) ![unity](crops/sheets/page_DemoGallery_unity.png)
Verdict: apagar — pre-V12 demo page replaced by DemoV12Item / DemoV12Media / V12 bars (plan A.3); 0 clients (Dev page), no final mockup is drawn by it
Nota: mock image grey

## page:DemoItem · DemoItem
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return ComponentGalleryDemoPages.Item(backdrop
![mock](crops/sheets/page_DemoItem_mock.png) ![unity](crops/sheets/page_DemoItem_unity.png)
Verdict: apagar — pre-V12 demo page replaced by DemoV12Item / DemoV12Media / V12 bars (plan A.3); 0 clients (Dev page), no final mockup is drawn by it
Nota: mock image grey

## page:DemoWorld · DemoWorld
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return ComponentGalleryDemoPages.World(backdrop
![mock](crops/sheets/page_DemoWorld_mock.png) ![unity](crops/sheets/page_DemoWorld_unity.png)
Verdict: apagar — pre-V12 demo page replaced by DemoV12Item / DemoV12Media / V12 bars (plan A.3); 0 clients (Dev page), no final mockup is drawn by it
Nota: mock image grey

## page:DemoV8 · DemoV8
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryHarness.cs:79: var built = page == Page.DemoV8 ? ComponentGalleryV8Page.Build(backdrop) : ComponentGaller
![mock](crops/sheets/page_DemoV8_mock.png) ![unity](crops/sheets/page_DemoV8_unity.png)
Verdict: apagar — pre-V12 demo page replaced by DemoV12Item / DemoV12Media / V12 bars (plan A.3); 0 clients (Dev page), no final mockup is drawn by it
Nota: mock image grey

## page:DemoV12Item · DemoV12Item
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryV12Page.cs: Item(wall)
![mock](crops/sheets/page_DemoV12Item_mock.png) ![unity](crops/sheets/page_DemoV12Item_unity.png)
Verdict: ✓ igual
Nota: page = v12_final_item; style of the 4 looks matches the final print (checked both); rebuilds pending

## mock:v12/item/bar · v12/item · bar
screen item · div · 4x · "The royal processionVideo · 0:55"
![mock](crops/sheets/mock_v12_item_bar_mock.png) ![unity](crops/sheets/mock_v12_item_bar_unity.png)
Verdict: ✓ igual
Nota: bar face --ts-glass-bar =s (parity_after); TsNavBar/TsItemBar plate rebuilds are structure (A.2)

## mock:v12/item/time · v12/item · time
screen item · div · 2x · "0:12 / 0:55"
![mock](crops/sheets/mock_v12_item_time_mock.png) ![unity](crops/sheets/mock_v12_item_time_unity.png)
Verdict: ✓ igual
Nota: ink tokens equal (parity_after)

## mock:v12/item/n_of_N · v12/item · n of N
screen item · div · 2x · "1 of 12"
![mock](crops/sheets/mock_v12_item_n_of_N_mock.png) ![unity](crops/sheets/mock_v12_item_n_of_N_unity.png)
Verdict: ✓ igual
Nota: ink tokens equal (parity_after)

## mock:v12/alerts/bar · v12/alerts · bar
screen home · div · 4x · "Search or ask"
![mock](crops/sheets/mock_v12_alerts_bar_mock.png) ![unity](crops/sheets/mock_v12_alerts_bar_unity.png)
Verdict: ✓ igual
Nota: bar face --ts-glass-bar =s (parity_after); TsNavBar/TsItemBar plate rebuilds are structure (A.2)

## mock:v12/alerts/search · v12/alerts · search
screen home · span · 1x · "Search or ask"
![mock](crops/sheets/mock_v12_alerts_search_mock.png) ![unity](crops/sheets/mock_v12_alerts_search_unity.png)
Verdict: ✓ igual
Nota: search pill: field face/edges = in parity

## mock:v12/controls/bar · v12/controls · bar
screen settings · div · 2x · "Settings"
![mock](crops/sheets/mock_v12_controls_bar_mock.png) ![unity](crops/sheets/mock_v12_controls_bar_unity.png)
Verdict: ✓ igual
Nota: bar face --ts-glass-bar =s (parity_after); TsNavBar/TsItemBar plate rebuilds are structure (A.2)

## mock:v12/bars/bar · v12/bars · bar
screen home-bar · div · 4x · "Search or ask"
![mock](crops/sheets/mock_v12_bars_bar_mock.png) ![unity](crops/sheets/mock_v12_bars_bar_unity.png)
Verdict: ✓ igual
Nota: bar face --ts-glass-bar =s (parity_after); TsNavBar/TsItemBar plate rebuilds are structure (A.2)

## mock:v12/bars/search · v12/bars · search
screen home-bar · span · 1x · "Search or ask"
![mock](crops/sheets/mock_v12_bars_search_mock.png) ![unity](crops/sheets/mock_v12_bars_search_unity.png)
Verdict: ✓ igual
Nota: search pill: field face/edges = in parity

## mock:v12/ontap/bar · v12/ontap · bar
screen world · div · 4x · "Search or ask"
![mock](crops/sheets/mock_v12_ontap_bar_mock.png) ![unity](crops/sheets/mock_v12_ontap_bar_unity.png)
Verdict: ✓ igual
Nota: bar face --ts-glass-bar =s (parity_after); TsNavBar/TsItemBar plate rebuilds are structure (A.2)

## mock:v12/ontap/search · v12/ontap · search
screen world · span · 1x · "Search or ask"
![mock](crops/sheets/mock_v12_ontap_search_mock.png) ![unity](crops/sheets/mock_v12_ontap_search_unity.png)
Verdict: ✓ igual
Nota: search pill: field face/edges = in parity

## mock:v12/media/bar · v12/media · bar
screen filters-level1 · div · 2x · "The Ribeira Palace"
![mock](crops/sheets/mock_v12_media_bar_mock.png) ![unity](crops/sheets/mock_v12_media_bar_unity.png)
Verdict: ✓ igual
Nota: bar face --ts-glass-bar =s (parity_after); TsNavBar/TsItemBar plate rebuilds are structure (A.2)

## mock:v12/media/lvP · v12/media · lvP
screen filters-level1 · div · 2x · "GridTimeline All · 12 All3D360°Animation"
![mock](crops/sheets/mock_v12_media_lvP_mock.png) ![unity](crops/sheets/mock_v12_media_lvP_unity.png)
Verdict: ✓ igual
Nota: well/period-key faces = in parity_after; rebuild on well surface is structure

## mock:v12/media/nested.thin · v12/media · nested.thin
screen filters-level1 · div · 2x · "All · 12"
![mock](crops/sheets/mock_v12_media_nested.thin_mock.png) ![unity](crops/sheets/mock_v12_media_nested.thin_unity.png)
Verdict: ✓ igual
Nota: nested face =s, nested-line =d (parity_after)

## mock:v12/media/lvS · v12/media · lvS
screen filters-level2 · div · 1x · "1 November 1755 · 4 9:4010:0011:002 Nov"
![mock](crops/sheets/mock_v12_media_lvS_mock.png) ![unity](crops/sheets/mock_v12_media_lvS_unity.png)
Verdict: ✓ igual
Nota: well/period-key faces = in parity_after; rebuild on well surface is structure

## mock:v12/parts/numb · v12/parts · numb
screen parts · div · 7x · "1"
![mock](crops/sheets/mock_v12_parts_numb_mock.png) ![unity](crops/sheets/mock_v12_parts_numb_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)

## mock:v12/parts/part · v12/parts · part
screen parts · div · 4x · "The Domed church"
![mock](crops/sheets/mock_v12_parts_part_mock.png) ![unity](crops/sheets/mock_v12_parts_part_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)

## mock:v11/card/panel_lead · v11/card · panel lead
screen card · div · 1x · "Tap and I'll show you the Ribeira Palace"
![mock](crops/sheets/mock_v11_card_panel_lead_mock.png) ![unity](crops/sheets/mock_v11_card_panel_lead_unity.png)
Verdict: ✓ igual
Nota: Guide lights --ts-live-light-* =d V11 (parity_after)

## mock:v11/card/bar · v11/card · bar
screen card · div · 1x · "Guide AboutStoriesMediaGamesVisit"
![mock](crops/sheets/mock_v11_card_bar_mock.png) ![unity](crops/sheets/mock_v11_card_bar_unity.png)
Verdict: ✓ igual
Nota: bar face --ts-glass-bar =s (parity_after); TsNavBar/TsItemBar plate rebuilds are structure (A.2)

## mock:v11/chat/bar · v11/chat · bar
screen chat · div · 2x · "Search or ask"
![mock](crops/sheets/mock_v11_chat_bar_mock.png) ![unity](crops/sheets/mock_v11_chat_bar_unity.png)
Verdict: ✓ igual
Nota: bar face --ts-glass-bar =s (parity_after); TsNavBar/TsItemBar plate rebuilds are structure (A.2)

## mock:v11/chat/head · v11/chat · head
screen chat · div · 1x · "Answering you…"
![mock](crops/sheets/mock_v11_chat_head_mock.png) ![unity](crops/sheets/mock_v11_chat_head_unity.png)
Verdict: ✓ igual
Nota: Guide lights --ts-live-light-* =d V11 (parity_after)

## mock:v11/cta/bar · v11/cta · bar
screen cta · div · 2x · "Guide About"
![mock](crops/sheets/mock_v11_cta_bar_mock.png) ![unity](crops/sheets/mock_v11_cta_bar_unity.png)
Verdict: ✓ igual
Nota: bar face --ts-glass-bar =s (parity_after); TsNavBar/TsItemBar plate rebuilds are structure (A.2)

# buttons/discs/chips/CTA

## type:TsAnimatedIcon · TsAnimatedIcon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Icons/TsAnimatedIcon.cs:9` · clients: 2 · class
![mock](crops/sheets/type_TsAnimatedIcon_mock.png) ![unity](crops/sheets/type_TsAnimatedIcon_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsAnimatedIcon/const:UssClass · UssClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Icons/TsAnimatedIcon.cs:12` · const = "ts-animated-icon"
![mock](crops/sheets/type_TsAnimatedIcon_mock.png) ![unity](crops/sheets/type_TsAnimatedIcon_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsAnimatedIcon/variant:Glyph · Glyph
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Icons/TsAnimatedIcon.cs:20` · variant
![mock](crops/sheets/type_TsAnimatedIcon_mock.png) ![unity](crops/sheets/type_TsAnimatedIcon_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsAvatarButton · TsAvatarButton
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsAvatarButton.cs:15` · clients: 22 · class
![mock](crops/sheets/type_TsAvatarButton_mock.png) ![unity](crops/sheets/type_TsAvatarButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsAvatarButton/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsAvatarButton.cs:18` · const = "ts-avbtn"
![mock](crops/sheets/type_TsAvatarButton_mock.png) ![unity](crops/sheets/type_TsAvatarButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsAvatarButton/part:Face · Face
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsAvatarButton.cs:81` · part
![mock](crops/sheets/type_TsAvatarButton_mock.png) ![unity](crops/sheets/type_TsAvatarButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsAvatarButton/variant:Size · Size
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsAvatarButton.cs:89` · variant
![mock](crops/sheets/type_TsAvatarButton_mock.png) ![unity](crops/sheets/type_TsAvatarButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsAvatarButton/variant:State · State
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsAvatarButton.cs:101` · variant
![mock](crops/sheets/type_TsAvatarButton_mock.png) ![unity](crops/sheets/type_TsAvatarButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsAvatarButton/variant:Selected · Selected
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsAvatarButton.cs:103` · variant
![mock](crops/sheets/type_TsAvatarButton_mock.png) ![unity](crops/sheets/type_TsAvatarButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsAvatarButton/variant:Out · Out
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsAvatarButton.cs:105` · variant
![mock](crops/sheets/type_TsAvatarButton_mock.png) ![unity](crops/sheets/type_TsAvatarButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsAvatarButton/variant:Progress · Progress
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsAvatarButton.cs:107` · variant
![mock](crops/sheets/type_TsAvatarButton_mock.png) ![unity](crops/sheets/type_TsAvatarButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsAvatarButton/variant:Level · Level
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsAvatarButton.cs:109` · variant
![mock](crops/sheets/type_TsAvatarButton_mock.png) ![unity](crops/sheets/type_TsAvatarButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsAvatarButton/variant:ReduceMotion · ReduceMotion
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsAvatarButton.cs:110` · variant
![mock](crops/sheets/type_TsAvatarButton_mock.png) ![unity](crops/sheets/type_TsAvatarButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsAvatarButton/variant:Mirror · Mirror
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsAvatarButton.cs:112` · variant
![mock](crops/sheets/type_TsAvatarButton_mock.png) ![unity](crops/sheets/type_TsAvatarButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsButton · TsButton
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsButton.cs:10` · clients: 48 · class
![mock](crops/sheets/type_TsButton_mock.png) ![unity](crops/sheets/type_TsButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsButton/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsButton.cs:13` · const = "ts-btn"
![mock](crops/sheets/type_TsButton_mock.png) ![unity](crops/sheets/type_TsButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsButton/const:Kinds · Kinds
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsButton.cs:14` · const = { "main", "tonal", "glass", "outline", "outline-bold", "text", "soft", "positive", "cta" }
![mock](crops/sheets/type_TsButton_mock.png) ![unity](crops/sheets/type_TsButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: plan drops kind "cta"; "outline-bold" (CameraPageView.cs:98, ConsentView.cs:74), "positive" (ConsentView.cs:75), "text", "soft" have clients.

### type:TsButton/const:Sizes · Sizes
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsButton.cs:15` · const = { "s", "m", "l" }
![mock](crops/sheets/type_TsButton_mock.png) ![unity](crops/sheets/type_TsButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsButton/const:Roles · Roles
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsButton.cs:16` · const = ButtonStateRule.Roles
![mock](crops/sheets/type_TsButton_mock.png) ![unity](crops/sheets/type_TsButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsButton/variant:Kind · Kind
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsButton.cs:39` · variant
![mock](crops/sheets/type_TsButton_mock.png) ![unity](crops/sheets/type_TsButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsButton/variant:Size · Size
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsButton.cs:40` · variant
![mock](crops/sheets/type_TsButton_mock.png) ![unity](crops/sheets/type_TsButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsButton/variant:Icon · Icon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsButton.cs:59` · variant
![mock](crops/sheets/type_TsButton_mock.png) ![unity](crops/sheets/type_TsButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsButtonStack · TsButtonStack
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsButtonStack.cs:9` · clients: 2 · class
![mock](crops/sheets/type_TsButtonStack_mock.png) ![unity](crops/sheets/type_TsButtonStack_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsButtonStack/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsButtonStack.cs:12` · const = "ts-button-stack"
![mock](crops/sheets/type_TsButtonStack_mock.png) ![unity](crops/sheets/type_TsButtonStack_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsButtonStack/const:StackedClass · StackedClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsButtonStack.cs:13` · const = Block + "--stacked"
![mock](crops/sheets/type_TsButtonStack_mock.png) ![unity](crops/sheets/type_TsButtonStack_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsButtonStack/const:FirstClass · FirstClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsButtonStack.cs:13` · const = Block + "__first"
![mock](crops/sheets/type_TsButtonStack_mock.png) ![unity](crops/sheets/type_TsButtonStack_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsChip · TsChip
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/TsChip.cs:12` · clients: 44 · class
![mock](crops/sheets/type_TsChip_mock.png) ![unity](crops/sheets/type_TsChip_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: plan A.2 lists TsChip.Dot() as unused, but Media/Runtime/Page/Pieces/ModelPiece.cs:223 calls chip.Dot(true, ...): keep it.

### type:TsChip/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/TsChip.cs:15` · const = "ts-chip"
![mock](crops/sheets/type_TsChip_mock.png) ![unity](crops/sheets/type_TsChip_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsChip/const:Kinds · Kinds
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/TsChip.cs:16` · const = { "filter", "suggestion" }
![mock](crops/sheets/type_TsChip_mock.png) ![unity](crops/sheets/type_TsChip_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsChip/variant:Kind · Kind
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/TsChip.cs:71` · variant
![mock](crops/sheets/type_TsChip_mock.png) ![unity](crops/sheets/type_TsChip_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsChip/variant:On · On
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/TsChip.cs:72` · variant
![mock](crops/sheets/type_TsChip_mock.png) ![unity](crops/sheets/type_TsChip_unity.png)
Verdict: ≠ corrigir — chosen chip: Premium light/dark Unity is a clear glass tint (`--ts-result-fill`) with a rim, the mock "Everything" is a solid accent face (blue / beige); Playful light line cream vs mock navy — owner: Chips.uss `.ts-chip--on` (face = `--ts-accent`, ink `--ts-on-accent`)

### type:TsChip/variant:Icon · Icon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/TsChip.cs:79` · variant
![mock](crops/sheets/type_TsChip_mock.png) ![unity](crops/sheets/type_TsChip_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: `IconDisc` (ts-chip--icon-disc) is the V11 "Show me on the wall" icon disc the mock draws (K1): keep.

### type:TsChip/const:FamilyPrefix · FamilyPrefix
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/TsChip.cs:101` · const = "ts-dot--"
![mock](crops/sheets/type_TsChip_mock.png) ![unity](crops/sheets/type_TsChip_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsChip/variant:Value · Value
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/TsChip.cs:104` · variant
![mock](crops/sheets/type_TsChip_mock.png) ![unity](crops/sheets/type_TsChip_unity.png)
Verdict: 🔴 Decisão: TsChip.Value / `ts-chip__value` has 0 clients (no `.Value =` on a chip outside Services) and no mock chip shows a value — A) delete (recommended) B) keep as catalogue

## type:TsChipRow · TsChipRow
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/TsChipRow.cs:13` · clients: 0 · class
![mock](crops/sheets/type_TsChipRow_mock.png) ![unity](crops/sheets/type_TsChipRow_unity.png)
Verdict: 🔴 Decisão: TsChipRow has 0 clients but ComponentGalleryV11Page uses it for the chat suggestion strip the V11/V12 mock draws (chips cut at the right edge, ts-live image); K1 says keep what a mockup shows — A) keep, GuidePanelView adopts it in PROPAGATE (recommended) B) delete with the V11 demo cell

### type:TsChipRow/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/TsChipRow.cs:16` · const = "ts-chiprow"
![mock](crops/sheets/type_TsChipRow_mock.png) ![unity](crops/sheets/type_TsChipRow_unity.png)
Verdict: 🔴 Decisão: follows type:TsChipRow — A) keep with it (recommended) B) delete with it

## type:TsHalo · TsHalo
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs:10` · clients: 35 · class
![mock](crops/sheets/type_TsHalo_mock.png) ![unity](crops/sheets/type_TsHalo_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsHalo/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs:13` · const = "ts-halo"
![mock](crops/sheets/type_TsHalo_mock.png) ![unity](crops/sheets/type_TsHalo_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsHalo/const:Disc · Disc
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs:14` · const = "disc"
![mock](crops/sheets/type_TsHalo_mock.png) ![unity](crops/sheets/type_TsHalo_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsHalo/const:Pill · Pill
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs:14` · const = "pill"
![mock](crops/sheets/type_TsHalo_mock.png) ![unity](crops/sheets/type_TsHalo_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsHalo/const:Box · Box
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs:14` · const = "box"
![mock](crops/sheets/type_TsHalo_mock.png) ![unity](crops/sheets/type_TsHalo_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsHalo/const:Balloon · Balloon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs:14` · const = "balloon"
![mock](crops/sheets/type_TsHalo_mock.png) ![unity](crops/sheets/type_TsHalo_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsHalo/const:HaloToken · HaloToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs:19` · const = "--ts-cta-halo"
![mock](crops/sheets/type_TsHalo_mock.png) ![unity](crops/sheets/type_TsHalo_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsHalo/variant:Shape · Shape
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs:33` · variant
![mock](crops/sheets/type_TsHalo_mock.png) ![unity](crops/sheets/type_TsHalo_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsHalo/variant:Radius · Radius
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs:34` · variant
![mock](crops/sheets/type_TsHalo_mock.png) ![unity](crops/sheets/type_TsHalo_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsHalo/variant:Sparks · Sparks
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs:37` · variant
![mock](crops/sheets/type_TsHalo_mock.png) ![unity](crops/sheets/type_TsHalo_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsHalo/variant:Thin · Thin
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs:40` · variant
![mock](crops/sheets/type_TsHalo_mock.png) ![unity](crops/sheets/type_TsHalo_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsHalo/variant:Strength · Strength
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs:42` · variant
![mock](crops/sheets/type_TsHalo_mock.png) ![unity](crops/sheets/type_TsHalo_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsHalo/variant:Soft · Soft
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs:46` · variant
![mock](crops/sheets/type_TsHalo_mock.png) ![unity](crops/sheets/type_TsHalo_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsHalo/variant:SoftColour · SoftColour
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs:49` · variant
![mock](crops/sheets/type_TsHalo_mock.png) ![unity](crops/sheets/type_TsHalo_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsHalo/variant:BandWidth · BandWidth
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs:50` · variant
![mock](crops/sheets/type_TsHalo_mock.png) ![unity](crops/sheets/type_TsHalo_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsHalo/const:LiveGlowToken · LiveGlowToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs:111` · const = "--ts-live-glow"
![mock](crops/sheets/type_TsHalo_mock.png) ![unity](crops/sheets/type_TsHalo_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsHalo/const:LiveGlowBlurToken · LiveGlowBlurToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsHalo.cs:111` · const = "--ts-live-glow-blur"
![mock](crops/sheets/type_TsHalo_mock.png) ![unity](crops/sheets/type_TsHalo_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsIcon · TsIcon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Icons/TsIcon.cs:15` · clients: 51 · class
![mock](crops/sheets/type_TsIcon_mock.png) ![unity](crops/sheets/type_TsIcon_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIcon/const:UssClass · UssClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Icons/TsIcon.cs:18` · const = "ts-icon"
![mock](crops/sheets/type_TsIcon_mock.png) ![unity](crops/sheets/type_TsIcon_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIcon/const:SpriteClass · SpriteClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Icons/TsIcon.cs:19` · const = "ts-icon--sprite"
![mock](crops/sheets/type_TsIcon_mock.png) ![unity](crops/sheets/type_TsIcon_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIcon/const:StrokeToken · StrokeToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Icons/TsIcon.cs:20` · const = "--ts-icon-stroke"
![mock](crops/sheets/type_TsIcon_mock.png) ![unity](crops/sheets/type_TsIcon_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIcon/const:StrokeScaleToken · StrokeScaleToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Icons/TsIcon.cs:21` · const = "--ts-icon-stroke-scale"
![mock](crops/sheets/type_TsIcon_mock.png) ![unity](crops/sheets/type_TsIcon_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIcon/variant:Key · Key
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Icons/TsIcon.cs:36` · variant
![mock](crops/sheets/type_TsIcon_mock.png) ![unity](crops/sheets/type_TsIcon_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIcon/variant:Filled · Filled
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Icons/TsIcon.cs:49` · variant
![mock](crops/sheets/type_TsIcon_mock.png) ![unity](crops/sheets/type_TsIcon_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIcon/variant:Ink · Ink
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Icons/TsIcon.cs:57` · variant
![mock](crops/sheets/type_TsIcon_mock.png) ![unity](crops/sheets/type_TsIcon_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIcon/variant:Sprite · Sprite
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Icons/TsIcon.cs:64` · variant
![mock](crops/sheets/type_TsIcon_mock.png) ![unity](crops/sheets/type_TsIcon_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsIconButton · TsIconButton
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsIconButton.cs:10` · clients: 95 · class
![mock](crops/sheets/type_TsIconButton_mock.png) ![unity](crops/sheets/type_TsIconButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIconButton/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsIconButton.cs:13` · const = "ts-ibtn"
![mock](crops/sheets/type_TsIconButton_mock.png) ![unity](crops/sheets/type_TsIconButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIconButton/const:Kinds · Kinds
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsIconButton.cs:14` · const = { "glass", "solid", "main", "plain" }
![mock](crops/sheets/type_TsIconButton_mock.png) ![unity](crops/sheets/type_TsIconButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIconButton/const:Sizes · Sizes
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsIconButton.cs:15` · const = { "s", "m", "l" }
![mock](crops/sheets/type_TsIconButton_mock.png) ![unity](crops/sheets/type_TsIconButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIconButton/const:Contexts · Contexts
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsIconButton.cs:16` · const = { "chrome", "field", "head" }
![mock](crops/sheets/type_TsIconButton_mock.png) ![unity](crops/sheets/type_TsIconButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIconButton/const:InHead · InHead
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsIconButton.cs:17` · const = "head"
![mock](crops/sheets/type_TsIconButton_mock.png) ![unity](crops/sheets/type_TsIconButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIconButton/const:Faces · Faces
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsIconButton.cs:18` · const = { "seal", "round", "balloon" }
![mock](crops/sheets/type_TsIconButton_mock.png) ![unity](crops/sheets/type_TsIconButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIconButton/variant:HitFloor · HitFloor
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsIconButton.cs:48` · variant
![mock](crops/sheets/type_TsIconButton_mock.png) ![unity](crops/sheets/type_TsIconButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIconButton/variant:Icon · Icon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsIconButton.cs:67` · variant
![mock](crops/sheets/type_TsIconButton_mock.png) ![unity](crops/sheets/type_TsIconButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIconButton/variant:Kind · Kind
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsIconButton.cs:68` · variant
![mock](crops/sheets/type_TsIconButton_mock.png) ![unity](crops/sheets/type_TsIconButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIconButton/variant:Size · Size
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsIconButton.cs:69` · variant
![mock](crops/sheets/type_TsIconButton_mock.png) ![unity](crops/sheets/type_TsIconButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIconButton/variant:Context · Context
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsIconButton.cs:70` · variant
![mock](crops/sheets/type_TsIconButton_mock.png) ![unity](crops/sheets/type_TsIconButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIconButton/variant:Face · Face
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsIconButton.cs:75` · variant
![mock](crops/sheets/type_TsIconButton_mock.png) ![unity](crops/sheets/type_TsIconButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIconButton/variant:Label · Label
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsIconButton.cs:79` · variant
![mock](crops/sheets/type_TsIconButton_mock.png) ![unity](crops/sheets/type_TsIconButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIconButton/variant:LabelRole · LabelRole
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsIconButton.cs:91` · variant
![mock](crops/sheets/type_TsIconButton_mock.png) ![unity](crops/sheets/type_TsIconButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIconButton/variant:LabelWeight · LabelWeight
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsIconButton.cs:92` · variant
![mock](crops/sheets/type_TsIconButton_mock.png) ![unity](crops/sheets/type_TsIconButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIconButton/variant:Status · Status
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsIconButton.cs:112` · variant
![mock](crops/sheets/type_TsIconButton_mock.png) ![unity](crops/sheets/type_TsIconButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIconButton/variant:HaloShape · HaloShape
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsIconButton.cs:119` · variant
![mock](crops/sheets/type_TsIconButton_mock.png) ![unity](crops/sheets/type_TsIconButton_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsPressable · TsPressable
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsPressable.cs:11` · clients: 1 · class
![mock](crops/sheets/type_TsPressable_mock.png) ![unity](crops/sheets/type_TsPressable_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsPressable/variant:Role · Role
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsPressable.cs:44` · variant
![mock](crops/sheets/type_TsPressable_mock.png) ![unity](crops/sheets/type_TsPressable_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsPressable/const:Tones · Tones
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsPressable.cs:59` · const = { "danger", "system" }
![mock](crops/sheets/type_TsPressable_mock.png) ![unity](crops/sheets/type_TsPressable_unity.png)
Verdict: apagar — 0 clients: no Tone/"danger" set outside Services; only its two modifiers read it; mock grey

### type:TsPressable/variant:Tone · Tone
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsPressable.cs:60` · variant
![mock](crops/sheets/type_TsPressable_mock.png) ![unity](crops/sheets/type_TsPressable_unity.png)
Verdict: apagar — 0 clients: no `.Tone =` outside Services; mock grey

### type:TsPressable/variant:Cta · Cta
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsPressable.cs:64` · variant
![mock](crops/sheets/type_TsPressable_mock.png) ![unity](crops/sheets/type_TsPressable_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsPressable/variant:Strong · Strong
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsPressable.cs:65` · variant
![mock](crops/sheets/type_TsPressable_mock.png) ![unity](crops/sheets/type_TsPressable_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsPressable/variant:Form · Form
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsPressable.cs:66` · variant
![mock](crops/sheets/type_TsPressable_mock.png) ![unity](crops/sheets/type_TsPressable_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-(state) · ts-(state)
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:145` · clients: 0
![mock](crops/sheets/uss_ts-_state_mock.png) ![unity](crops/sheets/uss_ts-_state_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts--focus · ts--focus
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:145` · clients: 0 · modifier
![mock](crops/sheets/uss_ts--focus_mock.png) ![unity](crops/sheets/uss_ts--focus_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts--key-focus · ts--key-focus
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:145` · clients: 0 · modifier
![mock](crops/sheets/uss_ts--key-focus_mock.png) ![unity](crops/sheets/uss_ts--key-focus_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts--pressed · ts--pressed
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:70` · clients: 0 · modifier
![mock](crops/sheets/uss_ts--pressed_mock.png) ![unity](crops/sheets/uss_ts--pressed_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-app · ts-app
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:60` · clients: 3
![mock](crops/sheets/uss_ts-app_mock.png) ![unity](crops/sheets/uss_ts-app_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-avbtn · ts-avbtn
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:257` · clients: 1
![mock](crops/sheets/uss_ts-avbtn_mock.png) ![unity](crops/sheets/uss_ts-avbtn_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-avbtn--accent-badge · ts-avbtn--accent-badge
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:299` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-avbtn--accent-badge_mock.png) ![unity](crops/sheets/uss_ts-avbtn--accent-badge_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-avbtn--cta · ts-avbtn--cta
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:441` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-avbtn--cta_mock.png) ![unity](crops/sheets/uss_ts-avbtn--cta_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-avbtn--normal · ts-avbtn--normal
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:301` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-avbtn--normal_mock.png) ![unity](crops/sheets/uss_ts-avbtn--normal_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-avbtn--selected · ts-avbtn--selected
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:278` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-avbtn--selected_mock.png) ![unity](crops/sheets/uss_ts-avbtn--selected_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-avbtn__badge · ts-avbtn__badge
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:286` · clients: 0 · part
![mock](crops/sheets/uss_ts-avbtn__badge_mock.png) ![unity](crops/sheets/uss_ts-avbtn__badge_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-avbtn__disc · ts-avbtn__disc
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:267` · clients: 0 · part
![mock](crops/sheets/uss_ts-avbtn__disc_mock.png) ![unity](crops/sheets/uss_ts-avbtn__disc_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-avbtn__face · ts-avbtn__face
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:279` · clients: 0 · part
![mock](crops/sheets/uss_ts-avbtn__face_mock.png) ![unity](crops/sheets/uss_ts-avbtn__face_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-avbtn__icon · ts-avbtn__icon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:298` · clients: 0 · part
![mock](crops/sheets/uss_ts-avbtn__icon_mock.png) ![unity](crops/sheets/uss_ts-avbtn__icon_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-avbtn__ring · ts-avbtn__ring
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:266` · clients: 0 · part
![mock](crops/sheets/uss_ts-avbtn__ring_mock.png) ![unity](crops/sheets/uss_ts-avbtn__ring_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-btn · ts-btn
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:5` · clients: 13
![mock](crops/sheets/uss_ts-btn_mock.png) ![unity](crops/sheets/uss_ts-btn_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-btn--checked · ts-btn--checked
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:150` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-btn--checked_mock.png) ![unity](crops/sheets/uss_ts-btn--checked_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-btn--cta · ts-btn--cta
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:56` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-btn--cta_mock.png) ![unity](crops/sheets/uss_ts-btn--cta_unity.png)
Verdict: ≠ corrigir — CTA face: Unity tonal face (Premium dark warm grey ~58,54,48, Playful dark navy ~38,42,110, Playful light beige) is lighter than the mock's glass disc face (28,28,30 / 17,26,72 / white .92) in 3 looks — owner: Buttons.uss:56 `.ts-btn--cta` (face = `--ts-button-glass` in all four looks, not `--ts-tonal`)

### uss:ts-btn--full · ts-btn--full
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:64` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-btn--full_mock.png) ![unity](crops/sheets/uss_ts-btn--full_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: `Full = true` used by EntryPageView.cs:91.

### uss:ts-btn--glass · ts-btn--glass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:44` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-btn--glass_mock.png) ![unity](crops/sheets/uss_ts-btn--glass_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-btn--l · ts-btn--l
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:63` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-btn--l_mock.png) ![unity](crops/sheets/uss_ts-btn--l_unity.png)
Verdict: apagar — 0 clients (clients build TsButton only s/m), mock draws none; plan A.2 unused

### uss:ts-btn--main · ts-btn--main
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:76` · clients: 1 · modifier
![mock](crops/sheets/uss_ts-btn--main_mock.png) ![unity](crops/sheets/uss_ts-btn--main_unity.png)
Verdict: ≠ corrigir — Playful light: the hand line on the accent (blue) face is cream/white in Unity, the mock draws it navy (Premium light/dark, Playful dark equal) — owner: Buttons.uss `.ts-style-balloons .ts-btn--main > .ts-frame` --hand-ink / `--ts-outline`

### uss:ts-btn--outline · ts-btn--outline
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:45` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-btn--outline_mock.png) ![unity](crops/sheets/uss_ts-btn--outline_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-btn--outline-bold · ts-btn--outline-bold
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:46` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-btn--outline-bold_mock.png) ![unity](crops/sheets/uss_ts-btn--outline-bold_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-btn--over-media · ts-btn--over-media
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:74` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-btn--over-media_mock.png) ![unity](crops/sheets/uss_ts-btn--over-media_unity.png)
Verdict: apagar — 0 clients (TsButton OverMedia never set outside Services), mock grey; plan A.2 unused

### uss:ts-btn--positive · ts-btn--positive
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:49` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-btn--positive_mock.png) ![unity](crops/sheets/uss_ts-btn--positive_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-btn--role-guide · ts-btn--role-guide
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:81` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-btn--role-guide_mock.png) ![unity](crops/sheets/uss_ts-btn--role-guide_unity.png)
Verdict: apagar — 0 clients (TsButton has no Role variant used outside Services), mock grey; plan A.2 unused (TsButton roles x6)

### uss:ts-btn--role-media · ts-btn--role-media
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:83` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-btn--role-media_mock.png) ![unity](crops/sheets/uss_ts-btn--role-media_unity.png)
Verdict: apagar — 0 clients (TsButton has no Role variant used outside Services), mock grey; plan A.2 unused (TsButton roles x6)

### uss:ts-btn--role-play · ts-btn--role-play
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:84` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-btn--role-play_mock.png) ![unity](crops/sheets/uss_ts-btn--role-play_unity.png)
Verdict: apagar — 0 clients (TsButton has no Role variant used outside Services), mock grey; plan A.2 unused (TsButton roles x6)

### uss:ts-btn--role-save · ts-btn--role-save
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:82` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-btn--role-save_mock.png) ![unity](crops/sheets/uss_ts-btn--role-save_unity.png)
Verdict: apagar — 0 clients (TsButton has no Role variant used outside Services), mock grey; plan A.2 unused (TsButton roles x6)

### uss:ts-btn--role-saved · ts-btn--role-saved
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:85` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-btn--role-saved_mock.png) ![unity](crops/sheets/uss_ts-btn--role-saved_unity.png)
Verdict: apagar — 0 clients (TsButton has no Role variant used outside Services), mock grey; plan A.2 unused (TsButton roles x6)

### uss:ts-btn--role-story · ts-btn--role-story
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:80` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-btn--role-story_mock.png) ![unity](crops/sheets/uss_ts-btn--role-story_unity.png)
Verdict: apagar — 0 clients (TsButton has no Role variant used outside Services), mock grey; plan A.2 unused (TsButton roles x6)

### uss:ts-btn--s · ts-btn--s
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:62` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-btn--s_mock.png) ![unity](crops/sheets/uss_ts-btn--s_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-btn--soft · ts-btn--soft
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:47` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-btn--soft_mock.png) ![unity](crops/sheets/uss_ts-btn--soft_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-btn--strong · ts-btn--strong
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:97` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-btn--strong_mock.png) ![unity](crops/sheets/uss_ts-btn--strong_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-btn--text · ts-btn--text
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:47` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-btn--text_mock.png) ![unity](crops/sheets/uss_ts-btn--text_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-btn--tonal · ts-btn--tonal
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:43` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-btn--tonal_mock.png) ![unity](crops/sheets/uss_ts-btn--tonal_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-btn--tone-system · ts-btn--tone-system
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:349` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-btn--tone-system_mock.png) ![unity](crops/sheets/uss_ts-btn--tone-system_unity.png)
Verdict: apagar — 0 clients (no Tone set outside Services), mock grey; plan A.2 unused

### uss:ts-btn__words · ts-btn__words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:28` · clients: 2 · part
![mock](crops/sheets/uss_ts-btn__words_mock.png) ![unity](crops/sheets/uss_ts-btn__words_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-button-stack · ts-button-stack
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:306` · clients: 0
![mock](crops/sheets/uss_ts-button-stack_mock.png) ![unity](crops/sheets/uss_ts-button-stack_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-button-stack--stacked · ts-button-stack--stacked
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:309` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-button-stack--stacked_mock.png) ![unity](crops/sheets/uss_ts-button-stack--stacked_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-button-stack__first · ts-button-stack__first
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:308` · clients: 0 · part
![mock](crops/sheets/uss_ts-button-stack__first_mock.png) ![unity](crops/sheets/uss_ts-button-stack__first_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-buttons-bold · ts-buttons-bold
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:80` · clients: 0
![mock](crops/sheets/uss_ts-buttons-bold_mock.png) ![unity](crops/sheets/uss_ts-buttons-bold_unity.png)
Verdict: apagar — 0 clients; only wraps the unused `.ts-btn--role-*` rules (Buttons.uss:80-91, 137), no mock

## uss:ts-buttons-soft · ts-buttons-soft
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:80` · clients: 0
![mock](crops/sheets/uss_ts-buttons-soft_mock.png) ![unity](crops/sheets/uss_ts-buttons-soft_unity.png)
Verdict: apagar — 0 clients; only wraps the unused `.ts-btn--role-*` rules (Buttons.uss:80-91, 137), no mock

## uss:ts-chip · ts-chip
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss:5` · clients: 6
![mock](crops/sheets/uss_ts-chip_mock.png) ![unity](crops/sheets/uss_ts-chip_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-chip--filter · ts-chip--filter
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss:65` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-chip--filter_mock.png) ![unity](crops/sheets/uss_ts-chip--filter_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-chip--icon-disc · ts-chip--icon-disc
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss:28` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-chip--icon-disc_mock.png) ![unity](crops/sheets/uss_ts-chip--icon-disc_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: the mock chip "Show me on the wall" draws this 28 pt icon disc (K1): keep.

### uss:ts-chip--on · ts-chip--on
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss:37` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-chip--on_mock.png) ![unity](crops/sheets/uss_ts-chip--on_unity.png)
Verdict: ≠ corrigir — chosen chip: Premium light/dark Unity is a clear glass tint (`--ts-result-fill`) with a rim, the mock "Everything" is a solid accent face (blue / beige); Playful light line cream vs mock navy — owner: Chips.uss `.ts-chip--on` (face = `--ts-accent`, ink `--ts-on-accent`)

### uss:ts-chip--over-media · ts-chip--over-media
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss:48` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-chip--over-media_mock.png) ![unity](crops/sheets/uss_ts-chip--over-media_unity.png)
Verdict: apagar — 0 clients (no TsChip OverMedia outside Services; TsIconButton/Bar OverMedia is a different part), no final mock draws it; plan A.2 unused

### uss:ts-chip--suggestion · ts-chip--suggestion
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss:41` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-chip--suggestion_mock.png) ![unity](crops/sheets/uss_ts-chip--suggestion_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-chip__check · ts-chip__check
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss:26` · clients: 0 · part
![mock](crops/sheets/uss_ts-chip__check_mock.png) ![unity](crops/sheets/uss_ts-chip__check_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-chip__dot · ts-chip__dot
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss:34` · clients: 0 · part
![mock](crops/sheets/uss_ts-chip__dot_mock.png) ![unity](crops/sheets/uss_ts-chip__dot_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-chip__hit · ts-chip__hit
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss:101` · clients: 0 · part
![mock](crops/sheets/uss_ts-chip__hit_mock.png) ![unity](crops/sheets/uss_ts-chip__hit_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-chip__value · ts-chip__value
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss:35` · clients: 0 · part
![mock](crops/sheets/uss_ts-chip__value_mock.png) ![unity](crops/sheets/uss_ts-chip__value_unity.png)
Verdict: 🔴 Decisão: follows type:TsChip/variant:Value — A) delete (recommended) B) keep

### uss:ts-chip__words · ts-chip__words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss:24` · clients: 5 · part
![mock](crops/sheets/uss_ts-chip__words_mock.png) ![unity](crops/sheets/uss_ts-chip__words_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-chiprow · ts-chiprow
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss:88` · clients: 0
![mock](crops/sheets/uss_ts-chiprow_mock.png) ![unity](crops/sheets/uss_ts-chiprow_unity.png)
Verdict: 🔴 Decisão: TsChipRow has 0 clients but ComponentGalleryV11Page uses it for the chat suggestion strip the V11/V12 mock draws (chips cut at the right edge, ts-live image); K1 says keep what a mockup shows — A) keep, GuidePanelView adopts it in PROPAGATE (recommended) B) delete with the V11 demo cell

### uss:ts-chiprow--end · ts-chiprow--end
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss:97` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-chiprow--end_mock.png) ![unity](crops/sheets/uss_ts-chiprow--end_unity.png)
Verdict: 🔴 Decisão: follows type:TsChipRow — A) keep with it (recommended) B) delete with it

### uss:ts-chiprow--fade-off · ts-chiprow--fade-off
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss:98` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-chiprow--fade-off_mock.png) ![unity](crops/sheets/uss_ts-chiprow--fade-off_unity.png)
Verdict: 🔴 Decisão: follows type:TsChipRow — A) keep with it (recommended) B) delete with it

### uss:ts-chiprow--over · ts-chiprow--over
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss:90` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-chiprow--over_mock.png) ![unity](crops/sheets/uss_ts-chiprow--over_unity.png)
Verdict: 🔴 Decisão: follows type:TsChipRow — A) keep with it (recommended) B) delete with it

### uss:ts-chiprow--wrap · ts-chiprow--wrap
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss:92` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-chiprow--wrap_mock.png) ![unity](crops/sheets/uss_ts-chiprow--wrap_unity.png)
Verdict: 🔴 Decisão: follows type:TsChipRow — A) keep with it (recommended) B) delete with it

### uss:ts-chiprow__fade · ts-chiprow__fade
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss:95` · clients: 0 · part
![mock](crops/sheets/uss_ts-chiprow__fade_mock.png) ![unity](crops/sheets/uss_ts-chiprow__fade_unity.png)
Verdict: 🔴 Decisão: follows type:TsChipRow — A) keep with it (recommended) B) delete with it

### uss:ts-chiprow__scroll · ts-chiprow__scroll
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss:89` · clients: 0 · part
![mock](crops/sheets/uss_ts-chiprow__scroll_mock.png) ![unity](crops/sheets/uss_ts-chiprow__scroll_unity.png)
Verdict: 🔴 Decisão: follows type:TsChipRow — A) keep with it (recommended) B) delete with it

### uss:ts-chiprow__wrap · ts-chiprow__wrap
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss:91` · clients: 0 · part
![mock](crops/sheets/uss_ts-chiprow__wrap_mock.png) ![unity](crops/sheets/uss_ts-chiprow__wrap_unity.png)
Verdict: 🔴 Decisão: follows type:TsChipRow — A) keep with it (recommended) B) delete with it

## uss:ts-halo · ts-halo
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:184` · clients: 1
![mock](crops/sheets/uss_ts-halo_mock.png) ![unity](crops/sheets/uss_ts-halo_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-ibtn · ts-ibtn
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:164` · clients: 2
![mock](crops/sheets/uss_ts-ibtn_mock.png) ![unity](crops/sheets/uss_ts-ibtn_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-ibtn--checked · ts-ibtn--checked
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:237` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-ibtn--checked_mock.png) ![unity](crops/sheets/uss_ts-ibtn--checked_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-ibtn--cta · ts-ibtn--cta
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:121` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-ibtn--cta_mock.png) ![unity](crops/sheets/uss_ts-ibtn--cta_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-ibtn--face-balloon · ts-ibtn--face-balloon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:409` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-ibtn--face-balloon_mock.png) ![unity](crops/sheets/uss_ts-ibtn--face-balloon_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-ibtn--face-round · ts-ibtn--face-round
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:379` · clients: 1 · modifier
![mock](crops/sheets/uss_ts-ibtn--face-round_mock.png) ![unity](crops/sheets/uss_ts-ibtn--face-round_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-ibtn--face-seal · ts-ibtn--face-seal
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:379` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-ibtn--face-seal_mock.png) ![unity](crops/sheets/uss_ts-ibtn--face-seal_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-ibtn--in-field · ts-ibtn--in-field
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:331` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-ibtn--in-field_mock.png) ![unity](crops/sheets/uss_ts-ibtn--in-field_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-ibtn--in-head · ts-ibtn--in-head
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:325` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-ibtn--in-head_mock.png) ![unity](crops/sheets/uss_ts-ibtn--in-head_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-ibtn--l · ts-ibtn--l
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:194` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-ibtn--l_mock.png) ![unity](crops/sheets/uss_ts-ibtn--l_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-ibtn--main · ts-ibtn--main
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:119` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-ibtn--main_mock.png) ![unity](crops/sheets/uss_ts-ibtn--main_unity.png)
Verdict: ≠ corrigir — Playful light: the hand line on the accent (blue) face is cream/white in Unity, the mock draws it navy (Premium light/dark, Playful dark equal) — owner: Buttons.uss `.ts-style-balloons .ts-ibtn--main > .ts-ibtn__disc > .ts-frame` --hand-ink / `--ts-outline`

### uss:ts-ibtn--over-media · ts-ibtn--over-media
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:198` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-ibtn--over-media_mock.png) ![unity](crops/sheets/uss_ts-ibtn--over-media_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-ibtn--plain · ts-ibtn--plain
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:200` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-ibtn--plain_mock.png) ![unity](crops/sheets/uss_ts-ibtn--plain_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-ibtn--role-guide · ts-ibtn--role-guide
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:245` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-ibtn--role-guide_mock.png) ![unity](crops/sheets/uss_ts-ibtn--role-guide_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-ibtn--role-media · ts-ibtn--role-media
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:247` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-ibtn--role-media_mock.png) ![unity](crops/sheets/uss_ts-ibtn--role-media_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-ibtn--role-play · ts-ibtn--role-play
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:248` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-ibtn--role-play_mock.png) ![unity](crops/sheets/uss_ts-ibtn--role-play_unity.png)
Verdict: apagar — 0 clients (OnTapView.RoleOf maps only guide/story/save/media; saved via SavedRole), mock grey; plan A.2 unused

### uss:ts-ibtn--role-save · ts-ibtn--role-save
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:246` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-ibtn--role-save_mock.png) ![unity](crops/sheets/uss_ts-ibtn--role-save_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-ibtn--role-saved · ts-ibtn--role-saved
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:209` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-ibtn--role-saved_mock.png) ![unity](crops/sheets/uss_ts-ibtn--role-saved_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-ibtn--role-story · ts-ibtn--role-story
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:244` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-ibtn--role-story_mock.png) ![unity](crops/sheets/uss_ts-ibtn--role-story_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-ibtn--s · ts-ibtn--s
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:193` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-ibtn--s_mock.png) ![unity](crops/sheets/uss_ts-ibtn--s_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-ibtn--selected · ts-ibtn--selected
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:332` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-ibtn--selected_mock.png) ![unity](crops/sheets/uss_ts-ibtn--selected_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-ibtn--solid · ts-ibtn--solid
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:192` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-ibtn--solid_mock.png) ![unity](crops/sheets/uss_ts-ibtn--solid_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-ibtn--strong · ts-ibtn--strong
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:205` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-ibtn--strong_mock.png) ![unity](crops/sheets/uss_ts-ibtn--strong_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-ibtn--tone-danger · ts-ibtn--tone-danger
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:359` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-ibtn--tone-danger_mock.png) ![unity](crops/sheets/uss_ts-ibtn--tone-danger_unity.png)
Verdict: apagar — 0 clients (no Tone set outside Services), mock grey; plan A.2 unused

### uss:ts-ibtn__disc · ts-ibtn__disc
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:116` · clients: 3 · part
![mock](crops/sheets/uss_ts-ibtn__disc_mock.png) ![unity](crops/sheets/uss_ts-ibtn__disc_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-ibtn__hit · ts-ibtn__hit
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:163` · clients: 0 · part
![mock](crops/sheets/uss_ts-ibtn__hit_mock.png) ![unity](crops/sheets/uss_ts-ibtn__hit_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-ibtn__label · ts-ibtn__label
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:191` · clients: 1 · part
![mock](crops/sheets/uss_ts-ibtn__label_mock.png) ![unity](crops/sheets/uss_ts-ibtn__label_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-icon · ts-icon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:36` · clients: 26
![mock](crops/sheets/uss_ts-icon_mock.png) ![unity](crops/sheets/uss_ts-icon_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-live · ts-live
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Chips/Chips.uss:79` · clients: 1
![mock](crops/sheets/uss_ts-live_mock.png) ![unity](crops/sheets/uss_ts-live_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-motion-reduced · ts-motion-reduced
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:159` · clients: 1
![mock](crops/sheets/uss_ts-motion-reduced_mock.png) ![unity](crops/sheets/uss_ts-motion-reduced_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-opt-button-shine-on · ts-opt-button-shine-on
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:232` · clients: 0
![mock](crops/sheets/uss_ts-opt-button-shine-on_mock.png) ![unity](crops/sheets/uss_ts-opt-button-shine-on_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services = 0), KitOptions ButtonShine study option the app never sets; plan A.1 study token; mock grey

## uss:ts-over-world · ts-over-world
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:329` · clients: 2
![mock](crops/sheets/uss_ts-over-world_mock.png) ![unity](crops/sheets/uss_ts-over-world_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-ring · ts-ring
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:116` · clients: 0
![mock](crops/sheets/uss_ts-ring_mock.png) ![unity](crops/sheets/uss_ts-ring_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-avatar-* · --ts-avatar-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:89` · clients: 0 · 21 names, e.g. --ts-avatar-icon-ink, --ts-avatar-ring-gap, --ts-avatar-badge-out
![mock](crops/sheets/tok_--ts-avatar-_mock.png) ![unity](crops/sheets/tok_--ts-avatar-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-button-* · --ts-button-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:83` · clients: 1 · 5 names, e.g. --ts-button-glass, --ts-button-glass-edge, --ts-button-height-s
![mock](crops/sheets/tok_--ts-button-_mock.png) ![unity](crops/sheets/tok_--ts-button-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-chip-* · --ts-chip-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:111` · clients: 5 · 8 names, e.g. --ts-chip-disc-face, --ts-chip-radius, --ts-chip-height
![mock](crops/sheets/tok_--ts-chip-_mock.png) ![unity](crops/sheets/tok_--ts-chip-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-control-* · --ts-control-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:65` · clients: 0 · 2 names, e.g. --ts-control-edge, --ts-control-inset
![mock](crops/sheets/tok_--ts-control-_mock.png) ![unity](crops/sheets/tok_--ts-control-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-cta-* · --ts-cta-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:349` · clients: 0 · 6 names, e.g. --ts-cta-lift, --ts-cta-scale, --ts-cta-scale-disc
![mock](crops/sheets/tok_--ts-cta-_mock.png) ![unity](crops/sheets/tok_--ts-cta-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-halo-* · --ts-halo-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:417` · clients: 0 · 5 names, e.g. --ts-halo-rim, --ts-halo-spark-edge-width, --ts-halo-spark-width
![mock](crops/sheets/tok_--ts-halo-_mock.png) ![unity](crops/sheets/tok_--ts-halo-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## mock:v12/controls/button · v12/controls · button
screen settings · div · 2x · "Save"
![mock](crops/sheets/mock_v12_controls_button_mock.png) ![unity](crops/sheets/mock_v12_controls_button_unity.png)
Verdict: ≠ corrigir — Playful light: the hand line on the accent (blue) face is cream/white in Unity, the mock draws it navy (Premium light/dark, Playful dark equal) — owner: Buttons.uss `.ts-style-balloons .ts-btn--main > .ts-frame` --hand-ink / `--ts-outline`
Nota: Unity main button (uss:ts-btn--main) vs this mock Save/Let's go: faces equal, Playful light line differs.

## mock:v12/cards/button · v12/cards · button
screen choose · div · 2x · "Let's go"
![mock](crops/sheets/mock_v12_cards_button_mock.png) ![unity](crops/sheets/mock_v12_cards_button_unity.png)
Verdict: ≠ corrigir — Playful light: the hand line on the accent (blue) face is cream/white in Unity, the mock draws it navy (Premium light/dark, Playful dark equal) — owner: Buttons.uss `.ts-style-balloons .ts-btn--main > .ts-frame` --hand-ink / `--ts-outline`
Nota: Unity main button (uss:ts-btn--main) vs this mock Save/Let's go: faces equal, Playful light line differs.

## mock:v12/media/button · v12/media · button
screen filters-level1 · span · 2x · "Story order"
![mock](crops/sheets/mock_v12_media_button_mock.png) ![unity](crops/sheets/mock_v12_media_button_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: Unity glass button (uss:ts-btn--glass) matches this white pill, lip and hand line in the 4 looks.

# bars

## type:TsChevron · TsChevron
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs:10` · clients: 71 · class
![mock](crops/sheets/type_TsChevron_mock.png) ![unity](crops/sheets/type_TsChevron_unity.png)
Verdict: ✓ igual

### type:TsChevron/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs:13` · const = "ts-chevron"
![mock](crops/sheets/type_TsChevron_mock.png) ![unity](crops/sheets/type_TsChevron_unity.png)
Verdict: ✓ igual

### type:TsChevron/const:Primary · Primary
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs:14` · const = "primary"
![mock](crops/sheets/type_TsChevron_mock.png) ![unity](crops/sheets/type_TsChevron_unity.png)
Verdict: ✓ igual

### type:TsChevron/const:Secondary · Secondary
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs:14` · const = "secondary"
![mock](crops/sheets/type_TsChevron_mock.png) ![unity](crops/sheets/type_TsChevron_unity.png)
Verdict: ✓ igual

### type:TsChevron/const:Alert · Alert
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs:14` · const = "alert"
![mock](crops/sheets/type_TsChevron_mock.png) ![unity](crops/sheets/type_TsChevron_unity.png)
Verdict: apagar — 0 clients (grep 0), mock chevrons have no alert form; plan A.2

### type:TsChevron/const:Up · Up
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs:15` · const = "up"
![mock](crops/sheets/type_TsChevron_mock.png) ![unity](crops/sheets/type_TsChevron_unity.png)
Verdict: ✓ igual

### type:TsChevron/const:Down · Down
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs:15` · const = "down"
![mock](crops/sheets/type_TsChevron_mock.png) ![unity](crops/sheets/type_TsChevron_unity.png)
Verdict: ✓ igual

### type:TsChevron/const:Left · Left
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs:15` · const = "left"
![mock](crops/sheets/type_TsChevron_mock.png) ![unity](crops/sheets/type_TsChevron_unity.png)
Verdict: ✓ igual

### type:TsChevron/const:Right · Right
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs:15` · const = "right"
![mock](crops/sheets/type_TsChevron_mock.png) ![unity](crops/sheets/type_TsChevron_unity.png)
Verdict: ✓ igual

### type:TsChevron/const:Forms · Forms
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs:16` · const = { Primary, Secondary, Alert }
![mock](crops/sheets/type_TsChevron_mock.png) ![unity](crops/sheets/type_TsChevron_unity.png)
Verdict: ✓ igual

### type:TsChevron/const:Directions · Directions
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs:17` · const = { Up, Down, Left, Right }
![mock](crops/sheets/type_TsChevron_mock.png) ![unity](crops/sheets/type_TsChevron_unity.png)
Verdict: ✓ igual

### type:TsChevron/const:LookOption · LookOption
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs:18` · const = "look"
![mock](crops/sheets/type_TsChevron_mock.png) ![unity](crops/sheets/type_TsChevron_unity.png)
Verdict: ✓ igual

### type:TsChevron/const:Looks · Looks
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs:19` · const = { "plain", "bold", "bold-light" }
![mock](crops/sheets/type_TsChevron_mock.png) ![unity](crops/sheets/type_TsChevron_unity.png)
Verdict: ✓ igual

### type:TsChevron/part:Button · Button
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs:69` · part
![mock](crops/sheets/type_TsChevron_mock.png) ![unity](crops/sheets/type_TsChevron_unity.png)
Verdict: ✓ igual

### type:TsChevron/part:Disc · Disc
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs:70` · part
![mock](crops/sheets/type_TsChevron_mock.png) ![unity](crops/sheets/type_TsChevron_unity.png)
Verdict: ✓ igual

### type:TsChevron/variant:Passive · Passive
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs:73` · variant
![mock](crops/sheets/type_TsChevron_mock.png) ![unity](crops/sheets/type_TsChevron_unity.png)
Verdict: ✓ igual

### type:TsChevron/const:RowClose · RowClose
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs:83` · const = "row-close"
![mock](crops/sheets/type_TsChevron_mock.png) ![unity](crops/sheets/type_TsChevron_unity.png)
Verdict: ✓ igual

### type:TsChevron/const:OnPaper · OnPaper
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs:83` · const = "on-paper"
![mock](crops/sheets/type_TsChevron_mock.png) ![unity](crops/sheets/type_TsChevron_unity.png)
Verdict: ✓ igual

### type:TsChevron/const:OnTab · OnTab
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs:83` · const = "on-tab"
![mock](crops/sheets/type_TsChevron_mock.png) ![unity](crops/sheets/type_TsChevron_unity.png)
Verdict: ✓ igual

### type:TsChevron/const:Wears · Wears
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs:84` · const = { RowClose, OnPaper, OnTab }
![mock](crops/sheets/type_TsChevron_mock.png) ![unity](crops/sheets/type_TsChevron_unity.png)
Verdict: ✓ igual

### type:TsChevron/variant:Form · Form
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs:88` · variant
![mock](crops/sheets/type_TsChevron_mock.png) ![unity](crops/sheets/type_TsChevron_unity.png)
Verdict: ✓ igual

### type:TsChevron/variant:Direction · Direction
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsChevron.cs:90` · variant
![mock](crops/sheets/type_TsChevron_mock.png) ![unity](crops/sheets/type_TsChevron_unity.png)
Verdict: ✓ igual

## type:TsCommandRows · TsCommandRows
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsCommandRows.cs:9` · clients: 8 · class
![mock](crops/sheets/type_TsCommandRows_mock.png) ![unity](crops/sheets/type_TsCommandRows_unity.png)
Verdict: ≠ corrigir — row 1 is a raised pill (control face), mock = sunk `.well.deep` (face, inner rim, drop) — owner: TsCommandRows floor 1 → TsSurface well (--ts-well-face/-volume/-drop)

### type:TsCommandRows/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsCommandRows.cs:12` · const = "ts-commands"
![mock](crops/sheets/type_TsCommandRows_mock.png) ![unity](crops/sheets/type_TsCommandRows_unity.png)
Verdict: ✓ igual

### type:TsCommandRows/const:Floors · Floors
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsCommandRows.cs:13` · const = "floors"
![mock](crops/sheets/type_TsCommandRows_mock.png) ![unity](crops/sheets/type_TsCommandRows_unity.png)
Verdict: ≠ corrigir — row 1 is a raised pill (control face), mock = sunk `.well.deep` (face, inner rim, drop) — owner: TsCommandRows floor 1 → TsSurface well (--ts-well-face/-volume/-drop)

### type:TsCommandRows/const:Banded · Banded
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsCommandRows.cs:13` · const = "banded"
![mock](crops/sheets/type_TsCommandRows_mock.png) ![unity](crops/sheets/type_TsCommandRows_unity.png)
Verdict: ✓ igual

### type:TsCommandRows/const:One · One
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsCommandRows.cs:13` · const = "one"
![mock](crops/sheets/type_TsCommandRows_mock.png) ![unity](crops/sheets/type_TsCommandRows_unity.png)
Verdict: ✓ igual

### type:TsCommandRows/const:Forms · Forms
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsCommandRows.cs:14` · const = { Floors, Banded, One }
![mock](crops/sheets/type_TsCommandRows_mock.png) ![unity](crops/sheets/type_TsCommandRows_unity.png)
Verdict: ✓ igual

### type:TsCommandRows/part:Item · Item
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsCommandRows.cs:28` · part
![mock](crops/sheets/type_TsCommandRows_mock.png) ![unity](crops/sheets/type_TsCommandRows_unity.png)
Verdict: ≠ corrigir — row 1 is a raised pill (control face), mock = sunk `.well.deep` (face, inner rim, drop) — owner: TsCommandRows floor 1 → TsSurface well (--ts-well-face/-volume/-drop)

### type:TsCommandRows/part:Rule · Rule
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsCommandRows.cs:29` · part
![mock](crops/sheets/type_TsCommandRows_mock.png) ![unity](crops/sheets/type_TsCommandRows_unity.png)
Verdict: ✓ igual

### type:TsCommandRows/part:All · All
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsCommandRows.cs:30` · part
![mock](crops/sheets/type_TsCommandRows_mock.png) ![unity](crops/sheets/type_TsCommandRows_unity.png)
Verdict: ✓ igual

### type:TsCommandRows/variant:Form · Form
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsCommandRows.cs:34` · variant
![mock](crops/sheets/type_TsCommandRows_mock.png) ![unity](crops/sheets/type_TsCommandRows_unity.png)
Verdict: ✓ igual

## type:TsItemBar · TsItemBar
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsItemBar.cs:14` · clients: 3 · class
![mock](crops/sheets/type_TsItemBar_mock.png) ![unity](crops/sheets/type_TsItemBar_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsItemBar/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsItemBar.cs:17` · const = "ts-itembar"
![mock](crops/sheets/type_TsItemBar_mock.png) ![unity](crops/sheets/type_TsItemBar_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsItemBar/const:Surface · Surface
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsItemBar.cs:18` · const = "item_bar"
![mock](crops/sheets/type_TsItemBar_mock.png) ![unity](crops/sheets/type_TsItemBar_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsItemBar/part:Thumb.Picture · Thumb.Picture
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsItemBar.cs:24` · part
![mock](crops/sheets/type_TsItemBar_mock.png) ![unity](crops/sheets/type_TsItemBar_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsItemBar/part:Bar · Bar
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsItemBar.cs:78` · part
![mock](crops/sheets/type_TsItemBar_mock.png) ![unity](crops/sheets/type_TsItemBar_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsItemBar/part:Content · Content
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsItemBar.cs:79` · part
![mock](crops/sheets/type_TsItemBar_mock.png) ![unity](crops/sheets/type_TsItemBar_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsItemBar/part:Guide · Guide
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsItemBar.cs:80` · part
![mock](crops/sheets/type_TsItemBar_mock.png) ![unity](crops/sheets/type_TsItemBar_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsItemBar/part:Strip · Strip
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsItemBar.cs:81` · part
![mock](crops/sheets/type_TsItemBar_mock.png) ![unity](crops/sheets/type_TsItemBar_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsItemBar/part:Count · Count
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsItemBar.cs:82` · part
![mock](crops/sheets/type_TsItemBar_mock.png) ![unity](crops/sheets/type_TsItemBar_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsNavBar · TsNavBar
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:9` · clients: 33 · class
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual
Nota: body/rims/hand line match; disc parts judged separately (≠ below); labels coloured per kind in mock = content.

### type:TsNavBar/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:12` · const = "ts-navbar"
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:ItemClass · ItemClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:13` · const = Block + "__item"
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:ChosenClass · ChosenClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:14` · const = Block + "__item--chosen"
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:OverHeroClass · OverHeroClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:15` · const = Block + "--over-hero"
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:HaloClass · HaloClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:16` · const = Block + "--halo"
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: 🔴 Decisão: chosen-disc halo (white glow round the chosen/Hi disc, NavBarView.cs:23 Halo=true) — mock discs carry only rim + drop, no glow (v12_final_bars) — A) delete Halo/Blur parts (plan A.2 calls Halo unused, but 1 client sets it) B) keep as card-bar option C) keep only in Premium dark where it shows most. Rec: A.

### type:TsNavBar/const:BoldClass · BoldClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:17` · const = Block + "--bold"
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:Bottom · Bottom
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:19` · const = "bottom"
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:Top · Top
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:19` · const = "top"
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:Floating · Floating
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:20` · const = "floating"
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:FullWidth · FullWidth
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:20` · const = "full_width"
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:FillSolid · FillSolid
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:21` · const = "solid"
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:FillGlass · FillGlass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:21` · const = "glass"
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:FillClear · FillClear
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:21` · const = "clear"
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:IndicatorRaised · IndicatorRaised
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:22` · const = "raised"
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:IndicatorPill · IndicatorPill
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:22` · const = "pill"
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:IndicatorUnderline · IndicatorUnderline
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:22` · const = "underline"
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:IndicatorNone · IndicatorNone
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:22` · const = "none"
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:Shapes · Shapes
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:23` · const = { Floating, FullWidth }
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:Fills · Fills
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:24` · const = { FillSolid, FillGlass, FillClear }
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:Indicators · Indicators
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:25` · const = { IndicatorRaised, IndicatorPill, IndicatorUnderline, IndicatorNone }
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:HiRaised · HiRaised
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:26` · const = "raised"
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:HiLit · HiLit
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:26` · const = "lit"
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:HighlightOne · HighlightOne
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:28` · const = "one"
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:HighlightNone · HighlightNone
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:28` · const = "none"
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:HiLooks · HiLooks
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:29` · const = { HiRaised, HiLit }
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/const:HighlightValues · HighlightValues
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:30` · const = { HighlightOne, HighlightNone }
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/variant:Look.Position · Look.Position
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:40` · variant
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/variant:Look.Shape · Look.Shape
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:41` · variant
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/variant:Look.Fill · Look.Fill
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:42` · variant
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/variant:Look.Indicator · Look.Indicator
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:43` · variant
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/variant:Look.Depth · Look.Depth
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:44` · variant
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/variant:Look.Labels · Look.Labels
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:45` · variant
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/variant:Look.Bold · Look.Bold
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:46` · variant
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/variant:Look.ChosenFilled · Look.ChosenFilled
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:47` · variant
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/variant:Look.HiLook · Look.HiLook
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:48` · variant
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/variant:ItemLook.Words · ItemLook.Words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:57` · variant
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/variant:ItemLook.Icon · ItemLook.Icon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:58` · variant
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/variant:ItemLook.SelectedIcon · ItemLook.SelectedIcon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:59` · variant
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/variant:ItemLook.IconToken · ItemLook.IconToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:60` · variant
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/variant:ItemLook.ChosenToken · ItemLook.ChosenToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:61` · variant
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/variant:ItemLook.ChosenWordsToken · ItemLook.ChosenWordsToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:62` · variant
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/variant:ItemLook.DiscInkToken · ItemLook.DiscInkToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:63` · variant
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/variant:ItemLook.Face · ItemLook.Face
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:66` · variant
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual (kept, K1) — the V12 mock bar draws the Guide item as Azu's face on the gold-ringed disc (mock:v12/bars/nb); 0 clients, restored after the after-print showed it lost

### type:TsNavBar/part:Item.Button · Item.Button
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:72` · part
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/part:Item.Icon · Item.Icon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:73` · part
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/part:Item.Label · Item.Label
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:74` · part
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/part:Surface · Surface
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:156` · part
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/part:Body · Body
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:157` · part
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/part:Frame · Frame
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:158` · part
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/part:Row · Row
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:159` · part
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/part:Pill · Pill
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:160` · part
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/part:Underline · Underline
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:161` · part
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/part:Disc · Disc
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:162` · part
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ≠ corrigir — chosen/lit disc is own KitPaint: Playful glint is a filled crescent + thick hand ring, mock = arc-stroke glint + thin hand ring (AT-258 A, control volume) — owner: TsNavBar disc → TsIconButton (--ts-glint-*, --ts-control-volume/-drop)

### type:TsNavBar/part:DiscFrame · DiscFrame
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:163` · part
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ≠ corrigir — chosen/lit disc is own KitPaint: Playful glint is a filled crescent + thick hand ring, mock = arc-stroke glint + thin hand ring (AT-258 A, control volume) — owner: TsNavBar disc → TsIconButton (--ts-glint-*, --ts-control-volume/-drop)

### type:TsNavBar/part:DiscBlur · DiscBlur
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:164` · part
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: 🔴 Decisão: chosen-disc halo (white glow round the chosen/Hi disc, NavBarView.cs:23 Halo=true) — mock discs carry only rim + drop, no glow (v12_final_bars) — A) delete Halo/Blur parts (plan A.2 calls Halo unused, but 1 client sets it) B) keep as card-bar option C) keep only in Premium dark where it shows most. Rec: A.

### type:TsNavBar/part:Blur · Blur
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:165` · part
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: 🔴 Decisão: chosen-disc halo (white glow round the chosen/Hi disc, NavBarView.cs:23 Halo=true) — mock discs carry only rim + drop, no glow (v12_final_bars) — A) delete Halo/Blur parts (plan A.2 calls Halo unused, but 1 client sets it) B) keep as card-bar option C) keep only in Premium dark where it shows most. Rec: A.

### type:TsNavBar/part:DiscIcon · DiscIcon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:166` · part
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ≠ corrigir — chosen/lit disc is own KitPaint: Playful glint is a filled crescent + thick hand ring, mock = arc-stroke glint + thin hand ring (AT-258 A, control volume) — owner: TsNavBar disc → TsIconButton (--ts-glint-*, --ts-control-volume/-drop)

### type:TsNavBar/part:Hi · Hi
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:167` · part
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ≠ corrigir — chosen/lit disc is own KitPaint: Playful glint is a filled crescent + thick hand ring, mock = arc-stroke glint + thin hand ring (AT-258 A, control volume) — owner: TsNavBar disc → TsIconButton (--ts-glint-*, --ts-control-volume/-drop)

### type:TsNavBar/part:HiFace · HiFace
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:168` · part
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ≠ corrigir — chosen/lit disc is own KitPaint: Playful glint is a filled crescent + thick hand ring, mock = arc-stroke glint + thin hand ring (AT-258 A, control volume) — owner: TsNavBar disc → TsIconButton (--ts-glint-*, --ts-control-volume/-drop)

### type:TsNavBar/part:HiIcon · HiIcon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:169` · part
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ≠ corrigir — chosen/lit disc is own KitPaint: Playful glint is a filled crescent + thick hand ring, mock = arc-stroke glint + thin hand ring (AT-258 A, control volume) — owner: TsNavBar disc → TsIconButton (--ts-glint-*, --ts-control-volume/-drop)

### type:TsNavBar/variant:ReduceMotion · ReduceMotion
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:199` · variant
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

### type:TsNavBar/variant:Clock · Clock
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsNavBar.cs:200` · variant
![mock](crops/sheets/type_TsNavBar_mock.png) ![unity](crops/sheets/type_TsNavBar_unity.png)
Verdict: ✓ igual

## type:TsPanelBar · TsPanelBar
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanelBar.cs:12` · clients: 25 · class
![mock](crops/sheets/type_TsPanelBar_mock.png) ![unity](crops/sheets/type_TsPanelBar_unity.png)
Verdict: ✓ igual

### type:TsPanelBar/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanelBar.cs:15` · const = "ts-panelbar"
![mock](crops/sheets/type_TsPanelBar_mock.png) ![unity](crops/sheets/type_TsPanelBar_unity.png)
Verdict: ✓ igual

### type:TsPanelBar/const:Gradient · Gradient
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanelBar.cs:16` · const = "gradient"
![mock](crops/sheets/type_TsPanelBar_mock.png) ![unity](crops/sheets/type_TsPanelBar_unity.png)
Verdict: ✓ igual

### type:TsPanelBar/const:Opaque · Opaque
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanelBar.cs:16` · const = "opaque"
![mock](crops/sheets/type_TsPanelBar_mock.png) ![unity](crops/sheets/type_TsPanelBar_unity.png)
Verdict: ✓ igual

### type:TsPanelBar/const:Glass · Glass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanelBar.cs:16` · const = "glass"
![mock](crops/sheets/type_TsPanelBar_mock.png) ![unity](crops/sheets/type_TsPanelBar_unity.png)
Verdict: ✓ igual

### type:TsPanelBar/const:OverMedia · OverMedia
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanelBar.cs:16` · const = "over-media"
![mock](crops/sheets/type_TsPanelBar_mock.png) ![unity](crops/sheets/type_TsPanelBar_unity.png)
Verdict: ✓ igual

### type:TsPanelBar/const:Page · Page
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanelBar.cs:16` · const = "page"
![mock](crops/sheets/type_TsPanelBar_mock.png) ![unity](crops/sheets/type_TsPanelBar_unity.png)
Verdict: ✓ igual

### type:TsPanelBar/const:Auto · Auto
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanelBar.cs:16` · const = "auto"
![mock](crops/sheets/type_TsPanelBar_mock.png) ![unity](crops/sheets/type_TsPanelBar_unity.png)
Verdict: ✓ igual

### type:TsPanelBar/const:Floating · Floating
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanelBar.cs:18` · const = "floating"
![mock](crops/sheets/type_TsPanelBar_mock.png) ![unity](crops/sheets/type_TsPanelBar_unity.png)
Verdict: apagar — 0 clients (grep 0), mock has no floating panel bar (TsTopBar capsule covers it); plan A.2

### type:TsPanelBar/const:Top · Top
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanelBar.cs:19` · const = "top"
![mock](crops/sheets/type_TsPanelBar_mock.png) ![unity](crops/sheets/type_TsPanelBar_unity.png)
Verdict: ✓ igual

### type:TsPanelBar/const:Bottom · Bottom
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanelBar.cs:19` · const = "bottom"
![mock](crops/sheets/type_TsPanelBar_mock.png) ![unity](crops/sheets/type_TsPanelBar_unity.png)
Verdict: ✓ igual

### type:TsPanelBar/const:SlotClass · SlotClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanelBar.cs:20` · const = TsIconButton.Block + "--in-" + TsIconButton.InHead
![mock](crops/sheets/type_TsPanelBar_mock.png) ![unity](crops/sheets/type_TsPanelBar_unity.png)
Verdict: ✓ igual

### type:TsPanelBar/const:Surfaces · Surfaces
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanelBar.cs:21` · const = { Gradient, Opaque, Glass, OverMedia, Page, Auto, Floating }
![mock](crops/sheets/type_TsPanelBar_mock.png) ![unity](crops/sheets/type_TsPanelBar_unity.png)
Verdict: ✓ igual

### type:TsPanelBar/const:Sides · Sides
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanelBar.cs:23` · const = { Top, Bottom }
![mock](crops/sheets/type_TsPanelBar_mock.png) ![unity](crops/sheets/type_TsPanelBar_unity.png)
Verdict: ✓ igual

### type:TsPanelBar/variant:PictureReach · PictureReach
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanelBar.cs:81` · variant
![mock](crops/sheets/type_TsPanelBar_mock.png) ![unity](crops/sheets/type_TsPanelBar_unity.png)
Verdict: ✓ igual

### type:TsPanelBar/variant:Foot · Foot
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanelBar.cs:85` · variant
![mock](crops/sheets/type_TsPanelBar_mock.png) ![unity](crops/sheets/type_TsPanelBar_unity.png)
Verdict: ✓ igual

### type:TsPanelBar/variant:StatusBar · StatusBar
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanelBar.cs:87` · variant
![mock](crops/sheets/type_TsPanelBar_mock.png) ![unity](crops/sheets/type_TsPanelBar_unity.png)
Verdict: ✓ igual

### type:TsPanelBar/variant:Surface · Surface
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanelBar.cs:121` · variant
![mock](crops/sheets/type_TsPanelBar_mock.png) ![unity](crops/sheets/type_TsPanelBar_unity.png)
Verdict: ✓ igual

### type:TsPanelBar/variant:Side · Side
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/TsPanelBar.cs:122` · variant
![mock](crops/sheets/type_TsPanelBar_mock.png) ![unity](crops/sheets/type_TsPanelBar_unity.png)
Verdict: ✓ igual

## type:TsPeriodHead · TsPeriodHead
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsPeriodHead.cs:9` · clients: 0 · class
![mock](crops/sheets/type_TsPeriodHead_mock.png) ![unity](crops/sheets/type_TsPeriodHead_unity.png)
Verdict: ✓ igual
Nota: ontology clients 0 but TsTimeline.cs:28,189 builds it; parity_after period-key face/edge = equal; Unity crop shows the top bar, key not visible.

### type:TsPeriodHead/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsPeriodHead.cs:12` · const = "ts-period"
![mock](crops/sheets/type_TsPeriodHead_mock.png) ![unity](crops/sheets/type_TsPeriodHead_unity.png)
Verdict: ✓ igual

### type:TsPeriodHead/part:Key · Key
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsPeriodHead.cs:32` · part
![mock](crops/sheets/type_TsPeriodHead_mock.png) ![unity](crops/sheets/type_TsPeriodHead_unity.png)
Verdict: ✓ igual

### type:TsPeriodHead/part:Date · Date
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsPeriodHead.cs:33` · part
![mock](crops/sheets/type_TsPeriodHead_mock.png) ![unity](crops/sheets/type_TsPeriodHead_unity.png)
Verdict: ✓ igual

### type:TsPeriodHead/part:Name · Name
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsPeriodHead.cs:34` · part
![mock](crops/sheets/type_TsPeriodHead_mock.png) ![unity](crops/sheets/type_TsPeriodHead_unity.png)
Verdict: ✓ igual

### type:TsPeriodHead/part:Count · Count
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsPeriodHead.cs:35` · part
![mock](crops/sheets/type_TsPeriodHead_mock.png) ![unity](crops/sheets/type_TsPeriodHead_unity.png)
Verdict: ✓ igual

### type:TsPeriodHead/part:Rule · Rule
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsPeriodHead.cs:36` · part
![mock](crops/sheets/type_TsPeriodHead_mock.png) ![unity](crops/sheets/type_TsPeriodHead_unity.png)
Verdict: apagar — mock has no rule under the period key (v12_final_media); --ts-period-rule-width = 0; 0 external clients

## type:TsPointer · TsPointer
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsPointer.cs:11` · clients: 1 · class
![mock](crops/sheets/type_TsPointer_mock.png) ![unity](crops/sheets/type_TsPointer_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### type:TsPointer/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsPointer.cs:14` · const = "ts-pointer"
![mock](crops/sheets/type_TsPointer_mock.png) ![unity](crops/sheets/type_TsPointer_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### type:TsPointer/const:Looks · Looks
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsPointer.cs:15` · const = { "chip", "dot", "arrow" }
![mock](crops/sheets/type_TsPointer_mock.png) ![unity](crops/sheets/type_TsPointer_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### type:TsPointer/const:KindRoles · KindRoles
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsPointer.cs:18` · const = { ButtonStateRule.Story, ButtonStateRule.Save, ButtonStateRule.Guide, ButtonStateRule.Media, ButtonStateRule.Play }
![mock](crops/sheets/type_TsPointer_mock.png) ![unity](crops/sheets/type_TsPointer_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### type:TsPointer/const:TiltToken · TiltToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsPointer.cs:21` · const = "--ts-tilt"
![mock](crops/sheets/type_TsPointer_mock.png) ![unity](crops/sheets/type_TsPointer_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### type:TsPointer/variant:Far · Far
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsPointer.cs:55` · variant
![mock](crops/sheets/type_TsPointer_mock.png) ![unity](crops/sheets/type_TsPointer_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### type:TsPointer/variant:Look · Look
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsPointer.cs:62` · variant
![mock](crops/sheets/type_TsPointer_mock.png) ![unity](crops/sheets/type_TsPointer_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### type:TsPointer/variant:Right · Right
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsPointer.cs:63` · variant
![mock](crops/sheets/type_TsPointer_mock.png) ![unity](crops/sheets/type_TsPointer_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### type:TsPointer/variant:Kind · Kind
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsPointer.cs:68` · variant
![mock](crops/sheets/type_TsPointer_mock.png) ![unity](crops/sheets/type_TsPointer_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### type:TsPointer/variant:Angle · Angle
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/TsPointer.cs:80` · variant
![mock](crops/sheets/type_TsPointer_mock.png) ![unity](crops/sheets/type_TsPointer_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

## type:TsTimeline · TsTimeline
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:11` · clients: 14 · class
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: ✓ igual

### type:TsTimeline/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:14` · const = "ts-timeline"
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: ✓ igual

### type:TsTimeline/const:Lanes · Lanes
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:15` · const = "lanes"
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: apagar — 0 clients (Media uses Periods, card block Events; grep TsTimeline.Lanes = 0), mock draws no lanes; plan A.2 (constructor default must move to Periods)

### type:TsTimeline/const:Events · Events
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:15` · const = "events"
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: ✓ igual

### type:TsTimeline/const:Periods · Periods
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:15` · const = "periods"
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: ✓ igual

### type:TsTimeline/const:Vertical · Vertical
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:16` · const = "vertical"
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: ✓ igual

### type:TsTimeline/const:Horizontal · Horizontal
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:16` · const = "horizontal"
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: ✓ igual

### type:TsTimeline/const:Looks · Looks
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:17` · const = { Lanes, Events, Periods }
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: ✓ igual

### type:TsTimeline/const:Directions · Directions
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:18` · const = { Vertical, Horizontal }
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: ✓ igual

### type:TsTimeline/variant:Lane.Period · Lane.Period
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:28` · variant
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: ✓ igual

### type:TsTimeline/variant:Lane.Grid · Lane.Grid
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:29` · variant
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: ✓ igual

### type:TsTimeline/variant:Lane.IsNow · Lane.IsNow
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:30` · variant
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: ✓ igual

### type:TsTimeline/variant:Event.Dot · Event.Dot
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:36` · variant
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: ✓ igual

### type:TsTimeline/variant:Event.IsNow · Event.IsNow
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:38` · variant
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: ✓ igual

### type:TsTimeline/variant:Look · Look
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:103` · variant
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: ✓ igual

### type:TsTimeline/variant:Direction · Direction
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:115` · variant
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: ✓ igual

### type:TsTimeline/variant:ReduceMotion · ReduceMotion
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:128` · variant
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: ✓ igual

### type:TsTimeline/part:Rail · Rail
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:129` · part
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: ✓ igual

### type:TsTimeline/part:Lead · Lead
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:130` · part
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: ✓ igual

### type:TsTimeline/part:Track · Track
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:131` · part
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: ✓ igual

### type:TsTimeline/part:NowLine · NowLine
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:132` · part
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: ✓ igual

### type:TsTimeline/variant:TopRoom · TopRoom
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:133` · variant
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: ✓ igual

### type:TsTimeline/part:NowTag · NowTag
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/TsTimeline.cs:134` · part
![mock](crops/sheets/type_TsTimeline_mock.png) ![unity](crops/sheets/type_TsTimeline_unity.png)
Verdict: ✓ igual

## type:TsTopBar · TsTopBar
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:12` · clients: 26 · class
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/const:RootClass · RootClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:14` · const = "ts-topbar"
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/const:TitleOption · TitleOption
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:16` · const = "title"
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/const:TitleWeights · TitleWeights
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:17` · const = { "bold", "medium" }
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/const:Row · Row
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:19` · const = "row"
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/const:Compact · Compact
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:19` · const = "compact"
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: apagar — 0 clients (grep Compact/Low/SetMinimise = 0), no mock top bar uses it; plan A.2

### type:TsTopBar/const:Large · Large
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:19` · const = "large"
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/const:InPanel · InPanel
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:19` · const = "in-panel"
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/const:Pinned · Pinned
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:19` · const = "pinned"
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/const:Forms · Forms
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:20` · const = { Row, Compact, Large, InPanel, Pinned }
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/const:LowClass · LowClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:21` · const = RootClass + "--low"
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: apagar — 0 clients (grep Compact/Low/SetMinimise = 0), no mock top bar uses it; plan A.2

### type:TsTopBar/const:PinnedInClass · PinnedInClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:21` · const = RootClass + "--pinned-in"
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/const:LineClass · LineClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:22` · const = RootClass + "__line"
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/const:HandLineClass · HandLineClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:22` · const = RootClass + "__line-hand"
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/const:GlowClass · GlowClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:22` · const = RootClass + "__glow"
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: apagar — mock head discs carry no glow (v12_final_item); --ts-topbar-glow-drop retired in parity_after; 0 clients

### type:TsTopBar/const:BandInClass · BandInClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:22` · const = RootClass + "__band-in"
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/part:Close · Close
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:27` · part
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/part:Where · Where
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:28` · part
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/part:Back · Back
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:29` · part
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/part:Down · Down
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:30` · part
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/part:Minimise · Minimise
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:31` · part
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: apagar — 0 clients (grep Compact/Low/SetMinimise = 0), no mock top bar uses it; plan A.2

### type:TsTopBar/part:BackChevron · BackChevron
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:32` · part
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/part:DownChevron · DownChevron
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:33` · part
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/part:Head · Head
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:34` · part
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/part:Title · Title
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:35` · part
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/part:Bar · Bar
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:37` · part
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/part:LeadPart · LeadPart
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:38` · part
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/part:Band · Band
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:119` · part
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/variant:Surface · Surface
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:122` · variant
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/const:OverMediaClass · OverMediaClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:219` · const = RootClass + "--over-media"
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/const:CapsuleClass · CapsuleClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:219` · const = RootClass + "--capsule"
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/const:HeadPathOnlyClass · HeadPathOnlyClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:219` · const = RootClass + "__head--path-only"
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/const:TitleOutClass · TitleOutClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:220` · const = RootClass + "__title--out"
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/variant:OverMedia · OverMedia
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:223` · variant
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/variant:Form · Form
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:234` · variant
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/variant:Subtitle · Subtitle
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:250` · variant
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### type:TsTopBar/part:LowRow · LowRow
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:285` · part
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: apagar — 0 clients (grep Compact/Low/SetMinimise = 0), no mock top bar uses it; plan A.2

### type:TsTopBar/variant:TitleIn · TitleIn
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsTopBar.cs:318` · variant
![mock](crops/sheets/type_TsTopBar_mock.png) ![unity](crops/sheets/type_TsTopBar_unity.png)
Verdict: ✓ igual

### uss:ts-navbar--full_width · ts-navbar--full_width
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:184` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-navbar--full_width_mock.png) ![unity](crops/sheets/uss_ts-navbar--full_width_unity.png)
Verdict: ✓ igual

### uss:ts-subrow--period-glow_underline · ts-subrow--period-glow_underline
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:270` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-subrow--period-glow_underline_mock.png) ![unity](crops/sheets/uss_ts-subrow--period-glow_underline_unity.png)
Verdict: 🔴 Decisão: period-key look "glow_underline" exists only as an AppDesignSettings.cs:35 doc string, mock keys are raised — A) delete the class + option name B) keep as app option. Rec: A.

## uss:ts-chevron · ts-chevron
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:388` · clients: 1
![mock](crops/sheets/uss_ts-chevron_mock.png) ![unity](crops/sheets/uss_ts-chevron_unity.png)
Verdict: ✓ igual

### uss:ts-chevron--look-bold · ts-chevron--look-bold
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:431` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-chevron--look-bold_mock.png) ![unity](crops/sheets/uss_ts-chevron--look-bold_unity.png)
Verdict: apagar — 0 clients (grep look-bold = 0), no mock shows bold chevron looks; plan A.2

### uss:ts-chevron--look-bold-light · ts-chevron--look-bold-light
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:431` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-chevron--look-bold-light_mock.png) ![unity](crops/sheets/uss_ts-chevron--look-bold-light_unity.png)
Verdict: apagar — 0 clients (grep look-bold = 0), no mock shows bold chevron looks; plan A.2

### uss:ts-chevron--on-paper · ts-chevron--on-paper
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:389` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-chevron--on-paper_mock.png) ![unity](crops/sheets/uss_ts-chevron--on-paper_unity.png)
Verdict: ✓ igual

### uss:ts-chevron--on-tab · ts-chevron--on-tab
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:185` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-chevron--on-tab_mock.png) ![unity](crops/sheets/uss_ts-chevron--on-tab_unity.png)
Verdict: ✓ igual

### uss:ts-chevron--primary · ts-chevron--primary
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:432` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-chevron--primary_mock.png) ![unity](crops/sheets/uss_ts-chevron--primary_unity.png)
Verdict: ✓ igual

### uss:ts-chevron--row-close · ts-chevron--row-close
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:386` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-chevron--row-close_mock.png) ![unity](crops/sheets/uss_ts-chevron--row-close_unity.png)
Verdict: ✓ igual

### uss:ts-chevron--secondary · ts-chevron--secondary
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:429` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-chevron--secondary_mock.png) ![unity](crops/sheets/uss_ts-chevron--secondary_unity.png)
Verdict: ✓ igual

## uss:ts-commands · ts-commands
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:135` · clients: 3
![mock](crops/sheets/uss_ts-commands_mock.png) ![unity](crops/sheets/uss_ts-commands_unity.png)
Verdict: ≠ corrigir — row 1 is a raised pill (control face), mock = sunk `.well.deep` (face, inner rim, drop) — owner: TsCommandRows floor 1 → TsSurface well (--ts-well-face/-volume/-drop)

### uss:ts-commands--banded · ts-commands--banded
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:159` · clients: 1 · modifier
![mock](crops/sheets/uss_ts-commands--banded_mock.png) ![unity](crops/sheets/uss_ts-commands--banded_unity.png)
Verdict: ✓ igual

### uss:ts-commands--floors · ts-commands--floors
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:312` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-commands--floors_mock.png) ![unity](crops/sheets/uss_ts-commands--floors_unity.png)
Verdict: ≠ corrigir — row 1 is a raised pill (control face), mock = sunk `.well.deep` (face, inner rim, drop) — owner: TsCommandRows floor 1 → TsSurface well (--ts-well-face/-volume/-drop)

### uss:ts-commands--one · ts-commands--one
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:160` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-commands--one_mock.png) ![unity](crops/sheets/uss_ts-commands--one_unity.png)
Verdict: ✓ igual

### uss:ts-commands__all · ts-commands__all
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:157` · clients: 0 · part
![mock](crops/sheets/uss_ts-commands__all_mock.png) ![unity](crops/sheets/uss_ts-commands__all_unity.png)
Verdict: ✓ igual

### uss:ts-commands__floor · ts-commands__floor
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:161` · clients: 1 · part
![mock](crops/sheets/uss_ts-commands__floor_mock.png) ![unity](crops/sheets/uss_ts-commands__floor_unity.png)
Verdict: ≠ corrigir — row 1 is a raised pill (control face), mock = sunk `.well.deep` (face, inner rim, drop) — owner: TsCommandRows floor 1 → TsSurface well (--ts-well-face/-volume/-drop)

### uss:ts-commands__floor--all · ts-commands__floor--all
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:141` · clients: 2 · part-modifier
![mock](crops/sheets/uss_ts-commands__floor--all_mock.png) ![unity](crops/sheets/uss_ts-commands__floor--all_unity.png)
Verdict: ✓ igual

### uss:ts-commands__floor--item · ts-commands__floor--item
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:136` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-commands__floor--item_mock.png) ![unity](crops/sheets/uss_ts-commands__floor--item_unity.png)
Verdict: ≠ corrigir — row 1 is a raised pill (control face), mock = sunk `.well.deep` (face, inner rim, drop) — owner: TsCommandRows floor 1 → TsSurface well (--ts-well-face/-volume/-drop)

### uss:ts-commands__gap · ts-commands__gap
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:158` · clients: 0 · part
![mock](crops/sheets/uss_ts-commands__gap_mock.png) ![unity](crops/sheets/uss_ts-commands__gap_unity.png)
Verdict: ✓ igual

### uss:ts-commands__item · ts-commands__item
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:149` · clients: 0 · part
![mock](crops/sheets/uss_ts-commands__item_mock.png) ![unity](crops/sheets/uss_ts-commands__item_unity.png)
Verdict: ≠ corrigir — row 1 is a raised pill (control face), mock = sunk `.well.deep` (face, inner rim, drop) — owner: TsCommandRows floor 1 → TsSurface well (--ts-well-face/-volume/-drop)

### uss:ts-commands__rule · ts-commands__rule
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:150` · clients: 0 · part
![mock](crops/sheets/uss_ts-commands__rule_mock.png) ![unity](crops/sheets/uss_ts-commands__rule_unity.png)
Verdict: ✓ igual

### uss:ts-commands__slot · ts-commands__slot
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:158` · clients: 0 · part
![mock](crops/sheets/uss_ts-commands__slot_mock.png) ![unity](crops/sheets/uss_ts-commands__slot_unity.png)
Verdict: ✓ igual

## uss:ts-itembar · ts-itembar
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:97` · clients: 0
![mock](crops/sheets/uss_ts-itembar_mock.png) ![unity](crops/sheets/uss_ts-itembar_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-itembar__content · ts-itembar__content
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:103` · clients: 0 · part
![mock](crops/sheets/uss_ts-itembar__content_mock.png) ![unity](crops/sheets/uss_ts-itembar__content_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-itembar__count · ts-itembar__count
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:131` · clients: 0 · part
![mock](crops/sheets/uss_ts-itembar__count_mock.png) ![unity](crops/sheets/uss_ts-itembar__count_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-itembar__guide · ts-itembar__guide
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:104` · clients: 0 · part
![mock](crops/sheets/uss_ts-itembar__guide_mock.png) ![unity](crops/sheets/uss_ts-itembar__guide_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-itembar__mark · ts-itembar__mark
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:121` · clients: 0 · part
![mock](crops/sheets/uss_ts-itembar__mark_mock.png) ![unity](crops/sheets/uss_ts-itembar__mark_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-itembar__mark--icon · ts-itembar__mark--icon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:247` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-itembar__mark--icon_mock.png) ![unity](crops/sheets/uss_ts-itembar__mark--icon_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-itembar__picture · ts-itembar__picture
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:119` · clients: 0 · part
![mock](crops/sheets/uss_ts-itembar__picture_mock.png) ![unity](crops/sheets/uss_ts-itembar__picture_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-itembar__thumb · ts-itembar__thumb
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:106` · clients: 1 · part
![mock](crops/sheets/uss_ts-itembar__thumb_mock.png) ![unity](crops/sheets/uss_ts-itembar__thumb_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-itembar__thumb--current · ts-itembar__thumb--current
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:118` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-itembar__thumb--current_mock.png) ![unity](crops/sheets/uss_ts-itembar__thumb--current_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-itembar__thumbs · ts-itembar__thumbs
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:105` · clients: 0 · part
![mock](crops/sheets/uss_ts-itembar__thumbs_mock.png) ![unity](crops/sheets/uss_ts-itembar__thumbs_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-navbar · ts-navbar
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:89` · clients: 0
![mock](crops/sheets/uss_ts-navbar_mock.png) ![unity](crops/sheets/uss_ts-navbar_unity.png)
Verdict: ✓ igual

### uss:ts-navbar--bold · ts-navbar--bold
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:117` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-navbar--bold_mock.png) ![unity](crops/sheets/uss_ts-navbar--bold_unity.png)
Verdict: ✓ igual

### uss:ts-navbar--fill-clear · ts-navbar--fill-clear
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:124` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-navbar--fill-clear_mock.png) ![unity](crops/sheets/uss_ts-navbar--fill-clear_unity.png)
Verdict: ✓ igual

### uss:ts-navbar--fill-glass · ts-navbar--fill-glass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:95` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-navbar--fill-glass_mock.png) ![unity](crops/sheets/uss_ts-navbar--fill-glass_unity.png)
Verdict: ✓ igual

### uss:ts-navbar--fill-solid · ts-navbar--fill-solid
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:97` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-navbar--fill-solid_mock.png) ![unity](crops/sheets/uss_ts-navbar--fill-solid_unity.png)
Verdict: ✓ igual

### uss:ts-navbar--halo · ts-navbar--halo
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:124` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-navbar--halo_mock.png) ![unity](crops/sheets/uss_ts-navbar--halo_unity.png)
Verdict: 🔴 Decisão: chosen-disc halo (white glow round the chosen/Hi disc, NavBarView.cs:23 Halo=true) — mock discs carry only rim + drop, no glow (v12_final_bars) — A) delete Halo/Blur parts (plan A.2 calls Halo unused, but 1 client sets it) B) keep as card-bar option C) keep only in Premium dark where it shows most. Rec: A.

### uss:ts-navbar--indicator-raised · ts-navbar--indicator-raised
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:133` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-navbar--indicator-raised_mock.png) ![unity](crops/sheets/uss_ts-navbar--indicator-raised_unity.png)
Verdict: ✓ igual

### uss:ts-navbar--labels-text · ts-navbar--labels-text
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:120` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-navbar--labels-text_mock.png) ![unity](crops/sheets/uss_ts-navbar--labels-text_unity.png)
Verdict: ✓ igual

### uss:ts-navbar--over-hero · ts-navbar--over-hero
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:98` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-navbar--over-hero_mock.png) ![unity](crops/sheets/uss_ts-navbar--over-hero_unity.png)
Verdict: ✓ igual

### uss:ts-navbar--top · ts-navbar--top
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:121` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-navbar--top_mock.png) ![unity](crops/sheets/uss_ts-navbar--top_unity.png)
Verdict: ✓ igual

### uss:ts-navbar__body · ts-navbar__body
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:93` · clients: 0 · part
![mock](crops/sheets/uss_ts-navbar__body_mock.png) ![unity](crops/sheets/uss_ts-navbar__body_unity.png)
Verdict: ✓ igual

### uss:ts-navbar__body--off · ts-navbar__body--off
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:98` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-navbar__body--off_mock.png) ![unity](crops/sheets/uss_ts-navbar__body--off_unity.png)
Verdict: ✓ igual

### uss:ts-navbar__disc · ts-navbar__disc
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:129` · clients: 0 · part
![mock](crops/sheets/uss_ts-navbar__disc_mock.png) ![unity](crops/sheets/uss_ts-navbar__disc_unity.png)
Verdict: ≠ corrigir — chosen/lit disc is own KitPaint: Playful glint is a filled crescent + thick hand ring, mock = arc-stroke glint + thin hand ring (AT-258 A, control volume) — owner: TsNavBar disc → TsIconButton (--ts-glint-*, --ts-control-volume/-drop)

### uss:ts-navbar__disc-blur · ts-navbar__disc-blur
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:130` · clients: 0 · part
![mock](crops/sheets/uss_ts-navbar__disc-blur_mock.png) ![unity](crops/sheets/uss_ts-navbar__disc-blur_unity.png)
Verdict: 🔴 Decisão: chosen-disc halo (white glow round the chosen/Hi disc, NavBarView.cs:23 Halo=true) — mock discs carry only rim + drop, no glow (v12_final_bars) — A) delete Halo/Blur parts (plan A.2 calls Halo unused, but 1 client sets it) B) keep as card-bar option C) keep only in Premium dark where it shows most. Rec: A.

### uss:ts-navbar__disc-icon · ts-navbar__disc-icon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:117` · clients: 0 · part
![mock](crops/sheets/uss_ts-navbar__disc-icon_mock.png) ![unity](crops/sheets/uss_ts-navbar__disc-icon_unity.png)
Verdict: ≠ corrigir — chosen/lit disc is own KitPaint: Playful glint is a filled crescent + thick hand ring, mock = arc-stroke glint + thin hand ring (AT-258 A, control volume) — owner: TsNavBar disc → TsIconButton (--ts-glint-*, --ts-control-volume/-drop)

### uss:ts-navbar__face · ts-navbar__face
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:339` · clients: 0 · part
![mock](crops/sheets/uss_ts-navbar__face_mock.png) ![unity](crops/sheets/uss_ts-navbar__face_unity.png)
Verdict: ✓ igual (kept, K1) — the V12 mock bar draws the Guide item as Azu's face on the gold-ringed disc (mock:v12/bars/nb); 0 clients, restored after the after-print showed it lost

### uss:ts-navbar__frame · ts-navbar__frame
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:91` · clients: 0 · part
![mock](crops/sheets/uss_ts-navbar__frame_mock.png) ![unity](crops/sheets/uss_ts-navbar__frame_unity.png)
Verdict: ✓ igual

### uss:ts-navbar__hi · ts-navbar__hi
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:146` · clients: 0 · part
![mock](crops/sheets/uss_ts-navbar__hi_mock.png) ![unity](crops/sheets/uss_ts-navbar__hi_unity.png)
Verdict: ≠ corrigir — chosen/lit disc is own KitPaint: Playful glint is a filled crescent + thick hand ring, mock = arc-stroke glint + thin hand ring (AT-258 A, control volume) — owner: TsNavBar disc → TsIconButton (--ts-glint-*, --ts-control-volume/-drop)

### uss:ts-navbar__hi--cta · ts-navbar__hi--cta
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:154` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-navbar__hi--cta_mock.png) ![unity](crops/sheets/uss_ts-navbar__hi--cta_unity.png)
Verdict: ≠ corrigir — chosen/lit disc is own KitPaint: Playful glint is a filled crescent + thick hand ring, mock = arc-stroke glint + thin hand ring (AT-258 A, control volume) — owner: TsNavBar disc → TsIconButton (--ts-glint-*, --ts-control-volume/-drop)

### uss:ts-navbar__hi--strong · ts-navbar__hi--strong
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:149` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-navbar__hi--strong_mock.png) ![unity](crops/sheets/uss_ts-navbar__hi--strong_unity.png)
Verdict: ≠ corrigir — chosen/lit disc is own KitPaint: Playful glint is a filled crescent + thick hand ring, mock = arc-stroke glint + thin hand ring (AT-258 A, control volume) — owner: TsNavBar disc → TsIconButton (--ts-glint-*, --ts-control-volume/-drop)

### uss:ts-navbar__hi-face · ts-navbar__hi-face
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:148` · clients: 0 · part
![mock](crops/sheets/uss_ts-navbar__hi-face_mock.png) ![unity](crops/sheets/uss_ts-navbar__hi-face_unity.png)
Verdict: ≠ corrigir — chosen/lit disc is own KitPaint: Playful glint is a filled crescent + thick hand ring, mock = arc-stroke glint + thin hand ring (AT-258 A, control volume) — owner: TsNavBar disc → TsIconButton (--ts-glint-*, --ts-control-volume/-drop)

### uss:ts-navbar__icon · ts-navbar__icon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:114` · clients: 0 · part
![mock](crops/sheets/uss_ts-navbar__icon_mock.png) ![unity](crops/sheets/uss_ts-navbar__icon_unity.png)
Verdict: ✓ igual

### uss:ts-navbar__item · ts-navbar__item
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:100` · clients: 0 · part
![mock](crops/sheets/uss_ts-navbar__item_mock.png) ![unity](crops/sheets/uss_ts-navbar__item_unity.png)
Verdict: ✓ igual

### uss:ts-navbar__item--chosen · ts-navbar__item--chosen
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:117` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-navbar__item--chosen_mock.png) ![unity](crops/sheets/uss_ts-navbar__item--chosen_unity.png)
Verdict: ≠ corrigir — chosen/lit disc is own KitPaint: Playful glint is a filled crescent + thick hand ring, mock = arc-stroke glint + thin hand ring (AT-258 A, control volume) — owner: TsNavBar disc → TsIconButton (--ts-glint-*, --ts-control-volume/-drop)

### uss:ts-navbar__item--face · ts-navbar__item--face
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:340` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-navbar__item--face_mock.png) ![unity](crops/sheets/uss_ts-navbar__item--face_unity.png)
Verdict: ✓ igual (kept, K1) — the V12 mock bar draws the Guide item as Azu's face on the gold-ringed disc (mock:v12/bars/nb); 0 clients, restored after the after-print showed it lost

### uss:ts-navbar__label · ts-navbar__label
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:119` · clients: 0 · part
![mock](crops/sheets/uss_ts-navbar__label_mock.png) ![unity](crops/sheets/uss_ts-navbar__label_unity.png)
Verdict: ✓ igual

### uss:ts-navbar__pill · ts-navbar__pill
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:134` · clients: 0 · part
![mock](crops/sheets/uss_ts-navbar__pill_mock.png) ![unity](crops/sheets/uss_ts-navbar__pill_unity.png)
Verdict: ✓ igual

### uss:ts-navbar__row · ts-navbar__row
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:99` · clients: 0 · part
![mock](crops/sheets/uss_ts-navbar__row_mock.png) ![unity](crops/sheets/uss_ts-navbar__row_unity.png)
Verdict: ✓ igual

### uss:ts-navbar__surface · ts-navbar__surface
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:90` · clients: 0 · part
![mock](crops/sheets/uss_ts-navbar__surface_mock.png) ![unity](crops/sheets/uss_ts-navbar__surface_unity.png)
Verdict: ✓ igual

### uss:ts-navbar__underline · ts-navbar__underline
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:135` · clients: 0 · part
![mock](crops/sheets/uss_ts-navbar__underline_mock.png) ![unity](crops/sheets/uss_ts-navbar__underline_unity.png)
Verdict: ✓ igual

## uss:ts-pageview · ts-pageview
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:253` · clients: 0
![mock](crops/sheets/uss_ts-pageview_mock.png) ![unity](crops/sheets/uss_ts-pageview_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-pageview--sheet · ts-pageview--sheet
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:253` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-pageview--sheet_mock.png) ![unity](crops/sheets/uss_ts-pageview--sheet_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-pageview__page · ts-pageview__page
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:252` · clients: 0 · part
![mock](crops/sheets/uss_ts-pageview__page_mock.png) ![unity](crops/sheets/uss_ts-pageview__page_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-pageview__row · ts-pageview__row
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:251` · clients: 0 · part
![mock](crops/sheets/uss_ts-pageview__row_mock.png) ![unity](crops/sheets/uss_ts-pageview__row_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-panelbar · ts-panelbar
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:158` · clients: 1
![mock](crops/sheets/uss_ts-panelbar_mock.png) ![unity](crops/sheets/uss_ts-panelbar_unity.png)
Verdict: ✓ igual

### uss:ts-panelbar--bottom · ts-panelbar--bottom
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:168` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-panelbar--bottom_mock.png) ![unity](crops/sheets/uss_ts-panelbar--bottom_unity.png)
Verdict: ✓ igual

### uss:ts-panelbar--floating · ts-panelbar--floating
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:186` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-panelbar--floating_mock.png) ![unity](crops/sheets/uss_ts-panelbar--floating_unity.png)
Verdict: apagar — 0 clients (grep 0), mock has no floating panel bar (TsTopBar capsule covers it); plan A.2

### uss:ts-panelbar--glass · ts-panelbar--glass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:160` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-panelbar--glass_mock.png) ![unity](crops/sheets/uss_ts-panelbar--glass_unity.png)
Verdict: ✓ igual

### uss:ts-panelbar--gradient · ts-panelbar--gradient
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:167` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-panelbar--gradient_mock.png) ![unity](crops/sheets/uss_ts-panelbar--gradient_unity.png)
Verdict: ✓ igual

### uss:ts-panelbar--opaque · ts-panelbar--opaque
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:164` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-panelbar--opaque_mock.png) ![unity](crops/sheets/uss_ts-panelbar--opaque_unity.png)
Verdict: ✓ igual

### uss:ts-panelbar--over-media · ts-panelbar--over-media
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:162` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-panelbar--over-media_mock.png) ![unity](crops/sheets/uss_ts-panelbar--over-media_unity.png)
Verdict: ✓ igual

### uss:ts-panelbar--page · ts-panelbar--page
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:162` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-panelbar--page_mock.png) ![unity](crops/sheets/uss_ts-panelbar--page_unity.png)
Verdict: ✓ igual

### uss:ts-panelbar--row · ts-panelbar--row
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:166` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-panelbar--row_mock.png) ![unity](crops/sheets/uss_ts-panelbar--row_unity.png)
Verdict: ✓ igual

### uss:ts-panelbar--titled · ts-panelbar--titled
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:170` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-panelbar--titled_mock.png) ![unity](crops/sheets/uss_ts-panelbar--titled_unity.png)
Verdict: ✓ igual

### uss:ts-panelbar--top · ts-panelbar--top
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:167` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-panelbar--top_mock.png) ![unity](crops/sheets/uss_ts-panelbar--top_unity.png)
Verdict: ✓ igual

### uss:ts-panelbar__fade · ts-panelbar__fade
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss:159` · clients: 0 · part
![mock](crops/sheets/uss_ts-panelbar__fade_mock.png) ![unity](crops/sheets/uss_ts-panelbar__fade_unity.png)
Verdict: ✓ igual

## uss:ts-period · ts-period
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:235` · clients: 0
![mock](crops/sheets/uss_ts-period_mock.png) ![unity](crops/sheets/uss_ts-period_unity.png)
Verdict: ✓ igual

### uss:ts-period--cta · ts-period--cta
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:287` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-period--cta_mock.png) ![unity](crops/sheets/uss_ts-period--cta_unity.png)
Verdict: ✓ igual

### uss:ts-period__count · ts-period__count
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:273` · clients: 0 · part
![mock](crops/sheets/uss_ts-period__count_mock.png) ![unity](crops/sheets/uss_ts-period__count_unity.png)
Verdict: ✓ igual

### uss:ts-period__date · ts-period__date
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:259` · clients: 0 · part
![mock](crops/sheets/uss_ts-period__date_mock.png) ![unity](crops/sheets/uss_ts-period__date_unity.png)
Verdict: ✓ igual

### uss:ts-period__key · ts-period__key
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:247` · clients: 0 · part
![mock](crops/sheets/uss_ts-period__key_mock.png) ![unity](crops/sheets/uss_ts-period__key_unity.png)
Verdict: ✓ igual

### uss:ts-period__name · ts-period__name
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:265` · clients: 0 · part
![mock](crops/sheets/uss_ts-period__name_mock.png) ![unity](crops/sheets/uss_ts-period__name_unity.png)
Verdict: ✓ igual

### uss:ts-period__rule · ts-period__rule
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:280` · clients: 0 · part
![mock](crops/sheets/uss_ts-period__rule_mock.png) ![unity](crops/sheets/uss_ts-period__rule_unity.png)
Verdict: apagar — mock has no rule under the period key (v12_final_media); --ts-period-rule-width = 0; 0 external clients

## uss:ts-pointer · ts-pointer
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:204` · clients: 0
![mock](crops/sheets/uss_ts-pointer_mock.png) ![unity](crops/sheets/uss_ts-pointer_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### uss:ts-pointer--look-arrow · ts-pointer--look-arrow
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:221` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-pointer--look-arrow_mock.png) ![unity](crops/sheets/uss_ts-pointer--look-arrow_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### uss:ts-pointer--look-chip · ts-pointer--look-chip
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:222` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-pointer--look-chip_mock.png) ![unity](crops/sheets/uss_ts-pointer--look-chip_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### uss:ts-pointer--look-dot · ts-pointer--look-dot
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:221` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-pointer--look-dot_mock.png) ![unity](crops/sheets/uss_ts-pointer--look-dot_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### uss:ts-pointer--role-guide · ts-pointer--role-guide
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:247` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-pointer--role-guide_mock.png) ![unity](crops/sheets/uss_ts-pointer--role-guide_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### uss:ts-pointer--role-media · ts-pointer--role-media
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:248` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-pointer--role-media_mock.png) ![unity](crops/sheets/uss_ts-pointer--role-media_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### uss:ts-pointer--role-play · ts-pointer--role-play
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:249` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-pointer--role-play_mock.png) ![unity](crops/sheets/uss_ts-pointer--role-play_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### uss:ts-pointer--role-save · ts-pointer--role-save
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:246` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-pointer--role-save_mock.png) ![unity](crops/sheets/uss_ts-pointer--role-save_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### uss:ts-pointer--role-story · ts-pointer--role-story
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:245` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-pointer--role-story_mock.png) ![unity](crops/sheets/uss_ts-pointer--role-story_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### uss:ts-pointer--target · ts-pointer--target
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:223` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-pointer--target_mock.png) ![unity](crops/sheets/uss_ts-pointer--target_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### uss:ts-pointer__arrow · ts-pointer__arrow
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:220` · clients: 0 · part
![mock](crops/sheets/uss_ts-pointer__arrow_mock.png) ![unity](crops/sheets/uss_ts-pointer__arrow_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### uss:ts-pointer__dot · ts-pointer__dot
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:219` · clients: 0 · part
![mock](crops/sheets/uss_ts-pointer__dot_mock.png) ![unity](crops/sheets/uss_ts-pointer__dot_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### uss:ts-pointer__far · ts-pointer__far
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:216` · clients: 0 · part
![mock](crops/sheets/uss_ts-pointer__far_mock.png) ![unity](crops/sheets/uss_ts-pointer__far_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### uss:ts-pointer__far--none · ts-pointer__far--none
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:217` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-pointer__far--none_mock.png) ![unity](crops/sheets/uss_ts-pointer__far--none_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

### uss:ts-pointer__name · ts-pointer__name
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:215` · clients: 0 · part
![mock](crops/sheets/uss_ts-pointer__name_mock.png) ![unity](crops/sheets/uss_ts-pointer__name_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; only KitUseAllowances), no mock DOM named pointer (v12/v11_mock.html), plan A.2 unused type

## uss:ts-subrow · ts-subrow
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:3` · clients: 1
![mock](crops/sheets/uss_ts-subrow_mock.png) ![unity](crops/sheets/uss_ts-subrow_unity.png)
Verdict: ✓ igual

### uss:ts-subrow--edge-arc · ts-subrow--edge-arc
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:69` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-subrow--edge-arc_mock.png) ![unity](crops/sheets/uss_ts-subrow--edge-arc_unity.png)
Verdict: apagar — 0 clients (grep edge-arc = 0), mock sub-row has no edge arc; plan A.2

### uss:ts-subrow--edge-arc-relief · ts-subrow--edge-arc-relief
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:70` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-subrow--edge-arc-relief_mock.png) ![unity](crops/sheets/uss_ts-subrow--edge-arc-relief_unity.png)
Verdict: apagar — 0 clients (grep edge-arc = 0), mock sub-row has no edge arc; plan A.2

### uss:ts-subrow--end · ts-subrow--end
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:48` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-subrow--end_mock.png) ![unity](crops/sheets/uss_ts-subrow--end_unity.png)
Verdict: ✓ igual

### uss:ts-subrow--head · ts-subrow--head
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:76` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-subrow--head_mock.png) ![unity](crops/sheets/uss_ts-subrow--head_unity.png)
Verdict: ✓ igual

### uss:ts-subrow--inner · ts-subrow--inner
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:290` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-subrow--inner_mock.png) ![unity](crops/sheets/uss_ts-subrow--inner_unity.png)
Verdict: ✓ igual

### uss:ts-subrow--keys-header · ts-subrow--keys-header
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:296` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-subrow--keys-header_mock.png) ![unity](crops/sheets/uss_ts-subrow--keys-header_unity.png)
Verdict: ✓ igual

### uss:ts-subrow--keys-tabs · ts-subrow--keys-tabs
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:296` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-subrow--keys-tabs_mock.png) ![unity](crops/sheets/uss_ts-subrow--keys-tabs_unity.png)
Verdict: ✓ igual

### uss:ts-subrow--layout-row · ts-subrow--layout-row
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:52` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-subrow--layout-row_mock.png) ![unity](crops/sheets/uss_ts-subrow--layout-row_unity.png)
Verdict: ✓ igual

### uss:ts-subrow--layout-scroll · ts-subrow--layout-scroll
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:44` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-subrow--layout-scroll_mock.png) ![unity](crops/sheets/uss_ts-subrow--layout-scroll_unity.png)
Verdict: ✓ igual

### uss:ts-subrow--lines-long · ts-subrow--lines-long
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:16` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-subrow--lines-long_mock.png) ![unity](crops/sheets/uss_ts-subrow--lines-long_unity.png)
Verdict: ✓ igual

### uss:ts-subrow--open · ts-subrow--open
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:18` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-subrow--open_mock.png) ![unity](crops/sheets/uss_ts-subrow--open_unity.png)
Verdict: ✓ igual

### uss:ts-subrow--over · ts-subrow--over
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:47` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-subrow--over_mock.png) ![unity](crops/sheets/uss_ts-subrow--over_unity.png)
Verdict: ✓ igual

### uss:ts-subrow--panel · ts-subrow--panel
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:315` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-subrow--panel_mock.png) ![unity](crops/sheets/uss_ts-subrow--panel_unity.png)
Verdict: ✓ igual

### uss:ts-subrow--period-outline · ts-subrow--period-outline
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:269` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-subrow--period-outline_mock.png) ![unity](crops/sheets/uss_ts-subrow--period-outline_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-subrow--period-raised · ts-subrow--period-raised
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:268` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-subrow--period-raised_mock.png) ![unity](crops/sheets/uss_ts-subrow--period-raised_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-subrow--periods · ts-subrow--periods
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:264` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-subrow--periods_mock.png) ![unity](crops/sheets/uss_ts-subrow--periods_unity.png)
Verdict: ✓ igual

### uss:ts-subrow--well-glow · ts-subrow--well-glow
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:263` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-subrow--well-glow_mock.png) ![unity](crops/sheets/uss_ts-subrow--well-glow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-subrow--well-raised · ts-subrow--well-raised
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:259` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-subrow--well-raised_mock.png) ![unity](crops/sheets/uss_ts-subrow--well-raised_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-subrow--well-sunk · ts-subrow--well-sunk
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:262` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-subrow--well-sunk_mock.png) ![unity](crops/sheets/uss_ts-subrow--well-sunk_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-subrow__arc · ts-subrow__arc
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:65` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__arc_mock.png) ![unity](crops/sheets/uss_ts-subrow__arc_unity.png)
Verdict: apagar — 0 clients (grep edge-arc = 0), mock sub-row has no edge arc; plan A.2

### uss:ts-subrow__cell · ts-subrow__cell
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:5` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__cell_mock.png) ![unity](crops/sheets/uss_ts-subrow__cell_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__cell--open · ts-subrow__cell--open
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:6` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-subrow__cell--open_mock.png) ![unity](crops/sheets/uss_ts-subrow__cell--open_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__close · ts-subrow__close
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:41` · clients: 3 · part
![mock](crops/sheets/uss_ts-subrow__close_mock.png) ![unity](crops/sheets/uss_ts-subrow__close_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__dot-cell · ts-subrow__dot-cell
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:278` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__dot-cell_mock.png) ![unity](crops/sheets/uss_ts-subrow__dot-cell_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__dots · ts-subrow__dots
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:274` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__dots_mock.png) ![unity](crops/sheets/uss_ts-subrow__dots_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__inner · ts-subrow__inner
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:260` · clients: 1 · part
![mock](crops/sheets/uss_ts-subrow__inner_mock.png) ![unity](crops/sheets/uss_ts-subrow__inner_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__inner-body · ts-subrow__inner-body
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:286` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__inner-body_mock.png) ![unity](crops/sheets/uss_ts-subrow__inner-body_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__inner-close · ts-subrow__inner-close
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:359` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__inner-close_mock.png) ![unity](crops/sheets/uss_ts-subrow__inner-close_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__inner-rule · ts-subrow__inner-rule
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:284` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__inner-rule_mock.png) ![unity](crops/sheets/uss_ts-subrow__inner-rule_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__inner-title · ts-subrow__inner-title
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:287` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__inner-title_mock.png) ![unity](crops/sheets/uss_ts-subrow__inner-title_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__key · ts-subrow__key
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:266` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__key_mock.png) ![unity](crops/sheets/uss_ts-subrow__key_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__key--on · ts-subrow__key--on
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:271` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-subrow__key--on_mock.png) ![unity](crops/sheets/uss_ts-subrow__key--on_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__key-words · ts-subrow__key-words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:267` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__key-words_mock.png) ![unity](crops/sheets/uss_ts-subrow__key-words_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__keys · ts-subrow__keys
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:265` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__keys_mock.png) ![unity](crops/sheets/uss_ts-subrow__keys_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__kind · ts-subrow__kind
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:51` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__kind_mock.png) ![unity](crops/sheets/uss_ts-subrow__kind_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__main · ts-subrow__main
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:4` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__main_mock.png) ![unity](crops/sheets/uss_ts-subrow__main_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__mist · ts-subrow__mist
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:46` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__mist_mock.png) ![unity](crops/sheets/uss_ts-subrow__mist_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__paper · ts-subrow__paper
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:40` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__paper_mock.png) ![unity](crops/sheets/uss_ts-subrow__paper_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__periods · ts-subrow__periods
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:258` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__periods_mock.png) ![unity](crops/sheets/uss_ts-subrow__periods_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__row · ts-subrow__row
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:17` · clients: 1 · part
![mock](crops/sheets/uss_ts-subrow__row_mock.png) ![unity](crops/sheets/uss_ts-subrow__row_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__rule · ts-subrow__rule
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:20` · clients: 1 · part
![mock](crops/sheets/uss_ts-subrow__rule_mock.png) ![unity](crops/sheets/uss_ts-subrow__rule_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__slide · ts-subrow__slide
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:43` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__slide_mock.png) ![unity](crops/sheets/uss_ts-subrow__slide_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__stop · ts-subrow__stop
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:279` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__stop_mock.png) ![unity](crops/sheets/uss_ts-subrow__stop_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__stop--moment · ts-subrow__stop--moment
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:290` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-subrow__stop--moment_mock.png) ![unity](crops/sheets/uss_ts-subrow__stop--moment_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__stop--on · ts-subrow__stop--on
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:282` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-subrow__stop--on_mock.png) ![unity](crops/sheets/uss_ts-subrow__stop--on_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__stop-line · ts-subrow__stop-line
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:280` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__stop-line_mock.png) ![unity](crops/sheets/uss_ts-subrow__stop-line_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__stop-mark · ts-subrow__stop-mark
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:289` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__stop-mark_mock.png) ![unity](crops/sheets/uss_ts-subrow__stop-mark_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__stop-words · ts-subrow__stop-words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:281` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__stop-words_mock.png) ![unity](crops/sheets/uss_ts-subrow__stop-words_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__subs · ts-subrow__subs
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:29` · clients: 1 · part
![mock](crops/sheets/uss_ts-subrow__subs_mock.png) ![unity](crops/sheets/uss_ts-subrow__subs_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__tab · ts-subrow__tab
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:7` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__tab_mock.png) ![unity](crops/sheets/uss_ts-subrow__tab_unity.png)
Verdict: ✓ igual

### uss:ts-subrow__track · ts-subrow__track
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:276` · clients: 0 · part
![mock](crops/sheets/uss_ts-subrow__track_mock.png) ![unity](crops/sheets/uss_ts-subrow__track_unity.png)
Verdict: ✓ igual

## uss:ts-timeline · ts-timeline
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:8` · clients: 1
![mock](crops/sheets/uss_ts-timeline_mock.png) ![unity](crops/sheets/uss_ts-timeline_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline--horizontal · ts-timeline--horizontal
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:182` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-timeline--horizontal_mock.png) ![unity](crops/sheets/uss_ts-timeline--horizontal_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline--lanes · ts-timeline--lanes
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:13` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-timeline--lanes_mock.png) ![unity](crops/sheets/uss_ts-timeline--lanes_unity.png)
Verdict: apagar — 0 clients (Media uses Periods, card block Events; grep TsTimeline.Lanes = 0), mock draws no lanes; plan A.2 (constructor default must move to Periods)

### uss:ts-timeline--periods · ts-timeline--periods
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:213` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-timeline--periods_mock.png) ![unity](crops/sheets/uss_ts-timeline--periods_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__card · ts-timeline__card
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:67` · clients: 0 · part
![mock](crops/sheets/uss_ts-timeline__card_mock.png) ![unity](crops/sheets/uss_ts-timeline__card_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__content · ts-timeline__content
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:99` · clients: 0 · part
![mock](crops/sheets/uss_ts-timeline__content_mock.png) ![unity](crops/sheets/uss_ts-timeline__content_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__date · ts-timeline__date
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:160` · clients: 0 · part
![mock](crops/sheets/uss_ts-timeline__date_mock.png) ![unity](crops/sheets/uss_ts-timeline__date_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__dot · ts-timeline__dot
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:143` · clients: 0 · part
![mock](crops/sheets/uss_ts-timeline__dot_mock.png) ![unity](crops/sheets/uss_ts-timeline__dot_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__event · ts-timeline__event
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:131` · clients: 0 · part
![mock](crops/sheets/uss_ts-timeline__event_mock.png) ![unity](crops/sheets/uss_ts-timeline__event_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__event-body · ts-timeline__event-body
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:154` · clients: 0 · part
![mock](crops/sheets/uss_ts-timeline__event-body_mock.png) ![unity](crops/sheets/uss_ts-timeline__event-body_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__event-marker · ts-timeline__event-marker
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:135` · clients: 0 · part
![mock](crops/sheets/uss_ts-timeline__event-marker_mock.png) ![unity](crops/sheets/uss_ts-timeline__event-marker_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__event-rail · ts-timeline__event-rail
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:148` · clients: 0 · part
![mock](crops/sheets/uss_ts-timeline__event-rail_mock.png) ![unity](crops/sheets/uss_ts-timeline__event-rail_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__head · ts-timeline__head
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:80` · clients: 0 · part
![mock](crops/sheets/uss_ts-timeline__head_mock.png) ![unity](crops/sheets/uss_ts-timeline__head_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__label · ts-timeline__label
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:85` · clients: 0 · part
![mock](crops/sheets/uss_ts-timeline__label_mock.png) ![unity](crops/sheets/uss_ts-timeline__label_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__lane · ts-timeline__lane
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:28` · clients: 0 · part
![mock](crops/sheets/uss_ts-timeline__lane_mock.png) ![unity](crops/sheets/uss_ts-timeline__lane_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__lane--first · ts-timeline__lane--first
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:34` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-timeline__lane--first_mock.png) ![unity](crops/sheets/uss_ts-timeline__lane--first_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__lane--now · ts-timeline__lane--now
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:39` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-timeline__lane--now_mock.png) ![unity](crops/sheets/uss_ts-timeline__lane--now_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__lane-marker · ts-timeline__lane-marker
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:43` · clients: 0 · part
![mock](crops/sheets/uss_ts-timeline__lane-marker_mock.png) ![unity](crops/sheets/uss_ts-timeline__lane-marker_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__lead · ts-timeline__lead
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:24` · clients: 0 · part
![mock](crops/sheets/uss_ts-timeline__lead_mock.png) ![unity](crops/sheets/uss_ts-timeline__lead_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__name · ts-timeline__name
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:91` · clients: 0 · part
![mock](crops/sheets/uss_ts-timeline__name_mock.png) ![unity](crops/sheets/uss_ts-timeline__name_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__now · ts-timeline__now
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:105` · clients: 0 · part
![mock](crops/sheets/uss_ts-timeline__now_mock.png) ![unity](crops/sheets/uss_ts-timeline__now_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__now--off · ts-timeline__now--off
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:217` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-timeline__now--off_mock.png) ![unity](crops/sheets/uss_ts-timeline__now--off_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__now-dash · ts-timeline__now-dash
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:9` · clients: 0 · part
![mock](crops/sheets/uss_ts-timeline__now-dash_mock.png) ![unity](crops/sheets/uss_ts-timeline__now-dash_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__now-tag · ts-timeline__now-tag
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:123` · clients: 0 · part
![mock](crops/sheets/uss_ts-timeline__now-tag_mock.png) ![unity](crops/sheets/uss_ts-timeline__now-tag_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__period · ts-timeline__period
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:221` · clients: 0 · part
![mock](crops/sheets/uss_ts-timeline__period_mock.png) ![unity](crops/sheets/uss_ts-timeline__period_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__period--first · ts-timeline__period--first
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:225` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-timeline__period--first_mock.png) ![unity](crops/sheets/uss_ts-timeline__period--first_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__rail · ts-timeline__rail
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:17` · clients: 0 · part
![mock](crops/sheets/uss_ts-timeline__rail_mock.png) ![unity](crops/sheets/uss_ts-timeline__rail_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__ring · ts-timeline__ring
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:50` · clients: 0 · part
![mock](crops/sheets/uss_ts-timeline__ring_mock.png) ![unity](crops/sheets/uss_ts-timeline__ring_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__title · ts-timeline__title
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:167` · clients: 0 · part
![mock](crops/sheets/uss_ts-timeline__title_mock.png) ![unity](crops/sheets/uss_ts-timeline__title_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-timeline__track-content · ts-timeline__track-content
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:176` · clients: 0 · part
![mock](crops/sheets/uss_ts-timeline__track-content_mock.png) ![unity](crops/sheets/uss_ts-timeline__track-content_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-topbar · ts-topbar
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:8` · clients: 1
![mock](crops/sheets/uss_ts-topbar_mock.png) ![unity](crops/sheets/uss_ts-topbar_unity.png)
Verdict: ✓ igual

### uss:ts-topbar--capsule · ts-topbar--capsule
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:73` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-topbar--capsule_mock.png) ![unity](crops/sheets/uss_ts-topbar--capsule_unity.png)
Verdict: ✓ igual

### uss:ts-topbar--in-panel · ts-topbar--in-panel
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:53` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-topbar--in-panel_mock.png) ![unity](crops/sheets/uss_ts-topbar--in-panel_unity.png)
Verdict: ✓ igual

### uss:ts-topbar--large · ts-topbar--large
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:50` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-topbar--large_mock.png) ![unity](crops/sheets/uss_ts-topbar--large_unity.png)
Verdict: ✓ igual

### uss:ts-topbar--low · ts-topbar--low
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:59` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-topbar--low_mock.png) ![unity](crops/sheets/uss_ts-topbar--low_unity.png)
Verdict: apagar — 0 clients (grep Compact/Low/SetMinimise = 0), no mock top bar uses it; plan A.2

### uss:ts-topbar--pinned · ts-topbar--pinned
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:61` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-topbar--pinned_mock.png) ![unity](crops/sheets/uss_ts-topbar--pinned_unity.png)
Verdict: ✓ igual

### uss:ts-topbar--pinned-in · ts-topbar--pinned-in
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:72` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-topbar--pinned-in_mock.png) ![unity](crops/sheets/uss_ts-topbar--pinned-in_unity.png)
Verdict: ✓ igual

### uss:ts-topbar__band-in · ts-topbar__band-in
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:307` · clients: 0 · part
![mock](crops/sheets/uss_ts-topbar__band-in_mock.png) ![unity](crops/sheets/uss_ts-topbar__band-in_unity.png)
Verdict: ✓ igual

### uss:ts-topbar__button · ts-topbar__button
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:21` · clients: 0 · part
![mock](crops/sheets/uss_ts-topbar__button_mock.png) ![unity](crops/sheets/uss_ts-topbar__button_unity.png)
Verdict: ✓ igual

### uss:ts-topbar__glow · ts-topbar__glow
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:306` · clients: 0 · part
![mock](crops/sheets/uss_ts-topbar__glow_mock.png) ![unity](crops/sheets/uss_ts-topbar__glow_unity.png)
Verdict: apagar — mock head discs carry no glow (v12_final_item); --ts-topbar-glow-drop retired in parity_after; 0 clients

### uss:ts-topbar__head · ts-topbar__head
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:29` · clients: 1 · part
![mock](crops/sheets/uss_ts-topbar__head_mock.png) ![unity](crops/sheets/uss_ts-topbar__head_unity.png)
Verdict: ✓ igual

### uss:ts-topbar__head--path-only · ts-topbar__head--path-only
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:51` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-topbar__head--path-only_mock.png) ![unity](crops/sheets/uss_ts-topbar__head--path-only_unity.png)
Verdict: ✓ igual

### uss:ts-topbar__large · ts-topbar__large
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:48` · clients: 0 · part
![mock](crops/sheets/uss_ts-topbar__large_mock.png) ![unity](crops/sheets/uss_ts-topbar__large_unity.png)
Verdict: ✓ igual

### uss:ts-topbar__lead · ts-topbar__lead
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:23` · clients: 0 · part
![mock](crops/sheets/uss_ts-topbar__lead_mock.png) ![unity](crops/sheets/uss_ts-topbar__lead_unity.png)
Verdict: ✓ igual

### uss:ts-topbar__line · ts-topbar__line
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:302` · clients: 0 · part
![mock](crops/sheets/uss_ts-topbar__line_mock.png) ![unity](crops/sheets/uss_ts-topbar__line_unity.png)
Verdict: ✓ igual

### uss:ts-topbar__line-hand · ts-topbar__line-hand
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:304` · clients: 0 · part
![mock](crops/sheets/uss_ts-topbar__line-hand_mock.png) ![unity](crops/sheets/uss_ts-topbar__line-hand_unity.png)
Verdict: ✓ igual

### uss:ts-topbar__row · ts-topbar__row
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:15` · clients: 0 · part
![mock](crops/sheets/uss_ts-topbar__row_mock.png) ![unity](crops/sheets/uss_ts-topbar__row_unity.png)
Verdict: ✓ igual

### uss:ts-topbar__subtitle · ts-topbar__subtitle
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:47` · clients: 0 · part
![mock](crops/sheets/uss_ts-topbar__subtitle_mock.png) ![unity](crops/sheets/uss_ts-topbar__subtitle_unity.png)
Verdict: ✓ igual

### uss:ts-topbar__title · ts-topbar__title
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:39` · clients: 0 · part
![mock](crops/sheets/uss_ts-topbar__title_mock.png) ![unity](crops/sheets/uss_ts-topbar__title_unity.png)
Verdict: ✓ igual

### uss:ts-topbar__title--out · ts-topbar__title--out
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:46` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-topbar__title--out_mock.png) ![unity](crops/sheets/uss_ts-topbar__title--out_unity.png)
Verdict: ✓ igual

### uss:ts-topbar__trail · ts-topbar__trail
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:24` · clients: 0 · part
![mock](crops/sheets/uss_ts-topbar__trail_mock.png) ![unity](crops/sheets/uss_ts-topbar__trail_unity.png)
Verdict: ✓ igual

### uss:ts-topbar__where · ts-topbar__where
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:22` · clients: 0 · part
![mock](crops/sheets/uss_ts-topbar__where_mock.png) ![unity](crops/sheets/uss_ts-topbar__where_unity.png)
Verdict: ✓ igual

## uss:ts-touch-catdot · ts-touch-catdot
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss:244` · clients: 0
![mock](crops/sheets/uss_ts-touch-catdot_mock.png) ![unity](crops/sheets/uss_ts-touch-catdot_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-chevron-* · --ts-chevron-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:87` · clients: 1 · 8 names, e.g. --ts-chevron-face, --ts-chevron-secondary-alpha, --ts-chevron-breath
![mock](crops/sheets/tok_--ts-chevron-_mock.png) ![unity](crops/sheets/tok_--ts-chevron-_unity.png)
Verdict: ✓ igual

## tok:--ts-commands-* · --ts-commands-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:554` · clients: 1 · 23 names, e.g. --ts-commands-item-inset, --ts-commands-all-inset, --ts-commands-item-radius
![mock](crops/sheets/tok_--ts-commands-_mock.png) ![unity](crops/sheets/tok_--ts-commands-_unity.png)
Verdict: ✓ igual

## tok:--ts-itembar-* · --ts-itembar-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:301` · clients: 0 · 9 names, e.g. --ts-itembar-thumb, --ts-itembar-thumb-radius, --ts-itembar-gap
![mock](crops/sheets/tok_--ts-itembar-_mock.png) ![unity](crops/sheets/tok_--ts-itembar-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-navbar-* · --ts-navbar-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:261` · clients: 13 · 32 names, e.g. --ts-navbar-pad, --ts-navbar-icon, --ts-navbar-disc-icon-raised
![mock](crops/sheets/tok_--ts-navbar-_mock.png) ![unity](crops/sheets/tok_--ts-navbar-_unity.png)
Verdict: ✓ igual

## tok:--ts-period-* · --ts-period-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:566` · clients: 0 · 13 names, e.g. --ts-period-pad-x, --ts-period-pad-y, --ts-period-radius
![mock](crops/sheets/tok_--ts-period-_mock.png) ![unity](crops/sheets/tok_--ts-period-_unity.png)
Verdict: ✓ igual

## tok:--ts-subrow-* · --ts-subrow-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:197` · clients: 0 · 41 names, e.g. --ts-subrow-close, --ts-subrow-close-icon, --ts-subrow-kind-pad-top
![mock](crops/sheets/tok_--ts-subrow-_mock.png) ![unity](crops/sheets/tok_--ts-subrow-_unity.png)
Verdict: ✓ igual

## tok:--ts-topbar-* · --ts-topbar-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:236` · clients: 2 · 12 names, e.g. --ts-topbar-fade, --ts-topbar-under, --ts-topbar-gradient-ramp
![mock](crops/sheets/tok_--ts-topbar-_mock.png) ![unity](crops/sheets/tok_--ts-topbar-_unity.png)
Verdict: ✓ igual

## page:Nav · Nav
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return Nav(backdrop)
![mock](crops/sheets/page_Nav_mock.png) ![unity](crops/sheets/page_Nav_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:PageBars · PageBars
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return PageBars(backdrop)
![mock](crops/sheets/page_PageBars_mock.png) ![unity](crops/sheets/page_PageBars_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:Timeline · Timeline
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return ComponentGalleryTimeline.Build(backdrop)
![mock](crops/sheets/page_Timeline_mock.png) ![unity](crops/sheets/page_Timeline_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:DemoSubRow · DemoSubRow
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return ComponentGalleryDemoPages.SubRowPage(backdrop
![mock](crops/sheets/page_DemoSubRow_mock.png) ![unity](crops/sheets/page_DemoSubRow_unity.png)
Verdict: apagar — old pre-V12 demo page, 0 clients; screen kept by DemoV12Item / DemoV12SubRow / Timeline catalogue (plan A.3, C3, accepted in checklist)

## page:DemoCommands · DemoCommands
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return ComponentGalleryDemoPages.CommandsPage(backdrop
![mock](crops/sheets/page_DemoCommands_mock.png) ![unity](crops/sheets/page_DemoCommands_unity.png)
Verdict: apagar — old pre-V12 demo page, 0 clients; screen kept by DemoV12Item / DemoV12SubRow / Timeline catalogue (plan A.3, C3, accepted in checklist)

## page:DemoTimeline · DemoTimeline
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return ComponentGalleryDemoPages.TimelinePage(backdrop
![mock](crops/sheets/page_DemoTimeline_mock.png) ![unity](crops/sheets/page_DemoTimeline_unity.png)
Verdict: apagar — old pre-V12 demo page, 0 clients; screen kept by DemoV12Item / DemoV12SubRow / Timeline catalogue (plan A.3, C3, accepted in checklist)

## page:DemoV12CardBar · DemoV12CardBar
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryV12Page.cs: CardBarFrame(wall)
![mock](crops/sheets/page_DemoV12CardBar_mock.png) ![unity](crops/sheets/page_DemoV12CardBar_unity.png)
Verdict: ✓ igual

## page:DemoV12HomeBar · DemoV12HomeBar
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryV12Page.cs: HomeBarFrame(wall)
![mock](crops/sheets/page_DemoV12HomeBar_mock.png) ![unity](crops/sheets/page_DemoV12HomeBar_unity.png)
Verdict: ✓ igual

## page:DemoV12SubRow · DemoV12SubRow
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryV12Page.cs: SubRowFrame(wall)
![mock](crops/sheets/page_DemoV12SubRow_mock.png) ![unity](crops/sheets/page_DemoV12SubRow_unity.png)
Verdict: ✓ igual

# controls/fields/choice/progress

## type:TsChoice · TsChoice
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsChoice.cs:11` · clients: 15 · class
![mock](crops/sheets/type_TsChoice_mock.png) ![unity](crops/sheets/type_TsChoice_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsChoice/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsChoice.cs:14` · const = "ts-choice"
![mock](crops/sheets/type_TsChoice_mock.png) ![unity](crops/sheets/type_TsChoice_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsChoice/const:Layouts · Layouts
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsChoice.cs:15` · const = { "list", "grid" }
![mock](crops/sheets/type_TsChoice_mock.png) ![unity](crops/sheets/type_TsChoice_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsChoice/variant:Layout · Layout
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsChoice.cs:31` · variant
![mock](crops/sheets/type_TsChoice_mock.png) ![unity](crops/sheets/type_TsChoice_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsDivider · TsDivider
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsDivider.cs:11` · clients: 0 · class
![mock](crops/sheets/type_TsDivider_mock.png) ![unity](crops/sheets/type_TsDivider_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsDivider/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsDivider.cs:14` · const = "ts-divider"
![mock](crops/sheets/type_TsDivider_mock.png) ![unity](crops/sheets/type_TsDivider_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsDivider/const:Hair · Hair
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsDivider.cs:15` · const = "hair"
![mock](crops/sheets/type_TsDivider_mock.png) ![unity](crops/sheets/type_TsDivider_unity.png)
Verdict: apagar — Hair form: 0 clients (grep 0 outside Tests/KitFormsTests), plan A.2 unused variant; mock grey (the mock `.rule` is the period-rule, not a TsDivider)

### type:TsDivider/const:Track · Track
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsDivider.cs:15` · const = "track"
![mock](crops/sheets/type_TsDivider_mock.png) ![unity](crops/sheets/type_TsDivider_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsDivider/const:Rail · Rail
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsDivider.cs:15` · const = "rail"
![mock](crops/sheets/type_TsDivider_mock.png) ![unity](crops/sheets/type_TsDivider_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsDivider/const:Forms · Forms
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsDivider.cs:16` · const = { Hair, Track, Rail }
![mock](crops/sheets/type_TsDivider_mock.png) ![unity](crops/sheets/type_TsDivider_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsDivider/variant:Form · Form
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsDivider.cs:30` · variant
![mock](crops/sheets/type_TsDivider_mock.png) ![unity](crops/sheets/type_TsDivider_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsDots · TsDots
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsDots.cs:11` · clients: 11 · class
![mock](crops/sheets/type_TsDots_mock.png) ![unity](crops/sheets/type_TsDots_unity.png)
Verdict: ≠ corrigir — mock pill is a raised glass capsule with rim + Playful hand line; Unity pill is flat scrim without rim/hand line (paints own glass, Messages.uss:116) — owner: TsSurface glass (--ts-glass-panel) via TsDots pill

### type:TsDots/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsDots.cs:14` · const = "ts-dots"
![mock](crops/sheets/type_TsDots_mock.png) ![unity](crops/sheets/type_TsDots_unity.png)
Verdict: ≠ corrigir — mock pill is a raised glass capsule with rim + Playful hand line; Unity pill is flat scrim without rim/hand line (paints own glass, Messages.uss:116) — owner: TsSurface glass (--ts-glass-panel) via TsDots pill

### type:TsDots/const:Shapes · Shapes
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsDots.cs:15` · const = { "steps", "round" }
![mock](crops/sheets/type_TsDots_mock.png) ![unity](crops/sheets/type_TsDots_unity.png)
Verdict: ✓ igual

### type:TsDots/variant:Shape · Shape
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsDots.cs:37` · variant
![mock](crops/sheets/type_TsDots_mock.png) ![unity](crops/sheets/type_TsDots_unity.png)
Verdict: ✓ igual

### type:TsDots/variant:Upto · Upto
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsDots.cs:45` · variant
![mock](crops/sheets/type_TsDots_mock.png) ![unity](crops/sheets/type_TsDots_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsDots/variant:CountText · CountText
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsDots.cs:53` · variant
![mock](crops/sheets/type_TsDots_mock.png) ![unity](crops/sheets/type_TsDots_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsField · TsField
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:14` · clients: 15 · class
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:17` · const = "ts-field"
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/const:Kinds · Kinds
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:18` · const = { "text", "search", "button" }
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/const:Sizes · Sizes
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:19` · const = { "regular", "compact" }
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/const:Forms · Forms
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:20` · const = { "plain", "outlined" }
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: apagar — plain/outlined Form and LabelWords: 0 clients (grep 0 outside Services/Dev/Tests), plan A.2 unused variants; mock grey

### type:TsField/const:Contexts · Contexts
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:21` · const = { "content", "chrome" }
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/const:Materials · Materials
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:22` · const = { "glass", "solid" }
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/const:States · States
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:23` · const = { "focus", "error", "disabled", "loading" }
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: 🔴 Decisão: field states focus/error/disabled/loading have 0 clients and no mockup, plan A.2 lists them unused — A) delete all (a text field then has no error look) B) keep focus+error+disabled, delete loading+spinner (recommended: onboarding/Editor name forms will need validation) C) keep all as catalogue

### type:TsField/const:Lifts · Lifts
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:24` · const = { "raised" }
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/part:OpenHalo · OpenHalo
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:102` · part
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/const:OpenHaloToken · OpenHaloToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:103` · const = "--ts-field-open-halo"
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/variant:Lead · Lead
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:106` · variant
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/variant:Rest · Rest
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:107` · variant
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/variant:Size · Size
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:108` · variant
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/variant:Chosen · Chosen
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:109` · variant
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/variant:Open · Open
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:110` · variant
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/const:DotToken · DotToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:114` · const = TsText.WallDotToken
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/variant:Kind · Kind
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:202` · variant
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/variant:Form · Form
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:203` · variant
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: apagar — plain/outlined Form and LabelWords: 0 clients (grep 0 outside Services/Dev/Tests), plan A.2 unused variants; mock grey

### type:TsField/variant:Context · Context
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:204` · variant
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/variant:Material · Material
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:205` · variant
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/variant:State · State
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:206` · variant
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: 🔴 Decisão: field states focus/error/disabled/loading have 0 clients and no mockup, plan A.2 lists them unused — A) delete all (a text field then has no error look) B) keep focus+error+disabled, delete loading+spinner (recommended: onboarding/Editor name forms will need validation) C) keep all as catalogue

### type:TsField/variant:Value · Value
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:207` · variant
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/variant:Placeholder · Placeholder
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:208` · variant
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/variant:PlaceholderShort · PlaceholderShort
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:210` · variant
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/variant:Lines · Lines
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:214` · variant
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/variant:Lift · Lift
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:230` · variant
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsField/variant:LabelWords · LabelWords
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:231` · variant
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: apagar — plain/outlined Form and LabelWords: 0 clients (grep 0 outside Services/Dev/Tests), plan A.2 unused variants; mock grey

### type:TsField/variant:Error · Error
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/TsField.cs:233` · variant
![mock](crops/sheets/type_TsField_mock.png) ![unity](crops/sheets/type_TsField_unity.png)
Verdict: 🔴 Decisão: field states focus/error/disabled/loading have 0 clients and no mockup, plan A.2 lists them unused — A) delete all (a text field then has no error look) B) keep focus+error+disabled, delete loading+spinner (recommended: onboarding/Editor name forms will need validation) C) keep all as catalogue

## type:TsList · TsList
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsList.cs:9` · clients: 0 · class
![mock](crops/sheets/type_TsList_mock.png) ![unity](crops/sheets/type_TsList_unity.png)
Verdict: apagar — 0 clients, mock grey and mock DOM has no ts-list; only ComponentKitViewTests:197 builds it (grep Framework/Apps outside Services/Dev/Tests: 0)

### type:TsList/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsList.cs:12` · const = "ts-list"
![mock](crops/sheets/type_TsList_mock.png) ![unity](crops/sheets/type_TsList_unity.png)
Verdict: apagar — 0 clients, mock grey and mock DOM has no ts-list; only ComponentKitViewTests:197 builds it (grep Framework/Apps outside Services/Dev/Tests: 0)

### type:TsList/const:Dividers · Dividers
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsList.cs:13` · const = { "full", "none" }
![mock](crops/sheets/type_TsList_mock.png) ![unity](crops/sheets/type_TsList_unity.png)
Verdict: apagar — 0 clients, mock grey and mock DOM has no ts-list; only ComponentKitViewTests:197 builds it (grep Framework/Apps outside Services/Dev/Tests: 0)

### type:TsList/variant:DividerStyle · DividerStyle
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsList.cs:31` · variant
![mock](crops/sheets/type_TsList_mock.png) ![unity](crops/sheets/type_TsList_unity.png)
Verdict: apagar — 0 clients, mock grey and mock DOM has no ts-list; only ComponentKitViewTests:197 builds it (grep Framework/Apps outside Services/Dev/Tests: 0)

## type:TsListRow · TsListRow
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsListRow.cs:10` · clients: 19 · class
![mock](crops/sheets/type_TsListRow_mock.png) ![unity](crops/sheets/type_TsListRow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsListRow/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsListRow.cs:13` · const = "ts-row"
![mock](crops/sheets/type_TsListRow_mock.png) ![unity](crops/sheets/type_TsListRow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsListRow/const:BareClass · BareClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsListRow.cs:53` · const = Block + "--bare"
![mock](crops/sheets/type_TsListRow_mock.png) ![unity](crops/sheets/type_TsListRow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsListRow/variant:Bare · Bare
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsListRow.cs:54` · variant
![mock](crops/sheets/type_TsListRow_mock.png) ![unity](crops/sheets/type_TsListRow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsListRow/variant:Line · Line
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsListRow.cs:59` · variant
![mock](crops/sheets/type_TsListRow_mock.png) ![unity](crops/sheets/type_TsListRow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsListRow/variant:Icon · Icon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsListRow.cs:72` · variant
![mock](crops/sheets/type_TsListRow_mock.png) ![unity](crops/sheets/type_TsListRow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsListRow/variant:Picture · Picture
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsListRow.cs:85` · variant
![mock](crops/sheets/type_TsListRow_mock.png) ![unity](crops/sheets/type_TsListRow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsListRow/variant:Expanded · Expanded
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsListRow.cs:97` · variant
![mock](crops/sheets/type_TsListRow_mock.png) ![unity](crops/sheets/type_TsListRow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsListRow/variant:About · About
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsListRow.cs:100` · variant
![mock](crops/sheets/type_TsListRow_mock.png) ![unity](crops/sheets/type_TsListRow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsListRow/variant:Progress · Progress
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsListRow.cs:114` · variant
![mock](crops/sheets/type_TsListRow_mock.png) ![unity](crops/sheets/type_TsListRow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsListRow/const:EndDiscClass · EndDiscClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsListRow.cs:138` · const = "ts-row__end--disc"
![mock](crops/sheets/type_TsListRow_mock.png) ![unity](crops/sheets/type_TsListRow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsListRow/variant:Trailing · Trailing
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsListRow.cs:141` · variant
![mock](crops/sheets/type_TsListRow_mock.png) ![unity](crops/sheets/type_TsListRow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsOpenRow · TsOpenRow
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsOpenRow.cs:14` · clients: 6 · class
![mock](crops/sheets/type_TsOpenRow_mock.png) ![unity](crops/sheets/type_TsOpenRow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsOpenRow/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsOpenRow.cs:16` · const = "ts-open-row"
![mock](crops/sheets/type_TsOpenRow_mock.png) ![unity](crops/sheets/type_TsOpenRow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsOpenRow/const:Plain · Plain
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsOpenRow.cs:17` · const = OpenRowMotionRule.Plain
![mock](crops/sheets/type_TsOpenRow_mock.png) ![unity](crops/sheets/type_TsOpenRow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsOpenRow/const:Nudge · Nudge
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsOpenRow.cs:17` · const = OpenRowMotionRule.Nudge
![mock](crops/sheets/type_TsOpenRow_mock.png) ![unity](crops/sheets/type_TsOpenRow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsOpenRow/const:Shine · Shine
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsOpenRow.cs:17` · const = OpenRowMotionRule.Shine
![mock](crops/sheets/type_TsOpenRow_mock.png) ![unity](crops/sheets/type_TsOpenRow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsOpenRow/const:Emphases · Emphases
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsOpenRow.cs:18` · const = OpenRowMotionRule.Emphases
![mock](crops/sheets/type_TsOpenRow_mock.png) ![unity](crops/sheets/type_TsOpenRow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsOpenRow/part:Words · Words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsOpenRow.cs:22` · part
![mock](crops/sheets/type_TsOpenRow_mock.png) ![unity](crops/sheets/type_TsOpenRow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsOpenRow/part:Chevron · Chevron
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsOpenRow.cs:23` · part
![mock](crops/sheets/type_TsOpenRow_mock.png) ![unity](crops/sheets/type_TsOpenRow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsOpenRow/variant:Clock · Clock
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsOpenRow.cs:27` · variant
![mock](crops/sheets/type_TsOpenRow_mock.png) ![unity](crops/sheets/type_TsOpenRow_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsProgress · TsProgress
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsProgress.cs:21` · clients: 23 · class
![mock](crops/sheets/type_TsProgress_mock.png) ![unity](crops/sheets/type_TsProgress_unity.png)
Verdict: ≠ corrigir — mock bar sits in a recessed track with rim (well) and a full pill fill; Unity track is a thin flat line without well relief — owner: --ts-progress-track / ts-progress__track (Messages.uss:261, Media.uss:267)

### type:TsProgress/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsProgress.cs:24` · const = "ts-progress"
![mock](crops/sheets/type_TsProgress_mock.png) ![unity](crops/sheets/type_TsProgress_unity.png)
Verdict: ≠ corrigir — mock bar sits in a recessed track with rim (well) and a full pill fill; Unity track is a thin flat line without well relief — owner: --ts-progress-track / ts-progress__track (Messages.uss:261,Media.uss:267)

### type:TsProgress/const:Shapes · Shapes
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsProgress.cs:25` · const = { "bar", "segments", "ring", "time" }
![mock](crops/sheets/type_TsProgress_mock.png) ![unity](crops/sheets/type_TsProgress_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsProgress/variant:Value · Value
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsProgress.cs:93` · variant
![mock](crops/sheets/type_TsProgress_mock.png) ![unity](crops/sheets/type_TsProgress_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsProgress/variant:Listening · Listening
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsProgress.cs:96` · variant
![mock](crops/sheets/type_TsProgress_mock.png) ![unity](crops/sheets/type_TsProgress_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsProgress/variant:CountWords · CountWords
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsProgress.cs:106` · variant
![mock](crops/sheets/type_TsProgress_mock.png) ![unity](crops/sheets/type_TsProgress_unity.png)
Verdict: apagar — ring/CountWords: 0 clients (grep outside Services: 0), plan A.2 «Round progress» = TsProgress.StrokeArc only; mock grey

## type:TsSegmented · TsSegmented
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/TsSegmented.cs:15` · clients: 25 · class
![mock](crops/sheets/type_TsSegmented_mock.png) ![unity](crops/sheets/type_TsSegmented_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsSegmented/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/TsSegmented.cs:18` · const = "ts-seg"
![mock](crops/sheets/type_TsSegmented_mock.png) ![unity](crops/sheets/type_TsSegmented_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsSegmented/const:Selections · Selections
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/TsSegmented.cs:19` · const = { "thumb", "fill", "auto" }
![mock](crops/sheets/type_TsSegmented_mock.png) ![unity](crops/sheets/type_TsSegmented_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsSegmented/const:Sizes · Sizes
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/TsSegmented.cs:20` · const = { "regular", "compact" }
![mock](crops/sheets/type_TsSegmented_mock.png) ![unity](crops/sheets/type_TsSegmented_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsSegmented/variant:Selected · Selected
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/TsSegmented.cs:54` · variant
![mock](crops/sheets/type_TsSegmented_mock.png) ![unity](crops/sheets/type_TsSegmented_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsSegmented/variant:Size · Size
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/TsSegmented.cs:65` · variant
![mock](crops/sheets/type_TsSegmented_mock.png) ![unity](crops/sheets/type_TsSegmented_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsSlider · TsSlider
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/TsSlider.cs:10` · clients: 6 · class
![mock](crops/sheets/type_TsSlider_mock.png) ![unity](crops/sheets/type_TsSlider_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsSlider/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/TsSlider.cs:13` · const = "ts-slider"
![mock](crops/sheets/type_TsSlider_mock.png) ![unity](crops/sheets/type_TsSlider_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsSlider/variant:Value · Value
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/TsSlider.cs:57` · variant
![mock](crops/sheets/type_TsSlider_mock.png) ![unity](crops/sheets/type_TsSlider_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsSwitch · TsSwitch
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/TsSwitch.cs:8` · clients: 5 · class
![mock](crops/sheets/type_TsSwitch_mock.png) ![unity](crops/sheets/type_TsSwitch_unity.png)
Verdict: ≠ corrigir — mock track has a double bezel (grooved well ring + outer light rim, light and dark) while Unity track is a flat fill without rim/inner groove — owner: --ts-track-volume / ts-switch__track-volume (Controls.uss:144)

### type:TsSwitch/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/TsSwitch.cs:11` · const = "ts-switch"
![mock](crops/sheets/type_TsSwitch_mock.png) ![unity](crops/sheets/type_TsSwitch_unity.png)
Verdict: ≠ corrigir — mock track has a double bezel (grooved well ring + outer light rim, light and dark) while Unity track is a flat fill without rim/inner groove — owner: --ts-track-volume / ts-switch__track-volume (Controls.uss:144)
Nota: knob matches (glossy rim); parity row --ts-track-volume is `no-mock`, so the mock bezel is not mapped to a token yet.

## uss:ts-choice · ts-choice
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:5` · clients: 2
![mock](crops/sheets/uss_ts-choice_mock.png) ![unity](crops/sheets/uss_ts-choice_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-choice--grid · ts-choice--grid
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:6` · clients: 2 · modifier
![mock](crops/sheets/uss_ts-choice--grid_mock.png) ![unity](crops/sheets/uss_ts-choice--grid_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-choice__icon · ts-choice__icon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:23` · clients: 1 · part
![mock](crops/sheets/uss_ts-choice__icon_mock.png) ![unity](crops/sheets/uss_ts-choice__icon_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-choice__mark · ts-choice__mark
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:35` · clients: 1 · part
![mock](crops/sheets/uss_ts-choice__mark_mock.png) ![unity](crops/sheets/uss_ts-choice__mark_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-choice__opt · ts-choice__opt
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:8` · clients: 1 · part
![mock](crops/sheets/uss_ts-choice__opt_mock.png) ![unity](crops/sheets/uss_ts-choice__opt_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-choice__opt--on · ts-choice__opt--on
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:49` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-choice__opt--on_mock.png) ![unity](crops/sheets/uss_ts-choice__opt--on_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-choice__sub · ts-choice__sub
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:21` · clients: 1 · part
![mock](crops/sheets/uss_ts-choice__sub_mock.png) ![unity](crops/sheets/uss_ts-choice__sub_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-choice__text · ts-choice__text
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:18` · clients: 0 · part
![mock](crops/sheets/uss_ts-choice__text_mock.png) ![unity](crops/sheets/uss_ts-choice__text_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-choice__words · ts-choice__words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:20` · clients: 0 · part
![mock](crops/sheets/uss_ts-choice__words_mock.png) ![unity](crops/sheets/uss_ts-choice__words_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-divider · ts-divider
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:152` · clients: 0
![mock](crops/sheets/uss_ts-divider_mock.png) ![unity](crops/sheets/uss_ts-divider_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-divider--across · ts-divider--across
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:152` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-divider--across_mock.png) ![unity](crops/sheets/uss_ts-divider--across_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-divider--down · ts-divider--down
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:155` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-divider--down_mock.png) ![unity](crops/sheets/uss_ts-divider--down_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-divider--hair · ts-divider--hair
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:149` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-divider--hair_mock.png) ![unity](crops/sheets/uss_ts-divider--hair_unity.png)
Verdict: apagar — Hair form: 0 clients (grep 0 outside Tests/KitFormsTests), plan A.2 unused variant; mock grey (the mock `.rule` is the period-rule, not a TsDivider)

### uss:ts-divider--rail · ts-divider--rail
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:151` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-divider--rail_mock.png) ![unity](crops/sheets/uss_ts-divider--rail_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-divider--track · ts-divider--track
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:150` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-divider--track_mock.png) ![unity](crops/sheets/uss_ts-divider--track_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-dots · ts-dots
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:85` · clients: 1
![mock](crops/sheets/uss_ts-dots_mock.png) ![unity](crops/sheets/uss_ts-dots_unity.png)
Verdict: ≠ corrigir — mock pill is a raised glass capsule with rim + Playful hand line; Unity pill is flat scrim without rim/hand line (paints own glass, Messages.uss:116) — owner: TsSurface glass (--ts-glass-panel) via TsDots pill

### uss:ts-dots--on-scrim · ts-dots--on-scrim
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:108` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-dots--on-scrim_mock.png) ![unity](crops/sheets/uss_ts-dots--on-scrim_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-dots--pill · ts-dots--pill
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:110` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-dots--pill_mock.png) ![unity](crops/sheets/uss_ts-dots--pill_unity.png)
Verdict: ≠ corrigir — mock pill is a raised glass capsule with rim + Playful hand line; Unity pill is flat scrim without rim/hand line (paints own glass, Messages.uss:116) — owner: TsSurface glass (--ts-glass-panel) via TsDots pill

### uss:ts-dots--round · ts-dots--round
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:98` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-dots--round_mock.png) ![unity](crops/sheets/uss_ts-dots--round_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-dots__count · ts-dots__count
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:97` · clients: 0 · part
![mock](crops/sheets/uss_ts-dots__count_mock.png) ![unity](crops/sheets/uss_ts-dots__count_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-dots__dot · ts-dots__dot
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:86` · clients: 0 · part
![mock](crops/sheets/uss_ts-dots__dot_mock.png) ![unity](crops/sheets/uss_ts-dots__dot_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-dots__dot--now · ts-dots__dot--now
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:96` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-dots__dot--now_mock.png) ![unity](crops/sheets/uss_ts-dots__dot--now_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-field · ts-field
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:5` · clients: 1
![mock](crops/sheets/uss_ts-field_mock.png) ![unity](crops/sheets/uss_ts-field_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-field--button · ts-field--button
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:71` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-field--button_mock.png) ![unity](crops/sheets/uss_ts-field--button_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-field--chosen · ts-field--chosen
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:89` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-field--chosen_mock.png) ![unity](crops/sheets/uss_ts-field--chosen_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-field--chrome · ts-field--chrome
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:50` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-field--chrome_mock.png) ![unity](crops/sheets/uss_ts-field--chrome_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-field--compact · ts-field--compact
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:84` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-field--compact_mock.png) ![unity](crops/sheets/uss_ts-field--compact_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-field--disabled · ts-field--disabled
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:46` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-field--disabled_mock.png) ![unity](crops/sheets/uss_ts-field--disabled_unity.png)
Verdict: 🔴 Decisão: field states focus/error/disabled/loading have 0 clients and no mockup, plan A.2 lists them unused — A) delete all (a text field then has no error look) B) keep focus+error+disabled, delete loading+spinner (recommended: onboarding/Editor name forms will need validation) C) keep all as catalogue

### uss:ts-field--error · ts-field--error
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:45` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-field--error_mock.png) ![unity](crops/sheets/uss_ts-field--error_unity.png)
Verdict: 🔴 Decisão: field states focus/error/disabled/loading have 0 clients and no mockup, plan A.2 lists them unused — A) delete all (a text field then has no error look) B) keep focus+error+disabled, delete loading+spinner (recommended: onboarding/Editor name forms will need validation) C) keep all as catalogue

### uss:ts-field--focus · ts-field--focus
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:44` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-field--focus_mock.png) ![unity](crops/sheets/uss_ts-field--focus_unity.png)
Verdict: 🔴 Decisão: field states focus/error/disabled/loading have 0 clients and no mockup, plan A.2 lists them unused — A) delete all (a text field then has no error look) B) keep focus+error+disabled, delete loading+spinner (recommended: onboarding/Editor name forms will need validation) C) keep all as catalogue

### uss:ts-field--focused · ts-field--focused
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:44` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-field--focused_mock.png) ![unity](crops/sheets/uss_ts-field--focused_unity.png)
Verdict: 🔴 Decisão: field states focus/error/disabled/loading have 0 clients and no mockup, plan A.2 lists them unused — A) delete all (a text field then has no error look) B) keep focus+error+disabled, delete loading+spinner (recommended: onboarding/Editor name forms will need validation) C) keep all as catalogue

### uss:ts-field--form-outlined · ts-field--form-outlined
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:28` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-field--form-outlined_mock.png) ![unity](crops/sheets/uss_ts-field--form-outlined_unity.png)
Verdict: apagar — plain/outlined Form and LabelWords: 0 clients (grep 0 outside Services/Dev/Tests), plan A.2 unused variants; mock grey

### uss:ts-field--form-plain · ts-field--form-plain
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:133` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-field--form-plain_mock.png) ![unity](crops/sheets/uss_ts-field--form-plain_unity.png)
Verdict: apagar — plain/outlined Form and LabelWords: 0 clients (grep 0 outside Services/Dev/Tests), plan A.2 unused variants; mock grey

### uss:ts-field--lift-raised · ts-field--lift-raised
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:104` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-field--lift-raised_mock.png) ![unity](crops/sheets/uss_ts-field--lift-raised_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-field--material-glass · ts-field--material-glass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:135` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-field--material-glass_mock.png) ![unity](crops/sheets/uss_ts-field--material-glass_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-field--material-solid · ts-field--material-solid
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:51` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-field--material-solid_mock.png) ![unity](crops/sheets/uss_ts-field--material-solid_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-field--multiline · ts-field--multiline
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:95` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-field--multiline_mock.png) ![unity](crops/sheets/uss_ts-field--multiline_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-field--open · ts-field--open
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:124` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-field--open_mock.png) ![unity](crops/sheets/uss_ts-field--open_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-field--search · ts-field--search
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:21` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-field--search_mock.png) ![unity](crops/sheets/uss_ts-field--search_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-field--tools · ts-field--tools
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:66` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-field--tools_mock.png) ![unity](crops/sheets/uss_ts-field--tools_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-field__clear · ts-field__clear
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:42` · clients: 0 · part
![mock](crops/sheets/uss_ts-field__clear_mock.png) ![unity](crops/sheets/uss_ts-field__clear_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-field__filter · ts-field__filter
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:87` · clients: 0 · part
![mock](crops/sheets/uss_ts-field__filter_mock.png) ![unity](crops/sheets/uss_ts-field__filter_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-field__glass · ts-field__glass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:27` · clients: 0 · part
![mock](crops/sheets/uss_ts-field__glass_mock.png) ![unity](crops/sheets/uss_ts-field__glass_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-field__input · ts-field__input
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:29` · clients: 4 · part
![mock](crops/sheets/uss_ts-field__input_mock.png) ![unity](crops/sheets/uss_ts-field__input_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-field__label · ts-field__label
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:4` · clients: 0 · part
![mock](crops/sheets/uss_ts-field__label_mock.png) ![unity](crops/sheets/uss_ts-field__label_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-field__msg · ts-field__msg
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:47` · clients: 0 · part
![mock](crops/sheets/uss_ts-field__msg_mock.png) ![unity](crops/sheets/uss_ts-field__msg_unity.png)
Verdict: 🔴 Decisão: field states focus/error/disabled/loading have 0 clients and no mockup, plan A.2 lists them unused — A) delete all (a text field then has no error look) B) keep focus+error+disabled, delete loading+spinner (recommended: onboarding/Editor name forms will need validation) C) keep all as catalogue

### uss:ts-field__spinner · ts-field__spinner
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:43` · clients: 0 · part
![mock](crops/sheets/uss_ts-field__spinner_mock.png) ![unity](crops/sheets/uss_ts-field__spinner_unity.png)
Verdict: 🔴 Decisão: field states focus/error/disabled/loading have 0 clients and no mockup, plan A.2 lists them unused — A) delete all (a text field then has no error look) B) keep focus+error+disabled, delete loading+spinner (recommended: onboarding/Editor name forms will need validation) C) keep all as catalogue

### uss:ts-field__tool · ts-field__tool
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:42` · clients: 0 · part
![mock](crops/sheets/uss_ts-field__tool_mock.png) ![unity](crops/sheets/uss_ts-field__tool_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-field__tools · ts-field__tools
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:41` · clients: 0 · part
![mock](crops/sheets/uss_ts-field__tools_mock.png) ![unity](crops/sheets/uss_ts-field__tools_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-field__words · ts-field__words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:86` · clients: 0 · part
![mock](crops/sheets/uss_ts-field__words_mock.png) ![unity](crops/sheets/uss_ts-field__words_unity.png)
Verdict: apagar — plain/outlined Form and LabelWords: 0 clients (grep 0 outside Services/Dev/Tests), plan A.2 unused variants; mock grey

### uss:ts-field__words-box · ts-field__words-box
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:85` · clients: 0 · part
![mock](crops/sheets/uss_ts-field__words-box_mock.png) ![unity](crops/sheets/uss_ts-field__words-box_unity.png)
Verdict: apagar — plain/outlined Form and LabelWords: 0 clients (grep 0 outside Services/Dev/Tests), plan A.2 unused variants; mock grey

## uss:ts-field-group · ts-field-group
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:3` · clients: 0
![mock](crops/sheets/uss_ts-field-group_mock.png) ![unity](crops/sheets/uss_ts-field-group_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-field-group--button · ts-field-group--button
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Fields/Fields.uss:70` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-field-group--button_mock.png) ![unity](crops/sheets/uss_ts-field-group--button_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-list · ts-list
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:118` · clients: 0
![mock](crops/sheets/uss_ts-list_mock.png) ![unity](crops/sheets/uss_ts-list_unity.png)
Verdict: apagar — 0 clients, mock grey and mock DOM has no ts-list; only ComponentKitViewTests:197 builds it (grep Framework/Apps outside Services/Dev/Tests: 0)

### uss:ts-list--dividers-none · ts-list--dividers-none
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:120` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-list--dividers-none_mock.png) ![unity](crops/sheets/uss_ts-list--dividers-none_unity.png)
Verdict: apagar — 0 clients, mock grey and mock DOM has no ts-list; only ComponentKitViewTests:197 builds it (grep Framework/Apps outside Services/Dev/Tests: 0)

## uss:ts-mode-dark · ts-mode-dark
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:41` · clients: 5
![mock](crops/sheets/uss_ts-mode-dark_mock.png) ![unity](crops/sheets/uss_ts-mode-dark_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-open-row · ts-open-row
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:160` · clients: 0
![mock](crops/sheets/uss_ts-open-row_mock.png) ![unity](crops/sheets/uss_ts-open-row_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-open-row__chevron · ts-open-row__chevron
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:170` · clients: 0 · part
![mock](crops/sheets/uss_ts-open-row__chevron_mock.png) ![unity](crops/sheets/uss_ts-open-row__chevron_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-open-row__words · ts-open-row__words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:169` · clients: 0 · part
![mock](crops/sheets/uss_ts-open-row__words_mock.png) ![unity](crops/sheets/uss_ts-open-row__words_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-progress · ts-progress
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:261` · clients: 1
![mock](crops/sheets/uss_ts-progress_mock.png) ![unity](crops/sheets/uss_ts-progress_unity.png)
Verdict: ≠ corrigir — mock bar sits in a recessed track with rim (well) and a full pill fill; Unity track is a thin flat line without well relief — owner: --ts-progress-track / ts-progress__track (Messages.uss:261, Media.uss:267)

### uss:ts-progress--marks · ts-progress--marks
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:347` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-progress--marks_mock.png) ![unity](crops/sheets/uss_ts-progress--marks_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-progress--ring · ts-progress--ring
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:262` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-progress--ring_mock.png) ![unity](crops/sheets/uss_ts-progress--ring_unity.png)
Verdict: apagar — ring/CountWords: 0 clients (grep outside Services: 0), plan A.2 «Round progress» = TsProgress.StrokeArc only; mock grey

### uss:ts-progress--thin · ts-progress--thin
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:322` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-progress--thin_mock.png) ![unity](crops/sheets/uss_ts-progress--thin_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-progress--time · ts-progress--time
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:335` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-progress--time_mock.png) ![unity](crops/sheets/uss_ts-progress--time_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-progress__band · ts-progress__band
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:336` · clients: 0 · part
![mock](crops/sheets/uss_ts-progress__band_mock.png) ![unity](crops/sheets/uss_ts-progress__band_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-progress__clock · ts-progress__clock
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:318` · clients: 0 · part
![mock](crops/sheets/uss_ts-progress__clock_mock.png) ![unity](crops/sheets/uss_ts-progress__clock_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-progress__clock--end · ts-progress__clock--end
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:320` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-progress__clock--end_mock.png) ![unity](crops/sheets/uss_ts-progress__clock--end_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-progress__clock--start · ts-progress__clock--start
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:319` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-progress__clock--start_mock.png) ![unity](crops/sheets/uss_ts-progress__clock--start_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-progress__count · ts-progress__count
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:315` · clients: 0 · part
![mock](crops/sheets/uss_ts-progress__count_mock.png) ![unity](crops/sheets/uss_ts-progress__count_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-progress__count--none · ts-progress__count--none
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:316` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-progress__count--none_mock.png) ![unity](crops/sheets/uss_ts-progress__count--none_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-progress__fill · ts-progress__fill
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:273` · clients: 0 · part
![mock](crops/sheets/uss_ts-progress__fill_mock.png) ![unity](crops/sheets/uss_ts-progress__fill_unity.png)
Verdict: ≠ corrigir — mock bar sits in a recessed track with rim (well) and a full pill fill; Unity track is a thin flat line without well relief — owner: --ts-progress-track / ts-progress__track (Messages.uss:261, Media.uss:267)

### uss:ts-progress__knob · ts-progress__knob
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:341` · clients: 0 · part
![mock](crops/sheets/uss_ts-progress__knob_mock.png) ![unity](crops/sheets/uss_ts-progress__knob_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-progress__name · ts-progress__name
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:343` · clients: 0 · part
![mock](crops/sheets/uss_ts-progress__name_mock.png) ![unity](crops/sheets/uss_ts-progress__name_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-progress__name--current · ts-progress__name--current
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:344` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-progress__name--current_mock.png) ![unity](crops/sheets/uss_ts-progress__name--current_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-progress__names · ts-progress__names
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:342` · clients: 0 · part
![mock](crops/sheets/uss_ts-progress__names_mock.png) ![unity](crops/sheets/uss_ts-progress__names_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-progress__ring · ts-progress__ring
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:301` · clients: 0 · part
![mock](crops/sheets/uss_ts-progress__ring_mock.png) ![unity](crops/sheets/uss_ts-progress__ring_unity.png)
Verdict: apagar — ring/CountWords: 0 clients (grep outside Services: 0), plan A.2 «Round progress» = TsProgress.StrokeArc only; mock grey

### uss:ts-progress__seg · ts-progress__seg
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:288` · clients: 0 · part
![mock](crops/sheets/uss_ts-progress__seg_mock.png) ![unity](crops/sheets/uss_ts-progress__seg_unity.png)
Verdict: 🔴 Decisão: segments shape has 0 clients and no mockup (plan A.2 unused variant); may suit story-chapter/progress-map navs — A) delete shape + seg parts B) keep as catalogue until a nav adopts it (recommended: K1 spirit, no mock evidence either way) C) delete and rebuild from TsDots steps

### uss:ts-progress__seg--on · ts-progress__seg--on
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:300` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-progress__seg--on_mock.png) ![unity](crops/sheets/uss_ts-progress__seg--on_unity.png)
Verdict: 🔴 Decisão: segments shape has 0 clients and no mockup (plan A.2 unused variant); may suit story-chapter/progress-map navs — A) delete shape + seg parts B) keep as catalogue until a nav adopts it (recommended: K1 spirit, no mock evidence either way) C) delete and rebuild from TsDots steps

### uss:ts-progress__seg--read · ts-progress__seg--read
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:299` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-progress__seg--read_mock.png) ![unity](crops/sheets/uss_ts-progress__seg--read_unity.png)
Verdict: 🔴 Decisão: segments shape has 0 clients and no mockup (plan A.2 unused variant); may suit story-chapter/progress-map navs — A) delete shape + seg parts B) keep as catalogue until a nav adopts it (recommended: K1 spirit, no mock evidence either way) C) delete and rebuild from TsDots steps

### uss:ts-progress__segs · ts-progress__segs
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:287` · clients: 0 · part
![mock](crops/sheets/uss_ts-progress__segs_mock.png) ![unity](crops/sheets/uss_ts-progress__segs_unity.png)
Verdict: 🔴 Decisão: segments shape has 0 clients and no mockup (plan A.2 unused variant); may suit story-chapter/progress-map navs — A) delete shape + seg parts B) keep as catalogue until a nav adopts it (recommended: K1 spirit, no mock evidence either way) C) delete and rebuild from TsDots steps

### uss:ts-progress__span · ts-progress__span
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:338` · clients: 0 · part
![mock](crops/sheets/uss_ts-progress__span_mock.png) ![unity](crops/sheets/uss_ts-progress__span_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-progress__span--current · ts-progress__span--current
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:339` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-progress__span--current_mock.png) ![unity](crops/sheets/uss_ts-progress__span--current_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-progress__span-fill · ts-progress__span-fill
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:340` · clients: 0 · part
![mock](crops/sheets/uss_ts-progress__span-fill_mock.png) ![unity](crops/sheets/uss_ts-progress__span-fill_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-progress__time-track · ts-progress__time-track
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:337` · clients: 0 · part
![mock](crops/sheets/uss_ts-progress__time-track_mock.png) ![unity](crops/sheets/uss_ts-progress__time-track_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-progress__touched · ts-progress__touched
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:346` · clients: 0 · part
![mock](crops/sheets/uss_ts-progress__touched_mock.png) ![unity](crops/sheets/uss_ts-progress__touched_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-progress__track · ts-progress__track
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:267` · clients: 0 · part
![mock](crops/sheets/uss_ts-progress__track_mock.png) ![unity](crops/sheets/uss_ts-progress__track_unity.png)
Verdict: ≠ corrigir — mock bar sits in a recessed track with rim (well) and a full pill fill; Unity track is a thin flat line without well relief — owner: --ts-progress-track / ts-progress__track (Messages.uss:261, Media.uss:267)

## uss:ts-row · ts-row
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:5` · clients: 1
![mock](crops/sheets/uss_ts-row_mock.png) ![unity](crops/sheets/uss_ts-row_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-row--bare · ts-row--bare
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:31` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-row--bare_mock.png) ![unity](crops/sheets/uss_ts-row--bare_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-row--chosen · ts-row--chosen
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:117` · clients: 1 · modifier
![mock](crops/sheets/uss_ts-row--chosen_mock.png) ![unity](crops/sheets/uss_ts-row--chosen_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-row--chosen-plain · ts-row--chosen-plain
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:145` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-row--chosen-plain_mock.png) ![unity](crops/sheets/uss_ts-row--chosen-plain_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-row--last · ts-row--last
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:119` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-row--last_mock.png) ![unity](crops/sheets/uss_ts-row--last_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-row--two · ts-row--two
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:13` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-row--two_mock.png) ![unity](crops/sheets/uss_ts-row--two_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-row__about · ts-row__about
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:28` · clients: 0 · part
![mock](crops/sheets/uss_ts-row__about_mock.png) ![unity](crops/sheets/uss_ts-row__about_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-row__end · ts-row__end
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:23` · clients: 0 · part
![mock](crops/sheets/uss_ts-row__end_mock.png) ![unity](crops/sheets/uss_ts-row__end_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-row__end--disc · ts-row__end--disc
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:26` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-row__end--disc_mock.png) ![unity](crops/sheets/uss_ts-row__end--disc_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-row__icon · ts-row__icon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:14` · clients: 0 · part
![mock](crops/sheets/uss_ts-row__icon_mock.png) ![unity](crops/sheets/uss_ts-row__icon_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-row__line · ts-row__line
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:22` · clients: 0 · part
![mock](crops/sheets/uss_ts-row__line_mock.png) ![unity](crops/sheets/uss_ts-row__line_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-row__pic · ts-row__pic
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:15` · clients: 0 · part
![mock](crops/sheets/uss_ts-row__pic_mock.png) ![unity](crops/sheets/uss_ts-row__pic_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-row__progress · ts-row__progress
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:29` · clients: 0 · part
![mock](crops/sheets/uss_ts-row__progress_mock.png) ![unity](crops/sheets/uss_ts-row__progress_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-row__text · ts-row__text
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:20` · clients: 0 · part
![mock](crops/sheets/uss_ts-row__text_mock.png) ![unity](crops/sheets/uss_ts-row__text_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-row__words · ts-row__words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:21` · clients: 2 · part
![mock](crops/sheets/uss_ts-row__words_mock.png) ![unity](crops/sheets/uss_ts-row__words_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-seg · ts-seg
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:62` · clients: 2
![mock](crops/sheets/uss_ts-seg_mock.png) ![unity](crops/sheets/uss_ts-seg_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-seg--compact · ts-seg--compact
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:115` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-seg--compact_mock.png) ![unity](crops/sheets/uss_ts-seg--compact_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-seg--list · ts-seg--list
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:99` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-seg--list_mock.png) ![unity](crops/sheets/uss_ts-seg--list_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-seg--selected-auto · ts-seg--selected-auto
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:100` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-seg--selected-auto_mock.png) ![unity](crops/sheets/uss_ts-seg--selected-auto_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-seg--selected-fill · ts-seg--selected-fill
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:99` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-seg--selected-fill_mock.png) ![unity](crops/sheets/uss_ts-seg--selected-fill_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-seg__count · ts-seg__count
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:92` · clients: 0 · part
![mock](crops/sheets/uss_ts-seg__count_mock.png) ![unity](crops/sheets/uss_ts-seg__count_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-seg__count--none · ts-seg__count--none
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:93` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-seg__count--none_mock.png) ![unity](crops/sheets/uss_ts-seg__count--none_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-seg__item · ts-seg__item
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:74` · clients: 3 · part
![mock](crops/sheets/uss_ts-seg__item_mock.png) ![unity](crops/sheets/uss_ts-seg__item_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-seg__item--on · ts-seg__item--on
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:95` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-seg__item--on_mock.png) ![unity](crops/sheets/uss_ts-seg__item--on_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-seg__track-volume · ts-seg__track-volume
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:146` · clients: 0 · part
![mock](crops/sheets/uss_ts-seg__track-volume_mock.png) ![unity](crops/sheets/uss_ts-seg__track-volume_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-seg__words · ts-seg__words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:91` · clients: 0 · part
![mock](crops/sheets/uss_ts-seg__words_mock.png) ![unity](crops/sheets/uss_ts-seg__words_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-slider · ts-slider
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:145` · clients: 0
![mock](crops/sheets/uss_ts-slider_mock.png) ![unity](crops/sheets/uss_ts-slider_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-slider--value-hidden · ts-slider--value-hidden
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:198` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-slider--value-hidden_mock.png) ![unity](crops/sheets/uss_ts-slider--value-hidden_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-slider__end · ts-slider__end
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:265` · clients: 0 · part
![mock](crops/sheets/uss_ts-slider__end_mock.png) ![unity](crops/sheets/uss_ts-slider__end_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-slider__ends · ts-slider__ends
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:264` · clients: 0 · part
![mock](crops/sheets/uss_ts-slider__ends_mock.png) ![unity](crops/sheets/uss_ts-slider__ends_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-slider__head · ts-slider__head
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:195` · clients: 0 · part
![mock](crops/sheets/uss_ts-slider__head_mock.png) ![unity](crops/sheets/uss_ts-slider__head_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-slider__knob · ts-slider__knob
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:149` · clients: 0 · part
![mock](crops/sheets/uss_ts-slider__knob_mock.png) ![unity](crops/sheets/uss_ts-slider__knob_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-slider__label · ts-slider__label
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:196` · clients: 0 · part
![mock](crops/sheets/uss_ts-slider__label_mock.png) ![unity](crops/sheets/uss_ts-slider__label_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-slider__pin · ts-slider__pin
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:262` · clients: 0 · part
![mock](crops/sheets/uss_ts-slider__pin_mock.png) ![unity](crops/sheets/uss_ts-slider__pin_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-slider__pin-words · ts-slider__pin-words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:263` · clients: 0 · part
![mock](crops/sheets/uss_ts-slider__pin-words_mock.png) ![unity](crops/sheets/uss_ts-slider__pin-words_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-slider__track · ts-slider__track
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:199` · clients: 1 · part
![mock](crops/sheets/uss_ts-slider__track_mock.png) ![unity](crops/sheets/uss_ts-slider__track_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-slider__track-volume · ts-slider__track-volume
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:145` · clients: 0 · part
![mock](crops/sheets/uss_ts-slider__track-volume_mock.png) ![unity](crops/sheets/uss_ts-slider__track-volume_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-slider__value · ts-slider__value
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:197` · clients: 0 · part
![mock](crops/sheets/uss_ts-slider__value_mock.png) ![unity](crops/sheets/uss_ts-slider__value_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-switch · ts-switch
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:5` · clients: 0
![mock](crops/sheets/uss_ts-switch_mock.png) ![unity](crops/sheets/uss_ts-switch_unity.png)
Verdict: ≠ corrigir — mock track has a double bezel (grooved well ring + outer light rim, light and dark) while Unity track is a flat fill without rim/inner groove — owner: --ts-track-volume / ts-switch__track-volume (Controls.uss:144)

### uss:ts-switch__knob · ts-switch__knob
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:24` · clients: 0 · part
![mock](crops/sheets/uss_ts-switch__knob_mock.png) ![unity](crops/sheets/uss_ts-switch__knob_unity.png)
Verdict: ✓ igual

### uss:ts-switch__track-volume · ts-switch__track-volume
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Controls/Controls.uss:144` · clients: 0 · part
![mock](crops/sheets/uss_ts-switch__track-volume_mock.png) ![unity](crops/sheets/uss_ts-switch__track-volume_unity.png)
Verdict: ≠ corrigir — mock track has a double bezel (grooved well ring + outer light rim, light and dark) while Unity track is a flat fill without rim/inner groove — owner: --ts-track-volume / ts-switch__track-volume (Controls.uss:144)
Nota: knob matches (glossy rim); parity row --ts-track-volume is `no-mock`, so the mock bezel recipe is not mapped to a token yet.
Nota: knob matches (glossy rim); parity row --ts-track-volume is `no-mock`, so the mock bezel is not mapped to a token yet.

## tok:--ts-chosen-* · --ts-chosen-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:377` · clients: 4 · 5 names, e.g. --ts-chosen-blur-size, --ts-chosen-blur-down, --ts-chosen-blur-alpha
![mock](crops/sheets/tok_--ts-chosen-_mock.png) ![unity](crops/sheets/tok_--ts-chosen-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-eyebrow-* · --ts-eyebrow-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:839` · clients: 0 · 1 names, e.g. --ts-eyebrow-caps
![mock](crops/sheets/tok_--ts-eyebrow-_mock.png) ![unity](crops/sheets/tok_--ts-eyebrow-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-field-* · --ts-field-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:232` · clients: 0 · 2 names, e.g. --ts-field-open-halo, --ts-field-raised
![mock](crops/sheets/tok_--ts-field-_mock.png) ![unity](crops/sheets/tok_--ts-field-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-progress-* · --ts-progress-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:64` · clients: 3 · 5 names, e.g. --ts-progress-track, --ts-progress-time-names, --ts-progress-time-knob
![mock](crops/sheets/tok_--ts-progress-_mock.png) ![unity](crops/sheets/tok_--ts-progress-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-row-* · --ts-row-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:187` · clients: 0 · 2 names, e.g. --ts-row-height, --ts-row-height-2
![mock](crops/sheets/tok_--ts-row-_mock.png) ![unity](crops/sheets/tok_--ts-row-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-seg-* · --ts-seg-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:596` · clients: 0 · 4 names, e.g. --ts-seg-height, --ts-seg-pad-x, --ts-seg-check
![mock](crops/sheets/tok_--ts-seg-_mock.png) ![unity](crops/sheets/tok_--ts-seg-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-segment-* · --ts-segment-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:2578` · clients: 5 · 1 names, e.g. --ts-segment-height
![mock](crops/sheets/tok_--ts-segment-_mock.png) ![unity](crops/sheets/tok_--ts-segment-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-slider-* · --ts-slider-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:177` · clients: 4 · 1 names, e.g. --ts-slider-thumb
![mock](crops/sheets/tok_--ts-slider-_mock.png) ![unity](crops/sheets/tok_--ts-slider-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-statusrow-* · --ts-statusrow-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:735` · clients: 0 · 2 names, e.g. --ts-statusrow-pad, --ts-statusrow-gap
![mock](crops/sheets/tok_--ts-statusrow-_mock.png) ![unity](crops/sheets/tok_--ts-statusrow-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-switch-* · --ts-switch-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:174` · clients: 0 · 3 names, e.g. --ts-switch-width, --ts-switch-height, --ts-switch-thumb
![mock](crops/sheets/tok_--ts-switch-_mock.png) ![unity](crops/sheets/tok_--ts-switch-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-track-* · --ts-track-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:598` · clients: 5 · 3 names, e.g. --ts-track-floor-height, --ts-track-floor, --ts-track-face
![mock](crops/sheets/tok_--ts-track-_mock.png) ![unity](crops/sheets/tok_--ts-track-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-well-* · --ts-well-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:2665` · clients: 0 · 1 names, e.g. --ts-well-face
![mock](crops/sheets/tok_--ts-well-_mock.png) ![unity](crops/sheets/tok_--ts-well-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:Start · Start
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return Start(backdrop)
![mock](crops/sheets/page_Start_mock.png) ![unity](crops/sheets/page_Start_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:Hello · Hello
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return Hello(backdrop)
![mock](crops/sheets/page_Hello_mock.png) ![unity](crops/sheets/page_Hello_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:Choose · Choose
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return Choose(backdrop)
![mock](crops/sheets/page_Choose_mock.png) ![unity](crops/sheets/page_Choose_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:Consent · Consent
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return Consent(backdrop)
![mock](crops/sheets/page_Consent_mock.png) ![unity](crops/sheets/page_Consent_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:Controls · Controls
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return Controls()
![mock](crops/sheets/page_Controls_mock.png) ![unity](crops/sheets/page_Controls_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:Lists · Lists
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return Lists(backdrop)
![mock](crops/sheets/page_Lists_mock.png) ![unity](crops/sheets/page_Lists_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:Guardian · Guardian
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return Consent(backdrop
![mock](crops/sheets/page_Guardian_mock.png) ![unity](crops/sheets/page_Guardian_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:Assent · Assent
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return Consent(backdrop
![mock](crops/sheets/page_Assent_mock.png) ![unity](crops/sheets/page_Assent_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:Camera · Camera
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return Camera(backdrop
![mock](crops/sheets/page_Camera_mock.png) ![unity](crops/sheets/page_Camera_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:CameraOff · CameraOff
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return Camera(backdrop
![mock](crops/sheets/page_CameraOff_mock.png) ![unity](crops/sheets/page_CameraOff_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:Fields · Fields
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return Fields(backdrop)
![mock](crops/sheets/page_Fields_mock.png) ![unity](crops/sheets/page_Fields_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:DemoSettings · DemoSettings
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return ComponentGalleryDemoPages.Settings(backdrop
![mock](crops/sheets/page_DemoSettings_mock.png) ![unity](crops/sheets/page_DemoSettings_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:TplSheet · TplSheet
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return ComponentGalleryTemplates.Sheet(backdrop)
![mock](crops/sheets/page_TplSheet_mock.png) ![unity](crops/sheets/page_TplSheet_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:TplFull · TplFull
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return ComponentGalleryTemplates.Full(backdrop
![mock](crops/sheets/page_TplFull_mock.png) ![unity](crops/sheets/page_TplFull_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:TplList · TplList
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return ComponentGalleryTemplates.List(backdrop)
![mock](crops/sheets/page_TplList_mock.png) ![unity](crops/sheets/page_TplList_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:TplForm · TplForm
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return ComponentGalleryTemplates.Form(backdrop)
![mock](crops/sheets/page_TplForm_mock.png) ![unity](crops/sheets/page_TplForm_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:TplAr · TplAr
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return ComponentGalleryTemplates.Ar(backdrop)
![mock](crops/sheets/page_TplAr_mock.png) ![unity](crops/sheets/page_TplAr_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:DemoV12Controls · DemoV12Controls
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryV12Page.cs: Controls(wall)
![mock](crops/sheets/page_DemoV12Controls_mock.png) ![unity](crops/sheets/page_DemoV12Controls_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:DemoV12Cards · DemoV12Cards
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryV12Page.cs: Cards(look)
![mock](crops/sheets/page_DemoV12Cards_mock.png) ![unity](crops/sheets/page_DemoV12Cards_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

# notices/badges/media/timeline

## type:TsBadge · TsBadge
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsBadge.cs:17` · clients: 11 · class
![mock](crops/sheets/type_TsBadge_mock.png) ![unity](crops/sheets/type_TsBadge_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsBadge/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsBadge.cs:20` · const = "ts-badge"
![mock](crops/sheets/type_TsBadge_mock.png) ![unity](crops/sheets/type_TsBadge_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsBadge/const:Forms · Forms
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsBadge.cs:21` · const = { "accent", "soft", "correct", "dot", "tag", "soon", "caption", "wall", "strong" }
![mock](crops/sheets/type_TsBadge_mock.png) ![unity](crops/sheets/type_TsBadge_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsBadge/const:Pill · Pill
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsBadge.cs:22` · const = "ts-pill"
![mock](crops/sheets/type_TsBadge_mock.png) ![unity](crops/sheets/type_TsBadge_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsBadge/const:PillShapes · PillShapes
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsBadge.cs:23` · const = { "round", "tag" }
![mock](crops/sheets/type_TsBadge_mock.png) ![unity](crops/sheets/type_TsBadge_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsBadge/variant:Form · Form
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsBadge.cs:67` · variant
![mock](crops/sheets/type_TsBadge_mock.png) ![unity](crops/sheets/type_TsBadge_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsBadge/variant:Tight · Tight
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsBadge.cs:84` · variant
![mock](crops/sheets/type_TsBadge_mock.png) ![unity](crops/sheets/type_TsBadge_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsBadge/variant:Icon · Icon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsBadge.cs:96` · variant
![mock](crops/sheets/type_TsBadge_mock.png) ![unity](crops/sheets/type_TsBadge_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsCompare · TsCompare
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsCompare.cs:13` · clients: 7 · class
![mock](crops/sheets/type_TsCompare_mock.png) ![unity](crops/sheets/type_TsCompare_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsCompare/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsCompare.cs:16` · const = "ts-compare"
![mock](crops/sheets/type_TsCompare_mock.png) ![unity](crops/sheets/type_TsCompare_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsCompare/part:Now · Now
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsCompare.cs:18` · part
![mock](crops/sheets/type_TsCompare_mock.png) ![unity](crops/sheets/type_TsCompare_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsCompare/part:ThenClip · ThenClip
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsCompare.cs:19` · part
![mock](crops/sheets/type_TsCompare_mock.png) ![unity](crops/sheets/type_TsCompare_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsCompare/part:Then · Then
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsCompare.cs:20` · part
![mock](crops/sheets/type_TsCompare_mock.png) ![unity](crops/sheets/type_TsCompare_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsCompare/part:Handle · Handle
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsCompare.cs:21` · part
![mock](crops/sheets/type_TsCompare_mock.png) ![unity](crops/sheets/type_TsCompare_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsCompare/part:Knob · Knob
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsCompare.cs:22` · part
![mock](crops/sheets/type_TsCompare_mock.png) ![unity](crops/sheets/type_TsCompare_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsCompare/part:ThenTag · ThenTag
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsCompare.cs:23` · part
![mock](crops/sheets/type_TsCompare_mock.png) ![unity](crops/sheets/type_TsCompare_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsCompare/part:NowTag · NowTag
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsCompare.cs:24` · part
![mock](crops/sheets/type_TsCompare_mock.png) ![unity](crops/sheets/type_TsCompare_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsCountdownPill · TsCountdownPill
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsCountdownPill.cs:11` · clients: 0 · class
![mock](crops/sheets/type_TsCountdownPill_mock.png) ![unity](crops/sheets/type_TsCountdownPill_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### type:TsCountdownPill/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsCountdownPill.cs:14` · const = "ts-countdown"
![mock](crops/sheets/type_TsCountdownPill_mock.png) ![unity](crops/sheets/type_TsCountdownPill_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### type:TsCountdownPill/enum:EndReason · EndReason
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsCountdownPill.cs:15` · enum (Timeout, KeepOpen, PanelTap)
![mock](crops/sheets/type_TsCountdownPill_mock.png) ![unity](crops/sheets/type_TsCountdownPill_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### type:TsCountdownPill/variant:Seconds · Seconds
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsCountdownPill.cs:45` · variant
![mock](crops/sheets/type_TsCountdownPill_mock.png) ![unity](crops/sheets/type_TsCountdownPill_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

## type:TsEmptyState · TsEmptyState
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsEmptyState.cs:9` · clients: 5 · class
![mock](crops/sheets/type_TsEmptyState_mock.png) ![unity](crops/sheets/type_TsEmptyState_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsEmptyState/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsEmptyState.cs:12` · const = "ts-empty"
![mock](crops/sheets/type_TsEmptyState_mock.png) ![unity](crops/sheets/type_TsEmptyState_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsEmptyState/part:Illustration · Illustration
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsEmptyState.cs:37` · part
![mock](crops/sheets/type_TsEmptyState_mock.png) ![unity](crops/sheets/type_TsEmptyState_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsEmptyState/part:Pill · Pill
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsEmptyState.cs:38` · part
![mock](crops/sheets/type_TsEmptyState_mock.png) ![unity](crops/sheets/type_TsEmptyState_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsEmptyState/part:Title · Title
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsEmptyState.cs:39` · part
![mock](crops/sheets/type_TsEmptyState_mock.png) ![unity](crops/sheets/type_TsEmptyState_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsEmptyState/part:Line · Line
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsEmptyState.cs:40` · part
![mock](crops/sheets/type_TsEmptyState_mock.png) ![unity](crops/sheets/type_TsEmptyState_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsEmptyState/part:Actions · Actions
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsEmptyState.cs:41` · part
![mock](crops/sheets/type_TsEmptyState_mock.png) ![unity](crops/sheets/type_TsEmptyState_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsIllustration · TsIllustration
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsIllustration.cs:15` · clients: 10 · class
![mock](crops/sheets/type_TsIllustration_mock.png) ![unity](crops/sheets/type_TsIllustration_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIllustration/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsIllustration.cs:17` · const = "ts-illustration"
![mock](crops/sheets/type_TsIllustration_mock.png) ![unity](crops/sheets/type_TsIllustration_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIllustration/const:Kinds · Kinds
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsIllustration.cs:18` · const = { "azulejo", "effect", "camera-off" }
![mock](crops/sheets/type_TsIllustration_mock.png) ![unity](crops/sheets/type_TsIllustration_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIllustration/part:Grid · Grid
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsIllustration.cs:25` · part
![mock](crops/sheets/type_TsIllustration_mock.png) ![unity](crops/sheets/type_TsIllustration_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIllustration/part:Hole · Hole
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsIllustration.cs:26` · part
![mock](crops/sheets/type_TsIllustration_mock.png) ![unity](crops/sheets/type_TsIllustration_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIllustration/part:Flying · Flying
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsIllustration.cs:27` · part
![mock](crops/sheets/type_TsIllustration_mock.png) ![unity](crops/sheets/type_TsIllustration_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsIllustration/part:Disc · Disc
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsIllustration.cs:31` · part
![mock](crops/sheets/type_TsIllustration_mock.png) ![unity](crops/sheets/type_TsIllustration_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsMaskedImage · TsMaskedImage
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMaskedImage.cs:13` · clients: 9 · class
![mock](crops/sheets/type_TsMaskedImage_mock.png) ![unity](crops/sheets/type_TsMaskedImage_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMaskedImage/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMaskedImage.cs:16` · const = "ts-masked"
![mock](crops/sheets/type_TsMaskedImage_mock.png) ![unity](crops/sheets/type_TsMaskedImage_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMaskedImage/const:MaterialPath · MaterialPath
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMaskedImage.cs:17` · const = "TileStories/Ui/TsMaskedImage"
![mock](crops/sheets/type_TsMaskedImage_mock.png) ![unity](crops/sheets/type_TsMaskedImage_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMaskedImage/const:Motifs · Motifs
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMaskedImage.cs:18` · const = { "soft", "arch", "scallop", "cartouche" }
![mock](crops/sheets/type_TsMaskedImage_mock.png) ![unity](crops/sheets/type_TsMaskedImage_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMaskedImage/variant:OwnRise · OwnRise
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMaskedImage.cs:76` · variant
![mock](crops/sheets/type_TsMaskedImage_mock.png) ![unity](crops/sheets/type_TsMaskedImage_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMaskedImage/variant:RadiusToken · RadiusToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMaskedImage.cs:80` · variant
![mock](crops/sheets/type_TsMaskedImage_mock.png) ![unity](crops/sheets/type_TsMaskedImage_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMaskedImage/variant:Picture · Picture
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMaskedImage.cs:85` · variant
![mock](crops/sheets/type_TsMaskedImage_mock.png) ![unity](crops/sheets/type_TsMaskedImage_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMaskedImage/variant:Motif · Motif
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMaskedImage.cs:88` · variant
![mock](crops/sheets/type_TsMaskedImage_mock.png) ![unity](crops/sheets/type_TsMaskedImage_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMaskedImage/variant:Reveal · Reveal
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMaskedImage.cs:91` · variant
![mock](crops/sheets/type_TsMaskedImage_mock.png) ![unity](crops/sheets/type_TsMaskedImage_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsMediaFrame · TsMediaFrame
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaFrame.cs:12` · clients: 6 · class
![mock](crops/sheets/type_TsMediaFrame_mock.png) ![unity](crops/sheets/type_TsMediaFrame_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaFrame/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaFrame.cs:15` · const = "ts-media"
![mock](crops/sheets/type_TsMediaFrame_mock.png) ![unity](crops/sheets/type_TsMediaFrame_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaFrame/const:Shapes · Shapes
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaFrame.cs:16` · const = { "rounded", "arch" }
![mock](crops/sheets/type_TsMediaFrame_mock.png) ![unity](crops/sheets/type_TsMediaFrame_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps: only Flush/Thumb of TsMediaFrame are used); v12_final_item picture shows only the progress line, no caption/tag/control/arch

### type:TsMediaFrame/const:Controls · Controls
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaFrame.cs:17` · const = { "none", "play", "expand" }
![mock](crops/sheets/type_TsMediaFrame_mock.png) ![unity](crops/sheets/type_TsMediaFrame_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps: only Flush/Thumb of TsMediaFrame are used); v12_final_item picture shows only the progress line, no caption/tag/control/arch

### type:TsMediaFrame/part:Picture · Picture
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaFrame.cs:52` · part
![mock](crops/sheets/type_TsMediaFrame_mock.png) ![unity](crops/sheets/type_TsMediaFrame_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaFrame/variant:Caption · Caption
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaFrame.cs:53` · variant
![mock](crops/sheets/type_TsMediaFrame_mock.png) ![unity](crops/sheets/type_TsMediaFrame_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps: only Flush/Thumb of TsMediaFrame are used); v12_final_item picture shows only the progress line, no caption/tag/control/arch

### type:TsMediaFrame/variant:Shape · Shape
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaFrame.cs:56` · variant
![mock](crops/sheets/type_TsMediaFrame_mock.png) ![unity](crops/sheets/type_TsMediaFrame_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps: only Flush/Thumb of TsMediaFrame are used); v12_final_item picture shows only the progress line, no caption/tag/control/arch

### type:TsMediaFrame/variant:Bleed · Bleed
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaFrame.cs:63` · variant
![mock](crops/sheets/type_TsMediaFrame_mock.png) ![unity](crops/sheets/type_TsMediaFrame_unity.png)
Verdict: ✓ igual (keep-list K1: v12_final_item draws the video progress line)
Nota: 0 clients today, PROPAGATE adopts.

### type:TsMediaFrame/variant:Progress · Progress
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaFrame.cs:76` · variant
![mock](crops/sheets/type_TsMediaFrame_mock.png) ![unity](crops/sheets/type_TsMediaFrame_unity.png)
Verdict: ✓ igual (keep-list K1: v12_final_item draws the video progress line)
Nota: 0 clients today, PROPAGATE adopts.

### type:TsMediaFrame/part:Fill · Fill
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaFrame.cs:94` · part
![mock](crops/sheets/type_TsMediaFrame_mock.png) ![unity](crops/sheets/type_TsMediaFrame_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaFrame/const:ThumbRadii · ThumbRadii
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaFrame.cs:108` · const = { "m", "s", "round" }
![mock](crops/sheets/type_TsMediaFrame_mock.png) ![unity](crops/sheets/type_TsMediaFrame_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaFrame/variant:Tag · Tag
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaFrame.cs:122` · variant
![mock](crops/sheets/type_TsMediaFrame_mock.png) ![unity](crops/sheets/type_TsMediaFrame_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps: only Flush/Thumb of TsMediaFrame are used); v12_final_item picture shows only the progress line, no caption/tag/control/arch

### type:TsMediaFrame/variant:Control · Control
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaFrame.cs:140` · variant
![mock](crops/sheets/type_TsMediaFrame_mock.png) ![unity](crops/sheets/type_TsMediaFrame_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps: only Flush/Thumb of TsMediaFrame are used); v12_final_item picture shows only the progress line, no caption/tag/control/arch

## type:TsMediaGrid · TsMediaGrid
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaGrid.cs:8` · clients: 9 · class
![mock](crops/sheets/type_TsMediaGrid_mock.png) ![unity](crops/sheets/type_TsMediaGrid_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaGrid/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaGrid.cs:11` · const = "ts-media-grid"
![mock](crops/sheets/type_TsMediaGrid_mock.png) ![unity](crops/sheets/type_TsMediaGrid_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaGrid/const:RowClass · RowClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaGrid.cs:12` · const = Block + "__row"
![mock](crops/sheets/type_TsMediaGrid_mock.png) ![unity](crops/sheets/type_TsMediaGrid_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaGrid/const:ColumnClass · ColumnClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaGrid.cs:12` · const = Block + "__column"
![mock](crops/sheets/type_TsMediaGrid_mock.png) ![unity](crops/sheets/type_TsMediaGrid_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaGrid/const:HoleClass · HoleClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaGrid.cs:12` · const = Block + "__hole"
![mock](crops/sheets/type_TsMediaGrid_mock.png) ![unity](crops/sheets/type_TsMediaGrid_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaGrid/const:NextClass · NextClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaGrid.cs:13` · const = Block + "__tile--next"
![mock](crops/sheets/type_TsMediaGrid_mock.png) ![unity](crops/sheets/type_TsMediaGrid_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsMediaTile · TsMediaTile
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaTile.cs:14` · clients: 6 · class
![mock](crops/sheets/type_TsMediaTile_mock.png) ![unity](crops/sheets/type_TsMediaTile_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaTile/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaTile.cs:17` · const = "ts-media-tile"
![mock](crops/sheets/type_TsMediaTile_mock.png) ![unity](crops/sheets/type_TsMediaTile_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaTile/const:Shapes · Shapes
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaTile.cs:18` · const = { "square", "big", "wide", "tall" }
![mock](crops/sheets/type_TsMediaTile_mock.png) ![unity](crops/sheets/type_TsMediaTile_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaTile/const:Sizes · Sizes
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaTile.cs:19` · const = { "m", "s" }
![mock](crops/sheets/type_TsMediaTile_mock.png) ![unity](crops/sheets/type_TsMediaTile_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaTile/part:Picture · Picture
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaTile.cs:21` · part
![mock](crops/sheets/type_TsMediaTile_mock.png) ![unity](crops/sheets/type_TsMediaTile_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaTile/part:Live · Live
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaTile.cs:23` · part
![mock](crops/sheets/type_TsMediaTile_mock.png) ![unity](crops/sheets/type_TsMediaTile_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaTile/part:Chip · Chip
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaTile.cs:24` · part
![mock](crops/sheets/type_TsMediaTile_mock.png) ![unity](crops/sheets/type_TsMediaTile_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaTile/part:Tag · Tag
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaTile.cs:25` · part
![mock](crops/sheets/type_TsMediaTile_mock.png) ![unity](crops/sheets/type_TsMediaTile_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaTile/part:Play · Play
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaTile.cs:26` · part
![mock](crops/sheets/type_TsMediaTile_mock.png) ![unity](crops/sheets/type_TsMediaTile_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaTile/part:Full · Full
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaTile.cs:27` · part
![mock](crops/sheets/type_TsMediaTile_mock.png) ![unity](crops/sheets/type_TsMediaTile_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaTile/part:Wide · Wide
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaTile.cs:28` · part
![mock](crops/sheets/type_TsMediaTile_mock.png) ![unity](crops/sheets/type_TsMediaTile_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaTile/part:WideLine · WideLine
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaTile.cs:29` · part
![mock](crops/sheets/type_TsMediaTile_mock.png) ![unity](crops/sheets/type_TsMediaTile_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaTile/part:WideTitle · WideTitle
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaTile.cs:30` · part
![mock](crops/sheets/type_TsMediaTile_mock.png) ![unity](crops/sheets/type_TsMediaTile_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaTile/part:WallDot · WallDot
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaTile.cs:31` · part
![mock](crops/sheets/type_TsMediaTile_mock.png) ![unity](crops/sheets/type_TsMediaTile_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaTile/variant:Shape · Shape
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaTile.cs:60` · variant
![mock](crops/sheets/type_TsMediaTile_mock.png) ![unity](crops/sheets/type_TsMediaTile_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaTile/variant:Size · Size
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaTile.cs:62` · variant
![mock](crops/sheets/type_TsMediaTile_mock.png) ![unity](crops/sheets/type_TsMediaTile_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsMediaTile/variant:Mark · Mark
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsMediaTile.cs:67` · variant
![mock](crops/sheets/type_TsMediaTile_mock.png) ![unity](crops/sheets/type_TsMediaTile_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsMini · TsMini
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/TsMini.cs:12` · clients: 14 · class
![mock](crops/sheets/type_TsMini_mock.png) ![unity](crops/sheets/type_TsMini_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)
Nota: mock part 7 Mini; DemoV12Parts draws only balloon; TsMini 14 clients (Card/Guide faces).

### type:TsMini/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/TsMini.cs:14` · const = "ts-mini"
![mock](crops/sheets/type_TsMini_mock.png) ![unity](crops/sheets/type_TsMini_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)
Nota: mock part 7 Mini; DemoV12Parts draws only balloon; TsMini 14 clients (Card/Guide faces).

## type:TsNotice · TsNotice
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsNotice.cs:13` · clients: 13 · class
![mock](crops/sheets/type_TsNotice_mock.png) ![unity](crops/sheets/type_TsNotice_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### type:TsNotice/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsNotice.cs:16` · const = "ts-message"
![mock](crops/sheets/type_TsNotice_mock.png) ![unity](crops/sheets/type_TsNotice_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### type:TsNotice/const:LookOption · LookOption
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsNotice.cs:17` · const = "notice"
![mock](crops/sheets/type_TsNotice_mock.png) ![unity](crops/sheets/type_TsNotice_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### type:TsNotice/const:Kinds · Kinds
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsNotice.cs:18` · const = { "system", "toast" }
![mock](crops/sheets/type_TsNotice_mock.png) ![unity](crops/sheets/type_TsNotice_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### type:TsNotice/const:Statuses · Statuses
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsNotice.cs:19` · const = { "info", "warn", "ok" }
![mock](crops/sheets/type_TsNotice_mock.png) ![unity](crops/sheets/type_TsNotice_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### type:TsNotice/const:Looks · Looks
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsNotice.cs:20` · const = { "disc", "edge", "tile" }
![mock](crops/sheets/type_TsNotice_mock.png) ![unity](crops/sheets/type_TsNotice_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### type:TsNotice/variant:Kind · Kind
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsNotice.cs:75` · variant
![mock](crops/sheets/type_TsNotice_mock.png) ![unity](crops/sheets/type_TsNotice_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### type:TsNotice/variant:Status · Status
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsNotice.cs:76` · variant
![mock](crops/sheets/type_TsNotice_mock.png) ![unity](crops/sheets/type_TsNotice_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### type:TsNotice/variant:Sub · Sub
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsNotice.cs:79` · variant
![mock](crops/sheets/type_TsNotice_mock.png) ![unity](crops/sheets/type_TsNotice_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### type:TsNotice/variant:Icon · Icon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsNotice.cs:91` · variant
![mock](crops/sheets/type_TsNotice_mock.png) ![unity](crops/sheets/type_TsNotice_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### type:TsNotice/variant:Compact · Compact
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsNotice.cs:103` · variant
![mock](crops/sheets/type_TsNotice_mock.png) ![unity](crops/sheets/type_TsNotice_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### type:TsNotice/variant:Below · Below
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsNotice.cs:112` · variant
![mock](crops/sheets/type_TsNotice_mock.png) ![unity](crops/sheets/type_TsNotice_unity.png)
Verdict: apagar — look tile / Below: 0 clients, option value the app never picks, mock draws none (plan A.2 row 136)

### type:TsNotice/variant:Closed · Closed
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsNotice.cs:126` · variant
![mock](crops/sheets/type_TsNotice_mock.png) ![unity](crops/sheets/type_TsNotice_unity.png)
Verdict: ✓ igual (keep-list: TsNotice close mark, shown in v12_final_alerts)

### type:TsNotice/variant:Look · Look
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsNotice.cs:139` · variant
![mock](crops/sheets/type_TsNotice_mock.png) ![unity](crops/sheets/type_TsNotice_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### type:TsNotice/variant:Tapped · Tapped
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsNotice.cs:154` · variant
![mock](crops/sheets/type_TsNotice_mock.png) ![unity](crops/sheets/type_TsNotice_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

## type:TsPictureLink · TsPictureLink
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsPictureLink.cs:11` · clients: 1 · class
![mock](crops/sheets/type_TsPictureLink_mock.png) ![unity](crops/sheets/type_TsPictureLink_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsPictureLink/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsPictureLink.cs:14` · const = "ts-plink"
![mock](crops/sheets/type_TsPictureLink_mock.png) ![unity](crops/sheets/type_TsPictureLink_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsPictureLink/variant:Picture · Picture
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsPictureLink.cs:41` · variant
![mock](crops/sheets/type_TsPictureLink_mock.png) ![unity](crops/sheets/type_TsPictureLink_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsPictureLink/variant:Tag · Tag
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/TsPictureLink.cs:42` · variant
![mock](crops/sheets/type_TsPictureLink_mock.png) ![unity](crops/sheets/type_TsPictureLink_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsRecon · TsRecon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsRecon.cs:10` · clients: 0 · class
![mock](crops/sheets/type_TsRecon_mock.png) ![unity](crops/sheets/type_TsRecon_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### type:TsRecon/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsRecon.cs:13` · const = "ts-recon"
![mock](crops/sheets/type_TsRecon_mock.png) ![unity](crops/sheets/type_TsRecon_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### type:TsRecon/const:Forms · Forms
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsRecon.cs:14` · const = { "full", "icon", "compact" }
![mock](crops/sheets/type_TsRecon_mock.png) ![unity](crops/sheets/type_TsRecon_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### type:TsRecon/variant:Ai · Ai
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsRecon.cs:41` · variant
![mock](crops/sheets/type_TsRecon_mock.png) ![unity](crops/sheets/type_TsRecon_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### type:TsRecon/variant:Form · Form
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsRecon.cs:48` · variant
![mock](crops/sheets/type_TsRecon_mock.png) ![unity](crops/sheets/type_TsRecon_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### type:TsRecon/variant:Inert · Inert
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsRecon.cs:51` · variant
![mock](crops/sheets/type_TsRecon_mock.png) ![unity](crops/sheets/type_TsRecon_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

## type:TsSkeleton · TsSkeleton
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsSkeleton.cs:9` · clients: 1 · class
![mock](crops/sheets/type_TsSkeleton_mock.png) ![unity](crops/sheets/type_TsSkeleton_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### type:TsSkeleton/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsSkeleton.cs:12` · const = "ts-skeleton"
![mock](crops/sheets/type_TsSkeleton_mock.png) ![unity](crops/sheets/type_TsSkeleton_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### type:TsSkeleton/const:LowClass · LowClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsSkeleton.cs:13` · const = Block + "--low"
![mock](crops/sheets/type_TsSkeleton_mock.png) ![unity](crops/sheets/type_TsSkeleton_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

## type:TsStamp · TsStamp
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsStamp.cs:12` · clients: 0 · class
![mock](crops/sheets/type_TsStamp_mock.png) ![unity](crops/sheets/type_TsStamp_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### type:TsStamp/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsStamp.cs:15` · const = "ts-stamp"
![mock](crops/sheets/type_TsStamp_mock.png) ![unity](crops/sheets/type_TsStamp_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### type:TsStamp/const:Sizes · Sizes
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsStamp.cs:16` · const = { "s", "m", "l" }
![mock](crops/sheets/type_TsStamp_mock.png) ![unity](crops/sheets/type_TsStamp_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### type:TsStamp/variant:Collected · Collected
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsStamp.cs:48` · variant
![mock](crops/sheets/type_TsStamp_mock.png) ![unity](crops/sheets/type_TsStamp_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### type:TsStamp/variant:Size · Size
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsStamp.cs:50` · variant
![mock](crops/sheets/type_TsStamp_mock.png) ![unity](crops/sheets/type_TsStamp_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### type:TsStamp/variant:Picture · Picture
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsStamp.cs:53` · variant
![mock](crops/sheets/type_TsStamp_mock.png) ![unity](crops/sheets/type_TsStamp_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

## type:TsStatusDot · TsStatusDot
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsStatusDot.cs:15` · clients: 8 · class
![mock](crops/sheets/type_TsStatusDot_mock.png) ![unity](crops/sheets/type_TsStatusDot_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### type:TsStatusDot/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsStatusDot.cs:18` · const = "ts-status-dot"
![mock](crops/sheets/type_TsStatusDot_mock.png) ![unity](crops/sheets/type_TsStatusDot_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### type:TsStatusDot/const:BeatClass · BeatClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsStatusDot.cs:19` · const = Block + "--beat"
![mock](crops/sheets/type_TsStatusDot_mock.png) ![unity](crops/sheets/type_TsStatusDot_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### type:TsStatusDot/const:BeatToken · BeatToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsStatusDot.cs:20` · const = "--ts-duration-pulse"
![mock](crops/sheets/type_TsStatusDot_mock.png) ![unity](crops/sheets/type_TsStatusDot_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### type:TsStatusDot/const:Kinds · Kinds
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsStatusDot.cs:21` · const = { "status", "wall", "family", "notice", "stop", "event", "record" }
![mock](crops/sheets/type_TsStatusDot_mock.png) ![unity](crops/sheets/type_TsStatusDot_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### type:TsStatusDot/const:Statuses · Statuses
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsStatusDot.cs:22` · const = { "ok", "look", "limited", "gone", "error", "off", "chosen" }
![mock](crops/sheets/type_TsStatusDot_mock.png) ![unity](crops/sheets/type_TsStatusDot_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### type:TsStatusDot/const:Sizes · Sizes
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsStatusDot.cs:23` · const = { "m", "s", "xs" }
![mock](crops/sheets/type_TsStatusDot_mock.png) ![unity](crops/sheets/type_TsStatusDot_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### type:TsStatusDot/const:Families · Families
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsStatusDot.cs:24` · const = { "stories", "media", "play", "guides", "visit", "community" }
![mock](crops/sheets/type_TsStatusDot_mock.png) ![unity](crops/sheets/type_TsStatusDot_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### type:TsStatusDot/const:NoticeTones · NoticeTones
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsStatusDot.cs:25` · const = { "info", "warn", "ok" }
![mock](crops/sheets/type_TsStatusDot_mock.png) ![unity](crops/sheets/type_TsStatusDot_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### type:TsStatusDot/variant:Kind · Kind
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsStatusDot.cs:53` · variant
![mock](crops/sheets/type_TsStatusDot_mock.png) ![unity](crops/sheets/type_TsStatusDot_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### type:TsStatusDot/variant:Tone · Tone
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsStatusDot.cs:71` · variant
![mock](crops/sheets/type_TsStatusDot_mock.png) ![unity](crops/sheets/type_TsStatusDot_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### type:TsStatusDot/variant:Size · Size
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsStatusDot.cs:86` · variant
![mock](crops/sheets/type_TsStatusDot_mock.png) ![unity](crops/sheets/type_TsStatusDot_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### type:TsStatusDot/variant:Status · Status
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/TsStatusDot.cs:98` · variant
![mock](crops/sheets/type_TsStatusDot_mock.png) ![unity](crops/sheets/type_TsStatusDot_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

## type:TsStatusRow · TsStatusRow
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsStatusRow.cs:8` · clients: 0 · class
![mock](crops/sheets/type_TsStatusRow_mock.png) ![unity](crops/sheets/type_TsStatusRow_unity.png)
Verdict: ✓ igual (keep-list Q2/K1; no mockup)
Nota: 0 clients; AR-status adoption by PROPAGATE.

### type:TsStatusRow/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsStatusRow.cs:10` · const = "ts-statusrow"
![mock](crops/sheets/type_TsStatusRow_mock.png) ![unity](crops/sheets/type_TsStatusRow_unity.png)
Verdict: ✓ igual (keep-list Q2/K1; no mockup)
Nota: 0 clients; AR-status adoption by PROPAGATE.

### type:TsStatusRow/part:Disc · Disc
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsStatusRow.cs:32` · part
![mock](crops/sheets/type_TsStatusRow_mock.png) ![unity](crops/sheets/type_TsStatusRow_unity.png)
Verdict: ✓ igual (keep-list Q2/K1; no mockup)
Nota: 0 clients; AR-status adoption by PROPAGATE.

### type:TsStatusRow/part:Eyebrow · Eyebrow
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsStatusRow.cs:33` · part
![mock](crops/sheets/type_TsStatusRow_mock.png) ![unity](crops/sheets/type_TsStatusRow_unity.png)
Verdict: ✓ igual (keep-list Q2/K1; no mockup)
Nota: 0 clients; AR-status adoption by PROPAGATE.

### type:TsStatusRow/part:Title · Title
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsStatusRow.cs:34` · part
![mock](crops/sheets/type_TsStatusRow_mock.png) ![unity](crops/sheets/type_TsStatusRow_unity.png)
Verdict: ✓ igual (keep-list Q2/K1; no mockup)
Nota: 0 clients; AR-status adoption by PROPAGATE.

### type:TsStatusRow/part:Close · Close
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/TsStatusRow.cs:35` · part
![mock](crops/sheets/type_TsStatusRow_mock.png) ![unity](crops/sheets/type_TsStatusRow_unity.png)
Verdict: ✓ igual (keep-list Q2/K1; no mockup)
Nota: 0 clients; AR-status adoption by PROPAGATE.

## type:TsTile · TsTile
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsTile.cs:11` · clients: 0 · class
![mock](crops/sheets/type_TsTile_mock.png) ![unity](crops/sheets/type_TsTile_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### type:TsTile/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsTile.cs:14` · const = "ts-tile"
![mock](crops/sheets/type_TsTile_mock.png) ![unity](crops/sheets/type_TsTile_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### type:TsTile/variant:Line · Line
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsTile.cs:44` · variant
![mock](crops/sheets/type_TsTile_mock.png) ![unity](crops/sheets/type_TsTile_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### type:TsTile/part:Picture · Picture
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/TsTile.cs:45` · part
![mock](crops/sheets/type_TsTile_mock.png) ![unity](crops/sheets/type_TsTile_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

## type:TsTiles · TsTiles
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsTiles.cs:11` · clients: 2 · class
![mock](crops/sheets/type_TsTiles_mock.png) ![unity](crops/sheets/type_TsTiles_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsTiles/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsTiles.cs:14` · const = "ts-tiles"
![mock](crops/sheets/type_TsTiles_mock.png) ![unity](crops/sheets/type_TsTiles_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsTiles/const:TileClass · TileClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsTiles.cs:15` · const = Block + "__tile"
![mock](crops/sheets/type_TsTiles_mock.png) ![unity](crops/sheets/type_TsTiles_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsTiles/const:LowClass · LowClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsTiles.cs:15` · const = TileClass + "--low"
![mock](crops/sheets/type_TsTiles_mock.png) ![unity](crops/sheets/type_TsTiles_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsTiles/const:DelayTokens · DelayTokens
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsTiles.cs:18` · const = { "", "--ts-duration-fast", "--ts-duration", "--ts-duration-slow", "--ts-duration-slower" }
![mock](crops/sheets/type_TsTiles_mock.png) ![unity](crops/sheets/type_TsTiles_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsTransport · TsTransport
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/TsTransport.cs:10` · clients: 17 · class
![mock](crops/sheets/type_TsTransport_mock.png) ![unity](crops/sheets/type_TsTransport_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsTransport/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/TsTransport.cs:12` · const = "ts-transport"
![mock](crops/sheets/type_TsTransport_mock.png) ![unity](crops/sheets/type_TsTransport_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsTransport/const:Keys · Keys
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/TsTransport.cs:13` · const = { "back10", "fwd10", "prev", "next", "play", "pause", "stop" }
![mock](crops/sheets/type_TsTransport_mock.png) ![unity](crops/sheets/type_TsTransport_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsTransport/const:Sizes · Sizes
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/TsTransport.cs:14` · const = { "s", "m" }
![mock](crops/sheets/type_TsTransport_mock.png) ![unity](crops/sheets/type_TsTransport_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-badge · ts-badge
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:210` · clients: 1
![mock](crops/sheets/uss_ts-badge_mock.png) ![unity](crops/sheets/uss_ts-badge_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-badge--accent · ts-badge--accent
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:246` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-badge--accent_mock.png) ![unity](crops/sheets/uss_ts-badge--accent_unity.png)
Verdict: apagar — 0 clients: no TsBadge in Framework/Apps uses form accent/soft/correct/dot; mock draws none (plan A.2 unused variants)

### uss:ts-badge--caption · ts-badge--caption
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:238` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-badge--caption_mock.png) ![unity](crops/sheets/uss_ts-badge--caption_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-badge--correct · ts-badge--correct
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:224` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-badge--correct_mock.png) ![unity](crops/sheets/uss_ts-badge--correct_unity.png)
Verdict: apagar — 0 clients: no TsBadge in Framework/Apps uses form accent/soft/correct/dot; mock draws none (plan A.2 unused variants)

### uss:ts-badge--dot · ts-badge--dot
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:227` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-badge--dot_mock.png) ![unity](crops/sheets/uss_ts-badge--dot_unity.png)
Verdict: apagar — 0 clients: no TsBadge in Framework/Apps uses form accent/soft/correct/dot; mock draws none (plan A.2 unused variants)

### uss:ts-badge--glass · ts-badge--glass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:231` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-badge--glass_mock.png) ![unity](crops/sheets/uss_ts-badge--glass_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-badge--icon · ts-badge--icon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:233` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-badge--icon_mock.png) ![unity](crops/sheets/uss_ts-badge--icon_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-badge--soft · ts-badge--soft
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:222` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-badge--soft_mock.png) ![unity](crops/sheets/uss_ts-badge--soft_unity.png)
Verdict: apagar — 0 clients: no TsBadge in Framework/Apps uses form accent/soft/correct/dot; mock draws none (plan A.2 unused variants)

### uss:ts-badge--soon · ts-badge--soon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:235` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-badge--soon_mock.png) ![unity](crops/sheets/uss_ts-badge--soon_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-badge--strong · ts-badge--strong
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:243` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-badge--strong_mock.png) ![unity](crops/sheets/uss_ts-badge--strong_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-badge--tag · ts-badge--tag
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:229` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-badge--tag_mock.png) ![unity](crops/sheets/uss_ts-badge--tag_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-badge--wall · ts-badge--wall
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:241` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-badge--wall_mock.png) ![unity](crops/sheets/uss_ts-badge--wall_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-badge__check · ts-badge__check
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:221` · clients: 0 · part
![mock](crops/sheets/uss_ts-badge__check_mock.png) ![unity](crops/sheets/uss_ts-badge__check_unity.png)
Verdict: apagar — 0 clients: no TsBadge in Framework/Apps uses form accent/soft/correct/dot; mock draws none (plan A.2 unused variants)

### uss:ts-badge__words · ts-badge__words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:220` · clients: 0 · part
![mock](crops/sheets/uss_ts-badge__words_mock.png) ![unity](crops/sheets/uss_ts-badge__words_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-compare · ts-compare
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:214` · clients: 0
![mock](crops/sheets/uss_ts-compare_mock.png) ![unity](crops/sheets/uss_ts-compare_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-compare--framed · ts-compare--framed
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:215` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-compare--framed_mock.png) ![unity](crops/sheets/uss_ts-compare--framed_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-compare__clip · ts-compare__clip
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:217` · clients: 0 · part
![mock](crops/sheets/uss_ts-compare__clip_mock.png) ![unity](crops/sheets/uss_ts-compare__clip_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-compare__handle · ts-compare__handle
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:219` · clients: 0 · part
![mock](crops/sheets/uss_ts-compare__handle_mock.png) ![unity](crops/sheets/uss_ts-compare__handle_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-compare__knob · ts-compare__knob
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:220` · clients: 0 · part
![mock](crops/sheets/uss_ts-compare__knob_mock.png) ![unity](crops/sheets/uss_ts-compare__knob_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-compare__picture · ts-compare__picture
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:216` · clients: 0 · part
![mock](crops/sheets/uss_ts-compare__picture_mock.png) ![unity](crops/sheets/uss_ts-compare__picture_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-compare__tag · ts-compare__tag
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:221` · clients: 0 · part
![mock](crops/sheets/uss_ts-compare__tag_mock.png) ![unity](crops/sheets/uss_ts-compare__tag_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-compare__tag--now · ts-compare__tag--now
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:223` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-compare__tag--now_mock.png) ![unity](crops/sheets/uss_ts-compare__tag--now_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-compare__tag--then · ts-compare__tag--then
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:222` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-compare__tag--then_mock.png) ![unity](crops/sheets/uss_ts-compare__tag--then_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-countdown · ts-countdown
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:391` · clients: 0
![mock](crops/sheets/uss_ts-countdown_mock.png) ![unity](crops/sheets/uss_ts-countdown_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-countdown--still · ts-countdown--still
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:399` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-countdown--still_mock.png) ![unity](crops/sheets/uss_ts-countdown--still_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-countdown__ring · ts-countdown__ring
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:397` · clients: 0 · part
![mock](crops/sheets/uss_ts-countdown__ring_mock.png) ![unity](crops/sheets/uss_ts-countdown__ring_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-countdown__words · ts-countdown__words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:398` · clients: 0 · part
![mock](crops/sheets/uss_ts-countdown__words_mock.png) ![unity](crops/sheets/uss_ts-countdown__words_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

## uss:ts-empty · ts-empty
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:238` · clients: 0
![mock](crops/sheets/uss_ts-empty_mock.png) ![unity](crops/sheets/uss_ts-empty_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-empty__actions · ts-empty__actions
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:243` · clients: 0 · part
![mock](crops/sheets/uss_ts-empty__actions_mock.png) ![unity](crops/sheets/uss_ts-empty__actions_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-empty__illustration · ts-empty__illustration
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:239` · clients: 0 · part
![mock](crops/sheets/uss_ts-empty__illustration_mock.png) ![unity](crops/sheets/uss_ts-empty__illustration_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-empty__line · ts-empty__line
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:242` · clients: 0 · part
![mock](crops/sheets/uss_ts-empty__line_mock.png) ![unity](crops/sheets/uss_ts-empty__line_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-empty__pill · ts-empty__pill
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:240` · clients: 0 · part
![mock](crops/sheets/uss_ts-empty__pill_mock.png) ![unity](crops/sheets/uss_ts-empty__pill_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-empty__title · ts-empty__title
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:241` · clients: 0 · part
![mock](crops/sheets/uss_ts-empty__title_mock.png) ![unity](crops/sheets/uss_ts-empty__title_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-illustration · ts-illustration
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:273` · clients: 0
![mock](crops/sheets/uss_ts-illustration_mock.png) ![unity](crops/sheets/uss_ts-illustration_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-illustration--camera-off · ts-illustration--camera-off
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:291` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-illustration--camera-off_mock.png) ![unity](crops/sheets/uss_ts-illustration--camera-off_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-illustration--effect · ts-illustration--effect
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:283` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-illustration--effect_mock.png) ![unity](crops/sheets/uss_ts-illustration--effect_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-illustration__disc · ts-illustration__disc
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:288` · clients: 0 · part
![mock](crops/sheets/uss_ts-illustration__disc_mock.png) ![unity](crops/sheets/uss_ts-illustration__disc_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-illustration__disc--material · ts-illustration__disc--material
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:289` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-illustration__disc--material_mock.png) ![unity](crops/sheets/uss_ts-illustration__disc--material_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-illustration__flying · ts-illustration__flying
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:278` · clients: 0 · part
![mock](crops/sheets/uss_ts-illustration__flying_mock.png) ![unity](crops/sheets/uss_ts-illustration__flying_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-illustration__flying--landed · ts-illustration__flying--landed
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:281` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-illustration__flying--landed_mock.png) ![unity](crops/sheets/uss_ts-illustration__flying--landed_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-illustration__grid · ts-illustration__grid
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:274` · clients: 0 · part
![mock](crops/sheets/uss_ts-illustration__grid_mock.png) ![unity](crops/sheets/uss_ts-illustration__grid_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-illustration__hole · ts-illustration__hole
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:275` · clients: 0 · part
![mock](crops/sheets/uss_ts-illustration__hole_mock.png) ![unity](crops/sheets/uss_ts-illustration__hole_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-illustration__ring · ts-illustration__ring
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:284` · clients: 0 · part
![mock](crops/sheets/uss_ts-illustration__ring_mock.png) ![unity](crops/sheets/uss_ts-illustration__ring_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-illustration__ring--1 · ts-illustration__ring--1
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:285` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-illustration__ring--1_mock.png) ![unity](crops/sheets/uss_ts-illustration__ring--1_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-illustration__ring--2 · ts-illustration__ring--2
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:286` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-illustration__ring--2_mock.png) ![unity](crops/sheets/uss_ts-illustration__ring--2_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-illustration__ring--3 · ts-illustration__ring--3
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:287` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-illustration__ring--3_mock.png) ![unity](crops/sheets/uss_ts-illustration__ring--3_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-illustration__tile · ts-illustration__tile
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:275` · clients: 0 · part
![mock](crops/sheets/uss_ts-illustration__tile_mock.png) ![unity](crops/sheets/uss_ts-illustration__tile_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-masked · ts-masked
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:6` · clients: 1
![mock](crops/sheets/uss_ts-masked_mock.png) ![unity](crops/sheets/uss_ts-masked_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-masked--scrim · ts-masked--scrim
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:17` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-masked--scrim_mock.png) ![unity](crops/sheets/uss_ts-masked--scrim_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-media · ts-media
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:19` · clients: 1
![mock](crops/sheets/uss_ts-media_mock.png) ![unity](crops/sheets/uss_ts-media_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media--bleed · ts-media--bleed
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:264` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-media--bleed_mock.png) ![unity](crops/sheets/uss_ts-media--bleed_unity.png)
Verdict: ✓ igual (keep-list K1: v12_final_item draws the video progress line)
Nota: 0 clients today, PROPAGATE adopts.

### uss:ts-media--dim-off · ts-media--dim-off
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:34` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-media--dim-off_mock.png) ![unity](crops/sheets/uss_ts-media--dim-off_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps: only Flush/Thumb of TsMediaFrame are used); v12_final_item picture shows only the progress line, no caption/tag/control/arch

### uss:ts-media--flush · ts-media--flush
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:30` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-media--flush_mock.png) ![unity](crops/sheets/uss_ts-media--flush_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media--shape-arch · ts-media--shape-arch
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:29` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-media--shape-arch_mock.png) ![unity](crops/sheets/uss_ts-media--shape-arch_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps: only Flush/Thumb of TsMediaFrame are used); v12_final_item picture shows only the progress line, no caption/tag/control/arch

### uss:ts-media__caption · ts-media__caption
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:39` · clients: 0 · part
![mock](crops/sheets/uss_ts-media__caption_mock.png) ![unity](crops/sheets/uss_ts-media__caption_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps: only Flush/Thumb of TsMediaFrame are used); v12_final_item picture shows only the progress line, no caption/tag/control/arch

### uss:ts-media__caption--none · ts-media__caption--none
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:40` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-media__caption--none_mock.png) ![unity](crops/sheets/uss_ts-media__caption--none_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps: only Flush/Thumb of TsMediaFrame are used); v12_final_item picture shows only the progress line, no caption/tag/control/arch

### uss:ts-media__ctl · ts-media__ctl
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:36` · clients: 0 · part
![mock](crops/sheets/uss_ts-media__ctl_mock.png) ![unity](crops/sheets/uss_ts-media__ctl_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps: only Flush/Thumb of TsMediaFrame are used); v12_final_item picture shows only the progress line, no caption/tag/control/arch

### uss:ts-media__ctl--expand · ts-media__ctl--expand
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:38` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-media__ctl--expand_mock.png) ![unity](crops/sheets/uss_ts-media__ctl--expand_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps: only Flush/Thumb of TsMediaFrame are used); v12_final_item picture shows only the progress line, no caption/tag/control/arch

### uss:ts-media__ctl--play · ts-media__ctl--play
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:37` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-media__ctl--play_mock.png) ![unity](crops/sheets/uss_ts-media__ctl--play_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps: only Flush/Thumb of TsMediaFrame are used); v12_final_item picture shows only the progress line, no caption/tag/control/arch

### uss:ts-media__fill · ts-media__fill
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:32` · clients: 0 · part
![mock](crops/sheets/uss_ts-media__fill_mock.png) ![unity](crops/sheets/uss_ts-media__fill_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media__frame · ts-media__frame
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:20` · clients: 0 · part
![mock](crops/sheets/uss_ts-media__frame_mock.png) ![unity](crops/sheets/uss_ts-media__frame_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media__picture · ts-media__picture
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:33` · clients: 0 · part
![mock](crops/sheets/uss_ts-media__picture_mock.png) ![unity](crops/sheets/uss_ts-media__picture_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media__progress · ts-media__progress
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:266` · clients: 0 · part
![mock](crops/sheets/uss_ts-media__progress_mock.png) ![unity](crops/sheets/uss_ts-media__progress_unity.png)
Verdict: ✓ igual (keep-list K1: v12_final_item draws the video progress line)
Nota: 0 clients today, PROPAGATE adopts.

### uss:ts-media__tag · ts-media__tag
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:35` · clients: 0 · part
![mock](crops/sheets/uss_ts-media__tag_mock.png) ![unity](crops/sheets/uss_ts-media__tag_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps: only Flush/Thumb of TsMediaFrame are used); v12_final_item picture shows only the progress line, no caption/tag/control/arch

## uss:ts-media-grid · ts-media-grid
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Timeline/Timeline.uss:229` · clients: 0
![mock](crops/sheets/uss_ts-media-grid_mock.png) ![unity](crops/sheets/uss_ts-media-grid_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media-grid--big-span · ts-media-grid--big-span
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:260` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-media-grid--big-span_mock.png) ![unity](crops/sheets/uss_ts-media-grid--big-span_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media-grid__column · ts-media-grid__column
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:255` · clients: 0 · part
![mock](crops/sheets/uss_ts-media-grid__column_mock.png) ![unity](crops/sheets/uss_ts-media-grid__column_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media-grid__hole · ts-media-grid__hole
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:257` · clients: 0 · part
![mock](crops/sheets/uss_ts-media-grid__hole_mock.png) ![unity](crops/sheets/uss_ts-media-grid__hole_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media-grid__row · ts-media-grid__row
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:254` · clients: 0 · part
![mock](crops/sheets/uss_ts-media-grid__row_mock.png) ![unity](crops/sheets/uss_ts-media-grid__row_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media-grid__tile--next · ts-media-grid__tile--next
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:257` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-media-grid__tile--next_mock.png) ![unity](crops/sheets/uss_ts-media-grid__tile--next_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-media-tile · ts-media-tile
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:78` · clients: 0
![mock](crops/sheets/uss_ts-media-tile_mock.png) ![unity](crops/sheets/uss_ts-media-tile_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media-tile--big · ts-media-tile--big
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:96` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-media-tile--big_mock.png) ![unity](crops/sheets/uss_ts-media-tile--big_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media-tile--gallery · ts-media-tile--gallery
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:133` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-media-tile--gallery_mock.png) ![unity](crops/sheets/uss_ts-media-tile--gallery_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media-tile--mark · ts-media-tile--mark
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:151` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-media-tile--mark_mock.png) ![unity](crops/sheets/uss_ts-media-tile--mark_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media-tile--no-picture · ts-media-tile--no-picture
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:187` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-media-tile--no-picture_mock.png) ![unity](crops/sheets/uss_ts-media-tile--no-picture_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media-tile--s · ts-media-tile--s
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:87` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-media-tile--s_mock.png) ![unity](crops/sheets/uss_ts-media-tile--s_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media-tile--stage · ts-media-tile--stage
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:92` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-media-tile--stage_mock.png) ![unity](crops/sheets/uss_ts-media-tile--stage_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media-tile--wide · ts-media-tile--wide
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:163` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-media-tile--wide_mock.png) ![unity](crops/sheets/uss_ts-media-tile--wide_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media-tile__chip · ts-media-tile__chip
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:125` · clients: 0 · part
![mock](crops/sheets/uss_ts-media-tile__chip_mock.png) ![unity](crops/sheets/uss_ts-media-tile__chip_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media-tile__full · ts-media-tile__full
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:145` · clients: 0 · part
![mock](crops/sheets/uss_ts-media-tile__full_mock.png) ![unity](crops/sheets/uss_ts-media-tile__full_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media-tile__live · ts-media-tile__live
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:110` · clients: 0 · part
![mock](crops/sheets/uss_ts-media-tile__live_mock.png) ![unity](crops/sheets/uss_ts-media-tile__live_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media-tile__picture · ts-media-tile__picture
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:100` · clients: 0 · part
![mock](crops/sheets/uss_ts-media-tile__picture_mock.png) ![unity](crops/sheets/uss_ts-media-tile__picture_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media-tile__play · ts-media-tile__play
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:138` · clients: 0 · part
![mock](crops/sheets/uss_ts-media-tile__play_mock.png) ![unity](crops/sheets/uss_ts-media-tile__play_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media-tile__tag · ts-media-tile__tag
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:119` · clients: 0 · part
![mock](crops/sheets/uss_ts-media-tile__tag_mock.png) ![unity](crops/sheets/uss_ts-media-tile__tag_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media-tile__wall-dot · ts-media-tile__wall-dot
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:157` · clients: 0 · part
![mock](crops/sheets/uss_ts-media-tile__wall-dot_mock.png) ![unity](crops/sheets/uss_ts-media-tile__wall-dot_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media-tile__wide · ts-media-tile__wide
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:178` · clients: 0 · part
![mock](crops/sheets/uss_ts-media-tile__wide_mock.png) ![unity](crops/sheets/uss_ts-media-tile__wide_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media-tile__wide-play · ts-media-tile__wide-play
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:207` · clients: 0 · part
![mock](crops/sheets/uss_ts-media-tile__wide-play_mock.png) ![unity](crops/sheets/uss_ts-media-tile__wide-play_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-media-tile__wide-words · ts-media-tile__wide-words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:195` · clients: 0 · part
![mock](crops/sheets/uss_ts-media-tile__wide-words_mock.png) ![unity](crops/sheets/uss_ts-media-tile__wide-words_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-message · ts-message
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:5` · clients: 7
![mock](crops/sheets/uss_ts-message_mock.png) ![unity](crops/sheets/uss_ts-message_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### uss:ts-message--below · ts-message--below
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:424` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-message--below_mock.png) ![unity](crops/sheets/uss_ts-message--below_unity.png)
Verdict: apagar — 0 clients (no `Below =` outside TsNotice); v12_final_alerts draws none (plan row 136)

### uss:ts-message--compact · ts-message--compact
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:69` · clients: 2 · modifier
![mock](crops/sheets/uss_ts-message--compact_mock.png) ![unity](crops/sheets/uss_ts-message--compact_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### uss:ts-message--icon · ts-message--icon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:23` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-message--icon_mock.png) ![unity](crops/sheets/uss_ts-message--icon_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### uss:ts-message--notice-disc · ts-message--notice-disc
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:37` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-message--notice-disc_mock.png) ![unity](crops/sheets/uss_ts-message--notice-disc_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### uss:ts-message--notice-tile · ts-message--notice-tile
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:39` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-message--notice-tile_mock.png) ![unity](crops/sheets/uss_ts-message--notice-tile_unity.png)
Verdict: apagar — look tile / Below: 0 clients, option value the app never picks, mock draws none (plan A.2 row 136)

### uss:ts-message--ok · ts-message--ok
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:32` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-message--ok_mock.png) ![unity](crops/sheets/uss_ts-message--ok_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### uss:ts-message--stack · ts-message--stack
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:67` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-message--stack_mock.png) ![unity](crops/sheets/uss_ts-message--stack_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### uss:ts-message--system · ts-message--system
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:37` · clients: 1 · modifier
![mock](crops/sheets/uss_ts-message--system_mock.png) ![unity](crops/sheets/uss_ts-message--system_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### uss:ts-message--toast · ts-message--toast
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:58` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-message--toast_mock.png) ![unity](crops/sheets/uss_ts-message--toast_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### uss:ts-message--warn · ts-message--warn
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:30` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-message--warn_mock.png) ![unity](crops/sheets/uss_ts-message--warn_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### uss:ts-message--wide · ts-message--wide
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:70` · clients: 1 · modifier
![mock](crops/sheets/uss_ts-message--wide_mock.png) ![unity](crops/sheets/uss_ts-message--wide_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### uss:ts-message__act · ts-message__act
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:29` · clients: 0 · part
![mock](crops/sheets/uss_ts-message__act_mock.png) ![unity](crops/sheets/uss_ts-message__act_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### uss:ts-message__acts · ts-message__acts
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:27` · clients: 2 · part
![mock](crops/sheets/uss_ts-message__acts_mock.png) ![unity](crops/sheets/uss_ts-message__acts_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### uss:ts-message__acts--none · ts-message__acts--none
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:28` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-message__acts--none_mock.png) ![unity](crops/sheets/uss_ts-message__acts--none_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### uss:ts-message__close · ts-message__close
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:407` · clients: 0 · part
![mock](crops/sheets/uss_ts-message__close_mock.png) ![unity](crops/sheets/uss_ts-message__close_unity.png)
Verdict: ✓ igual (keep-list: TsNotice close mark, shown in v12_final_alerts)

### uss:ts-message__close--none · ts-message__close--none
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:408` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-message__close--none_mock.png) ![unity](crops/sheets/uss_ts-message__close--none_unity.png)
Verdict: ✓ igual (keep-list: TsNotice close mark, shown in v12_final_alerts)

### uss:ts-message__icon · ts-message__icon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:24` · clients: 0 · part
![mock](crops/sheets/uss_ts-message__icon_mock.png) ![unity](crops/sheets/uss_ts-message__icon_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### uss:ts-message__light · ts-message__light
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:412` · clients: 0 · part
![mock](crops/sheets/uss_ts-message__light_mock.png) ![unity](crops/sheets/uss_ts-message__light_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### uss:ts-message__status · ts-message__status
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:22` · clients: 0 · part
![mock](crops/sheets/uss_ts-message__status_mock.png) ![unity](crops/sheets/uss_ts-message__status_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### uss:ts-message__sub · ts-message__sub
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:20` · clients: 0 · part
![mock](crops/sheets/uss_ts-message__sub_mock.png) ![unity](crops/sheets/uss_ts-message__sub_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### uss:ts-message__sub--none · ts-message__sub--none
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:21` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-message__sub--none_mock.png) ![unity](crops/sheets/uss_ts-message__sub--none_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### uss:ts-message__text · ts-message__text
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:18` · clients: 1 · part
![mock](crops/sheets/uss_ts-message__text_mock.png) ![unity](crops/sheets/uss_ts-message__text_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

### uss:ts-message__words · ts-message__words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:19` · clients: 0 · part
![mock](crops/sheets/uss_ts-message__words_mock.png) ![unity](crops/sheets/uss_ts-message__words_unity.png)
Verdict: ✓ igual
Nota: Premium dark info/Download/Not now matches v12_final_alerts; 4 looks of DemoV12Alerts match mock (solid plate, status disc, light, close x).

## uss:ts-mini · ts-mini
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/Mini.uss:5` · clients: 3
![mock](crops/sheets/uss_ts-mini_mock.png) ![unity](crops/sheets/uss_ts-mini_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)
Nota: mock part 7 Mini; DemoV12Parts draws only balloon; TsMini 14 clients (Card/Guide faces).

### uss:ts-mini--pop-media · ts-mini--pop-media
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/Mini.uss:65` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-mini--pop-media_mock.png) ![unity](crops/sheets/uss_ts-mini--pop-media_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)
Nota: mock part 7 Mini; DemoV12Parts draws only balloon; TsMini 14 clients (Card/Guide faces).

### uss:ts-mini__caption · ts-mini__caption
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/Mini.uss:43` · clients: 0 · part
![mock](crops/sheets/uss_ts-mini__caption_mock.png) ![unity](crops/sheets/uss_ts-mini__caption_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)
Nota: mock part 7 Mini; DemoV12Parts draws only balloon; TsMini 14 clients (Card/Guide faces).

### uss:ts-mini__close · ts-mini__close
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/Mini.uss:16` · clients: 0 · part
![mock](crops/sheets/uss_ts-mini__close_mock.png) ![unity](crops/sheets/uss_ts-mini__close_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)
Nota: mock part 7 Mini; DemoV12Parts draws only balloon; TsMini 14 clients (Card/Guide faces).

### uss:ts-mini__controls · ts-mini__controls
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/Mini.uss:36` · clients: 0 · part
![mock](crops/sheets/uss_ts-mini__controls_mock.png) ![unity](crops/sheets/uss_ts-mini__controls_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)
Nota: mock part 7 Mini; DemoV12Parts draws only balloon; TsMini 14 clients (Card/Guide faces).

### uss:ts-mini__end · ts-mini__end
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/Mini.uss:37` · clients: 0 · part
![mock](crops/sheets/uss_ts-mini__end_mock.png) ![unity](crops/sheets/uss_ts-mini__end_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)
Nota: mock part 7 Mini; DemoV12Parts draws only balloon; TsMini 14 clients (Card/Guide faces).

### uss:ts-mini__foot · ts-mini__foot
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/Mini.uss:39` · clients: 0 · part
![mock](crops/sheets/uss_ts-mini__foot_mock.png) ![unity](crops/sheets/uss_ts-mini__foot_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)
Nota: mock part 7 Mini; DemoV12Parts draws only balloon; TsMini 14 clients (Card/Guide faces).

### uss:ts-mini__mark · ts-mini__mark
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/Mini.uss:42` · clients: 0 · part
![mock](crops/sheets/uss_ts-mini__mark_mock.png) ![unity](crops/sheets/uss_ts-mini__mark_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)
Nota: mock part 7 Mini; DemoV12Parts draws only balloon; TsMini 14 clients (Card/Guide faces).

### uss:ts-mini__open · ts-mini__open
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/Mini.uss:17` · clients: 0 · part
![mock](crops/sheets/uss_ts-mini__open_mock.png) ![unity](crops/sheets/uss_ts-mini__open_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)
Nota: mock part 7 Mini; DemoV12Parts draws only balloon; TsMini 14 clients (Card/Guide faces).

### uss:ts-mini__pic · ts-mini__pic
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/Mini.uss:28` · clients: 0 · part
![mock](crops/sheets/uss_ts-mini__pic_mock.png) ![unity](crops/sheets/uss_ts-mini__pic_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)
Nota: mock part 7 Mini; DemoV12Parts draws only balloon; TsMini 14 clients (Card/Guide faces).

### uss:ts-mini__pop · ts-mini__pop
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/Mini.uss:49` · clients: 0 · part
![mock](crops/sheets/uss_ts-mini__pop_mock.png) ![unity](crops/sheets/uss_ts-mini__pop_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)
Nota: mock part 7 Mini; DemoV12Parts draws only balloon; TsMini 14 clients (Card/Guide faces).

### uss:ts-mini__pop-eyebrow · ts-mini__pop-eyebrow
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/Mini.uss:60` · clients: 0 · part
![mock](crops/sheets/uss_ts-mini__pop-eyebrow_mock.png) ![unity](crops/sheets/uss_ts-mini__pop-eyebrow_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)
Nota: mock part 7 Mini; DemoV12Parts draws only balloon; TsMini 14 clients (Card/Guide faces).

### uss:ts-mini__pop-pic · ts-mini__pop-pic
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/Mini.uss:58` · clients: 0 · part
![mock](crops/sheets/uss_ts-mini__pop-pic_mock.png) ![unity](crops/sheets/uss_ts-mini__pop-pic_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)
Nota: mock part 7 Mini; DemoV12Parts draws only balloon; TsMini 14 clients (Card/Guide faces).

### uss:ts-mini__pop-title · ts-mini__pop-title
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/Mini.uss:61` · clients: 0 · part
![mock](crops/sheets/uss_ts-mini__pop-title_mock.png) ![unity](crops/sheets/uss_ts-mini__pop-title_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)
Nota: mock part 7 Mini; DemoV12Parts draws only balloon; TsMini 14 clients (Card/Guide faces).

### uss:ts-mini__pop-words · ts-mini__pop-words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/Mini.uss:59` · clients: 0 · part
![mock](crops/sheets/uss_ts-mini__pop-words_mock.png) ![unity](crops/sheets/uss_ts-mini__pop-words_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)
Nota: mock part 7 Mini; DemoV12Parts draws only balloon; TsMini 14 clients (Card/Guide faces).

### uss:ts-mini__row · ts-mini__row
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/Mini.uss:15` · clients: 0 · part
![mock](crops/sheets/uss_ts-mini__row_mock.png) ![unity](crops/sheets/uss_ts-mini__row_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)
Nota: mock part 7 Mini; DemoV12Parts draws only balloon; TsMini 14 clients (Card/Guide faces).

### uss:ts-mini__sub · ts-mini__sub
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/Mini.uss:35` · clients: 0 · part
![mock](crops/sheets/uss_ts-mini__sub_mock.png) ![unity](crops/sheets/uss_ts-mini__sub_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)
Nota: mock part 7 Mini; DemoV12Parts draws only balloon; TsMini 14 clients (Card/Guide faces).

### uss:ts-mini__title · ts-mini__title
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/Mini.uss:34` · clients: 0 · part
![mock](crops/sheets/uss_ts-mini__title_mock.png) ![unity](crops/sheets/uss_ts-mini__title_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)
Nota: mock part 7 Mini; DemoV12Parts draws only balloon; TsMini 14 clients (Card/Guide faces).

### uss:ts-mini__words · ts-mini__words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/Mini.uss:33` · clients: 0 · part
![mock](crops/sheets/uss_ts-mini__words_mock.png) ![unity](crops/sheets/uss_ts-mini__words_unity.png)
Verdict: ✓ igual (not built: Q7, U-CL V12 parts round)
Nota: mock part 7 Mini; DemoV12Parts draws only balloon; TsMini 14 clients (Card/Guide faces).

## uss:ts-motif-arch · ts-motif-arch
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:14` · clients: 0
![mock](crops/sheets/uss_ts-motif-arch_mock.png) ![unity](crops/sheets/uss_ts-motif-arch_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps: only Flush/Thumb of TsMediaFrame are used); v12_final_item picture shows only the progress line, no caption/tag/control/arch

## uss:ts-motif-cartouche · ts-motif-cartouche
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:16` · clients: 0
![mock](crops/sheets/uss_ts-motif-cartouche_mock.png) ![unity](crops/sheets/uss_ts-motif-cartouche_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps: only Flush/Thumb of TsMediaFrame are used); v12_final_item picture shows only the progress line, no caption/tag/control/arch

## uss:ts-motif-scallop · ts-motif-scallop
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:15` · clients: 0
![mock](crops/sheets/uss_ts-motif-scallop_mock.png) ![unity](crops/sheets/uss_ts-motif-scallop_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps: only Flush/Thumb of TsMediaFrame are used); v12_final_item picture shows only the progress line, no caption/tag/control/arch

## uss:ts-pill · ts-pill
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:193` · clients: 0
![mock](crops/sheets/uss_ts-pill_mock.png) ![unity](crops/sheets/uss_ts-pill_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: mock mapped here is the V11 «Show me on the wall» button (TsButton); ts-pill is TsBadge's pill shape (11 clients via TsBadge).

### uss:ts-pill--round · ts-pill--round
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:194` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-pill--round_mock.png) ![unity](crops/sheets/uss_ts-pill--round_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: mock mapped here is the V11 «Show me on the wall» button (TsButton); ts-pill is TsBadge's pill shape (11 clients via TsBadge).

### uss:ts-pill--tag · ts-pill--tag
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:200` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-pill--tag_mock.png) ![unity](crops/sheets/uss_ts-pill--tag_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: mock mapped here is the V11 «Show me on the wall» button (TsButton); ts-pill is TsBadge's pill shape (11 clients via TsBadge).

### uss:ts-pill--tight · ts-pill--tight
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:206` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-pill--tight_mock.png) ![unity](crops/sheets/uss_ts-pill--tight_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: mock mapped here is the V11 «Show me on the wall» button (TsButton); ts-pill is TsBadge's pill shape (11 clients via TsBadge).

## uss:ts-plink · ts-plink
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:56` · clients: 0
![mock](crops/sheets/uss_ts-plink_mock.png) ![unity](crops/sheets/uss_ts-plink_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-plink__next · ts-plink__next
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:75` · clients: 0 · part
![mock](crops/sheets/uss_ts-plink__next_mock.png) ![unity](crops/sheets/uss_ts-plink__next_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-plink__picture · ts-plink__picture
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:71` · clients: 0 · part
![mock](crops/sheets/uss_ts-plink__picture_mock.png) ![unity](crops/sheets/uss_ts-plink__picture_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-plink__picture--none · ts-plink__picture--none
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:72` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-plink__picture--none_mock.png) ![unity](crops/sheets/uss_ts-plink__picture--none_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-plink__tag · ts-plink__tag
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:73` · clients: 0 · part
![mock](crops/sheets/uss_ts-plink__tag_mock.png) ![unity](crops/sheets/uss_ts-plink__tag_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-plink__words · ts-plink__words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:74` · clients: 0 · part
![mock](crops/sheets/uss_ts-plink__words_mock.png) ![unity](crops/sheets/uss_ts-plink__words_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-recon · ts-recon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:351` · clients: 0
![mock](crops/sheets/uss_ts-recon_mock.png) ![unity](crops/sheets/uss_ts-recon_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-recon--compact · ts-recon--compact
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:373` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-recon--compact_mock.png) ![unity](crops/sheets/uss_ts-recon--compact_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-recon--icon · ts-recon--icon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:373` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-recon--icon_mock.png) ![unity](crops/sheets/uss_ts-recon--icon_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-recon--inert · ts-recon--inert
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:378` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-recon--inert_mock.png) ![unity](crops/sheets/uss_ts-recon--inert_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-recon--kind-imagined · ts-recon--kind-imagined
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:375` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-recon--kind-imagined_mock.png) ![unity](crops/sheets/uss_ts-recon--kind-imagined_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-recon__ai · ts-recon__ai
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:362` · clients: 0 · part
![mock](crops/sheets/uss_ts-recon__ai_mock.png) ![unity](crops/sheets/uss_ts-recon__ai_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-recon__ai--none · ts-recon__ai--none
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:372` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-recon__ai--none_mock.png) ![unity](crops/sheets/uss_ts-recon__ai--none_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-recon__w · ts-recon__w
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:361` · clients: 0 · part
![mock](crops/sheets/uss_ts-recon__w_mock.png) ![unity](crops/sheets/uss_ts-recon__w_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

## uss:ts-skeleton · ts-skeleton
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:126` · clients: 0
![mock](crops/sheets/uss_ts-skeleton_mock.png) ![unity](crops/sheets/uss_ts-skeleton_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-skeleton--low · ts-skeleton--low
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:153` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-skeleton--low_mock.png) ![unity](crops/sheets/uss_ts-skeleton--low_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-skeleton__line · ts-skeleton__line
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:128` · clients: 0 · part
![mock](crops/sheets/uss_ts-skeleton__line_mock.png) ![unity](crops/sheets/uss_ts-skeleton__line_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-skeleton__line--short · ts-skeleton__line--short
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:152` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-skeleton__line--short_mock.png) ![unity](crops/sheets/uss_ts-skeleton__line--short_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-skeleton__lines · ts-skeleton__lines
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:144` · clients: 0 · part
![mock](crops/sheets/uss_ts-skeleton__lines_mock.png) ![unity](crops/sheets/uss_ts-skeleton__lines_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-skeleton__pic · ts-skeleton__pic
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:128` · clients: 0 · part
![mock](crops/sheets/uss_ts-skeleton__pic_mock.png) ![unity](crops/sheets/uss_ts-skeleton__pic_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-skeleton__row · ts-skeleton__row
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:127` · clients: 0 · part
![mock](crops/sheets/uss_ts-skeleton__row_mock.png) ![unity](crops/sheets/uss_ts-skeleton__row_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

## uss:ts-stamp · ts-stamp
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:59` · clients: 0
![mock](crops/sheets/uss_ts-stamp_mock.png) ![unity](crops/sheets/uss_ts-stamp_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-stamp--got · ts-stamp--got
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:77` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-stamp--got_mock.png) ![unity](crops/sheets/uss_ts-stamp--got_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-stamp--l · ts-stamp--l
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:75` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-stamp--l_mock.png) ![unity](crops/sheets/uss_ts-stamp--l_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-stamp--m · ts-stamp--m
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:73` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-stamp--m_mock.png) ![unity](crops/sheets/uss_ts-stamp--m_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-stamp--s · ts-stamp--s
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:95` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-stamp--s_mock.png) ![unity](crops/sheets/uss_ts-stamp--s_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-stamp--seal-frame · ts-stamp--seal-frame
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:97` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-stamp--seal-frame_mock.png) ![unity](crops/sheets/uss_ts-stamp--seal-frame_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-stamp__glyph · ts-stamp__glyph
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:74` · clients: 0 · part
![mock](crops/sheets/uss_ts-stamp__glyph_mock.png) ![unity](crops/sheets/uss_ts-stamp__glyph_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-stamp__glyph--hidden · ts-stamp__glyph--hidden
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:76` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-stamp__glyph--hidden_mock.png) ![unity](crops/sheets/uss_ts-stamp__glyph--hidden_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-stamp__seal · ts-stamp__seal
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:79` · clients: 0 · part
![mock](crops/sheets/uss_ts-stamp__seal_mock.png) ![unity](crops/sheets/uss_ts-stamp__seal_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

## uss:ts-status-dot · ts-status-dot
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:242` · clients: 1
![mock](crops/sheets/uss_ts-status-dot_mock.png) ![unity](crops/sheets/uss_ts-status-dot_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--beat · ts-status-dot--beat
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:151` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--beat_mock.png) ![unity](crops/sheets/uss_ts-status-dot--beat_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--chosen · ts-status-dot--chosen
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:148` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--chosen_mock.png) ![unity](crops/sheets/uss_ts-status-dot--chosen_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--corner · ts-status-dot--corner
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:133` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--corner_mock.png) ![unity](crops/sheets/uss_ts-status-dot--corner_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--error · ts-status-dot--error
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:145` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--error_mock.png) ![unity](crops/sheets/uss_ts-status-dot--error_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--event · ts-status-dot--event
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:188` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--event_mock.png) ![unity](crops/sheets/uss_ts-status-dot--event_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--family · ts-status-dot--family
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:171` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--family_mock.png) ![unity](crops/sheets/uss_ts-status-dot--family_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--gone · ts-status-dot--gone
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:144` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--gone_mock.png) ![unity](crops/sheets/uss_ts-status-dot--gone_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--limited · ts-status-dot--limited
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:146` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--limited_mock.png) ![unity](crops/sheets/uss_ts-status-dot--limited_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--look · ts-status-dot--look
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:146` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--look_mock.png) ![unity](crops/sheets/uss_ts-status-dot--look_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--moment · ts-status-dot--moment
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:186` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--moment_mock.png) ![unity](crops/sheets/uss_ts-status-dot--moment_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--off · ts-status-dot--off
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:147` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--off_mock.png) ![unity](crops/sheets/uss_ts-status-dot--off_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--ok · ts-status-dot--ok
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:143` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--ok_mock.png) ![unity](crops/sheets/uss_ts-status-dot--ok_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--on · ts-status-dot--on
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:183` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--on_mock.png) ![unity](crops/sheets/uss_ts-status-dot--on_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--record · ts-status-dot--record
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:162` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--record_mock.png) ![unity](crops/sheets/uss_ts-status-dot--record_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--s · ts-status-dot--s
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:169` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--s_mock.png) ![unity](crops/sheets/uss_ts-status-dot--s_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--status · ts-status-dot--status
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:134` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--status_mock.png) ![unity](crops/sheets/uss_ts-status-dot--status_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--stop · ts-status-dot--stop
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:182` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--stop_mock.png) ![unity](crops/sheets/uss_ts-status-dot--stop_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--tone-community · ts-status-dot--tone-community
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:177` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--tone-community_mock.png) ![unity](crops/sheets/uss_ts-status-dot--tone-community_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--tone-guides · ts-status-dot--tone-guides
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:175` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--tone-guides_mock.png) ![unity](crops/sheets/uss_ts-status-dot--tone-guides_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--tone-info · ts-status-dot--tone-info
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:178` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--tone-info_mock.png) ![unity](crops/sheets/uss_ts-status-dot--tone-info_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--tone-media · ts-status-dot--tone-media
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:173` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--tone-media_mock.png) ![unity](crops/sheets/uss_ts-status-dot--tone-media_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--tone-ok · ts-status-dot--tone-ok
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:180` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--tone-ok_mock.png) ![unity](crops/sheets/uss_ts-status-dot--tone-ok_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--tone-play · ts-status-dot--tone-play
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:174` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--tone-play_mock.png) ![unity](crops/sheets/uss_ts-status-dot--tone-play_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--tone-stories · ts-status-dot--tone-stories
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:172` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--tone-stories_mock.png) ![unity](crops/sheets/uss_ts-status-dot--tone-stories_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--tone-visit · ts-status-dot--tone-visit
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:176` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--tone-visit_mock.png) ![unity](crops/sheets/uss_ts-status-dot--tone-visit_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--tone-warn · ts-status-dot--tone-warn
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:179` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--tone-warn_mock.png) ![unity](crops/sheets/uss_ts-status-dot--tone-warn_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--wall · ts-status-dot--wall
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:154` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--wall_mock.png) ![unity](crops/sheets/uss_ts-status-dot--wall_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot--xs · ts-status-dot--xs
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:170` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-status-dot--xs_mock.png) ![unity](crops/sheets/uss_ts-status-dot--xs_unity.png)
Verdict: apagar — 0 clients (TsText.WallDot replaces it); not drawn by mock (plan A.2 inline wall dot)

### uss:ts-status-dot__half · ts-status-dot__half
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:149` · clients: 0 · part
![mock](crops/sheets/uss_ts-status-dot__half_mock.png) ![unity](crops/sheets/uss_ts-status-dot__half_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

### uss:ts-status-dot__mark · ts-status-dot__mark
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:242` · clients: 0 · part
![mock](crops/sheets/uss_ts-status-dot__mark_mock.png) ![unity](crops/sheets/uss_ts-status-dot__mark_unity.png)
Verdict: ✓ igual
Nota: mock V11 chat ardot = green dot in white ring; Unity ok/look/limited dots ring+face print in kit/Marks; sheet crop shows disc only. Tokens parity: no ≠ rows.

## uss:ts-statusrow · ts-statusrow
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:440` · clients: 0
![mock](crops/sheets/uss_ts-statusrow_mock.png) ![unity](crops/sheets/uss_ts-statusrow_unity.png)
Verdict: ✓ igual (keep-list Q2/K1; no mockup)
Nota: 0 clients; AR-status adoption by PROPAGATE.

### uss:ts-statusrow__eyebrow · ts-statusrow__eyebrow
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:443` · clients: 0 · part
![mock](crops/sheets/uss_ts-statusrow__eyebrow_mock.png) ![unity](crops/sheets/uss_ts-statusrow__eyebrow_unity.png)
Verdict: ✓ igual (keep-list Q2/K1; no mockup)
Nota: 0 clients; AR-status adoption by PROPAGATE.

### uss:ts-statusrow__title · ts-statusrow__title
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:444` · clients: 0 · part
![mock](crops/sheets/uss_ts-statusrow__title_mock.png) ![unity](crops/sheets/uss_ts-statusrow__title_unity.png)
Verdict: ✓ igual (keep-list Q2/K1; no mockup)
Nota: 0 clients; AR-status adoption by PROPAGATE.

### uss:ts-statusrow__words · ts-statusrow__words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Messages/Messages.uss:441` · clients: 0 · part
![mock](crops/sheets/uss_ts-statusrow__words_mock.png) ![unity](crops/sheets/uss_ts-statusrow__words_unity.png)
Verdict: ✓ igual (keep-list Q2/K1; no mockup)
Nota: 0 clients; AR-status adoption by PROPAGATE.

## uss:ts-thumb · ts-thumb
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:228` · clients: 0
![mock](crops/sheets/uss_ts-thumb_mock.png) ![unity](crops/sheets/uss_ts-thumb_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-thumb--ground · ts-thumb--ground
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:250` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-thumb--ground_mock.png) ![unity](crops/sheets/uss_ts-thumb--ground_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-thumb--round · ts-thumb--round
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:242` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-thumb--round_mock.png) ![unity](crops/sheets/uss_ts-thumb--round_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-thumb--s · ts-thumb--s
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss:236` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-thumb--s_mock.png) ![unity](crops/sheets/uss_ts-thumb--s_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-tile · ts-tile
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:35` · clients: 0
![mock](crops/sheets/uss_ts-tile_mock.png) ![unity](crops/sheets/uss_ts-tile_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-tile__line · ts-tile__line
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:50` · clients: 0 · part
![mock](crops/sheets/uss_ts-tile__line_mock.png) ![unity](crops/sheets/uss_ts-tile__line_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-tile__line--none · ts-tile__line--none
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:51` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-tile__line--none_mock.png) ![unity](crops/sheets/uss_ts-tile__line--none_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-tile__name · ts-tile__name
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:49` · clients: 0 · part
![mock](crops/sheets/uss_ts-tile__name_mock.png) ![unity](crops/sheets/uss_ts-tile__name_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-tile__pic · ts-tile__pic
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:43` · clients: 0 · part
![mock](crops/sheets/uss_ts-tile__pic_mock.png) ![unity](crops/sheets/uss_ts-tile__pic_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

### uss:ts-tile__text · ts-tile__text
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Lists/Lists.uss:48` · clients: 0 · part
![mock](crops/sheets/uss_ts-tile__text_mock.png) ![unity](crops/sheets/uss_ts-tile__text_unity.png)
Verdict: apagar — 0 clients (grep Framework/Apps outside Services/Dev/Tests = 0; plan A.2 unused type) and no V12/V11 mock DOM or print draws it

## uss:ts-tiles · ts-tiles
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:62` · clients: 2
![mock](crops/sheets/uss_ts-tiles_mock.png) ![unity](crops/sheets/uss_ts-tiles_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-tiles__corner · ts-tiles__corner
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:79` · clients: 0 · part
![mock](crops/sheets/uss_ts-tiles__corner_mock.png) ![unity](crops/sheets/uss_ts-tiles__corner_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-tiles__corner--a · ts-tiles__corner--a
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:89` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-tiles__corner--a_mock.png) ![unity](crops/sheets/uss_ts-tiles__corner--a_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-tiles__corner--b · ts-tiles__corner--b
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:90` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-tiles__corner--b_mock.png) ![unity](crops/sheets/uss_ts-tiles__corner--b_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-tiles__dot · ts-tiles__dot
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:79` · clients: 0 · part
![mock](crops/sheets/uss_ts-tiles__dot_mock.png) ![unity](crops/sheets/uss_ts-tiles__dot_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-tiles__tile · ts-tiles__tile
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:63` · clients: 0 · part
![mock](crops/sheets/uss_ts-tiles__tile_mock.png) ![unity](crops/sheets/uss_ts-tiles__tile_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-tiles__tile--even · ts-tiles__tile--even
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:106` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-tiles__tile--even_mock.png) ![unity](crops/sheets/uss_ts-tiles__tile--even_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-tiles__tile--low · ts-tiles__tile--low
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:92` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-tiles__tile--low_mock.png) ![unity](crops/sheets/uss_ts-tiles__tile--low_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-tiles__tile--odd · ts-tiles__tile--odd
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:105` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-tiles__tile--odd_mock.png) ![unity](crops/sheets/uss_ts-tiles__tile--odd_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-transport · ts-transport
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Mini/Mini.uss:88` · clients: 0
![mock](crops/sheets/uss_ts-transport_mock.png) ![unity](crops/sheets/uss_ts-transport_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-transport__key--main · ts-transport__key--main
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:315` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-transport__key--main_mock.png) ![unity](crops/sheets/uss_ts-transport__key--main_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-compare-* · --ts-compare-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:259` · clients: 0 · 1 names, e.g. --ts-compare-line
![mock](crops/sheets/tok_--ts-compare-_mock.png) ![unity](crops/sheets/tok_--ts-compare-_unity.png)
Verdict: ✓ igual (token parity: parity_after.tsv has no ≠ rows for this family)

## tok:--ts-media-* · --ts-media-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:91` · clients: 52 · 43 names, e.g. --ts-media-plan-line, --ts-media-plan-cone, --ts-media-plan-dot
![mock](crops/sheets/tok_--ts-media-_mock.png) ![unity](crops/sheets/tok_--ts-media-_unity.png)
Verdict: ✓ igual (token parity: parity_after.tsv has no ≠ rows for this family)

## tok:--ts-notice-* · --ts-notice-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:113` · clients: 0 · 26 names, e.g. --ts-notice-light-info, --ts-notice-light-warn, --ts-notice-light-ok
![mock](crops/sheets/tok_--ts-notice-_mock.png) ![unity](crops/sheets/tok_--ts-notice-_unity.png)
Verdict: ✓ igual (token parity: parity_after.tsv has no ≠ rows for this family)

## tok:--ts-stamp-* · --ts-stamp-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1056` · clients: 5 · 2 names, e.g. --ts-stamp-small-thumbs, --ts-stamp-large-thumbs
![mock](crops/sheets/tok_--ts-stamp-_mock.png) ![unity](crops/sheets/tok_--ts-stamp-_unity.png)
Verdict: apagar — only reader is TsStamp.cs:19-20 (itself apagar); no mock
Nota: grep Framework/Apps outside Services: 0.

## tok:--ts-status-* · --ts-status-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1253` · clients: 15 · 7 names, e.g. --ts-status-0, --ts-status-1, --ts-status-2
![mock](crops/sheets/tok_--ts-status-_mock.png) ![unity](crops/sheets/tok_--ts-status-_unity.png)
Verdict: ✓ igual (token parity: parity_after.tsv has no ≠ rows for this family)

## tok:--ts-tile-* · --ts-tile-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1060` · clients: 1 · 3 names, e.g. --ts-tile-ground-alpha, --ts-tile-corner-alpha, --ts-tile-petal-alpha
![mock](crops/sheets/tok_--ts-tile-_mock.png) ![unity](crops/sheets/tok_--ts-tile-_unity.png)
Verdict: ✓ igual (token parity: parity_after.tsv has no ≠ rows for this family)

## page:Media · Media
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return Media(backdrop)
![mock](crops/sheets/page_Media_mock.png) ![unity](crops/sheets/page_Media_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: catalogue page; Alerts/Media prints compared with v12_final_alerts/_item/_media where drawn

## page:Downloads · Downloads
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return Downloads(backdrop)
![mock](crops/sheets/page_Downloads_mock.png) ![unity](crops/sheets/page_Downloads_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: catalogue page; Alerts/Media prints compared with v12_final_alerts/_item/_media where drawn

## page:States · States
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return States(backdrop)
![mock](crops/sheets/page_States_mock.png) ![unity](crops/sheets/page_States_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: catalogue page; Alerts/Media prints compared with v12_final_alerts/_item/_media where drawn

## page:PageMarks · PageMarks
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return PageMarks(backdrop)
![mock](crops/sheets/page_PageMarks_mock.png) ![unity](crops/sheets/page_PageMarks_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: catalogue page; Alerts/Media prints compared with v12_final_alerts/_item/_media where drawn

## page:MediaControls · MediaControls
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return ComponentGalleryMediaControls.Build(backdrop)
![mock](crops/sheets/page_MediaControls_mock.png) ![unity](crops/sheets/page_MediaControls_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: catalogue page; Alerts/Media prints compared with v12_final_alerts/_item/_media where drawn

## page:Explore · Explore
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return new TileStories.AppShell.ExploreView(true
![mock](crops/sheets/page_Explore_mock.png) ![unity](crops/sheets/page_Explore_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: catalogue page; Alerts/Media prints compared with v12_final_alerts/_item/_media where drawn

## page:Marks · Marks
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return ComponentGalleryMarks.Build(backdrop)
![mock](crops/sheets/page_Marks_mock.png) ![unity](crops/sheets/page_Marks_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: catalogue page; Alerts/Media prints compared with v12_final_alerts/_item/_media where drawn

## page:DemoV12Alerts · DemoV12Alerts
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryV12Page.cs: Alerts(wall
![mock](crops/sheets/page_DemoV12Alerts_mock.png) ![unity](crops/sheets/page_DemoV12Alerts_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: catalogue page; Alerts/Media prints compared with v12_final_alerts/_item/_media where drawn

## page:DemoV12Downloads · DemoV12Downloads
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryV12Page.cs: Downloads()
![mock](crops/sheets/page_DemoV12Downloads_mock.png) ![unity](crops/sheets/page_DemoV12Downloads_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: catalogue page; Alerts/Media prints compared with v12_final_alerts/_item/_media where drawn

## page:DemoV12Media1 · DemoV12Media1
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryV12Page.cs: Media(wall
![mock](crops/sheets/page_DemoV12Media1_mock.png) ![unity](crops/sheets/page_DemoV12Media1_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: catalogue page; Alerts/Media prints compared with v12_final_alerts/_item/_media where drawn

## page:DemoV12Media2 · DemoV12Media2
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryV12Page.cs: Media(wall
![mock](crops/sheets/page_DemoV12Media2_mock.png) ![unity](crops/sheets/page_DemoV12Media2_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: catalogue page; Alerts/Media prints compared with v12_final_alerts/_item/_media where drawn

## page:DemoV12Parts · DemoV12Parts
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · 
![mock](crops/sheets/page_DemoV12Parts_mock.png) ![unity](crops/sheets/page_DemoV12Parts_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: catalogue page; Alerts/Media prints compared with v12_final_alerts/_item/_media where drawn

# guide/talk/recorder/balloons/ontap

## type:TsBubble · TsBubble
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsBubble.cs:16` · clients: 9 · class
![mock](crops/sheets/type_TsBubble_mock.png) ![unity](crops/sheets/type_TsBubble_unity.png)
Verdict: ✓ igual

### type:TsBubble/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsBubble.cs:19` · const = "ts-bubble"
![mock](crops/sheets/type_TsBubble_mock.png) ![unity](crops/sheets/type_TsBubble_unity.png)
Verdict: ✓ igual

### type:TsBubble/const:Tails · Tails
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsBubble.cs:20` · const = { "none", "down", "up", "left", "right" }
![mock](crops/sheets/type_TsBubble_mock.png) ![unity](crops/sheets/type_TsBubble_unity.png)
Verdict: ✓ igual
Nota: trim to { none, down } when up/left/right are deleted

### type:TsBubble/const:Surfaces · Surfaces
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsBubble.cs:21` · const = { "solid", "glass" }
![mock](crops/sheets/type_TsBubble_mock.png) ![unity](crops/sheets/type_TsBubble_unity.png)
Verdict: ✓ igual
Nota: trim to solid when glass is deleted

### type:TsBubble/variant:Live · Live
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsBubble.cs:69` · variant
![mock](crops/sheets/type_TsBubble_mock.png) ![unity](crops/sheets/type_TsBubble_unity.png)
Verdict: ✓ igual

### type:TsBubble/part:LiveLayer · LiveLayer
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsBubble.cs:81` · part
![mock](crops/sheets/type_TsBubble_mock.png) ![unity](crops/sheets/type_TsBubble_unity.png)
Verdict: ✓ igual

### type:TsBubble/variant:Tail · Tail
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsBubble.cs:87` · variant
![mock](crops/sheets/type_TsBubble_mock.png) ![unity](crops/sheets/type_TsBubble_unity.png)
Verdict: ✓ igual

### type:TsBubble/variant:Surface · Surface
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsBubble.cs:88` · variant
![mock](crops/sheets/type_TsBubble_mock.png) ![unity](crops/sheets/type_TsBubble_unity.png)
Verdict: apagar — glass surface: 0 clients (only ComponentGalleryPages.cs:320-336), mock draws only a flat/solid bubble, plan A.2 unused variants
Nota: solid stays (TsSurface.Wear card); keep Surface only if solid default is needed internally

### type:TsBubble/variant:Note · Note
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsBubble.cs:95` · variant
![mock](crops/sheets/type_TsBubble_mock.png) ![unity](crops/sheets/type_TsBubble_unity.png)
Verdict: ✓ igual

### type:TsBubble/variant:Picture · Picture
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsBubble.cs:98` · variant
![mock](crops/sheets/type_TsBubble_mock.png) ![unity](crops/sheets/type_TsBubble_unity.png)
Verdict: ✓ igual

### type:TsBubble/variant:Secret · Secret
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsBubble.cs:116` · variant
![mock](crops/sheets/type_TsBubble_mock.png) ![unity](crops/sheets/type_TsBubble_unity.png)
Verdict: apagar — Secret psst bubble: 0 clients (only ComponentGalleryPages.cs:320-336), mock draws only a flat/solid bubble, plan A.2 unused variants

## type:TsDemoArc · TsDemoArc
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsDemoArc.cs:10` · clients: 4 · class
![mock](crops/sheets/type_TsDemoArc_mock.png) ![unity](crops/sheets/type_TsDemoArc_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsDemoArc/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsDemoArc.cs:12` · const = "ts-demo-arc"
![mock](crops/sheets/type_TsDemoArc_mock.png) ![unity](crops/sheets/type_TsDemoArc_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsDemoHand · TsDemoHand
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsDemoHand.cs:12` · clients: 12 · class
![mock](crops/sheets/type_TsDemoHand_mock.png) ![unity](crops/sheets/type_TsDemoHand_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsDemoHand/const:LayerClass · LayerClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsDemoHand.cs:14` · const = "ts-demo-hand"
![mock](crops/sheets/type_TsDemoHand_mock.png) ![unity](crops/sheets/type_TsDemoHand_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsDemoHand/const:VeilClass · VeilClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsDemoHand.cs:14` · const = "ts-demo-hand__veil"
![mock](crops/sheets/type_TsDemoHand_mock.png) ![unity](crops/sheets/type_TsDemoHand_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsDemoHand/const:LabelClass · LabelClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsDemoHand.cs:14` · const = "ts-demo-hand__label"
![mock](crops/sheets/type_TsDemoHand_mock.png) ![unity](crops/sheets/type_TsDemoHand_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsDemoHand/const:LayerName · LayerName
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsDemoHand.cs:15` · const = "ts-demo-hand"
![mock](crops/sheets/type_TsDemoHand_mock.png) ![unity](crops/sheets/type_TsDemoHand_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsDemoHand/part:Label · Label
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsDemoHand.cs:32` · part
![mock](crops/sheets/type_TsDemoHand_mock.png) ![unity](crops/sheets/type_TsDemoHand_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsDemoHand/part:Veil · Veil
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsDemoHand.cs:34` · part
![mock](crops/sheets/type_TsDemoHand_mock.png) ![unity](crops/sheets/type_TsDemoHand_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsDemoRing · TsDemoRing
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsDemoRing.cs:7` · clients: 3 · class
![mock](crops/sheets/type_TsDemoRing_mock.png) ![unity](crops/sheets/type_TsDemoRing_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsDemoRing/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsDemoRing.cs:9` · const = "ts-demo-ring"
![mock](crops/sheets/type_TsDemoRing_mock.png) ![unity](crops/sheets/type_TsDemoRing_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsPointMarker · TsPointMarker
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsPointMarker.cs:12` · clients: 13 · class
![mock](crops/sheets/type_TsPointMarker_mock.png) ![unity](crops/sheets/type_TsPointMarker_unity.png)
Verdict: ✓ igual

### type:TsPointMarker/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsPointMarker.cs:15` · const = "ts-pointmarker"
![mock](crops/sheets/type_TsPointMarker_mock.png) ![unity](crops/sheets/type_TsPointMarker_unity.png)
Verdict: ✓ igual

### type:TsPointMarker/variant:Number · Number
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsPointMarker.cs:48` · variant
![mock](crops/sheets/type_TsPointMarker_mock.png) ![unity](crops/sheets/type_TsPointMarker_unity.png)
Verdict: ✓ igual

### type:TsPointMarker/variant:Path · Path
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/TsPointMarker.cs:54` · variant
![mock](crops/sheets/type_TsPointMarker_mock.png) ![unity](crops/sheets/type_TsPointMarker_unity.png)
Verdict: ✓ igual

## type:TsReadAlong · TsReadAlong
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsReadAlong.cs:18` · clients: 27 · class
![mock](crops/sheets/type_TsReadAlong_mock.png) ![unity](crops/sheets/type_TsReadAlong_unity.png)
Verdict: ≠ corrigir — read-along highlight fill is a stronger amber pill with thick gold underline in the mock (light looks), Unity paler peach with thin underline; dark fill browner — owner: --ts-read-head (Theme asset) / --ts-read-tail

### type:TsReadAlong/const:LayerClass · LayerClass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsReadAlong.cs:20` · const = "ts-read-along"
![mock](crops/sheets/type_TsReadAlong_mock.png) ![unity](crops/sheets/type_TsReadAlong_unity.png)
Verdict: ✓ igual

### type:TsReadAlong/const:HeadToken · HeadToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsReadAlong.cs:21` · const = "--ts-read-head"
![mock](crops/sheets/type_TsReadAlong_mock.png) ![unity](crops/sheets/type_TsReadAlong_unity.png)
Verdict: ≠ corrigir — read-along highlight fill is a stronger amber pill with thick gold underline in the mock (light looks), Unity paler peach with thin underline; dark fill browner — owner: --ts-read-head (Theme asset) / --ts-read-tail

### type:TsReadAlong/const:TailToken · TailToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsReadAlong.cs:21` · const = "--ts-read-tail"
![mock](crops/sheets/type_TsReadAlong_mock.png) ![unity](crops/sheets/type_TsReadAlong_unity.png)
Verdict: ✓ igual

### type:TsReadAlong/const:UnderlineToken · UnderlineToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsReadAlong.cs:21` · const = "--ts-gold-ink"
![mock](crops/sheets/type_TsReadAlong_mock.png) ![unity](crops/sheets/type_TsReadAlong_unity.png)
Verdict: ✓ igual

### type:TsReadAlong/const:RadiusToken · RadiusToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsReadAlong.cs:22` · const = "--ts-radius-s"
![mock](crops/sheets/type_TsReadAlong_mock.png) ![unity](crops/sheets/type_TsReadAlong_unity.png)
Verdict: ✓ igual

### type:TsReadAlong/part:Text · Text
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsReadAlong.cs:31` · part
![mock](crops/sheets/type_TsReadAlong_mock.png) ![unity](crops/sheets/type_TsReadAlong_unity.png)
Verdict: ✓ igual

### type:TsReadAlong/part:Layer · Layer
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsReadAlong.cs:32` · part
![mock](crops/sheets/type_TsReadAlong_mock.png) ![unity](crops/sheets/type_TsReadAlong_unity.png)
Verdict: ✓ igual

### type:TsReadAlong/variant:Mode · Mode
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsReadAlong.cs:33` · variant
![mock](crops/sheets/type_TsReadAlong_mock.png) ![unity](crops/sheets/type_TsReadAlong_unity.png)
Verdict: ✓ igual

### type:TsReadAlong/variant:Trail · Trail
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsReadAlong.cs:34` · variant
![mock](crops/sheets/type_TsReadAlong_mock.png) ![unity](crops/sheets/type_TsReadAlong_unity.png)
Verdict: ✓ igual

### type:TsReadAlong/variant:Glide · Glide
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsReadAlong.cs:35` · variant
![mock](crops/sheets/type_TsReadAlong_mock.png) ![unity](crops/sheets/type_TsReadAlong_unity.png)
Verdict: ✓ igual

### type:TsReadAlong/variant:Clock · Clock
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsReadAlong.cs:37` · variant
![mock](crops/sheets/type_TsReadAlong_mock.png) ![unity](crops/sheets/type_TsReadAlong_unity.png)
Verdict: ✓ igual

### type:TsReadAlong/variant:Reduced · Reduced
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/TsReadAlong.cs:40` · variant
![mock](crops/sheets/type_TsReadAlong_mock.png) ![unity](crops/sheets/type_TsReadAlong_unity.png)
Verdict: ✓ igual

## type:TsShowFrame · TsShowFrame
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsShowFrame.cs:15` · clients: 17 · class
![mock](crops/sheets/type_TsShowFrame_mock.png) ![unity](crops/sheets/type_TsShowFrame_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsShowFrame/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsShowFrame.cs:18` · const = "ts-show-frame"
![mock](crops/sheets/type_TsShowFrame_mock.png) ![unity](crops/sheets/type_TsShowFrame_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsShowFrame/const:CloseName · CloseName
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsShowFrame.cs:18` · const = "ts-show-frame-close"
![mock](crops/sheets/type_TsShowFrame_mock.png) ![unity](crops/sheets/type_TsShowFrame_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsShowFrame/const:GoldToken · GoldToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsShowFrame.cs:19` · const = "--ts-wall-mark"
![mock](crops/sheets/type_TsShowFrame_mock.png) ![unity](crops/sheets/type_TsShowFrame_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsShowFrame/const:UnderToken · UnderToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsShowFrame.cs:19` · const = "--ts-frame-under"
![mock](crops/sheets/type_TsShowFrame_mock.png) ![unity](crops/sheets/type_TsShowFrame_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsShowFrame/const:ScanToken · ScanToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsShowFrame.cs:19` · const = "--ts-on-scrim"
![mock](crops/sheets/type_TsShowFrame_mock.png) ![unity](crops/sheets/type_TsShowFrame_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsShowFrame/const:ScanRoundToken · ScanRoundToken
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsShowFrame.cs:19` · const = "--ts-radius-m"
![mock](crops/sheets/type_TsShowFrame_mock.png) ![unity](crops/sheets/type_TsShowFrame_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsShowFrame/const:ShowLook · ShowLook
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsShowFrame.cs:20` · const = "show"
![mock](crops/sheets/type_TsShowFrame_mock.png) ![unity](crops/sheets/type_TsShowFrame_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsShowFrame/const:ScanLook · ScanLook
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsShowFrame.cs:20` · const = "scan"
![mock](crops/sheets/type_TsShowFrame_mock.png) ![unity](crops/sheets/type_TsShowFrame_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsShowFrame/part:CloseDisc · CloseDisc
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsShowFrame.cs:57` · part
![mock](crops/sheets/type_TsShowFrame_mock.png) ![unity](crops/sheets/type_TsShowFrame_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsShowFrame/variant:Tint · Tint
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsShowFrame.cs:68` · variant
![mock](crops/sheets/type_TsShowFrame_mock.png) ![unity](crops/sheets/type_TsShowFrame_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsShowFrame/variant:Look · Look
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/TsShowFrame.cs:70` · variant
![mock](crops/sheets/type_TsShowFrame_mock.png) ![unity](crops/sheets/type_TsShowFrame_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsVoiceRecorder · TsVoiceRecorder
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsVoiceRecorder.cs:15` · clients: 5 · class
![mock](crops/sheets/type_TsVoiceRecorder_mock.png) ![unity](crops/sheets/type_TsVoiceRecorder_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsVoiceRecorder/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsVoiceRecorder.cs:18` · const = "ts-vrec"
![mock](crops/sheets/type_TsVoiceRecorder_mock.png) ![unity](crops/sheets/type_TsVoiceRecorder_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsVoiceRecorder/variant:Clock · Clock
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsVoiceRecorder.cs:119` · variant
![mock](crops/sheets/type_TsVoiceRecorder_mock.png) ![unity](crops/sheets/type_TsVoiceRecorder_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsVoiceRecorder/part:Avatar · Avatar
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsVoiceRecorder.cs:123` · part
![mock](crops/sheets/type_TsVoiceRecorder_mock.png) ![unity](crops/sheets/type_TsVoiceRecorder_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsVoiceRecorder/variant:Saving · Saving
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsVoiceRecorder.cs:237` · variant
![mock](crops/sheets/type_TsVoiceRecorder_mock.png) ![unity](crops/sheets/type_TsVoiceRecorder_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsVoiceRecorder/variant:GlowLevel · GlowLevel
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsVoiceRecorder.cs:245` · variant
![mock](crops/sheets/type_TsVoiceRecorder_mock.png) ![unity](crops/sheets/type_TsVoiceRecorder_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## type:TsVoiceWave · TsVoiceWave
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsVoiceWave.cs:13` · clients: 11 · class
![mock](crops/sheets/type_TsVoiceWave_mock.png) ![unity](crops/sheets/type_TsVoiceWave_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsVoiceWave/const:Block · Block
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsVoiceWave.cs:15` · const = "ts-wave"
![mock](crops/sheets/type_TsVoiceWave_mock.png) ![unity](crops/sheets/type_TsVoiceWave_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsVoiceWave/variant:Clock · Clock
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsVoiceWave.cs:34` · variant
![mock](crops/sheets/type_TsVoiceWave_mock.png) ![unity](crops/sheets/type_TsVoiceWave_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsVoiceWave/variant:Speaking · Speaking
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsVoiceWave.cs:47` · variant
![mock](crops/sheets/type_TsVoiceWave_mock.png) ![unity](crops/sheets/type_TsVoiceWave_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsVoiceWave/variant:ReduceMotion · ReduceMotion
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsVoiceWave.cs:62` · variant
![mock](crops/sheets/type_TsVoiceWave_mock.png) ![unity](crops/sheets/type_TsVoiceWave_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsVoiceWave/variant:Levels · Levels
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsVoiceWave.cs:66` · variant
![mock](crops/sheets/type_TsVoiceWave_mock.png) ![unity](crops/sheets/type_TsVoiceWave_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### type:TsVoiceWave/variant:Played · Played
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/TsVoiceWave.cs:78` · variant
![mock](crops/sheets/type_TsVoiceWave_mock.png) ![unity](crops/sheets/type_TsVoiceWave_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-bubble · ts-bubble
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:63` · clients: 5
![mock](crops/sheets/uss_ts-bubble_mock.png) ![unity](crops/sheets/uss_ts-bubble_unity.png)
Verdict: ✓ igual

### uss:ts-bubble--flat · ts-bubble--flat
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:207` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-bubble--flat_mock.png) ![unity](crops/sheets/uss_ts-bubble--flat_unity.png)
Verdict: ✓ igual

### uss:ts-bubble--form-floating · ts-bubble--form-floating
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:75` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-bubble--form-floating_mock.png) ![unity](crops/sheets/uss_ts-bubble--form-floating_unity.png)
Verdict: apagar — Floating form: 0 clients (only ComponentGalleryPages.cs:320-336), mock draws only a flat/solid bubble, plan A.2 unused variants

### uss:ts-bubble--glass · ts-bubble--glass
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:79` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-bubble--glass_mock.png) ![unity](crops/sheets/uss_ts-bubble--glass_unity.png)
Verdict: apagar — .ts-bubble--glass: 0 clients (only ComponentGalleryPages.cs:320-336), mock draws only a flat/solid bubble, plan A.2 unused variants

### uss:ts-bubble--mine · ts-bubble--mine
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:199` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-bubble--mine_mock.png) ![unity](crops/sheets/uss_ts-bubble--mine_unity.png)
Verdict: ✓ igual

### uss:ts-bubble--note · ts-bubble--note
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:203` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-bubble--note_mock.png) ![unity](crops/sheets/uss_ts-bubble--note_unity.png)
Verdict: ✓ igual

### uss:ts-bubble--secret · ts-bubble--secret
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:90` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-bubble--secret_mock.png) ![unity](crops/sheets/uss_ts-bubble--secret_unity.png)
Verdict: apagar — .ts-bubble--secret: 0 clients (only ComponentGalleryPages.cs:320-336), mock draws only a flat/solid bubble, plan A.2 unused variants

### uss:ts-bubble--solid · ts-bubble--solid
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:94` · clients: 1 · modifier
![mock](crops/sheets/uss_ts-bubble--solid_mock.png) ![unity](crops/sheets/uss_ts-bubble--solid_unity.png)
Verdict: ✓ igual

### uss:ts-bubble--tail-down · ts-bubble--tail-down
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:81` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-bubble--tail-down_mock.png) ![unity](crops/sheets/uss_ts-bubble--tail-down_unity.png)
Verdict: ✓ igual

### uss:ts-bubble--tail-left · ts-bubble--tail-left
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:85` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-bubble--tail-left_mock.png) ![unity](crops/sheets/uss_ts-bubble--tail-left_unity.png)
Verdict: apagar — tail left: 0 clients (only ComponentGalleryPages.cs:320-336), mock draws only a flat/solid bubble, plan A.2 unused variants

### uss:ts-bubble--tail-none · ts-bubble--tail-none
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:80` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-bubble--tail-none_mock.png) ![unity](crops/sheets/uss_ts-bubble--tail-none_unity.png)
Verdict: ✓ igual

### uss:ts-bubble--tail-right · ts-bubble--tail-right
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:87` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-bubble--tail-right_mock.png) ![unity](crops/sheets/uss_ts-bubble--tail-right_unity.png)
Verdict: apagar — tail right: 0 clients (only ComponentGalleryPages.cs:320-336), mock draws only a flat/solid bubble, plan A.2 unused variants

### uss:ts-bubble--tail-up · ts-bubble--tail-up
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:83` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-bubble--tail-up_mock.png) ![unity](crops/sheets/uss_ts-bubble--tail-up_unity.png)
Verdict: apagar — tail up: 0 clients (only ComponentGalleryPages.cs:320-336), mock draws only a flat/solid bubble, plan A.2 unused variants

### uss:ts-bubble--unsigned · ts-bubble--unsigned
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:71` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-bubble--unsigned_mock.png) ![unity](crops/sheets/uss_ts-bubble--unsigned_unity.png)
Verdict: ✓ igual

### uss:ts-bubble__acts · ts-bubble__acts
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:73` · clients: 1 · part
![mock](crops/sheets/uss_ts-bubble__acts_mock.png) ![unity](crops/sheets/uss_ts-bubble__acts_unity.png)
Verdict: ✓ igual

### uss:ts-bubble__in · ts-bubble__in
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:67` · clients: 0 · part
![mock](crops/sheets/uss_ts-bubble__in_mock.png) ![unity](crops/sheets/uss_ts-bubble__in_unity.png)
Verdict: ✓ igual

### uss:ts-bubble__picture · ts-bubble__picture
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:219` · clients: 0 · part
![mock](crops/sheets/uss_ts-bubble__picture_mock.png) ![unity](crops/sheets/uss_ts-bubble__picture_unity.png)
Verdict: ✓ igual

### uss:ts-bubble__rough · ts-bubble__rough
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:92` · clients: 0 · part
![mock](crops/sheets/uss_ts-bubble__rough_mock.png) ![unity](crops/sheets/uss_ts-bubble__rough_unity.png)
Verdict: ✓ igual

### uss:ts-bubble__sign · ts-bubble__sign
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:68` · clients: 2 · part
![mock](crops/sheets/uss_ts-bubble__sign_mock.png) ![unity](crops/sheets/uss_ts-bubble__sign_unity.png)
Verdict: ✓ igual

### uss:ts-bubble__tail · ts-bubble__tail
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:78` · clients: 0 · part
![mock](crops/sheets/uss_ts-bubble__tail_mock.png) ![unity](crops/sheets/uss_ts-bubble__tail_unity.png)
Verdict: ✓ igual

### uss:ts-bubble__text · ts-bubble__text
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:72` · clients: 0 · part
![mock](crops/sheets/uss_ts-bubble__text_mock.png) ![unity](crops/sheets/uss_ts-bubble__text_unity.png)
Verdict: ✓ igual

### uss:ts-bubble__who · ts-bubble__who
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:70` · clients: 2 · part
![mock](crops/sheets/uss_ts-bubble__who_mock.png) ![unity](crops/sheets/uss_ts-bubble__who_unity.png)
Verdict: ✓ igual

## uss:ts-demo-arc · ts-demo-arc
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/Show.uss:62` · clients: 0
![mock](crops/sheets/uss_ts-demo-arc_mock.png) ![unity](crops/sheets/uss_ts-demo-arc_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-demo-hand · ts-demo-hand
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/Show.uss:8` · clients: 0
![mock](crops/sheets/uss_ts-demo-hand_mock.png) ![unity](crops/sheets/uss_ts-demo-hand_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-demo-hand__label · ts-demo-hand__label
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/Show.uss:8` · clients: 0 · part
![mock](crops/sheets/uss_ts-demo-hand__label_mock.png) ![unity](crops/sheets/uss_ts-demo-hand__label_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-demo-hand__veil · ts-demo-hand__veil
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/Show.uss:4` · clients: 0 · part
![mock](crops/sheets/uss_ts-demo-hand__veil_mock.png) ![unity](crops/sheets/uss_ts-demo-hand__veil_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-demo-ring · ts-demo-ring
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/Show.uss:53` · clients: 0
![mock](crops/sheets/uss_ts-demo-ring_mock.png) ![unity](crops/sheets/uss_ts-demo-ring_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-edge-indicator · ts-edge-indicator
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Edge/Edge.uss:2` · clients: 0
![mock](crops/sheets/uss_ts-edge-indicator_mock.png) ![unity](crops/sheets/uss_ts-edge-indicator_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-edge-indicator__name · ts-edge-indicator__name
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Edge/Edge.uss:6` · clients: 0 · part
![mock](crops/sheets/uss_ts-edge-indicator__name_mock.png) ![unity](crops/sheets/uss_ts-edge-indicator__name_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-edge-indicator__paint · ts-edge-indicator__paint
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Edge/Edge.uss:2` · clients: 0 · part
![mock](crops/sheets/uss_ts-edge-indicator__paint_mock.png) ![unity](crops/sheets/uss_ts-edge-indicator__paint_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-edge-indicator__photo · ts-edge-indicator__photo
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Edge/Edge.uss:4` · clients: 0 · part
![mock](crops/sheets/uss_ts-edge-indicator__photo_mock.png) ![unity](crops/sheets/uss_ts-edge-indicator__photo_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-edge-indicator__photo-clip · ts-edge-indicator__photo-clip
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Edge/Edge.uss:5` · clients: 0 · part
![mock](crops/sheets/uss_ts-edge-indicator__photo-clip_mock.png) ![unity](crops/sheets/uss_ts-edge-indicator__photo-clip_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-edge-indicator__ring · ts-edge-indicator__ring
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Edge/Edge.uss:2` · clients: 0 · part
![mock](crops/sheets/uss_ts-edge-indicator__ring_mock.png) ![unity](crops/sheets/uss_ts-edge-indicator__ring_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-edge-indicator__small · ts-edge-indicator__small
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Edge/Edge.uss:3` · clients: 0 · part
![mock](crops/sheets/uss_ts-edge-indicator__small_mock.png) ![unity](crops/sheets/uss_ts-edge-indicator__small_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-full-balloon · ts-full-balloon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Balloon/Balloon.uss:5` · clients: 0
![mock](crops/sheets/uss_ts-full-balloon_mock.png) ![unity](crops/sheets/uss_ts-full-balloon_unity.png)
Verdict: ✓ igual

### uss:ts-full-balloon__body · ts-full-balloon__body
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Balloon/Balloon.uss:11` · clients: 0 · part
![mock](crops/sheets/uss_ts-full-balloon__body_mock.png) ![unity](crops/sheets/uss_ts-full-balloon__body_unity.png)
Verdict: ✓ igual

### uss:ts-full-balloon__line · ts-full-balloon__line
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Balloon/Balloon.uss:10` · clients: 0 · part
![mock](crops/sheets/uss_ts-full-balloon__line_mock.png) ![unity](crops/sheets/uss_ts-full-balloon__line_unity.png)
Verdict: ✓ igual

### uss:ts-full-balloon__words · ts-full-balloon__words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Balloon/Balloon.uss:21` · clients: 0 · part
![mock](crops/sheets/uss_ts-full-balloon__words_mock.png) ![unity](crops/sheets/uss_ts-full-balloon__words_unity.png)
Verdict: ≠ corrigir — Playful tape fill: mock = light paper in light, navy in dark (AT-250, v12_final_ontap), Unity = per-role pastel/coloured tapes — owner: Balloon.uss __words--role-* (tape face/ink per look)

### uss:ts-full-balloon__words--ink · ts-full-balloon__words--ink
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Balloon/Balloon.uss:26` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-full-balloon__words--ink_mock.png) ![unity](crops/sheets/uss_ts-full-balloon__words--ink_unity.png)
Verdict: ✓ igual

### uss:ts-full-balloon__words--role-destructive · ts-full-balloon__words--role-destructive
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Balloon/Balloon.uss:33` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-full-balloon__words--role-destructive_mock.png) ![unity](crops/sheets/uss_ts-full-balloon__words--role-destructive_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: no client role (plan A.2 deletes unused roles)

### uss:ts-full-balloon__words--role-guide · ts-full-balloon__words--role-guide
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Balloon/Balloon.uss:28` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-full-balloon__words--role-guide_mock.png) ![unity](crops/sheets/uss_ts-full-balloon__words--role-guide_unity.png)
Verdict: ≠ corrigir — Playful tape fill: mock = light paper in light, navy in dark (AT-250, v12_final_ontap), Unity = per-role pastel/coloured tapes — owner: Balloon.uss __words--role-* (tape face/ink per look)

### uss:ts-full-balloon__words--role-media · ts-full-balloon__words--role-media
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Balloon/Balloon.uss:30` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-full-balloon__words--role-media_mock.png) ![unity](crops/sheets/uss_ts-full-balloon__words--role-media_unity.png)
Verdict: ≠ corrigir — Playful tape fill: mock = light paper in light, navy in dark (AT-250, v12_final_ontap), Unity = per-role pastel/coloured tapes — owner: Balloon.uss __words--role-* (tape face/ink per look)

### uss:ts-full-balloon__words--role-play · ts-full-balloon__words--role-play
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Balloon/Balloon.uss:31` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-full-balloon__words--role-play_mock.png) ![unity](crops/sheets/uss_ts-full-balloon__words--role-play_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: no client role (plan A.2 deletes unused roles)

### uss:ts-full-balloon__words--role-save · ts-full-balloon__words--role-save
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Balloon/Balloon.uss:29` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-full-balloon__words--role-save_mock.png) ![unity](crops/sheets/uss_ts-full-balloon__words--role-save_unity.png)
Verdict: ≠ corrigir — Playful tape fill: mock = light paper in light, navy in dark (AT-250, v12_final_ontap), Unity = per-role pastel/coloured tapes — owner: Balloon.uss __words--role-* (tape face/ink per look)

### uss:ts-full-balloon__words--role-saved · ts-full-balloon__words--role-saved
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Balloon/Balloon.uss:32` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-full-balloon__words--role-saved_mock.png) ![unity](crops/sheets/uss_ts-full-balloon__words--role-saved_unity.png)
Verdict: ✓ igual (no mockup; catalogue)
Nota: no client role (plan A.2 deletes unused roles)

### uss:ts-full-balloon__words--role-story · ts-full-balloon__words--role-story
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Balloon/Balloon.uss:27` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-full-balloon__words--role-story_mock.png) ![unity](crops/sheets/uss_ts-full-balloon__words--role-story_unity.png)
Verdict: ≠ corrigir — Playful tape fill: mock = light paper in light, navy in dark (AT-250, v12_final_ontap), Unity = per-role pastel/coloured tapes — owner: Balloon.uss __words--role-* (tape face/ink per look)

## uss:ts-mat-balloon · ts-mat-balloon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Materials.uss:4` · clients: 0
![mock](crops/sheets/uss_ts-mat-balloon_mock.png) ![unity](crops/sheets/uss_ts-mat-balloon_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-pointmarker · ts-pointmarker
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:188` · clients: 0
![mock](crops/sheets/uss_ts-pointmarker_mock.png) ![unity](crops/sheets/uss_ts-pointmarker_unity.png)
Verdict: ✓ igual

### uss:ts-pointmarker--chosen · ts-pointmarker--chosen
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:230` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-pointmarker--chosen_mock.png) ![unity](crops/sheets/uss_ts-pointmarker--chosen_unity.png)
Verdict: ✓ igual

### uss:ts-pointmarker--link · ts-pointmarker--link
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:223` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-pointmarker--link_mock.png) ![unity](crops/sheets/uss_ts-pointmarker--link_unity.png)
Verdict: ✓ igual

### uss:ts-pointmarker--path · ts-pointmarker--path
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:232` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-pointmarker--path_mock.png) ![unity](crops/sheets/uss_ts-pointmarker--path_unity.png)
Verdict: ✓ igual

### uss:ts-pointmarker__arrow · ts-pointmarker__arrow
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:222` · clients: 0 · part
![mock](crops/sheets/uss_ts-pointmarker__arrow_mock.png) ![unity](crops/sheets/uss_ts-pointmarker__arrow_unity.png)
Verdict: ✓ igual

### uss:ts-pointmarker__badge · ts-pointmarker__badge
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:210` · clients: 0 · part
![mock](crops/sheets/uss_ts-pointmarker__badge_mock.png) ![unity](crops/sheets/uss_ts-pointmarker__badge_unity.png)
Verdict: ✓ igual

### uss:ts-pointmarker__chosen · ts-pointmarker__chosen
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:224` · clients: 0 · part
![mock](crops/sheets/uss_ts-pointmarker__chosen_mock.png) ![unity](crops/sheets/uss_ts-pointmarker__chosen_unity.png)
Verdict: ✓ igual

### uss:ts-pointmarker__disc · ts-pointmarker__disc
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:198` · clients: 0 · part
![mock](crops/sheets/uss_ts-pointmarker__disc_mock.png) ![unity](crops/sheets/uss_ts-pointmarker__disc_unity.png)
Verdict: ✓ igual

### uss:ts-pointmarker__path · ts-pointmarker__path
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Page/Page.uss:234` · clients: 0 · part
![mock](crops/sheets/uss_ts-pointmarker__path_mock.png) ![unity](crops/sheets/uss_ts-pointmarker__path_unity.png)
Verdict: ✓ igual

## uss:ts-read-along · ts-read-along
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Type/Type.uss:161` · clients: 0
![mock](crops/sheets/uss_ts-read-along_mock.png) ![unity](crops/sheets/uss_ts-read-along_unity.png)
Verdict: ≠ corrigir — read-along highlight fill is a stronger amber pill with thick gold underline in the mock (light looks), Unity paler peach with thin underline; dark fill browner — owner: --ts-read-head (Theme asset) / --ts-read-tail

## uss:ts-show-frame · ts-show-frame
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/Show.uss:18` · clients: 0
![mock](crops/sheets/uss_ts-show-frame_mock.png) ![unity](crops/sheets/uss_ts-show-frame_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-show-frame__close · ts-show-frame__close
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/Show.uss:26` · clients: 0 · part
![mock](crops/sheets/uss_ts-show-frame__close_mock.png) ![unity](crops/sheets/uss_ts-show-frame__close_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-show-frame__close-disc · ts-show-frame__close-disc
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Show/Show.uss:40` · clients: 0 · part
![mock](crops/sheets/uss_ts-show-frame__close-disc_mock.png) ![unity](crops/sheets/uss_ts-show-frame__close-disc_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-style-balloons · ts-style-balloons
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Buttons/Buttons.uss:102` · clients: 40
![mock](crops/sheets/uss_ts-style-balloons_mock.png) ![unity](crops/sheets/uss_ts-style-balloons_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## uss:ts-vrec · ts-vrec
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:115` · clients: 0
![mock](crops/sheets/uss_ts-vrec_mock.png) ![unity](crops/sheets/uss_ts-vrec_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-vrec--paused · ts-vrec--paused
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:152` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-vrec--paused_mock.png) ![unity](crops/sheets/uss_ts-vrec--paused_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-vrec--previewing · ts-vrec--previewing
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:152` · clients: 0 · modifier
![mock](crops/sheets/uss_ts-vrec--previewing_mock.png) ![unity](crops/sheets/uss_ts-vrec--previewing_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-vrec__dot · ts-vrec__dot
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:150` · clients: 0 · part
![mock](crops/sheets/uss_ts-vrec__dot_mock.png) ![unity](crops/sheets/uss_ts-vrec__dot_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-vrec__head · ts-vrec__head
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:128` · clients: 0 · part
![mock](crops/sheets/uss_ts-vrec__head_mock.png) ![unity](crops/sheets/uss_ts-vrec__head_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-vrec__held · ts-vrec__held
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:171` · clients: 0 · part
![mock](crops/sheets/uss_ts-vrec__held_mock.png) ![unity](crops/sheets/uss_ts-vrec__held_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-vrec__hint · ts-vrec__hint
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:131` · clients: 0 · part
![mock](crops/sheets/uss_ts-vrec__hint_mock.png) ![unity](crops/sheets/uss_ts-vrec__hint_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-vrec__lock · ts-vrec__lock
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:172` · clients: 0 · part
![mock](crops/sheets/uss_ts-vrec__lock_mock.png) ![unity](crops/sheets/uss_ts-vrec__lock_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-vrec__pill · ts-vrec__pill
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:133` · clients: 0 · part
![mock](crops/sheets/uss_ts-vrec__pill_mock.png) ![unity](crops/sheets/uss_ts-vrec__pill_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-vrec__pill--cancel · ts-vrec__pill--cancel
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:156` · clients: 0 · part-modifier
![mock](crops/sheets/uss_ts-vrec__pill--cancel_mock.png) ![unity](crops/sheets/uss_ts-vrec__pill--cancel_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-vrec__pill-icon · ts-vrec__pill-icon
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:156` · clients: 0 · part
![mock](crops/sheets/uss_ts-vrec__pill-icon_mock.png) ![unity](crops/sheets/uss_ts-vrec__pill-icon_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-vrec__pill-words · ts-vrec__pill-words
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:169` · clients: 0 · part
![mock](crops/sheets/uss_ts-vrec__pill-words_mock.png) ![unity](crops/sheets/uss_ts-vrec__pill-words_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-vrec__plate · ts-vrec__plate
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:133` · clients: 0 · part
![mock](crops/sheets/uss_ts-vrec__plate_mock.png) ![unity](crops/sheets/uss_ts-vrec__plate_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-vrec__plate-foot · ts-vrec__plate-foot
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:148` · clients: 0 · part
![mock](crops/sheets/uss_ts-vrec__plate-foot_mock.png) ![unity](crops/sheets/uss_ts-vrec__plate-foot_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-vrec__plate-top · ts-vrec__plate-top
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:147` · clients: 0 · part
![mock](crops/sheets/uss_ts-vrec__plate-top_mock.png) ![unity](crops/sheets/uss_ts-vrec__plate-top_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-vrec__play · ts-vrec__play
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:155` · clients: 0 · part
![mock](crops/sheets/uss_ts-vrec__play_mock.png) ![unity](crops/sheets/uss_ts-vrec__play_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-vrec__time · ts-vrec__time
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:151` · clients: 0 · part
![mock](crops/sheets/uss_ts-vrec__time_mock.png) ![unity](crops/sheets/uss_ts-vrec__time_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-vrec__title · ts-vrec__title
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:130` · clients: 0 · part
![mock](crops/sheets/uss_ts-vrec__title_mock.png) ![unity](crops/sheets/uss_ts-vrec__title_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-vrec__veil · ts-vrec__veil
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:116` · clients: 0 · part
![mock](crops/sheets/uss_ts-vrec__veil_mock.png) ![unity](crops/sheets/uss_ts-vrec__veil_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

### uss:ts-vrec__wave · ts-vrec__wave
`TileStories/Assets/Framework/Services/Runtime/Ui/Components/Talk/Talk.uss:153` · clients: 0 · part
![mock](crops/sheets/uss_ts-vrec__wave_mock.png) ![unity](crops/sheets/uss_ts-vrec__wave_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-balloon-* · --ts-balloon-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:169` · clients: 0 · 20 names, e.g. --ts-balloon-bead, --ts-balloon-caption, --ts-balloon-panel
![mock](crops/sheets/tok_--ts-balloon-_mock.png) ![unity](crops/sheets/tok_--ts-balloon-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-bubble-* · --ts-bubble-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:178` · clients: 1 · 2 names, e.g. --ts-bubble-tail, --ts-bubble-max-width
![mock](crops/sheets/tok_--ts-bubble-_mock.png) ![unity](crops/sheets/tok_--ts-bubble-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-comet-* · --ts-comet-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:431` · clients: 0 · 5 names, e.g. --ts-comet-glow-width, --ts-comet-tail-share, --ts-comet-head-soft
![mock](crops/sheets/tok_--ts-comet-_mock.png) ![unity](crops/sheets/tok_--ts-comet-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-demo-* · --ts-demo-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:381` · clients: 0 · 31 names, e.g. --ts-demo-hand-lift, --ts-demo-hand-ripple, --ts-demo-hand-pill-w
![mock](crops/sheets/tok_--ts-demo-_mock.png) ![unity](crops/sheets/tok_--ts-demo-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-edge-* · --ts-edge-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:219` · clients: 0 · 13 names, e.g. --ts-edge-chevron, --ts-edge-small-w, --ts-edge-small-h
![mock](crops/sheets/tok_--ts-edge-_mock.png) ![unity](crops/sheets/tok_--ts-edge-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-fullballoon-* · --ts-fullballoon-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:192` · clients: 0 · 4 names, e.g. --ts-fullballoon-w, --ts-fullballoon-h, --ts-fullballoon-foot
![mock](crops/sheets/tok_--ts-fullballoon-_mock.png) ![unity](crops/sheets/tok_--ts-fullballoon-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-guide-* · --ts-guide-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1607` · clients: 0 · 2 names, e.g. --ts-guide-star, --ts-guide-label
![mock](crops/sheets/tok_--ts-guide-_mock.png) ![unity](crops/sheets/tok_--ts-guide-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-live-* · --ts-live-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:582` · clients: 1 · 23 names, e.g. --ts-live-comet-reach, --ts-live-speak-width-max, --ts-live-speak-glow-min
![mock](crops/sheets/tok_--ts-live-_mock.png) ![unity](crops/sheets/tok_--ts-live-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-minimap-* · --ts-minimap-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1533` · clients: 1 · 1 names, e.g. --ts-minimap-dot-edge
![mock](crops/sheets/tok_--ts-minimap-_mock.png) ![unity](crops/sheets/tok_--ts-minimap-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-ontap-* · --ts-ontap-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:179` · clients: 7 · 13 names, e.g. --ts-ontap-panel, --ts-ontap-piece, --ts-ontap-balloon-w
![mock](crops/sheets/tok_--ts-ontap-_mock.png) ![unity](crops/sheets/tok_--ts-ontap-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-read-* · --ts-read-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1559` · clients: 0 · 2 names, e.g. --ts-read-head, --ts-read-tail
![mock](crops/sheets/tok_--ts-read-_mock.png) ![unity](crops/sheets/tok_--ts-read-_unity.png)
Verdict: ≠ corrigir — read-along highlight fill is a stronger amber pill with thick gold underline in the mock (light looks), Unity paler peach with thin underline; dark fill browner — owner: --ts-read-head (Theme asset) / --ts-read-tail

## tok:--ts-readalong-* · --ts-readalong-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:433` · clients: 0 · 11 names, e.g. --ts-readalong-sliver, --ts-readalong-pad-x, --ts-readalong-pad-y
![mock](crops/sheets/tok_--ts-readalong-_mock.png) ![unity](crops/sheets/tok_--ts-readalong-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-show-* · --ts-show-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:393` · clients: 0 · 11 names, e.g. --ts-show-frame-corner-min, --ts-show-frame-corner-max, --ts-show-frame-stroke
![mock](crops/sheets/tok_--ts-show-_mock.png) ![unity](crops/sheets/tok_--ts-show-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-talk-* · --ts-talk-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:1604` · clients: 0 · 1 names, e.g. --ts-talk-guide
![mock](crops/sheets/tok_--ts-talk-_mock.png) ![unity](crops/sheets/tok_--ts-talk-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## tok:--ts-wave-* · --ts-wave-*
`TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss:932` · clients: 0 · 20 names, e.g. --ts-wave-still-share, --ts-wave-bar-share, --ts-wave-rest-1
![mock](crops/sheets/tok_--ts-wave-_mock.png) ![unity](crops/sheets/tok_--ts-wave-_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:Talk · Talk
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return Talk(backdrop)
![mock](crops/sheets/page_Talk_mock.png) ![unity](crops/sheets/page_Talk_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:Overlays · Overlays
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return Overlays(backdrop)
![mock](crops/sheets/page_Overlays_mock.png) ![unity](crops/sheets/page_Overlays_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:Effects · Effects
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return ComponentGalleryEffects.Build(backdrop)
![mock](crops/sheets/page_Effects_mock.png) ![unity](crops/sheets/page_Effects_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:EffectsDense · EffectsDense
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return ComponentGalleryEffects.BuildDense(backdrop)
![mock](crops/sheets/page_EffectsDense_mock.png) ![unity](crops/sheets/page_EffectsDense_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:Avatar · Avatar
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return Avatar(backdrop)
![mock](crops/sheets/page_Avatar_mock.png) ![unity](crops/sheets/page_Avatar_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:Recorder · Recorder
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return Recorder(backdrop)
![mock](crops/sheets/page_Recorder_mock.png) ![unity](crops/sheets/page_Recorder_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:Read · Read
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return Read(backdrop)
![mock](crops/sheets/page_Read_mock.png) ![unity](crops/sheets/page_Read_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:HelloRead · HelloRead
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return HelloRead(backdrop)
![mock](crops/sheets/page_HelloRead_mock.png) ![unity](crops/sheets/page_HelloRead_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:DemoGuide · DemoGuide
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryPages.cs: return ComponentGalleryDemoPages.Guide(backdrop
![mock](crops/sheets/page_DemoGuide_mock.png) ![unity](crops/sheets/page_DemoGuide_unity.png)
Verdict: ✓ igual (no mockup; catalogue)

## page:DemoV11Card · DemoV11Card
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryStudy.cs:466: "v11card" => ComponentGalleryHarness.Page.DemoV11Card,
![mock](crops/sheets/page_DemoV11Card_mock.png) ![unity](crops/sheets/page_DemoV11Card_unity.png)
Verdict: ✓ igual

## page:DemoV11Chat · DemoV11Chat
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryStudy.cs:467: "v11chat" => ComponentGalleryHarness.Page.DemoV11Chat,
![mock](crops/sheets/page_DemoV11Chat_mock.png) ![unity](crops/sheets/page_DemoV11Chat_unity.png)
Verdict: ✓ igual

## page:DemoV11Cta · DemoV11Cta
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryV11Page.cs:23: public static bool Shows(Page page) => page == Page.DemoV11Card || page == Page.DemoV11Cha
![mock](crops/sheets/page_DemoV11Cta_mock.png) ![unity](crops/sheets/page_DemoV11Cta_unity.png)
Verdict: ✓ igual

## page:DemoV12OnTap · DemoV12OnTap
`TileStories/Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryHarness.cs:18` · ComponentGalleryV12Page.cs: OnTap(wall)
![mock](crops/sheets/page_DemoV12OnTap_mock.png) ![unity](crops/sheets/page_DemoV12OnTap_unity.png)
Verdict: ≠ corrigir — Playful tape fill: mock = light paper in light, navy in dark (AT-250, v12_final_ontap), Unity = per-role pastel/coloured tapes — owner: Balloon.uss __words--role-* (tape face/ink per look)
Nota: big place balloon, category balloons, Azu on the wall: ✓ igual (not built: Q7, U-CL V12 parts round)

## mock:v11/card/Try_asking · v11/card · Try asking
screen card · div · 1x · "Try asking"
![mock](crops/sheets/mock_v11_card_Try_asking_mock.png) ![unity](crops/sheets/mock_v11_card_Try_asking_unity.png)
Verdict: ✓ igual
Nota: GuidePanelView.cs:231 ask_try, GuidePanel.uss:55; Unity crop empty

