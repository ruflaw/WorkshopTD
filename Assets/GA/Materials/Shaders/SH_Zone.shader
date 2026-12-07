Shader "Custom/SH_Zone"
{
    Properties
    {
        [HDR] _Color ("Color", Color) = (1.5, 0.35, 0.05, 1)
        _FillOpacity ("Fill Opacity", Range(0, 1)) = 0.2
        _LineSpacing ("Line Spacing (m)", Float) = 0.5
        _LineSpeed ("Line Speed (m/s)", Float) = 0.5
        _PulseSpeed ("Pulses per Second", Float) = 0.5
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "Unlit"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha 
            ZWrite Off
            Cull Off           

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half _FillOpacity;
                float _EdgeWidth;
                float _LineSpacing;
                float _LineSpeed;
                float _PulseSpeed;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionOS : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionOS = input.positionOS.xyz;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 scale = float3(length(UNITY_MATRIX_M._m00_m10_m20),
                                      length(UNITY_MATRIX_M._m01_m11_m21),
                                      length(UNITY_MATRIX_M._m02_m12_m22));

                float3 d = (0.5 - abs(input.positionOS)) * scale;
                float middle = d.x + d.y + d.z - min(d.x, min(d.y, d.z)) - max(d.x, max(d.y, d.z));
                half edge = 1 - smoothstep(_EdgeWidth * 0.5, _EdgeWidth, middle);

                float band = frac((input.positionWS.y - _Time.y * _LineSpeed) / _LineSpacing);
                half lines = pow(band, 6);

                half height = saturate(input.positionOS.y + 0.5);
                half fade = 1 - height * height;
                half pulse = 0.5 + 0.2 * sin(_Time.y * _PulseSpeed * 6.2832);

                half alpha = (_FillOpacity + lines * 0.1) * fade * pulse + edge;
                return half4(_Color.rgb, saturate(alpha));
            }
            ENDHLSL
        }
    }
}
