// The world light (TsLight.World): additive halo, floor pool, sweep band and dust mote on a world quad or particle.
// _Shape 0 halo, 1 pool, 2 sweep (at _Phase across the quad), 3 mote (vertex colour, particles); soft gradients, never a blur; neutral defaults.
// LifeWindowLight is this shader lighting by the wall's darkness (One Minus Dst Color, One): a window's light sits in its painted dark shape, the cream glaze around takes little.
// Budget (G4): 0 samples, half precision, no clip, SRP Batcher (UnityPerMaterial); additive, at most 2 layers a pixel.
Shader "TileStories/LifeLight"
{
    Properties
    {
        _Colour ("Colour", Color) = (0, 0, 0, 0)
        _Peak ("Peak", Float) = 0
        _Shape ("Shape", Float) = 0
        _Phase ("Phase", Float) = 0
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend ("Source blend", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Cull Off
            ZWrite Off
            Blend [_SrcBlend] One
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            // A lamp seen at night: a hot core a quarter of the halo's size, at 0.6 of its glow
            #define CORE_SIZE 4
            #define CORE_GLOW 0.6
            // A pool of light on the ground, seen from the front: 2.6 x as wide as deep
            #define POOL_DEPTH 2.6
            // The sweep: a band 0.14 of the quad wide, slanted 0.35 (about 20 degrees, light from above)
            #define SWEEP_SLANT 0.35
            #define SWEEP_WIDTH 0.14

            CBUFFER_START(UnityPerMaterial)
                half4 _Colour; half _Peak; half _Shape; half _Phase;
            CBUFFER_END

            struct Attributes { float4 position : POSITION; float2 uv : TEXCOORD0; half4 colour : COLOR; };
            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; half4 colour : COLOR; };

            Varyings vert(Attributes a)
            {
                Varyings v;
                v.position = TransformObjectToHClip(a.position.xyz);
                v.uv = a.uv;
                v.colour = a.colour;
                return v;
            }

            half4 frag(Varyings i) : SV_Target
            {
                half2 p = i.uv * 2 - 1;
                half k;
                half4 tint = _Colour;
                if (_Shape < 0.5)
                {
                    half r = length(p);
                    half soft = saturate(1 - r);
                    k = soft * soft + saturate(1 - r * CORE_SIZE) * CORE_GLOW;
                }
                else if (_Shape < 1.5)
                {
                    half r = length(p * half2(1, POOL_DEPTH));
                    half soft = saturate(1 - r);
                    k = soft * soft;
                }
                else if (_Shape < 2.5)
                {
                    half d = abs(i.uv.x - _Phase + (i.uv.y - 0.5) * SWEEP_SLANT);
                    half band = saturate(1 - d / SWEEP_WIDTH);
                    k = band * band * saturate(1 - p.y * p.y);
                }
                else
                {
                    half r = length(p);
                    k = saturate(1 - r) * saturate(1 - r);
                    tint = i.colour;
                }
                return half4(tint.rgb * (k * _Peak * tint.a), 0);
            }
            ENDHLSL
        }
    }
}
