// The reach test's block part (merge P6.0, BLOCKS_MAP.md §3; the P6 row's rule): one entry per block kind of the block library
// (core/catalogues.js LIB). Data only, read by two readers:
//   tests/reachcard.js (test11c, test11d): every entry's values read on the demo card (LAB.demoCard holds every kind once) in every
//     profile the scope bar sets, each equal to its token resolved for that profile;
//   tools/block_check.js (the build): a kind with no entry, or an entry with no value to read, fails the build ([reach]); each kind's
//     own CSS rules (css) and drawing functions (js) holding a literal fail it too ([literal]; tools/block_ratchet.json: the kinds not
//     rebuilt yet, a count that only goes down).
// An entry: kind (LIB's name); c: [selector inside the block, property, token] (at: a selector of the card instead of the block, for
// the Header's hero); own: [[a tag's marker, why]] the parts no shared component has ([reuse]); css: [[file under src/, selector pattern]] (its own rules, not a shared component's); js: its drawing functions,
// "KPREV.<kind>", a function's name, or "renderEl:<element kind>" (that case of renderEl). P6.1's block registry takes the parts over.
module.exports = [
  { kind: 'Header', at: '.hero', c: [['.w', 'color', '--ts-on-scrim']], css: [['card/hero.css', '\\.hero'], ['card/blocks.css', '\\.hero|\\.hsplit|\\.hloop|\\.hlisten']] },
  { kind: 'Inline', c: [['.flip b', 'font-size', '--ts-size-eyebrow']], css: [['card/card-base.css', '\\.flip'], ['card/elements.css', '\\.el-callout|\\.postcard']] },
  { kind: 'Story', c: [['h3', 'font-size', '--ts-size-heading'], ['.resume small', 'color', '--ts-ink-2']], css: [['card/blocks.css', '\\.capfade|\\.resume|\\.story-pic|\\.bt--stories']], js: ['KPREV.Story', 'storyPic'] },
  { kind: 'Quick Facts', c: [['.qf small', 'font-size', '--ts-size-eyebrow'], ['.qf small', 'color', '--ts-ink-2']], css: [['card/card-base.css', '\\.qf\\b'], ['card/blocks.css', '\\.qchips|\\.qbig']], js: ['KPREV.Quick Facts'] },
  { kind: 'Status', own: [['class="cond__ring', 'call 17 F30: the condition ring is the Status block\'s own part (the progress ring is for progress only)']], c: [['.cond__step', 'font-size', '--ts-size-eyebrow'], ['.cond__step', 'min-height', '--ts-touch-target'], ['.bt', 'font-size', '--ts-size-eyebrow']], css: [['card/blocks.css', '\\.cond']], js: ['KPREV.Status', 'conditionHtml'] },
  { kind: 'Actions', c: [['.apills button', 'border-top-left-radius', '--ts-pill-radius']], css: [['card/blocks.css', '\\.apills|\\.acirc|\\.asticky']], js: ['KPREV.Actions'] },
  { kind: 'Timeline', c: [['.tcard span', 'font-size', '--ts-size-eyebrow'], ['.tcard span', 'color', '--ts-ink-2']], css: [['card/blocks.css', '\\.hstrip|\\.tcard'], ['card/card-base.css', '\\.tl\\b']], js: ['KPREV.Timeline', 'hstrip'] },
  { kind: 'Compare Points', own: [['class="cond__ring', 'call 17 F30: the Status block\'s condition part, reused']], c: [['.cond__step', 'font-size', '--ts-size-eyebrow'], ['.cond__name', 'font-size', '--ts-size-caption']], css: [['card/blocks.css', '\\.cond|\\.cmp']], js: ['KPREV.Compare Points', 'conditionHtml'] },
  { kind: 'Dialogue', c: [['.dlg-them', 'background-color', '--ts-surface-2']], css: [['card/blocks.css', '\\.dlg|\\.dopts']], js: ['KPREV.Dialogue'] },
  { kind: 'Gallery', c: [['.fmt', 'color', '--ts-ink-2'], ['.fmt', 'font-size', '--ts-size-eyebrow']], css: [['media/gallery.css', '\\.ts-gallery'], ['card/elements.css', '\\.el-car|\\.cmarks|\\.cgrid|\\.cfilm|\\.cstack|\\.cone|\\.carr']], js: ['KPREV.Gallery'] },
  { kind: 'Before and After', c: [['.ts-compare__label .ts-badge', 'background-color', '--ts-tag']], css: [['media/compare.css', '\\.ts-compare']], js: ['KPREV.Before and After'] },
  { kind: 'Hotspot Image', own: [['class="pin', 'a numbered spot on the picture: no shared component has it (Unity: the HotspotImageBlockView\'s pin)']], c: [['.pin', 'width', '--ts-touch-target'], ['.pin', 'color', '--ts-ink']], css: [['card/card-base.css', '\\.hs\\b'], ['card/elements.css', '\\.hs\\b']], js: ['KPREV.Hotspot Image', 'hotspotHtml'] },
  { kind: 'Video', c: [['.ts-media', 'border-top-left-radius', '--ts-radius-m']], css: [['card/elements.css', '\\.el-vid|\\.vbadge'], ['card/blocks.css', '\\.vplay\\b']], js: ['KPREV.Video', 'renderEl:video'] },
  { kind: '3D Model', c: [['.ts-media', 'border-top-left-radius', '--ts-radius-m']], css: [['media/media.css', '\\.ts-model(?!-wall)']], js: ['KPREV.3D Model'] },
  { kind: '360 Panorama', c: [['.ts-media', 'border-top-left-radius', '--ts-radius-m']], css: [['media/media.css', '\\.ts-pano']], js: ['KPREV.360 Panorama'] },
  { kind: 'Audio Guide', c: [['.audio__title', 'font-size', '--ts-size-body'], ['.audio__time', 'color', '--ts-ink-2'], ['.achap .ts-row', 'min-height', '--ts-touch-target']], css: [['card/elements.css', '\\.audio|\\.aspeed|\\.acapline'], ['card/card-base.css', '\\.audio'], ['card/blocks.css', '\\.achap']], js: ['KPREV.Audio Guide', 'audioPlayerHtml', 'chaptersHtml'] },
  { kind: 'Knowledge Check', c: [['.kq__q', 'font-size', '--ts-size-body-open'], ['.ts-choice__opt', 'min-height', '--ts-touch-target']], css: [['card/card-base.css', '\\.kq|\\.kpic'], ['card/blocks.css', '\\.kq|\\.kpic|\\.kscore']], js: ['KPREV.Knowledge Check', 'kqHtml'] },
  { kind: 'Poll', c: [['.poll b', 'font-size', '--ts-size-body']], css: [['card/blocks.css', '\\.poll']], js: ['KPREV.Poll'] },
  { kind: 'Collect', c: [['.collect small', 'color', '--ts-ink-2']], css: [['card/blocks.css', '\\.collect|\\.stamp']], js: ['KPREV.Collect'] },
  { kind: 'Feedback', c: [['.fbk b', 'font-size', '--ts-size-body']], css: [['card/blocks.css', '\\.fbk|\\.thumbs2|\\.stars']], js: ['KPREV.Feedback'] },
  { kind: 'Place In AR', c: [['.placear small', 'color', '--ts-ink-2']], css: [['card/blocks.css', '\\.placear|\\.arfocal']], js: ['KPREV.Place In AR'] },
  { kind: 'Wall Locator', c: [['.wloc__name', 'font-size', '--ts-size-eyebrow'], ['.wloc__mark--this', 'background-color', '--ts-family-visit']], css: [['card/blocks.css', '\\.wloc|\\.nbrs']], js: ['KPREV.Wall Locator', 'wallLocatorHtml'] },
  { kind: 'Today Map', c: [['.fmt', 'font-size', '--ts-size-eyebrow']], css: [['card/blocks.css', '\\.tnmap'], ['card/card-base.css', '\\.map\\b']], js: ['KPREV.Today Map'] },
  { kind: 'Related', c: [['.bt', 'font-size', '--ts-size-eyebrow']], css: [['card/blocks.css', '\\.rcard|\\.nextalong']], js: ['KPREV.Related'] },
  { kind: 'Practical Info', c: [['.info dt', 'color', '--ts-ink-2']], css: [['card/card-base.css', '\\.info\\b'], ['card/blocks.css', '\\.info\\b']] },
  { kind: 'Sources', c: [['.srcs', 'font-size', '--ts-size-caption']], css: [['card/blocks.css', '\\.srcs']], js: ['KPREV.Sources'] },
  { kind: 'Contents', c: [['.cblock span', 'color', '--ts-ink-2']], css: [['card/blocks.css', '\\.cblock']], js: ['KPREV.Contents'] }
];
