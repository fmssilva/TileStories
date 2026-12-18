// The glass source's passes (TsGlassSource): 0 copy the world in place (uv transform, light grade), 1 halve, 2 one Gaussian direction +
// saturation, 3 the face laid over the blur as a browser blends it (in gamma: _Face is the token's colour as written, _Face2.x = 1 in a linear project).
Shader "Hidden/TileStories/GlassBlur"
{
    Properties { _MainTex ("Texture", 2D) = "white" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        CGINCLUDE
        #include "UnityCG.cginc"
        sampler2D _MainTex;
        float4 _MainTex_TexelSize;
        float4 _Place;
        float4 _Grade;
        float4 _Blur;
        float4 _Face;
        float4 _Face2;
        struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
        v2f vert(appdata_img v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord; return o; }
        float3 Saturate(float3 c, float s) { float l = dot(c, float3(0.2126, 0.7152, 0.0722)); return lerp(l.xxx, c, s); }
        ENDCG

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            fixed4 frag(v2f i) : SV_Target
            {
                float3 c = tex2D(_MainTex, i.uv * _Place.xy + _Place.zw).rgb * _Grade.x;
                c = Saturate(c, _Grade.y);
                c = (c - 0.5) * _Grade.z + 0.5;
                return fixed4(saturate(c), 1);
            }
            ENDCG
        }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            fixed4 frag(v2f i) : SV_Target
            {
                float2 d = _MainTex_TexelSize.xy * 0.5;
                float3 c = tex2D(_MainTex, i.uv + float2(-d.x, -d.y)).rgb + tex2D(_MainTex, i.uv + float2(d.x, -d.y)).rgb
                    + tex2D(_MainTex, i.uv + float2(-d.x, d.y)).rgb + tex2D(_MainTex, i.uv + float2(d.x, d.y)).rgb;
                return fixed4(c * 0.25, 1);
            }
            ENDCG
        }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            fixed4 frag(v2f i) : SV_Target
            {
                float sigma = max(_Blur.z, 0.001);
                int reach = (int)min(ceil(3.0 * sigma), 32.0);
                float2 step = _Blur.xy * _MainTex_TexelSize.xy;
                float3 sum = 0;
                float weight = 0;
                [loop] for (int k = -reach; k <= reach; k++)
                {
                    float w = exp(-0.5 * k * k / (sigma * sigma));
                    sum += tex2D(_MainTex, i.uv + step * k).rgb * w;
                    weight += w;
                }
                return fixed4(Saturate(sum / weight, _Blur.w), 1);
            }
            ENDCG
        }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            fixed4 frag(v2f i) : SV_Target
            {
                float3 c = tex2D(_MainTex, i.uv).rgb;
                float3 g = _Face2.x > 0.5 ? LinearToGammaSpace(c) : c;
                g = lerp(g, _Face.rgb, _Face.a);
                return fixed4(_Face2.x > 0.5 ? GammaToLinearSpace(g) : g, 1);
            }
            ENDCG
        }
    }
}
