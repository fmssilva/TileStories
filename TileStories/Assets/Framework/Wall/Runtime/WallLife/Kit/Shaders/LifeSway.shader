// Wall life's Balanco material: trees and sails bend from their foot in a gust; the picture moves, the region stays.
// V of the box is 0 at the top, 1 at the foot; _SwayCm, _GustS from the tokens (LifeLook), _Phase per region; neutral defaults.
// The joints stay the wall's: the bend fades to nothing near a joint (LifeJoints' map). Two gusts at 1 and 2.3 x the rate, 70/30, so the motion never repeats within a loop's reach.
// Budget (G4): 2 samples, half precision, no clip, SRP Batcher (UnityPerMaterial).
Shader "TileStories/LifeSway"
{
    Properties
    {
        _MainTex ("Wall picture", 2D) = "white" {}
        _T ("Strength now (0..1)", Float) = 0
        _Clock ("Clock (s)", Float) = 0
        _Phase ("Phase", Float) = 0
        _GustS ("Gust (s)", Float) = 0
        _SwayCm ("Sway (cm)", Float) = 0
        _UvPerCm ("Picture uv per cm", Vector) = (0, 0, 0, 0)
        _Alpha ("Alpha", Float) = 0
        _JointTex ("Joints (cm to the nearest column, row joint)", 2D) = "white" {}
        _JointReach ("Joint map reach (cm)", Float) = 0
        _JointCm ("Joint width held (cm)", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "LifeCommon.hlsl"

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_JointTex); SAMPLER(sampler_JointTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST; half _T; float _Clock; half _Phase; half _GustS; half _SwayCm; float4 _UvPerCm; half _Alpha; half _JointReach; half _JointCm;
            CBUFFER_END

            struct Attributes { float4 position : POSITION; float2 uv : TEXCOORD0; float2 box : TEXCOORD1; half4 colour : COLOR; };
            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; float2 box : TEXCOORD1; half mask : TEXCOORD2; };

            Varyings vert(Attributes a)
            {
                Varyings v;
                v.position = TransformObjectToHClip(a.position.xyz);
                v.uv = a.uv;
                v.box = a.box;
                v.mask = a.colour.a;
                return v;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float w = 1 - i.box.y;
                w *= w;
                float gust = _GustS > 0 ? _Clock / _GustS : 0;
                float s = sin(LIFE_TAU * gust + _Phase) * 0.7 + sin(LIFE_TAU * gust * 2.3 + _Phase * 1.7) * 0.3;
                half2 joints = SAMPLE_TEXTURE2D(_JointTex, sampler_JointTex, i.uv).rg * _JointReach;
                half room = saturate((joints.x - _JointCm) / max(_SwayCm, 1e-3));
                float2 off = float2(s * _SwayCm * w * _T * room, 0) * _UvPerCm.xy;
                half3 rgb = lerp(SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv - off).rgb, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv).rgb, Held(joints, _JointCm));
                return half4(rgb, i.mask * _Alpha);
            }
            ENDHLSL
        }
    }
}
