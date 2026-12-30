// Wall life's Surface material: reveal, flow, plate and dusk on a copy of the wall picture; the joints are the wall's, held still (LifeJoints' map, by geometry).
// Mesh: uv0 the wall picture (and its joint map), uv1 the region box 0..1, colour.a the feather (RegionMaskRule); the reveal grows from _Origin (cm, shared by a target's pieces). Every look value comes from the --ts-mat-life-* tokens (LifeLook); the defaults are neutral.
// Budget (G4): at most 3 samples (_MainTex twice on a flow, _PlateTex, _JointTex), half precision, no clip, SRP Batcher (UnityPerMaterial). Flow is a periodic ripple: its loop closes on itself, and never reaches across a joint.
Shader "TileStories/LifeSurface"
{
    Properties
    {
        _MainTex ("Wall picture", 2D) = "white" {}
        _PlateTex ("Plate", 2D) = "white" {}
        _Mode ("Mode", Float) = 0
        _T ("Progress", Float) = 0
        _Clock ("Clock (s)", Float) = 0
        _Origin ("Origin (cm) and reach (cm)", Vector) = (0, 0, 0, 0)
        _BoxCm ("Box (cm)", Vector) = (0, 0, 1, 1)
        _UvPerCm ("Picture uv per cm", Vector) = (0, 0, 0, 0)
        _Edge ("Front width (cm)", Float) = 0
        _EdgeLight ("Front light", Float) = 0
        _Grain ("Front grain", Float) = 0
        _Light ("Light", Color) = (0, 0, 0, 0)
        _Ink ("Ink", Color) = (0, 0, 0, 0)
        _Ground ("Ground", Color) = (0, 0, 0, 0)
        _Paint ("Paint", Color) = (0, 0, 0, 0)
        _Fill ("Fill", Float) = 0
        _Shade ("Shade", Color) = (0, 0, 0, 0)
        _Warm ("Warm", Color) = (0, 0, 0, 0)
        _Strength ("Strength", Float) = 0
        _Dark ("Dark", Float) = 0
        _FlowS ("Flow cycle (s)", Float) = 0
        _FlowCm ("Flow reach (cm)", Float) = 0
        _Alpha ("Alpha", Float) = 0
        _JointTex ("Joints (cm to the nearest column, row joint)", 2D) = "white" {}
        _JointReach ("Joint map reach (cm)", Float) = 0
        _JointCm ("Joint width held (cm)", Float) = 0
        _Keep ("Picture light kept in the paint", Float) = 0
        _Mid ("Dusk ramp middle (luma)", Float) = 0
        _Tint ("Dusk tint", Float) = 0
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
            TEXTURE2D(_PlateTex); SAMPLER(sampler_PlateTex);
            TEXTURE2D(_JointTex); SAMPLER(sampler_JointTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST; float4 _MainTex_TexelSize; float4 _PlateTex_ST; float4 _PlateTex_TexelSize;
                half _Mode; half _T; float _Clock; float4 _Origin; float4 _BoxCm; float4 _UvPerCm;
                half _Edge; half _EdgeLight; half _Grain; half4 _Light; half4 _Ink; half4 _Ground; half4 _Paint; half _Fill; half4 _Shade; half4 _Warm;
                half _Strength; half _Dark; half _FlowS; half _FlowCm; half _Alpha; half _JointReach; half _JointCm; half _Keep; half _Mid; half _Tint;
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

            float2 Cover(float2 uv, float box, float plate)
            {
                uv -= 0.5;
                if (box > plate) uv.y *= plate / box; else uv.x *= box / plate;
                return uv + 0.5;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float2 cm = _BoxCm.xy + i.box * _BoxCm.zw;
                half3 pic = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv).rgb;
                half2 joints = SAMPLE_TEXTURE2D(_JointTex, sampler_JointTex, i.uv).rg * _JointReach;
                half held = Held(joints, _JointCm);
                half3 rgb = pic;
                if (_Mode < 0.5 || (_Mode > 1.5 && _Mode < 2.5))
                {
                    // Reveal (0) and plate (2): a front from the origin, its edge irregular by the grain, lit as it passes
                    float d = length(cm - _Origin.xy) + (Noise(cm / max(_Edge, 1e-3)) - 0.5) * _Grain * _Edge * 2;
                    float at = _T * (_Origin.z + _Edge * 2);
                    half inside = 1 - smoothstep(at - _Edge, at, d);
                    half front = saturate(1 - abs(d - at + _Edge * 0.5) / max(_Edge, 1e-3));
                    half3 colour = _Mode < 0.5 ? Paint(pic, _Ink.rgb, _Paint.rgb, _Ground.rgb, _Fill, _Keep)
                        : SAMPLE_TEXTURE2D(_PlateTex, sampler_PlateTex, Cover(float2(i.box.x, 1 - i.box.y), _BoxCm.z / max(_BoxCm.w, 1e-3), _PlateTex_TexelSize.z / max(_PlateTex_TexelSize.w, 1))).rgb;
                    rgb = lerp(pic, colour, inside * _Strength);
                    rgb += _Light.rgb * front * front * _EdgeLight;
                }
                else if (_Mode < 1.5)
                {
                    // Flow (1): the water ripples inside each tile; the ripple fades to nothing a reach away from a joint, so no joint bends
                    float ph = LIFE_TAU * (_FlowS > 0 ? frac(_Clock / _FlowS) : 0);
                    float n = Noise(cm / max(_FlowCm * 4, 1e-3)) * LIFE_TAU;
                    half room = saturate(min(joints.x, joints.y) / max(_FlowCm, 1e-3) - _JointCm / max(_FlowCm, 1e-3));
                    float2 wave = float2(sin(cm.y / max(_FlowCm, 1e-3) + ph + n), cos(cm.x / max(_FlowCm * 2, 1e-3) + ph + n)) * _FlowCm * 0.5 * room;
                    half3 flowed = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv + wave * _UvPerCm.xy).rgb;
                    half glint = saturate((Luma(flowed) - Luma(pic)) / max(Luma(pic), 1e-2)) * Twinkle(cm, ph / LIFE_TAU);
                    rgb = lerp(pic, flowed + _Light.rgb * glint * _EdgeLight, _T);
                }
                else
                {
                    // Dusk (3): a colour ramp from the dusk shade to the warm light by the picture's brightness and its height (the light glaze high up warms, _Mid = the middle);
                    // the ramp keeps the picture's brightness (hue only, _Tint of it) so the drawing stays readable, darker toward the region's foot
                    half sky = 1 - i.box.y;
                    half l = Luma(pic);
                    half3 hue = lerp(_Shade.rgb, _Warm.rgb, saturate(l / max(2 * _Mid, 1e-2)) * sky);
                    hue /= max(max(hue.r, hue.g), max(hue.b, 1e-2));
                    rgb = lerp(pic, lerp(pic, l * hue, _Tint) * lerp(1 - _Dark, 1, sky), _T);
                    held = 0;
                }
                rgb = lerp(rgb, pic, held);
                return half4(rgb, i.mask * _Alpha);
            }
            ENDHLSL
        }
    }
}
