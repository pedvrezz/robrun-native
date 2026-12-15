Shader "NativeLab/CompatibleLit"
{
    Properties
    {
        _MainTex ("Base Map", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _BumpMap ("Normal Map", 2D) = "bump" {}
        _NormalStrength ("Normal Strength", Range(0,2)) = 1
        _UseNormalMap ("Use Normal Map", Float) = 0
        _UseAlphaClip ("Use Alpha Clip", Float) = 0
        _Cutoff ("Alpha Cutoff", Range(0,1)) = 0.5
        _Ambient ("Ambient Light", Range(0,1)) = 0.55
        _LightIntensity ("Light Intensity", Range(0,2)) = 0.85
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }

        Cull Back
        ZWrite On

        Pass
        {
            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _BumpMap;

            float4 _MainTex_ST;
            float4 _BumpMap_ST;

            fixed4 _Color;

            float _NormalStrength;
            float _UseNormalMap;
            float _UseAlphaClip;
            float _Cutoff;
            float _Ambient;
            float _LightIntensity;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float4 tangent : TANGENT;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 normalUV : TEXCOORD1;
                float3 normal : TEXCOORD2;
                float3 tangent : TEXCOORD3;
                float3 bitangent : TEXCOORD4;
            };

            v2f vert(appdata v)
            {
                v2f o;

                o.vertex = UnityObjectToClipPos(v.vertex);

                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.normalUV = TRANSFORM_TEX(v.uv, _BumpMap);

                o.normal = UnityObjectToWorldNormal(v.normal);

                o.tangent =
                    UnityObjectToWorldDir(v.tangent.xyz);

                o.bitangent =
                    cross(o.normal, o.tangent) *
                    v.tangent.w *
                    unity_WorldTransformParams.w;

                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 color =
                    tex2D(_MainTex, i.uv) * _Color;

                if (_UseAlphaClip > 0.5)
                    clip(color.a - _Cutoff);

                float3 normal = normalize(i.normal);

                if (_UseNormalMap > 0.5)
                {
                    float3 tangentNormal =
                        UnpackNormal(
                            tex2D(_BumpMap, i.normalUV));

                    tangentNormal.xy *= _NormalStrength;

                    tangentNormal = normalize(tangentNormal);

                    normal = normalize(
                        tangentNormal.x * i.tangent +
                        tangentNormal.y * i.bitangent +
                        tangentNormal.z * i.normal);
                }

                float3 lightDirection =
                    normalize(float3(0.5, 1.0, -0.6));

                float diffuse =
                    max(dot(normal, lightDirection), 0.0);

                float lighting =
                    _Ambient + diffuse * _LightIntensity;

                return fixed4(
                    color.rgb * lighting, 1.0);
            }

            ENDCG
        }
    }
}
