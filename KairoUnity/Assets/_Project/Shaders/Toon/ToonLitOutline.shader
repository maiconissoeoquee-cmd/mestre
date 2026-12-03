Shader "Kairo/Toon/ToonLitOutline"
{
    Properties
    {
        [MainTexture] _BaseMap ("Textura Base", 2D) = "white" {}
        [MainColor] _BaseColor ("Cor Base", Color) = (1,1,1,1)
        _ShadowColor ("Cor da Sombra", Color) = (0.25,0.28,0.42,1)
        _ToonThreshold ("Limiar Toon", Range(0,1)) = 0.48
        _ToonSoftness ("Suavidade Toon", Range(0.001,0.3)) = 0.055
        _RimColor ("Cor Rim Light", Color) = (0.4,0.8,1,1)
        _RimPower ("Força Rim Light", Range(0.5,8)) = 3
        _SpecularColor ("Cor Especular", Color) = (1,0.88,0.72,1)
        _SpecularPower ("Dureza Especular", Range(8,128)) = 48
        _OutlineColor ("Cor do Contorno", Color) = (0.035,0.04,0.09,1)
        _OutlineWidth ("Largura do Contorno", Range(0,0.06)) = 0.012
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }

        Pass
        {
            Name "ToonOutline"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Front
            ZWrite On

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex OutlineVertex
            #pragma fragment OutlineFragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _OutlineColor;
                float _OutlineWidth;
            CBUFFER_END

            struct OutlineAttributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct OutlineVaryings { float4 positionCS : SV_POSITION; };

            OutlineVaryings OutlineVertex(OutlineAttributes input)
            {
                OutlineVaryings output;
                float3 expanded = input.positionOS.xyz + normalize(input.normalOS) * _OutlineWidth;
                output.positionCS = TransformObjectToHClip(expanded);
                return output;
            }

            half4 OutlineFragment(OutlineVaryings input) : SV_Target
            {
                return half4(_OutlineColor.rgb, 1.0h);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ToonForward"
            Tags { "LightMode"="UniversalForward" }
            Cull Back
            ZWrite On

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex ToonVertex
            #pragma fragment ToonFragment
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float4 _BaseColor;
                float4 _ShadowColor;
                float _ToonThreshold;
                float _ToonSoftness;
                float4 _RimColor;
                float _RimPower;
                float4 _SpecularColor;
                float _SpecularPower;
            CBUFFER_END

            struct ToonAttributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct ToonVaryings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            ToonVaryings ToonVertex(ToonAttributes input)
            {
                ToonVaryings output;
                VertexPositionInputs positionInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normalInputs = GetVertexNormalInputs(input.normalOS);
                output.positionCS = positionInputs.positionCS;
                output.positionWS = positionInputs.positionWS;
                output.normalWS = NormalizeNormalPerVertex(normalInputs.normalWS);
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                return output;
            }

            half4 ToonFragment(ToonVaryings input) : SV_Target
            {
                half3 normalWS = NormalizeNormalPerPixel(input.normalWS);
                half3 viewDirection = SafeNormalize(GetWorldSpaceViewDir(input.positionWS));
                Light mainLight = GetMainLight(TransformWorldToShadowCoord(input.positionWS));

                half ndotl = saturate(dot(normalWS, mainLight.direction));
                half litBand = smoothstep(
                    _ToonThreshold - _ToonSoftness,
                    _ToonThreshold + _ToonSoftness,
                    ndotl * mainLight.shadowAttenuation);

                half4 baseSample = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv) * _BaseColor;
                half3 ambient = SampleSH(normalWS);
                half3 toonLight = lerp(_ShadowColor.rgb, mainLight.color, litBand);
                half3 diffuse = baseSample.rgb * (toonLight + ambient * 0.28h);

                half rim = pow(1.0h - saturate(dot(normalWS, viewDirection)), _RimPower);
                half3 rimLight = _RimColor.rgb * rim * _RimColor.a;

                half3 halfDirection = SafeNormalize(mainLight.direction + viewDirection);
                half specularAmount = pow(saturate(dot(normalWS, halfDirection)), _SpecularPower);
                half3 specular = _SpecularColor.rgb * specularAmount * litBand * 0.45h;

                return half4(diffuse + rimLight + specular, baseSample.a);
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
    }

    FallBack Off
}
