// The UI icons' drawings, generated from the Lab's UI_ICONS.
// The UI icons' drawings, GENERATED from the Lab's components/registry.js UI_ICONS (re-export when the Lab's set moves).
// Each key's SVG elements on the 24-unit grid, stroked at --ts-icon-stroke by TsIcon through IconPathRule. The Lab's one dash
// pattern (stroke-dasharray) draws solid here. Ahead of the Lab: Send (DC-93: the paper plane, filled), Trash (filled), Lock (DC-84), and the item page's
// On the wall (a 45° arrow to a folded map, AT-120), Compose (the mockup's lymd.js) and Animate (the el-anim mockup's film frame, AT-121), their animated frames <key>_0..5 (TsAnimatedIcon;
// MD-137, 341, 626), To the screen, the pair of On the wall (md-28's head; MD-625), and Order (md-22's foot: down and up arrows).
// Turn with the phone: a phone in a circling arrow (icons_ref/turn_phone_ref.png, AT-119). Drawn to the AT2 bar print (at2_bar_colours, U-AT3a4; keep them when re-exporting): Image (a landscape frame, the sun top left, one
// slope), Book open (two square pages on a notched spine), Pin (the wider ring), User.
// Ahead of the Lab, drawn to the el-icons line weight (U-CL K8, D-25 / AT-178; keep them when re-exporting): Video, Panorama, Timeline,
// Chart, Sources, Die, Azulejo, Quote (filled), Hand (the guide's demo finger, read by TsDemoHand) and Jump to (an arrow down to a line). One sign for the guide: Sparkles (AT-181).
// Drawn to the V12d final mock (AT-255; keep them when re-exporting): Search, Mic and Gear (the mock's sizes, morning list 6), Sliders (the filter's tick slider), List (Explore's three lines, the menu), Film, CC, Wand, Offline (a struck cloud), Download, Motion.
using System.Collections.Generic;

