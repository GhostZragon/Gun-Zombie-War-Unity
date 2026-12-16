Shader "TowerDefend/Vertex Animation/Unlit"
{
    Properties
    {
        _MainTex ("Albedo", 2D) = "white" {}
        [NoScaleOffset] _AnimMap ("Animation Map", 2D) = "black" {}
        _ClipLength ("Clip Length (Seconds)", Float) = 0
        _PlaybackSpeed ("Playback Speed", Float) = 1
        _PhaseOffset ("Phase Offset (Cycles)", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "DisableBatching" = "True" }

        Pass
        {
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile _ GAME_TIME_ON
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            sampler2D _AnimMap;
            float4 _AnimMap_TexelSize;
            float _PlaybackSpeed;
           #ifdef GAME_TIME_ON
                float _GameTime;
                #define VA_TIME _GameTime
            #else
                #define VA_TIME _Time.y
            #endif
            UNITY_INSTANCING_BUFFER_START(Playback)
                UNITY_DEFINE_INSTANCED_PROP(float, _ClipLength)
                UNITY_DEFINE_INSTANCED_PROP(float, _PhaseOffset)
            UNITY_INSTANCING_BUFFER_END(Playback)

            struct VertexInput
            {
                float4 position : POSITION;
                float2 uv : TEXCOORD0;
                uint vertexId : SV_VertexID;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct VertexOutput
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            VertexOutput Vert(VertexInput input)
            {
                UNITY_SETUP_INSTANCE_ID(input);

                float4 position = input.position;
                float clipLength = UNITY_ACCESS_INSTANCED_PROP(Playback, _ClipLength);
                if (clipLength > 0.0)
                {
                    float phaseOffset = UNITY_ACCESS_INSTANCED_PROP(Playback, _PhaseOffset);
                    // float cycle = frac(_Time.y * _PlaybackSpeed / clipLength + phaseOffset);
                    float cycle = frac(VA_TIME * _PlaybackSpeed / clipLength + phaseOffset);
                    float frame = floor(cycle * _AnimMap_TexelSize.w);

                    // Match the baker: column = vertex index, row = sampled pose.
                    float2 animUv = (float2(input.vertexId, frame) + 0.5) * _AnimMap_TexelSize.xy;
                    position = float4(tex2Dlod(_AnimMap, float4(animUv, 0.0, 0.0)).rgb, 1.0);
                }

                VertexOutput output;
                output.position = UnityObjectToClipPos(position);
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                return output;
            }

            fixed4 Frag(VertexOutput input) : SV_Target
            {
                return tex2D(_MainTex, input.uv);
            }
            ENDCG
        }
    }
}
