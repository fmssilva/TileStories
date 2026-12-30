// Wall life's shared shader maths: luma, the joints (LifeJoints' map: geometry, never the picture's colour), value noise, cells, the paint map and a twinkle; no texture sample.
// Every number here is a named constant with its reason; every look value is a --ts-mat-life-* token the material receives (LifeLook).
#ifndef TS_LIFE_COMMON
#define TS_LIFE_COMMON

// Rec. 601 luma weights
#define LIFE_LUMA half3(0.299, 0.587, 0.114)
// Blue minus red of a full cobalt stroke on the tin glaze: a stroke at this reads as fully drawn
#define LIFE_COBALT 0.4
// The luma of the darkest outlines of the drawing (manganese lines): ink below it
#define LIFE_INK_LUMA 0.12
#define LIFE_TAU 6.2831853

half Luma(half3 c) { return dot(c, LIFE_LUMA); }

// d: the joint map's (column, row) distances in cm. A joint w cm wide is held; its edge one pixel soft (no blur).
half Held(half2 d, half w)
{
    half m = min(d.x, d.y);
    return 1 - saturate((m - w * 0.5) / max(fwidth(m), 1e-3));
}

// Where two joints cross, within w cm of both: a tile's corner
half Corner(half2 d, half w)
{
    half m = max(d.x, d.y);
    return 1 - saturate((m - w * 0.5) / max(fwidth(m), 1e-3));
}

// Hash constants (a standard 2D hash)
float Hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }

// The nearest two cell centres' distances (Voronoi): a fracture runs where they are equal
float2 Cell(float2 p)
{
    float2 i = floor(p), f = frac(p);
    float d1 = 8, d2 = 8;
    for (int y = -1; y <= 1; y++)
        for (int x = -1; x <= 1; x++)
        {
            float2 o = float2(x, y);
            float2 c = o + float2(Hash(i + o), Hash(i + o + 17.3)) - f;
            float d = dot(c, c);
            if (d < d1) { d2 = d1; d1 = d; } else if (d < d2) d2 = d;
        }
    return float2(sqrt(d1), sqrt(d2));
}

float Noise(float2 p)
{
    float2 i = floor(p), f = frac(p);
    float2 u = f * f * (3 - 2 * f);
    return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), u.x), lerp(Hash(i + float2(0, 1)), Hash(i + float2(1, 1)), u.x), u.y);
}

// The blue drawing as paint: a cobalt stroke takes the paint colour, the white glaze the ground (fill of the way to the paint), the darkest lines the ink;
// keep = how much of the picture's own light stays (its brush marks read; 0 = flat colour)
half3 Paint(half3 pic, half3 ink, half3 paint, half3 ground, half fill, half keep)
{
    half lum = Luma(pic);
    half stroke = saturate((pic.b - pic.r) / LIFE_COBALT);
    half3 hue = lerp(lerp(ground, paint, fill), paint, stroke);
    hue = lerp(ink, hue, smoothstep(LIFE_INK_LUMA * 0.5, LIFE_INK_LUMA * 2, lum));
    return lerp(hue, hue * (lum / max(Luma(hue), 1e-2)), keep);
}

// A glint that sparkles on and off at a 1, 2 or 3 x rate per cm cell; on a third of each cycle
half Twinkle(float2 cm, float phase) { float n = Hash(floor(cm)); return saturate(sin(LIFE_TAU * phase * (1 + floor(n * 3)) + n * LIFE_TAU) * 3 - 2); }

#endif
