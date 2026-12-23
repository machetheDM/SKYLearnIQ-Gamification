// Painted, rubber and concrete surfaces. Made for low-cost phones: one light, no textures,
// and a cheap sky reflection worked out in the shader. Distant things fade into the haze.
Shader "Quest/Solid"
{
    Properties
    {
        _Color ("Colour", Color) = (1,1,1,1)
        _Shine ("Shine", Range(0,1)) = 0
        _Glow ("Glow", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Lambert fullforwardshadows noforwardadd nolightmap nometa finalcolor:haze
        #pragma target 3.0
        #include "UnityCG.cginc"

        fixed4 _Color;
        half _Shine, _Glow;

        struct Input { float3 worldPos; float3 worldRefl; float3 viewDir; };

        void surf (Input IN, inout SurfaceOutput o)
        {
            o.Albedo = _Color.rgb;
            half3 sky = lerp(half3(0.28, 0.2, 0.15), half3(0.6, 0.78, 0.95), smoothstep(-0.05, 0.25, IN.worldRefl.y));
            half edge = pow(1 - saturate(dot(normalize(IN.viewDir), o.Normal)), 4);
            o.Emission = _Color.rgb * _Glow + sky * _Shine * (0.08 + 0.6 * edge);
        }

        void haze (Input IN, SurfaceOutput o, inout fixed4 color)
        {
            half fade = saturate((distance(IN.worldPos, _WorldSpaceCameraPos) - 45) / 130);
            color.rgb = lerp(color.rgb, half3(0.62, 0.76, 0.88), fade * 0.8);
        }
        ENDCG
    }
    FallBack "Mobile/VertexLit"
}
