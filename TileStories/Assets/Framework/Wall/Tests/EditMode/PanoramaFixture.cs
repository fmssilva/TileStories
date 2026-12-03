// The Panorama's real numbers as a test fixture
using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The Panorama dev wall (proj_guides/_6.5_Panorama_Dev_Wall: wall.json, zones/*.json, places/*.json) and the panel's facts
    // (_6.0 section 9: about 113.6 cm tall, 8 tiles of about 14.2 cm, 22.92 px/cm for the strip, about 23.9 m long; the prints at 22
    // px/cm and 114 cm). Units are cm, in the panel frame. Test data only.
    internal static class PanoramaFixture
    {
        public const double PanelHeightCm = 113.6;
        public const double TileCm = 14.2;
        public const double StripPxPerCm = 22.92;
        public const double PrintPxPerCm = 22;

        // wall.json's plane: w 2393.4, h 114, cm_per_unit 1
        public static WallPlaneData Plane() => new WallPlaneData { w = 2393.4f, h = 114f, cm_per_unit = 1f };
        public static WallUnits Units() => new WallUnits(Plane());

        // zones/*.json: the three print zones as sections (west to east: Belem, Santos, Comercio)
        public static List<ZoneData> Sections() => new List<ZoneData>
        {
            LabWallFixture.Section("comercio_castelo_alfama", "Praça do Comércio, the Castle and Alfama", 1707.7f, 2067.7f, 114),
            LabWallFixture.Section("belem", "Belém", 212.2f, 492.2f, 114),
            LabWallFixture.Section("santos_madragoa_cotovia", "Santos, Madragoa and Cotovia", 1003.0f, 1323.0f, 114),
        };

        // wall.json's faces: one free-standing print each (on_the_u unknown until the museum's measurements)
        public static List<WallFace> Faces() => new List<WallFace>
        {
            Face("print_zone_1", "Praça do Comércio, the Castle and Alfama", 1707.7f, 360, "comercio_castelo_alfama"),
            Face("print_zone_2", "Belém", 212.2f, 280, "belem"),
            Face("print_zone_3", "Santos, Madragoa and Cotovia", 1003.0f, 320, "santos_madragoa_cotovia"),
        };

        public static WallFace Face(string id, string en, float x0, float w, string section, string joins = "", float turn = 0) => new WallFace
        {
            id = id, name = new List<ScopeCell> { new ScopeCell("en", en) }, x0_cm = x0, w_cm = w, h_cm = 114, section = section, joins = joins, turn_deg = turn,
        };

        // places/*.json: the 21 places' positions (panel frame), the Paco the one with a card
        public static List<WallPlaceFacts> Places() => new List<WallPlaceFacts>
        {
            P("convento_de_sao_jose_de_ribamar", 243.4, 48.9), P("ponte_do_ribeiro_de_alges", 325.0, 77.8),
            P("torre_de_belem", 349.2, 82.0, "Torre de Belém"), P("quinta_do_duque_de_cadaval", 354.2, 52.5),
            P("convento_do_bom_sucesso", 411.9, 66.1), P("mosteiro_dos_jeronimos", 462.1, 45.2, "Mosteiro dos Jerónimos"),
            P("palacio_dos_duques_de_aveiro", 1034.3, 78.1), P("mosteiro_de_sao_bento_da_saude", 1063.8, 54.7),
            P("noviciado_da_cotovia", 1122.8, 30.0), P("baluarte_da_porta_do_po", 1149.9, 94.9),
            P("casas_de_salvador_correia_de_sa", 1239.3, 72.7), P("armazens_da_companhia_geral_do_comercio", 1275.1, 100.1),
            P("palacio_dos_sousa_calhariz", 1317.3, 49.8),
            new WallPlaceFacts("paco_da_ribeira", 1806.0, 51.6, card: true, name: "Paço da Ribeira"),
            P("forte_de_sao_joao", 1863.1, 86.1), P("chafariz_de_apolo", 1889.7, 75.0), P("tribunal_da_vedoria", 1917.0, 83.9),
            P("castelo_de_sao_jorge", 1948.8, 6.2, "Castelo de São Jorge"), P("se_de_lisboa", 1956.8, 33.4),
            P("terreiro_do_trigo", 2014.4, 63.7), P("alfandega_das_sete_casas", 2023.6, 77.9),
        };

        private static WallPlaceFacts P(string id, double x, double y, string name = null) => new WallPlaceFacts(id, x, y, soon: true, name: name);

        // wall.json's place_order (west to east)
        public static List<string> PlaceOrder() => new List<string>
        {
            "convento_de_sao_jose_de_ribamar", "ponte_do_ribeiro_de_alges", "torre_de_belem", "quinta_do_duque_de_cadaval", "convento_do_bom_sucesso",
            "mosteiro_dos_jeronimos", "palacio_dos_duques_de_aveiro", "mosteiro_de_sao_bento_da_saude", "noviciado_da_cotovia", "baluarte_da_porta_do_po",
            "casas_de_salvador_correia_de_sa", "armazens_da_companhia_geral_do_comercio", "palacio_dos_sousa_calhariz", "paco_da_ribeira", "forte_de_sao_joao",
            "chafariz_de_apolo", "tribunal_da_vedoria", "castelo_de_sao_jorge", "se_de_lisboa", "terreiro_do_trigo", "alfandega_das_sete_casas",
        };

        // The Paco's outline (its CSV box, partial: the palace continues west of the print) and its tile part
        public static WallShape PacoOutline() => new WallShape
        {
            key = "shape_1", type = "polygon", default_corner = "sharp",
            knots = new List<WallKnot> { new WallKnot(1707.7f, 6.5f), new WallKnot(1910.0f, 6.5f), new WallKnot(1910.0f, 96.7f), new WallKnot(1707.7f, 96.7f) },
        };

        public static WallShape PacoTile() => new WallShape
        {
            key = "tile", type = "polygon", role = "tile",
            knots = new List<WallKnot> { new WallKnot(1798.7f, 71f), new WallKnot(1812.7f, 71f), new WallKnot(1812.7f, 85f), new WallKnot(1798.7f, 85f) },
        };
    }
}
