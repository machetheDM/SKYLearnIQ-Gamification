// Surfaces the lab makes in code: wires, liquids, waves. Lit on both sides, and see-through when alpha is below 1.
Shader "Quest/Sheet"
{
    Properties
    {
        _Color ("Colour", Color) = (1,1,1,1)
        [HideInInspector] _Src ("Source blend", Float) = 1
        [HideInInspector] _Dst ("Target blend", Float) = 0
        [HideInInspector] _ZWrite ("Depth write", Float) = 1
    }
    SubShader
    {
        Pass
        {
            Tags { "LightMode"="ForwardBase" }
            Blend [_Src] [_Dst]
            ZWrite [_ZWrite]
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            #include "UnityLightingCommon.cginc"
            fixed4 _Color;
            struct v2f { float4 pos : SV_POSITION; float3 normal : TEXCOORD0; float3 view : TEXCOORD1; };
            v2f vert (appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.view = WorldSpaceViewDir(v.vertex);
                return o;
            }
            fixed4 frag (v2f i) : SV_Target
            {
                half3 n = normalize(i.normal);
                if (dot(n, i.view) < 0) n = -n;
                half3 light = ShadeSH9(half4(n, 1)) + _LightColor0.rgb * saturate(dot(n, _WorldSpaceLightPos0.xyz));
                return fixed4(_Color.rgb * light, _Color.a);
            }
            ENDCG
        }
    }
    FallBack "Mobile/VertexLit"
}
