Shader "Custom/EnemyIndicator"
{
    Properties
    {
        [HDR] _Color ("Color", Color) = (0, 0.8, 1, 1)
        _Emission ("Emissive Intensity", Range(0, 200)) = 1
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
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
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
            };

            float4 _Color;
            float _Emission;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float3 finalColor = _Color.rgb * _Emission;
                return float4(finalColor, _Emission <= 1.0 ? 0.6 : _Color.a);
            }

            ENDCG
        }
    }

    FallBack Off
}
