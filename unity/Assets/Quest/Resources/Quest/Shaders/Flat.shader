// One flat colour with no lighting. Alpha below 1 is see-through (the windows and the drone's beam).
Shader "Quest/Flat"
{
    Properties
    {
        _Color ("Colour", Color) = (1,1,1,1)
        [HideInInspector] _Src ("Source blend", Float) = 1
        [HideInInspector] _Dst ("Target blend", Float) = 0
        [HideInInspector] _ZWrite ("Depth write", Float) = 1
        [HideInInspector] _ZTest ("Depth test", Float) = 4
    }
    SubShader
    {
        Pass
        {
            Blend [_Src] [_Dst]
            ZWrite [_ZWrite]
            ZTest [_ZTest]
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            fixed4 _Color;
            float4 vert (float4 v : POSITION) : SV_POSITION { return UnityObjectToClipPos(v); }
            fixed4 frag () : SV_Target { return _Color; }
            ENDCG
        }
    }
}
