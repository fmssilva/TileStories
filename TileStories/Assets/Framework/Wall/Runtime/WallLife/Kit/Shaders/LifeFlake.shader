// Wall life's Flake material: a particle as a leaf or a chip.
// The particle's colour comes from the tokens (LifeLook); its shape rides in uv0.z (custom data): 2 a leaf, 3 a chip with a dark edge.
// Budget (G4): no sample, half precision, no clip, SRP Batcher (UnityPerMaterial).
Shader "TileStories/LifeFlake"
{
    Properties
    {
        _Alpha ("Alpha", Float) = 0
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

            CBUFFER_START(UnityPerMaterial)
                half _Alpha;
            CBUFFER_END

            struct Attributes { float4 position : POSITION; half4 colour : COLOR; float3 uv : TEXCOORD0; };
            struct Varyings { float4 position : SV_POSITION; half4 colour : COLOR; float3 uv : TEXCOORD0; };

            Varyings vert(Attributes a)
            {
                Varyings v;
                v.position = TransformObjectToHClip(a.position.xyz);
                v.colour = a.colour;
                v.uv = a.uv;
                return v;
            }

            half4 frag(Varyings i) : SV_Target
            {
                half2 q = i.uv.xy * 2 - 1;
                if (i.uv.z > 2.5)
                {
                    half d = max(abs(q.x), abs(q.y));
                    half edge = smoothstep(0.6, 0.72, d);
                    half3 chip = lerp(lerp(i.colour.rgb, half3(1, 1, 1), 0.35 * saturate(q.y)), i.colour.rgb * 0.45, edge);
                    return half4(chip, (1 - smoothstep(0.88, 1.0, d)) * i.colour.a * _Alpha);
                }
                half leaf = saturate(1 - length(q * half2(1, 2.2))) * (1 - abs(q.x) * 0.3);
                return half4(i.colour.rgb * (0.8 + 0.4 * q.y), smoothstep(0.0, 0.25, leaf) * i.colour.a * _Alpha);
            }
            ENDHLSL
        }
    }
}
