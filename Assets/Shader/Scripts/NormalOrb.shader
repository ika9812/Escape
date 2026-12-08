Shader "Custom/NormalOrb"
{
    Properties
    {
        _BaseColor("Base Color",Color) = (0.0,0.5,1.0,1.0)

        _WhiteColor("White Color",Color) = (0.0,1.0,1.0,1.0)
        _BlackColor("Black Color",Color) = (0.0,0.0,0.2,1.0)

        _EmissionColor("Emission",Color) = (0.0,2.0,5.0,1.0)
        _MainTex("Energy Texture",2D) = "black"{}
        _ScrollSpeed("Scroll Speed",Vector) = (0.1,0.2,0,0)
        _FresnelPower("Fresnel Power",Range(0.1,8)) = 3
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _WhiteColor;
                float4 _BlackColor;
                float4 _EmissionColor;
                float4 _ScrollSpeed;
                float _FresnelPower;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 viewDirWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                
                VertexPositionInputs pos =
                    GetVertexPositionInputs(IN.positionOS.xyz);

                OUT.positionCS = pos.positionCS;
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.viewDirWS = GetWorldSpaceViewDir(pos.positionWS);
                OUT.uv = IN.uv;

                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 uv = IN.uv+_ScrollSpeed.xy*_Time.y;

                half4 tex = SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv);
                
                float mask = tex.r;

                float3 textureColor = lerp(_BlackColor.rgb,_WhiteColor.rgb,mask);

                float3 basecolor = textureColor*_BaseColor.rgb;

                float3 normal = normalize(IN.normalWS);
                float3 viewDir = normalize(IN.viewDirWS);

                float fresnel = pow(1.0 - saturate(dot(normal,viewDir)),_FresnelPower);

                float3 emission = _EmissionColor.rgb*fresnel;
                emission += _EmissionColor.rgb * mask * 0.5;
                float3 color = basecolor + emission;
                return half4(color,1);
            }
            ENDHLSL
        }
    }
}
