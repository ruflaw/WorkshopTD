Shader "Custom/HoloSquare"
{
    Properties
    {
        [HDR] _Color ("Hologram Color", Color) = (0, 0.8, 1, 1)
        _GlobalAlpha ("Global Alpha", Range(0, 1)) = 1.0

        // Shape
        _Radius ("Square Size", Range(0.01, 0.5)) = 0.4
        _Thickness ("Border Thickness", Range(0.001, 0.1)) = 0.025
        _Rotation ("Rotation", Range(0, 360)) = 0

        // Emission
        _RingEmission ("Border Emission", Range(0, 200)) = 5
        _FillEmission ("Fill Emission", Range(0, 200)) = 1

        // Alpha wave
        _MinAlpha ("Minimum Fill Alpha", Range(0, 1)) = 0.05
        _MaxAlpha ("Maximum Fill Alpha", Range(0, 1)) = 0.6
        _WaveSpeed ("Wave Speed", Float) = 0.5
        _WaveCount ("Wave Count", Float) = 1.0

        // Sphere
        _SphereCenter ("Sphere Center", Vector) = (0, 0, 0, 0)
        _SphereDiameter ("Sphere Diameter", Float) = 1.0

        // Depth
        _DepthTolerance ("Depth Tolerance", Range(0, 0.1)) = 0.02
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "DisableBatching" = "True"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        ZTest Always
        Cull Off

        Pass
        {
            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #include "UnityCG.cginc"

            #define TAU 6.28318530718

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                float4 screenPos : TEXCOORD2;
                float eyeDepth : TEXCOORD3;
            };

            float4 _Color;
            float _GlobalAlpha;

            float _Radius;
            float _Thickness;
            float _Rotation;

            float _RingEmission;
            float _FillEmission;

            float _MinAlpha;
            float _MaxAlpha;
            float _WaveSpeed;
            float _WaveCount;

            float4 _SphereCenter;
            float _SphereDiameter;

            float _DepthTolerance;

            UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);

            v2f vert(appdata v)
            {
                v2f o;

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;

                // Original quad center in world space.
                o.worldPos = mul(
                    unity_ObjectToWorld,
                    float4(0, 0, 0, 1)
                ).xyz;

                o.screenPos = ComputeScreenPos(o.vertex);
                o.eyeDepth = -UnityObjectToViewPos(v.vertex.xyz).z;

                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                // -------------------------
                // DEPTH TOLERANCE
                // -------------------------

                float rawDepth = SAMPLE_DEPTH_TEXTURE_PROJ(
                    _CameraDepthTexture,
                    UNITY_PROJ_COORD(i.screenPos)
                );

                float sceneDepth = LinearEyeDepth(rawDepth);
                float penetration = i.eyeDepth - sceneDepth;

                clip(_DepthTolerance - penetration);

                // -------------------------
                // SQUARE SHAPE
                // -------------------------

                float2 uv = i.uv - 0.5;

                // Optional rotation.
                float angle = radians(_Rotation);
                float s = sin(angle);
                float c = cos(angle);

                uv = mul(float2x2(c, -s, s, c), uv);

                // Square distance.
                float dist = max(abs(uv.x), abs(uv.y));

                float aa = max(fwidth(dist), 0.0001);

                // Outer square mask.
                float outer = 1.0 - smoothstep(
                    _Radius - aa,
                    _Radius + aa,
                    dist
                );

                // Interior square mask.
                float innerRadius = max(
                    _Radius - _Thickness,
                    0.0
                );

                float inner = 1.0 - smoothstep(
                    innerRadius - aa,
                    innerRadius + aa,
                    dist
                );

                // Border and fill masks.
                float ring = saturate(outer - inner);
                float fill = inner;

                // -------------------------
                // TRAVELING ALPHA WAVE
                // -------------------------

                float height = i.worldPos.y - _SphereCenter.y;

                float normalizedHeight = saturate(
                    height / max(_SphereDiameter, 0.0001) + 0.5
                );

                float phase = normalizedHeight * _WaveCount + _Time.y * _WaveSpeed;

                float wave = sin(phase * TAU) * 0.5 + 0.5;

                // Directly control the fill alpha.
                float pulse = lerp(
                    _MinAlpha,
                    _MaxAlpha,
                    wave
                );

                // -------------------------
                // FINAL ALPHA
                // -------------------------

                float ringAlpha = ring * 0.25;
                float fillAlpha = fill * pulse;

                float alpha = saturate(
                    (ringAlpha + fillAlpha) * _GlobalAlpha
                );

                // -------------------------
                // HDR EMISSION
                // -------------------------

                float3 ringColor = _Color.rgb * (_RingEmission * _GlobalAlpha);
                float3 fillColor = _Color.rgb * (_FillEmission * _GlobalAlpha);

                // Alpha-weighted color for normal blending.
                // Note: uses unscaled alpha sum for weighting so color ratios stay intact.
                float baseAlpha = saturate(ringAlpha + fillAlpha);
                float3 color = (
                    ringColor * ringAlpha +
                    fillColor * fillAlpha
                ) / max(baseAlpha, 0.0001);

                return float4(color, alpha);
            }

            ENDCG
        }
    }

    FallBack Off
}
