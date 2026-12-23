// Highveld sky: blue overhead, warm at the horizon.
Shader "Quest/Sky"
{
    Properties
    {
        _Top ("Top", Color) = (0.2, 0.55, 0.88, 1)
        _Middle ("Middle", Color) = (0.66, 0.84, 0.95, 1)
        _Horizon ("Horizon", Color) = (0.98, 0.84, 0.66, 1)
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Pass
        {
            ZWrite Off
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            fixed4 _Top, _Middle, _Horizon;
            struct v2f { float4 pos : SV_POSITION; float3 dir : TEXCOORD0; };
            v2f vert (float4 v : POSITION) { v2f o; o.pos = UnityObjectToClipPos(v); o.dir = v.xyz; return o; }
            fixed4 frag (v2f i) : SV_Target
            {
                half h = normalize(i.dir).y;
                return lerp(lerp(_Horizon, _Middle, smoothstep(0, 0.12, h)), _Top, smoothstep(0.1, 0.5, h));
            }
            ENDCG
        }
    }
}