namespace TileStories.Services
{
    public static class UiIcons
    {
        // Every key and its drawing, in the Lab's order
        public static readonly IReadOnlyDictionary<string, string> All = new Dictionary<string, string>
        {
            ["search"] = "<path d=\"M11 4a7 7 0 1 0 0 14 7 7 0 0 0 0-14zM16 16l5 5\"/>",
            ["minus"] = "<path d=\"M6 12h12\"/>",
            ["compare"] = "<path d=\"M12 3v18M8 8l-4 4 4 4M16 8l4 4-4 4\"/>",
            ["expand"] = "<path d=\"M14 4h6v6M10 20H4v-6M20 4l-7 7M4 20l7-7\"/>",
            ["gallery"] = "<rect x=\"3\" y=\"6\" width=\"14\" height=\"12\" rx=\"2\"/><path d=\"M7 3h12a2 2 0 0 1 2 2v10M3 15l4-4 4 4 3-3 3 3\"/>",
            ["gear"] = "<path d=\"M12 15a3 3 0 1 0 0-6 3 3 0 0 0 0 6zM19.4 15a1.65 1.65 0 0 0 .33 1.82l.06.06a2 2 0 1 1-2.83 2.83l-.06-.06a1.65 1.65 0 0 0-1.82-.33 1.65 1.65 0 0 0-1 1.51V21a2 2 0 1 1-4 0v-.09A1.65 1.65 0 0 0 9 19.4a1.65 1.65 0 0 0-1.82.33l-.06.06a2 2 0 1 1-2.83-2.83l.06-.06A1.65 1.65 0 0 0 4.68 15a1.65 1.65 0 0 0-1.51-1H3a2 2 0 1 1 0-4h.09A1.65 1.65 0 0 0 4.6 9a1.65 1.65 0 0 0-.33-1.82l-.06-.06a2 2 0 1 1 2.83-2.83l.06.06A1.65 1.65 0 0 0 9 4.68a1.65 1.65 0 0 0 1-1.51V3a2 2 0 1 1 4 0v.09a1.65 1.65 0 0 0 1 1.51 1.65 1.65 0 0 0 1.82-.33l.06-.06a2 2 0 1 1 2.83 2.83l-.06.06A1.65 1.65 0 0 0 19.4 9a1.65 1.65 0 0 0 1.51 1H21a2 2 0 1 1 0 4h-.09a1.65 1.65 0 0 0-1.51 1z\"/>",
            ["scan"] = "<path d=\"M4 9V5.5A1.5 1.5 0 015.5 4H9M15 4h3.5A1.5 1.5 0 0120 5.5V9M20 15v3.5a1.5 1.5 0 01-1.5 1.5H15M9 20H5.5A1.5 1.5 0 014 18.5V15\"/><path d=\"M4 12h16\"/>",
            ["check"] = "<path d=\"M5 12.5l4.5 4.5L19 7.5\"/>",
            ["close"] = "<path d=\"M6 6l12 12M18 6L6 18\"/>",
            ["back"] = "<path d=\"M15 5l-7 7 7 7\"/>",
            ["chev"] = "<path d=\"M9 5l7 7-7 7\"/>",
            ["more"] = "<circle cx=\"5\" cy=\"12\" r=\"1.2\"/><circle cx=\"12\" cy=\"12\" r=\"1.2\"/><circle cx=\"19\" cy=\"12\" r=\"1.2\"/>",
            ["play"] = "<path d=\"M8 5l11 7-11 7z\"/>",
            ["add"] = "<path d=\"M12 5v14M5 12h14\"/>",
            ["info"] = "<circle cx=\"12\" cy=\"12\" r=\"9\"/><path d=\"M12 11v6M12 7.5v.5\"/>",
            ["cloud"] = "<path d=\"M7 18h10a4 4 0 0 0 .5-8 6 6 0 0 0-11.4 1.6A3.3 3.3 0 0 0 7 18z\"/>",
            ["tour"] = "<path d=\"M5 19c4-1 3-7 7-8s4-6 7-6\"/><circle cx=\"5\" cy=\"19\" r=\"1.6\"/><circle cx=\"19\" cy=\"5\" r=\"1.6\"/>",
            ["sound"] = "<path d=\"M4 9h4l5-4v14l-5-4H4zM16.5 8.5a5 5 0 0 1 0 7\"/>",
            ["mic"] = "<path d=\"M12 3a3 3 0 0 0-3 3v6a3 3 0 0 0 6 0V6a3 3 0 0 0-3-3zM5 11a7 7 0 0 0 14 0M12 18v3\"/>",
            ["sliders"] = "<path d=\"M4 7h10M18 7h2M4 17h4M12 17h8M16 5v4M10 15v4\"/>",
            ["up"] = "<path d=\"M5 15l7-7 7 7\"/>",
            ["list"] = "<path d=\"M4 7h16M4 12h16M4 17h16\"/>",
            ["frame"] = "<path d=\"M4 9V5h4M16 5h4v4M20 15v4h-4M8 19H4v-4\"/>",
            ["compass"] = "<circle cx=\"12\" cy=\"12\" r=\"9\"/><path d=\"M15.5 8.5l-2 5-5 2 2-5z\"/>",
            ["expert"] = "<circle cx=\"10.5\" cy=\"10.5\" r=\"6\"/><path d=\"M15 15l5 5M10.5 8v5M8 10.5h5\"/>",
            ["down"] = "<path d=\"M5 9l7 7 7-7\"/>",
            ["pause"] = "<rect x=\"6.5\" y=\"5\" width=\"3.5\" height=\"14\" rx=\"1.2\"/><rect x=\"14\" y=\"5\" width=\"3.5\" height=\"14\" rx=\"1.2\"/>",
            ["stop"] = "<rect x=\"6\" y=\"6\" width=\"12\" height=\"12\" rx=\"2\"/>",
            ["prev"] = "<path d=\"M6 5v14M19 5l-9 7 9 7z\"/>",
            ["next"] = "<path d=\"M18 5v14M5 5l9 7-9 7z\"/>",
            ["mute"] = "<path d=\"M4 9h4l5-4v14l-5-4H4zM17 9l4 6M21 9l-4 6\"/>",
            ["keyboard"] = "<rect x=\"3\" y=\"6\" width=\"18\" height=\"12\" rx=\"2.5\"/><path d=\"M7 10h.01M10 10h.01M13 10h.01M16 10h.01M7 14h10\"/>",
            ["send"] = "<path d=\"M2.6 10.6 20.3 3.4c.8-.3 1.6.5 1.3 1.3l-7.2 17.7c-.4.9-1.6.8-1.9-.1l-2-6.6 5.6-6.9-6.9 5.6-6.6-2c-.9-.3-1-1.5-.1-1.9Z\"/>",
            ["all"] = "<path d=\"M7 10l5-5 5 5M7 14l5 5 5-5\"/>",
            ["lines"] = "<path d=\"M4 7h16M4 12h16M4 17h10\"/>",
            ["wave"] = "<path d=\"M4 10v4M8 6v12M12 3v18M16 7v10M20 10v4\"/>",
            ["back10"] = "<path d=\"M4.9 8.6A9 9 0 1 1 3 12.6M3.6 3.8l1.3 4.8 4.8-1.2M9.4 9.4v6.2M15 9.4c1.3 0 2 1.4 2 3.1s-.7 3.1-2 3.1-2-1.4-2-3.1.7-3.1 2-3.1z\"/>",
            ["fwd10"] = "<path d=\"M19.1 8.6A9 9 0 1 0 21 12.6M20.4 3.8l-1.3 4.8-4.8-1.2M8.4 9.4v6.2M14 9.4c1.3 0 2 1.4 2 3.1s-.7 3.1-2 3.1-2-1.4-2-3.1.7-3.1 2-3.1z\"/>",
            ["again"] = "<path d=\"M4.5 12a7.5 7.5 0 1 0 2.2-5.3M4.5 4.5v4h4\"/>",
            ["turn"] = "<path d=\"M12 3v18\"/><path d=\"M9 16.6C5.5 16 3 14.2 3 12c0-2.5 4-4.5 9-4.5s9 2 9 4.5c0 1.7-1.8 3.2-4.6 4\"/><path d=\"M14.6 14.2l2.8 2.3-2.5 2.6\"/>",
            ["eye"] = "<path d=\"M3 12s3.5-6 9-6 9 6 9 6-3.5 6-9 6-9-6-9-6z\"/><circle cx=\"12\" cy=\"12\" r=\"2.6\"/>",
            ["help"] = "<circle cx=\"12\" cy=\"12\" r=\"8.5\"/><path d=\"M9.6 9.6a2.5 2.5 0 1 1 3.4 2.3c-.7.3-1 .8-1 1.5v.4M12 16.6v.4\"/>",
            ["try"] = "<path d=\"M4 7.5l1.8 1.8L9.2 6M12.5 8h7.5M4 15.5l1.8 1.8 3.4-3.3M12.5 16h7.5\"/>",
            ["sparkles"] = "<path d=\"M11 3.2c.65 4.9 3.55 7.8 8.4 8.4-4.85.65-7.75 3.55-8.4 8.4-.65-4.85-3.55-7.75-8.4-8.4 4.85-.6 7.75-3.5 8.4-8.4ZM19 2.2c.25 1.45.95 2.15 2.4 2.4-1.45.25-2.15.95-2.4 2.4-.25-1.45-.95-2.15-2.4-2.4 1.45-.25 2.15-.95 2.4-2.4Z\"/>",
            ["bookOpen"] = "<path d=\"M3.5 5h6a2.5 2.5 0 0 1 2.5 2.5V20l-1-1.5H3.5zM20.5 5h-6A2.5 2.5 0 0 0 12 7.5V20l1-1.5h7.5z\"/>",
            ["image"] = "<rect x=\"3\" y=\"5\" width=\"18\" height=\"14\" rx=\"2\"/><circle cx=\"8.5\" cy=\"9.5\" r=\"1.8\"/><path d=\"M6.5 19l9-8.5 5.5 5\"/>",
            ["headphones"] = "<path d=\"M4 15v-3a8 8 0 0 1 16 0v3\"/><rect x=\"3.5\" y=\"14\" width=\"4\" height=\"6\" rx=\"1.5\"/><rect x=\"16.5\" y=\"14\" width=\"4\" height=\"6\" rx=\"1.5\"/>",
            ["playRound"] = "<circle cx=\"12\" cy=\"12\" r=\"9\"/><path d=\"M10 8.5l6 3.5-6 3.5z\"/>",
            ["pin"] = "<path d=\"M12 21s-6.5-6.4-6.5-11.2A6.5 6.5 0 0 1 18.5 9.8C18.5 14.6 12 21 12 21z\"/><circle cx=\"12\" cy=\"9.8\" r=\"2.6\"/>",
            ["star"] = "<path d=\"M12 3.5l2.6 5.4 5.9.8-4.3 4.1 1 5.8-5.2-2.8-5.2 2.8 1-5.8-4.3-4.1 5.9-.8z\"/>",
            ["chat"] = "<path d=\"M4 5h16v10H9l-5 4z\"/>",
            ["ar"] = "<path d=\"M4 8V5h3M17 5h3v3M20 16v3h-3M7 19H4v-3\"/><path d=\"M12 7l5 3v5l-5 3-5-3v-5z\"/>",  // the V11 mock's viewfinder (G-A 22; kept on re-export)
            ["model3d"] = "<path d=\"M12 6l5.7 3.3v6.6L12 19.2l-5.7-3.3V9.3z\"/><path d=\"M6.3 9.3l5.7 3.3 5.7-3.3M12 12.6v6.6\"/><path d=\"M12 6V1.8M10.2 3.6L12 1.8l1.8 1.8M6.3 15.9l-4.1 2.4M4.45 18.7l-2.25-.4.78-2.15M17.7 15.9l4.1 2.4M19.55 18.7l2.25-.4-.78-2.15\"/>",
            ["home"] = "<path d=\"M4 11l8-7 8 7v9H4z\"/><path d=\"M10 20v-5h4v5\"/>",
            ["clock"] = "<circle cx=\"12\" cy=\"12\" r=\"9\"/><path d=\"M12 7v5l3 2\"/>",
            ["map"] = "<path d=\"M3.5 6.5l5.5-2 6 2 5.5-2v13l-5.5 2-6-2-5.5 2z\"/><path d=\"M9 4.5v13M15 6.5v13\"/>",
            ["camera"] = "<rect x=\"3.5\" y=\"7\" width=\"17\" height=\"12\" rx=\"2\"/><circle cx=\"12\" cy=\"13\" r=\"3.5\"/><path d=\"M9 7l1.5-2.5h3L15 7\"/>",
            ["music"] = "<path d=\"M9 18V5l11-2v13\"/><circle cx=\"6.5\" cy=\"18\" r=\"2.5\"/><circle cx=\"17.5\" cy=\"16\" r=\"2.5\"/>",
            ["question"] = "<circle cx=\"12\" cy=\"12\" r=\"9\"/><path d=\"M9.5 9.5a2.5 2.5 0 1 1 3.5 2.3c-.6.3-1 .9-1 1.6v.6M12 17v.4\"/>",
            ["people"] = "<circle cx=\"9\" cy=\"8\" r=\"3\"/><circle cx=\"17\" cy=\"9\" r=\"2.4\"/><path d=\"M3.5 19c0-3 2.5-5 5.5-5s5.5 2 5.5 5M14.5 14.5c3 0 5.5 1.7 5.5 4.5\"/>",
            ["crown"] = "<path d=\"M4 17l-1-9 5 4 4-7 4 7 5-4-1 9z\"/><path d=\"M4 20h16\"/>",
            ["ship"] = "<path d=\"M3 16l2 4h14l2-4z\"/><path d=\"M12 3v13M12 4l6 8h-6M12 6l-5 6h5\"/>",
            ["church"] = "<path d=\"M12 2v4M10 4h4M6 21V11l6-5 6 5v10z\"/><path d=\"M10 21v-4a2 2 0 0 1 4 0v4\"/>",
            ["tower"] = "<path d=\"M7 21V8h10v13zM7 8V4h2v2h2V4h2v2h2V4h2v4\"/><path d=\"M11 21v-3h2v3\"/>",
            ["tree"] = "<path d=\"M12 21v-6\"/><path d=\"M12 3l6 8h-3l4 5H5l4-5H6z\"/>",
            ["ticket"] = "<path d=\"M3.5 8.5V6h17v2.5a2.5 2.5 0 0 0 0 5V16h-17v-2.5a2.5 2.5 0 0 0 0-5z\"/><path d=\"M14 6v10\" stroke-dasharray=\"2 2\"/>",
            ["access"] = "<circle cx=\"12\" cy=\"4.5\" r=\"1.8\"/><path d=\"M5 8.5l7 1.5 7-1.5M12 10v4l-3 7M12 14l3 7\"/>",
            ["landmark"] = "<path d=\"M3 21h18M5 18h14M6 18V10M10 18V10M14 18V10M18 18V10M4 10h16L12 4z\"/>",
            // the V11 mock's single 4-point star, filled (the CTA glyph and the comet head, G-A 7/24; kept on re-export)
            ["spark"] = "<path d=\"M12 3l2.2 6.8L21 12l-6.8 2.2L12 21l-2.2-6.8L3 12l6.8-2.2z\"/>",
            ["sparkle"] = "<path d=\"M12 3l1.8 5.2L19 10l-5.2 1.8L12 17l-1.8-5.2L5 10l5.2-1.8z\"/><path d=\"M19 15l.8 2.2L22 18l-2.2.8L19 21l-.8-2.2L16 18l2.2-.8z\"/>",
            ["heart"] = "<path d=\"M12 20s-7-4.4-7-10a4 4 0 0 1 7-2.6A4 4 0 0 1 19 10c0 5.6-7 10-7 10z\"/>",
            ["flag"] = "<path d=\"M5 21V4M5 4h12l-2 4 2 4H5\"/>",
            ["sun"] = "<circle cx=\"12\" cy=\"12\" r=\"4\"/><path d=\"M12 2v2.5M12 19.5V22M2 12h2.5M19.5 12H22M4.9 4.9l1.8 1.8M17.3 17.3l1.8 1.8M4.9 19.1l1.8-1.8M17.3 6.7l1.8-1.8\"/>",
            ["water"] = "<path d=\"M12 3s6 6.5 6 11a6 6 0 0 1-12 0c0-4.5 6-11 6-11z\"/>",
            ["key"] = "<circle cx=\"8\" cy=\"15\" r=\"4\"/><path d=\"M11 12l9-9M17 6l3 3M15 8l2 2\"/>",
            ["route"] = "<circle cx=\"6\" cy=\"18\" r=\"2.5\"/><circle cx=\"18\" cy=\"6\" r=\"2.5\"/><path d=\"M8.5 18H15a3 3 0 0 0 0-6H9a3 3 0 0 1 0-6h6.5\"/>",
            ["anchor"] = "<circle cx=\"12\" cy=\"5.8\" r=\"2.2\"/><path d=\"M12 8v13M8 11.5h8M4.5 14a7.5 7.5 0 0 0 15 0\"/>",
            ["bridge"] = "<path d=\"M2.5 9h19M3.5 9v12M20.5 9v12M3.5 16a4.25 4.25 0 0 1 8.5 0v5M12 21v-5a4.25 4.25 0 0 1 8.5 0\"/>",
            ["tilde"] = "<path d=\"M4 13c2.5-3.2 5-3.2 8 0s5.5 3.2 8 0\"/>",
            ["crack"] = "<path d=\"M13.5 3l-3.5 6.5 4 3-3.5 5.5 1 3\"/>",
            ["ruins"] = "<path d=\"M5 20h14M8 20v-8M12 20v-4.5M16 20v-10\"/>",
            ["gone"] = "<circle cx=\"5\" cy=\"20\" r=\".8\"/><circle cx=\"9.7\" cy=\"20\" r=\".8\"/><circle cx=\"14.3\" cy=\"20\" r=\".8\"/><circle cx=\"19\" cy=\"20\" r=\".8\"/><circle cx=\"5\" cy=\"15.3\" r=\".8\"/><circle cx=\"19\" cy=\"15.3\" r=\".8\"/><circle cx=\"5\" cy=\"10.6\" r=\".8\"/><circle cx=\"19\" cy=\"10.6\" r=\".8\"/><circle cx=\"8.5\" cy=\"7.3\" r=\".8\"/><circle cx=\"15.5\" cy=\"7.3\" r=\".8\"/><circle cx=\"12\" cy=\"4\" r=\".8\"/>",
            ["thumbUp"] = "<path d=\"M7.5 10.5v9.5M7.5 10.5l3.6-6.3c.4-.7 1.2-1 1.9-.7 1 .4 1.4 1.5 1.1 2.5l-.9 3h4.4c1.3 0 2.2 1.2 1.9 2.4l-1.6 6.6c-.2.9-1 1.5-1.9 1.5H7.5M7.5 10.5H4.5v9.5h3\"/>",
            ["thumbDown"] = "<path d=\"M16.5 13.5V4M16.5 13.5l-3.6 6.3c-.4.7-1.2 1-1.9.7-1-.4-1.4-1.5-1.1-2.5l.9-3H6.4c-1.3 0-2.2-1.2-1.9-2.4l1.6-6.6c.2-.9 1-1.5 1.9-1.5h8.5M16.5 13.5h3V4h-3\"/>",
            ["user"] = "<circle cx=\"12\" cy=\"7.8\" r=\"4.2\"/><path d=\"M4 20.5a8 8 0 0 1 16 0\"/>",
            ["grid"] = "<rect x=\"4\" y=\"4\" width=\"6.5\" height=\"6.5\" rx=\"1.2\"/><rect x=\"13.5\" y=\"4\" width=\"6.5\" height=\"6.5\" rx=\"1.2\"/><rect x=\"4\" y=\"13.5\" width=\"6.5\" height=\"6.5\" rx=\"1.2\"/><rect x=\"13.5\" y=\"13.5\" width=\"6.5\" height=\"6.5\" rx=\"1.2\"/>",
            ["phone"] = "<rect x=\"7\" y=\"2.5\" width=\"10\" height=\"19\" rx=\"2.2\"/><path d=\"M11 5h2\"/>",
            ["tablet"] = "<rect x=\"4.5\" y=\"2.5\" width=\"15\" height=\"19\" rx=\"2\"/><path d=\"M11 19h2\"/>",
            ["cameraOff"] = "<path d=\"M8.8 5.2h6.4l1.5 2.5h3a1.5 1.5 0 0 1 1.5 1.5v8.7a1.5 1.5 0 0 1-1.5 1.5H3.8a1.5 1.5 0 0 1-1.5-1.5V9.2a1.5 1.5 0 0 1 1.5-1.5h3z\"/><circle cx=\"12\" cy=\"13.5\" r=\"3.7\"/><path d=\"M3.5 3.5l17 17\"/>",
            ["chatOff"] = "<path d=\"M4 5h16v10H9l-5 4z\"/><path d=\"M5 3.5L19 18.5\"/>",
            ["navArrow"] = "<path d=\"M12 3l6.5 15.5L12 15l-6.5 3.5z\"/>",
            ["trash"] = "<path d=\"M9 3h6l1 2h4v2H4V5h4z\"/><path d=\"M5.5 8.5h13l-1.1 11.2a2 2 0 0 1-2 1.8H8.6a2 2 0 0 1-2-1.8z\"/>",
            ["lock"] = "<rect x=\"5\" y=\"10.5\" width=\"14\" height=\"10\" rx=\"2\"/><path d=\"M8 10.5V7.5a4 4 0 0 1 8 0v3\"/>",
            ["onWall"] = "<path d=\"M10 2.6L13.7 3.65L17.75 2.6L21.5 3.65V13.5L17.75 12.4L13.7 13.5L10 12.4Z\"/><path d=\"M13.7 3.65V13.5M17.75 2.6V12.4\"/><path d=\"M2 22L8.6 15.4\"/><path d=\"M3.8 15.4h4.8v4.8\"/>",
            ["compose"] = "<path d=\"M4.5 19.5l1-4.2L15.8 5a2 2 0 0 1 2.9 0l.3.3a2 2 0 0 1 0 2.9L8.7 18.5z\"/><path d=\"M13.8 7l3.2 3.2\"/><path d=\"M19.4 13.2l.75 1.75 1.75.75-1.75.75-.75 1.75-.75-1.75-1.75-.75 1.75-.75z\"/><path d=\"M5.2 2.8l.55 1.25 1.25.55-1.25.55-.55 1.25-.55-1.25-1.25-.55 1.25-.55z\"/>",
            ["animate"] = "<rect x=\"2.5\" y=\"3.5\" width=\"19\" height=\"17\" rx=\"3\"/><path d=\"M7 3.5v2.1M12 3.5v2.1M17 3.5v2.1M7 18.4v2.1M12 18.4v2.1M17 18.4v2.1\"/><path d=\"M5.5 16h13\"/><circle cx=\"10.8\" cy=\"9.8\" r=\"1.2\"/>",
            ["turn3d"] = "<path d=\"M12 7.5l3.9 2.25v4.5L12 16.5l-3.9-2.25v-4.5z\"/><path d=\"M8.1 9.75L12 12l3.9-2.25M12 12v4.5\"/><path d=\"M4.2 9.2A8.3 8.3 0 0 1 18.2 6\"/><path d=\"M18.6 2.8v3.4h-3.4\"/><path d=\"M19.8 14.8A8.3 8.3 0 0 1 5.8 18\"/><path d=\"M5.4 21.2v-3.4h3.4\"/>",
            ["turnPhone"] = "<rect x=\"8\" y=\"2.5\" width=\"8\" height=\"19\" rx=\"2\"/><path d=\"M11 4.6h2M11.2 19.3h1.6\"/><path d=\"M8 9.7A10.4 3.6 0 1 0 14.2 16.5\"/><path d=\"M12.3 14.9l1.9 1.6-1.9 1.6\"/><path d=\"M15.9 16.3A10.4 3.6 0 0 0 16 9.7\"/>",
            ["toScreen"] = "<rect x=\"10.4\" y=\"1.8\" width=\"8.2\" height=\"13\" rx=\"1.8\"/><path d=\"M13.5 4.4h2\"/><path d=\"M2.6 21.4l7.2-7.2\"/><path d=\"M4.4 14.2h5.4v5.4\"/>",
            ["order"] = "<path d=\"M8 4v16M4.5 16.5 8 20l3.5-3.5M16 20V4M12.5 7.5 16 4l3.5 3.5\"/>",
            ["video"] = "<rect x=\"3\" y=\"5\" width=\"18\" height=\"14\" rx=\"2.5\"/><path d=\"M10 9.3v5.4l4.5-2.7z\"/>",
            ["panorama"] = "<path d=\"M2.5 7.5c6.3-1.8 12.7-1.8 19 0v9c-6.3-1.8-12.7-1.8-19 0z\"/><path d=\"M6.5 15l3.5-3.6 2.6 2.6 2.2-2 2.7 2.7\"/>",
            ["timeline"] = "<path d=\"M3 12h18M12 7.5v9\"/><circle cx=\"6.5\" cy=\"12\" r=\"1.8\"/><circle cx=\"17.5\" cy=\"12\" r=\"1.8\"/>",
            ["chart"] = "<path d=\"M4 20h16M7.5 20v-6M12 20V6M16.5 20v-9.5\"/>",
            ["sources"] = "<path d=\"M6 3h8.5L19 7.5V21H6z\"/><path d=\"M14.5 3v4.5H19M9 11.5h7M9 14.5h7M9 17.5h4.5\"/>",
            ["die"] = "<rect x=\"4\" y=\"4\" width=\"16\" height=\"16\" rx=\"3.2\"/><circle cx=\"8.6\" cy=\"8.6\" r=\"1.1\"/><circle cx=\"12\" cy=\"12\" r=\"1.1\"/><circle cx=\"15.4\" cy=\"15.4\" r=\"1.1\"/>",
            ["azulejo"] = "<rect x=\"3\" y=\"3\" width=\"18\" height=\"18\" rx=\"1\"/><path d=\"M12 5.16C14.16 8.76 15.24 9.84 18.84 12C15.24 14.16 14.16 15.24 12 18.84C9.84 15.24 8.76 14.16 5.16 12C8.76 9.84 9.84 8.76 12 5.16Z\"/><circle cx=\"12\" cy=\"12\" r=\"1.1\"/>",
            ["quote"] = "<circle cx=\"7.5\" cy=\"15\" r=\"3\"/><path d=\"M4.6 14.4C4.6 10 6.6 7.2 10 5.6l.9 1.4C8.6 8.4 7.6 10.4 7.6 13z\"/><circle cx=\"16.5\" cy=\"15\" r=\"3\"/><path d=\"M13.6 14.4C13.6 10 15.6 7.2 19 5.6l.9 1.4C17.6 8.4 16.6 10.4 16.6 13z\"/>",
            ["hand"] = "<path d=\"M9.36 2.32C10.592 2.32 11.384 3.2 11.384 4.432L11.384 10.856L12.088 10.768C12.704 9.8 14.2 9.888 14.64 11.032C15.344 10.328 16.752 10.636 17.016 11.736C17.808 11.296 19.04 11.824 19.04 13.056L19.04 17.28C19.04 20.624 16.488 22.824 13.32 22.824C10.944 22.824 9.536 21.68 8.304 19.656L5.4 15.344C4.784 14.288 5.664 13.144 6.808 13.496L7.688 14.2L7.688 4.432C7.688 3.2 8.304 2.32 9.36 2.32Z\"/>",
            ["film"] = "<path d=\"M4 5h16v14H4zM8 5v14M16 5v14M4 9h4M4 15h4M16 9h4M16 15h4\"/>",
            ["cc"] = "<path d=\"M3 6h18v12H3zM10.5 10.2a2 2 0 1 0 0 3.6M17.5 10.2a2 2 0 1 0 0 3.6\"/>",
            ["wand"] = "<path d=\"M4 20L16 8M14 4v3M19 9h-3M18 5l-2 2M8 4l.5 2M20 15l-2 .5\"/>",
            ["offline"] = "<path d=\"M3 3l18 18M8 18h9a4 4 0 0 0 1.7-7.6A6 6 0 0 0 9 7.6M6 10.6A4 4 0 0 0 8 18\"/>",
            ["download"] = "<path d=\"M12 4v11M7 10l5 5 5-5M5 20h14\"/>",
            ["motion"] = "<path d=\"M4 8h10M4 16h10M17 5l3 3-3 3M17 13l3 3-3 3\"/>",
            ["jumpTo"] = "<path d=\"M12 4v11M7.5 10.5 12 15l4.5-4.5M5 20h14\"/>",
        };

