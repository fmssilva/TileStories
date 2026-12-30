// Wall life's Fissura material: the wall copy shaken inside its tiles (the joints held still), the joints opening into cracks from the origin, thin fractures across some tiles, chipped corners.
// Joints by geometry (LifeJoints' map); _TileCm is the joints' pitch (content, from the map); the ink, widths, share, time and the shake come from the tokens (LifeLook); neutral defaults.
// Budget (G4): 3 samples (the shaken and the still picture, the joint map), half precision, no clip, SRP Batcher (UnityPerMaterial).
Shader "TileStories/LifeCrack"
{
    Properties
    {
        _MainTex ("Wall picture", 2D) = "white" {}
        _T ("Growth (0..1)", Float) = 0
        _BoxCm ("Box (cm)", Vector) = (0, 0, 1, 1)
        _UvPerCm ("Picture uv per cm", Vector) = (0, 0, 0, 0)
        _Origin ("Origin (cm) and reach (cm)", Vector) = (0, 0, 0, 0)
        _TileCm ("Tile pitch (cm)", Float) = 0
        _Crack ("Crack ink", Color) = (0, 0, 0, 0)
        _Shake ("Shake (cm)", Vector) = (0, 0, 0, 0)
        _Alpha ("Alpha", Float) = 0
        _JointTex ("Joints (cm to the nearest column, row joint)", 2D) = "white" {}
        _JointReach ("Joint map reach (cm)", Float) = 0
        _JointCm ("Joint width held (cm)", Float) = 0
        _CrackCm ("Crack width (cm)", Float) = 0
        _ChipCm ("Chip size (cm)", Float) = 0
        _Share ("Share of tiles that crack", Float) = 0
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
                float4 _MainTex_ST; half _T; float4 _BoxCm; float4 _UvPerCm; float4 _Origin; half _TileCm; half4 _Crack; float4 _Shake; half _Alpha; half _JointReach; half _JointCm; half _CrackCm; half _ChipCm; half _Share;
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

            // The crack front's raggedness: a third of the reach
            #define FRONT_SPREAD 0.3
            // Fractures across a tile and chipped corners: half as many as the opened joints
            #define FEWER 0.5

            half4 frag(Varyings i) : SV_Target
            {
                float2 cm = _BoxCm.xy + i.box * _BoxCm.zw;
                half3 still = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv).rgb;
                half2 joints = SAMPLE_TEXTURE2D(_JointTex, sampler_JointTex, i.uv).rg * _JointReach;
                half room = saturate((min(joints.x, joints.y) - _JointCm) / max(length(_Shake.xy), 1e-3));
                half3 pic = lerp(SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv + _Shake.xy * room * _UvPerCm.xy).rgb, still, Held(joints, _JointCm));
                float pitch = max(_TileCm, 1);
                float2 tile = floor(cm / pitch);
                float reach = length(cm - _Origin.xy) / max(_Origin.z, 1) + (Noise(cm / pitch) - 0.5) * FRONT_SPREAD;
                half grown = saturate((_T * (1 + FRONT_SPREAD) - reach) / max(fwidth(reach), 1e-4));
                half open = Held(joints, _CrackCm) * step(1 - _Share, Hash(tile));
                float2 warp = (float2(Noise(cm / max(_CrackCm * 4, 1e-3)), Noise(cm / max(_CrackCm * 4, 1e-3) + 7.1)) - 0.5) * _CrackCm * 2;
                float2 c = Cell((cm + warp) / pitch);
                float e = (c.y - c.x) * pitch;
                half hair = (1 - saturate((e - _CrackCm * 0.25) / max(fwidth(e), 1e-3))) * step(1 - _Share * FEWER, Hash(tile + 3.1)) * (1 - Held(joints, _JointCm));
                half chip = Corner(joints, _ChipCm) * step(1 - _Share * FEWER, Hash(tile + 5.7));
                half crack = max(max(open, hair), chip) * grown;
                return half4(lerp(pic, _Crack.rgb, crack), i.mask * _Alpha);
            }
            ENDHLSL
        }
    }
}
