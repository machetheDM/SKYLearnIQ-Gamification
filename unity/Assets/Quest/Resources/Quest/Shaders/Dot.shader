// Bubbles, drops, sparks and electrons: round specks that always face the camera, all in one mesh.
Shader "Quest/Dot"
{
    SubShader
    {
        Tags { "Queue"="Transparent+5" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct appdata { float4 vertex : POSITION; float4 color : COLOR; float3 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float4 color : COLOR; float3 uv : TEXCOORD0; };
            v2f vert (appdata v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.color = v.color; o.uv = v.uv; return o; }
            fixed4 frag (v2f i) : SV_Target
            {
                half r = dot(i.uv.xy, i.uv.xy);
                clip(1 - r);
                half shade = lerp(0.72 + 0.28 * i.uv.y - 0.15 * r, 1, i.uv.z);     // z is 1 for bright dots
                return fixed4(i.color.rgb * shade, i.color.a * saturate((1 - r) * 6));
            }
            ENDCG
        }
    }
}