        public static readonly IReadOnlyDictionary<string, string> Frames = new Dictionary<string, string>
        {
            ["animate_0"] = "<rect x=\"2.5\" y=\"3.5\" width=\"19\" height=\"17\" rx=\"3\"/><path d=\"M7 3.5v2.1M12 3.5v2.1M17 3.5v2.1M7 18.4v2.1M12 18.4v2.1M17 18.4v2.1\"/><path d=\"M5.5 16h13\"/><circle cx=\"6.6\" cy=\"13.1\" r=\"1.2\"/>",
            ["animate_1"] = "<rect x=\"2.5\" y=\"3.5\" width=\"19\" height=\"17\" rx=\"3\"/><path d=\"M7 3.5v2.1M12 3.5v2.1M17 3.5v2.1M7 18.4v2.1M12 18.4v2.1M17 18.4v2.1\"/><path d=\"M5.5 16h13\"/><circle cx=\"8.6\" cy=\"10.2\" r=\"1.2\"/>",
            ["animate_2"] = "<rect x=\"2.5\" y=\"3.5\" width=\"19\" height=\"17\" rx=\"3\"/><path d=\"M7 3.5v2.1M12 3.5v2.1M17 3.5v2.1M7 18.4v2.1M12 18.4v2.1M17 18.4v2.1\"/><path d=\"M5.5 16h13\"/><circle cx=\"10.8\" cy=\"9.8\" r=\"1.2\"/>",
            ["animate_3"] = "<rect x=\"2.5\" y=\"3.5\" width=\"19\" height=\"17\" rx=\"3\"/><path d=\"M7 3.5v2.1M12 3.5v2.1M17 3.5v2.1M7 18.4v2.1M12 18.4v2.1M17 18.4v2.1\"/><path d=\"M5.5 16h13\"/><circle cx=\"13\" cy=\"10.6\" r=\"1.2\"/>",
            ["animate_4"] = "<rect x=\"2.5\" y=\"3.5\" width=\"19\" height=\"17\" rx=\"3\"/><path d=\"M7 3.5v2.1M12 3.5v2.1M17 3.5v2.1M7 18.4v2.1M12 18.4v2.1M17 18.4v2.1\"/><path d=\"M5.5 16h13\"/><path d=\"M14.2 14.2h2.6\"/>",
            ["animate_5"] = "<rect x=\"2.5\" y=\"3.5\" width=\"19\" height=\"17\" rx=\"3\"/><path d=\"M7 3.5v2.1M12 3.5v2.1M17 3.5v2.1M7 18.4v2.1M12 18.4v2.1M17 18.4v2.1\"/><path d=\"M5.5 16h13\"/><circle cx=\"17.4\" cy=\"11\" r=\"1.2\"/>",
            ["onWall_0"] = "<path d=\"M10 2.6L13.7 3.65L17.75 2.6L21.5 3.65V13.5L17.75 12.4L13.7 13.5L10 12.4Z\"/><path d=\"M13.7 3.65V13.5M17.75 2.6V12.4\"/><path d=\"M2 22L8.6 15.4\"/><path d=\"M3.8 15.4h4.8v4.8\"/>",
            ["onWall_1"] = "<path d=\"M10 2.6L13.7 3.65L17.75 2.6L21.5 3.65V13.5L17.75 12.4L13.7 13.5L10 12.4Z\"/><path d=\"M13.7 3.65V13.5M17.75 2.6V12.4\"/><path d=\"M2.6 21.4L9.2 14.8\"/><path d=\"M4.4 14.8h4.8v4.8\"/>",
            ["onWall_2"] = "<path d=\"M10 2.6L13.7 3.65L17.75 2.6L21.5 3.65V13.5L17.75 12.4L13.7 13.5L10 12.4Z\"/><path d=\"M13.7 3.65V13.5M17.75 2.6V12.4\"/><path d=\"M3.2 20.8L9.8 14.2\"/><path d=\"M5 14.2h4.8v4.8\"/>",
            ["onWall_3"] = "<path d=\"M10 2.6L13.7 3.65L17.75 2.6L21.5 3.65V13.5L17.75 12.4L13.7 13.5L10 12.4Z\"/><path d=\"M13.7 3.65V13.5M17.75 2.6V12.4\"/><path d=\"M3.8 20.2L10.4 13.6\"/><path d=\"M5.6 13.6h4.8v4.8\"/>",
            ["onWall_4"] = "<path d=\"M10 2.6L13.7 3.65L17.75 2.6L21.5 3.65V13.5L17.75 12.4L13.7 13.5L10 12.4Z\"/><path d=\"M13.7 3.65V13.5M17.75 2.6V12.4\"/><path d=\"M3.2 20.8L9.8 14.2\"/><path d=\"M5 14.2h4.8v4.8\"/>",
            ["onWall_5"] = "<path d=\"M10 2.6L13.7 3.65L17.75 2.6L21.5 3.65V13.5L17.75 12.4L13.7 13.5L10 12.4Z\"/><path d=\"M13.7 3.65V13.5M17.75 2.6V12.4\"/><path d=\"M2.6 21.4L9.2 14.8\"/><path d=\"M4.4 14.8h4.8v4.8\"/>",
            ["compose_0"] = "<path d=\"M4.5 19.5l1-4.2L15.8 5a2 2 0 0 1 2.9 0l.3.3a2 2 0 0 1 0 2.9L8.7 18.5z\"/><path d=\"M13.8 7l3.2 3.2\"/><path d=\"M19.4 13.2L20.15 14.95L21.9 15.7L20.15 16.45L19.4 18.2L18.65 16.45L16.9 15.7L18.65 14.95z\"/><path d=\"M5.2 2.8L5.74 4.06L7 4.6L5.74 5.14L5.2 6.4L4.66 5.14L3.4 4.6L4.66 4.06z\"/>",
            ["compose_1"] = "<path d=\"M4.5 19.5l1-4.2L15.8 5a2 2 0 0 1 2.9 0l.3.3a2 2 0 0 1 0 2.9L8.7 18.5z\"/><path d=\"M13.8 7l3.2 3.2\"/><path d=\"M19.4 14.2L19.85 15.25L20.9 15.7L19.85 16.15L19.4 17.2L18.95 16.15L17.9 15.7L18.95 15.25z\"/><path d=\"M5.2 2.44L5.85 3.95L7.36 4.6L5.85 5.25L5.2 6.76L4.55 5.25L3.04 4.6L4.55 3.95z\"/>",
            ["compose_2"] = "<path d=\"M4.5 19.5l1-4.2L15.8 5a2 2 0 0 1 2.9 0l.3.3a2 2 0 0 1 0 2.9L8.7 18.5z\"/><path d=\"M13.8 7l3.2 3.2\"/><path d=\"M19.4 14.95L19.62 15.47L20.15 15.7L19.62 15.92L19.4 16.45L19.17 15.92L18.65 15.7L19.17 15.47z\"/><path d=\"M5.2 2.8L5.74 4.06L7 4.6L5.74 5.14L5.2 6.4L4.66 5.14L3.4 4.6L4.66 4.06z\"/>",
            ["compose_3"] = "<path d=\"M4.5 19.5l1-4.2L15.8 5a2 2 0 0 1 2.9 0l.3.3a2 2 0 0 1 0 2.9L8.7 18.5z\"/><path d=\"M13.8 7l3.2 3.2\"/><path d=\"M19.4 14.2L19.85 15.25L20.9 15.7L19.85 16.15L19.4 17.2L18.95 16.15L17.9 15.7L18.95 15.25z\"/><path d=\"M5.2 3.52L5.52 4.28L6.28 4.6L5.52 4.92L5.2 5.68L4.88 4.92L4.12 4.6L4.88 4.28z\"/>",
            ["compose_4"] = "<path d=\"M4.5 19.5l1-4.2L15.8 5a2 2 0 0 1 2.9 0l.3.3a2 2 0 0 1 0 2.9L8.7 18.5z\"/><path d=\"M13.8 7l3.2 3.2\"/><path d=\"M19.4 13.2L20.15 14.95L21.9 15.7L20.15 16.45L19.4 18.2L18.65 16.45L16.9 15.7L18.65 14.95z\"/><path d=\"M5.2 4.06L5.36 4.44L5.74 4.6L5.36 4.76L5.2 5.14L5.04 4.76L4.66 4.6L5.04 4.44z\"/>",
            ["compose_5"] = "<path d=\"M4.5 19.5l1-4.2L15.8 5a2 2 0 0 1 2.9 0l.3.3a2 2 0 0 1 0 2.9L8.7 18.5z\"/><path d=\"M13.8 7l3.2 3.2\"/><path d=\"M19.4 12.7L20.3 14.8L22.4 15.7L20.3 16.6L19.4 18.7L18.5 16.6L16.4 15.7L18.5 14.8z\"/><path d=\"M5.2 3.52L5.52 4.28L6.28 4.6L5.52 4.92L5.2 5.68L4.88 4.92L4.12 4.6L4.88 4.28z\"/>",
        };

        // The drawings filled, never stroked: Trash (the recorder's delete) and Send, the paper plane (DC-93: one icon for everything sent to the guide or the search; ahead
        // of the Lab's set, keep it when re-exporting)
        private static readonly HashSet<string> Solid = new HashSet<string> { "send", "trash", "quote", "spark" };

        public static bool IsSolid(string key) => key != null && Solid.Contains(key);

        // The drawing of `key`, or "" when the set has none
        public static string Of(string key) => key == null ? "" : All.TryGetValue(key, out var v) ? v : Frames.TryGetValue(key, out var f) ? f : "";

        public static string FrameKey(string key, int frame) => key + "_" + frame;
    }
}
