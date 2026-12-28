Shader "Basurman/Fog"
{
    Properties
    {
        _MainTex ("Noise", 2D) = "gray" {}
        _Tint ("Tint", Color) = (0.72, 0.76, 0.82, 0.35)
        _Speed ("Scroll Speed", Vector) = (0.012, 0.007, 0, 0)
        _Scale ("World Scale", Float) = 0.15
        _Density ("Density", Range(0,1)) = 0.5
        _EdgeFade ("Edge Fade", Range(0.02, 0.49)) = 0.22
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float2 uv : TEXCOORD1;
            };

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
                float4 _Speed;
                float _Scale;
                float _Density;
                float _EdgeFade;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs v = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionHCS = v.positionCS;
                OUT.positionWS = v.positionWS;
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 uv = IN.positionWS.xz * _Scale;
                float2 a = uv + _Speed.xy * _Time.y;
                float2 b = uv * 1.7 - _Speed.xy * _Time.y * 0.6;

                half n1 = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, a).r;
                half n2 = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, b).r;
                half fog = saturate(n1 * n2 * 2.0 - (1.0 - _Density));

                float fx = smoothstep(0.0, _EdgeFade, IN.uv.x)
                         * (1.0 - smoothstep(1.0 - _EdgeFade, 1.0, IN.uv.x));
                float fy = smoothstep(0.0, _EdgeFade, IN.uv.y)
                         * (1.0 - smoothstep(1.0 - _EdgeFade, 1.0, IN.uv.y));

                return half4(_Tint.rgb, fog * _Tint.a * fx * fy);
            }
            ENDHLSL
        }
    }
}