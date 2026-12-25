// The 3D helpers' one material (HelperShapes): vertex colour lit by a fixed view light, a soft rim and a shine, two-sided, one pass.
// uv1.w: 1 a lit face, 2 an edge in _Ink, 3 a round body with an _Ink rim, -1 a flat shadow (no light). _Fill = how full the face is (Premium glass < 1); _Light, _RimGain, _ShinePow from tokens (HelperBody.Wear).
Shader "TileStories/HelperMatcap"
{
    Properties
    {
        _Ink ("Ink", Color) = (0.1, 0.1, 0.15, 1)
        _Rim ("Rim", Color) = (1, 1, 1, 1)
        _Fill ("Fill", Range(0, 1)) = 1
        _Shine ("Shine", Range(0, 1)) = 0.5
        _Light ("Light floor", Range(0, 1)) = 0.62
        _RimGain ("Rim strength", Range(0, 1)) = 0.35
        _ShinePow ("Shine sharpness", Float) = 24
        _LightDir ("Light direction (view space)", Vector) = (-0.35, 0.6, 0.72, 0)
        _RimPow ("Rim falloff", Float) = 3
        _EdgeLight ("Edge light share", Range(0, 1)) = 0.15
        _RoundRim ("Round body rim gain", Float) = 1.6
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest", Float) = 4
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Cull Off
            ZWrite Off
            ZTest [_ZTest]
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            fixed4 _Ink;
            fixed4 _Rim;
            float _Fill;
            float _Shine;
            float _Light;
            float _RimGain;
            float _ShinePow;
            float4 _LightDir;
            float _RimPow;
            float _EdgeLight;
            float _RoundRim;
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float4 kind : TEXCOORD1; fixed4 color : COLOR; };
            struct v2f { float4 pos : SV_POSITION; float3 n : TEXCOORD0; float3 v : TEXCOORD1; float kind : TEXCOORD2; fixed4 color : COLOR; };
            v2f vert(appdata i)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(i.vertex);
                o.n = normalize(mul((float3x3)UNITY_MATRIX_V, UnityObjectToWorldNormal(i.normal)));
                o.v = normalize(-UnityObjectToViewPos(i.vertex));
                o.kind = i.kind.w;
                o.color = i.color;
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 c = i.color;
                if (i.kind < 0) return c;
                float3 n = normalize(i.n);
                if (dot(n, i.v) < 0) n = -n;
                float3 l = normalize(_LightDir.xyz);
                float light = _Light + (1 - _Light) * saturate(dot(n, l));
                float facing = saturate(dot(n, i.v));
                float rim = pow(1 - facing, _RimPow);
                float shine = pow(saturate(dot(reflect(-l, n), i.v)), _ShinePow) * _Shine;
                if (i.kind > 1.5 && i.kind < 2.5) return fixed4(_Ink.rgb * (1 - _EdgeLight + _EdgeLight * light), c.a * _Ink.a);
                float3 rgb = c.rgb * light + _Rim.rgb * rim * _RimGain + shine;
                if (i.kind > 2.5) rgb = lerp(rgb, _Ink.rgb, saturate(rim * _RoundRim) * _Ink.a);
                return fixed4(rgb, c.a * lerp(_Fill, 1, rim));
            }
            ENDCG
        }
    }
}
