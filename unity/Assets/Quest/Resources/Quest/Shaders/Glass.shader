// Laboratory glass: clear face on, stronger towards the edges, with one highlight from the window.
Shader "Quest/Glass"
{
    Properties
    {
        _Color ("Colour", Color) = (0.86,0.92,0.95,1)
        _Low ("Strength face on", Range(0,1)) = 0.07
        _High ("Strength at the edge", Range(0,1)) = 0.62
        _Glow ("Glow", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent+10" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            fixed4 _Color; half _Low, _High, _Glow;
            struct v2f { float4 pos : SV_POSITION; float3 normal : TEXCOORD0; float3 view : TEXCOORD1; };
            v2f vert (appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.normal = mul((float3x3)UNITY_MATRIX_IT_MV, v.normal);
                o.view = -UnityObjectToViewPos(v.vertex);
                return o;
            }
            fixed4 frag (v2f i) : SV_Target
            {
                half3 n = normalize(i.normal), v = normalize(i.view);
                half edge = pow(1 - abs(dot(n, v)), 2.2);
                half shine = pow(saturate(abs(dot(n, normalize(v + half3(-0.45, 0.75, 0.5))))), 60);
                half3 c = lerp(_Color.rgb * lerp(0.55, 1, 1 - edge), 1, max(shine, _Glow * 0.4));
                return fixed4(c, saturate(lerp(_Low, _High, edge) + shine * 0.7 + _Glow * 0.4));
            }
            ENDCG
        }
    }
}
