// Wall life's Relief material: a cut piece of the wall picture standing off the wall, its silhouette's rim lit from above, and its soft contact shadow.
// Mode 0 the piece (on the ray of its rest place, so no joint moves; the picture as it is, a rim of light along its edge, brighter at the top), mode 1 its shadow (dark, the feather's softness), mode 2 the hole it leaves (its rest place in shade, so no ghost of it stays); tokens in LifeLook, neutral defaults.
// The edge sits at the feather's middle (colour.a 0.5): outside it the rim fades out, inside the picture is whole. Budget (G4): 1 sample, half precision, no clip, SRP Batcher (UnityPerMaterial).
Shader "TileStories/LifeRelief"
{
    Properties
    {
        _MainTex ("Wall picture", 2D) = "white" {}
        _Mode ("Mode", Float) = 0
        _T ("Lift (0..1)", Float) = 0
        _Light ("Light", Color) = (0, 0, 0, 0)
        _Rim ("Rim", Float) = 0
        _Shadow ("Shadow", Float) = 0
        _Alpha ("Alpha", Float) = 0
        _LiftWs ("Lift in world space", Vector) = (0, 0, 0, 0)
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

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST; half _Mode; half _T; half4 _Light; half _Rim; half _Shadow; half _Alpha; float4 _LiftWs;
            CBUFFER_END

            struct Attributes { float4 position : POSITION; float2 uv : TEXCOORD0; float2 box : TEXCOORD1; half4 colour : COLOR; };
            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; float2 box : TEXCOORD1; half mask : TEXCOORD2; };

            Varyings vert(Attributes a)
            {
                Varyings v;
                float3 w = TransformObjectToWorld(a.position.xyz);
                float lift = length(_LiftWs.xyz);
                if (lift > 1e-5)
                {
                    float3 n = _LiftWs.xyz / lift, rest = w - _LiftWs.xyz;
                    w = _WorldSpaceCameraPos + (rest - _WorldSpaceCameraPos) * (1 - lift / max(dot(n, _WorldSpaceCameraPos - rest), 1e-3));
                }
                v.position = TransformWorldToHClip(w);
                v.uv = a.uv;
                v.box = a.box;
                v.mask = a.colour.a;
                return v;
            }

            half4 frag(Varyings i) : SV_Target
            {
                if (_Mode > 1.5) return half4(0, 0, 0, smoothstep(0.5 - fwidth(i.mask), 0.5 + fwidth(i.mask), i.mask) * _Shadow * _T * _Alpha);
                if (_Mode > 0.5) return half4(0, 0, 0, i.mask * _Shadow * _T * _Alpha);
                half3 pic = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv).rgb;
                half inside = smoothstep(0.5 - fwidth(i.mask), 0.5 + fwidth(i.mask), i.mask);
                half rim = 1 - abs(i.mask - 0.5) * 2;
                half3 light = _Light.rgb * rim * rim * _Rim * (1 - i.box.y) * _T;
                return half4(lerp(light, pic + light, inside), saturate(inside + rim * rim * _Rim * _T) * _Alpha);
            }
            ENDHLSL
        }
    }
}
