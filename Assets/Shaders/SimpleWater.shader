Shader "Custom/SimpleWaterOpaque"
{
    Properties
    {
        _Color("Water Color", Color) = (0,0.5,1,1)
        _WaveSpeed("Wave Speed", Float) = 1
        _WaveScale("Wave Scale", Float) = 0.1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            float _WaveSpeed;
            float _WaveScale;
            float4 _Color;

            v2f vert(appdata v)
            {
                v2f o;
                // Simple sine wave on Y
                float wave = sin(v.vertex.x * 2 + _Time.y * _WaveSpeed) * _WaveScale;
                v.vertex.y += wave;

                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                return _Color; // fully opaque color
            }
            ENDCG
        }
    }
}
