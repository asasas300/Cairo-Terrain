Shader "CairoTerrain/StylizedWater"
{
    Properties
    {
        _ShallowColor ("Shallow Water Color", Color) = (0.20, 0.62, 0.60, 0.80)
        _DeepColor ("Deep Water Color", Color) = (0.07, 0.27, 0.36, 0.94)
        _FoamColor ("Foam Color", Color) = (0.90, 0.96, 0.95, 0.85)
        _WaveSpeed ("Wave Speed", Float) = 0.65
        _WaveScale ("Wave Scale", Float) = 0.55
        _WaveHeight ("Wave Height", Float) = 0.045
        _SparkleStrength ("Sun Sparkle", Range(0, 2)) = 1.15
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"

            fixed4 _ShallowColor;
            fixed4 _DeepColor;
            fixed4 _FoamColor;
            float _WaveSpeed;
            float _WaveScale;
            float _WaveHeight;
            float _SparkleStrength;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldPos : TEXCOORD0;
                float2 uv : TEXCOORD1;
                UNITY_FOG_COORDS(2)
            };

            v2f vert(appdata v)
            {
                v2f o;
                float4 world = mul(unity_ObjectToWorld, v.vertex);
                float t = _Time.y * _WaveSpeed;
                float wave = sin(world.x * 0.9 + t * 2.1) * cos(world.z * 0.8 + t * 1.7) * _WaveHeight;
                wave += sin((world.x + world.z) * 1.6 - t * 2.6) * (_WaveHeight * 0.45);
                world.y += wave;
                o.worldPos = world.xyz;
                o.pos = mul(UNITY_MATRIX_VP, world);
                o.uv = v.uv;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            float ripplePattern(float2 p, float t)
            {
                float r1 = sin(p.x * 2.3 + t * 1.8) * cos(p.y * 2.1 - t * 1.4);
                float r2 = sin((p.x * 1.4 - p.y * 1.9) * 2.4 + t * 2.2);
                float r3 = cos((p.x * 3.1 + p.y * 2.7) - t * 1.9);
                return (r1 + r2 * 0.7 + r3 * 0.4) * 0.35;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float t = _Time.y * _WaveSpeed;
                float2 wp = i.worldPos.xz * _WaveScale;

                // Perturbed water normal from procedural ripples
                float eps = 0.08;
                float h0 = ripplePattern(wp, t);
                float hx = ripplePattern(wp + float2(eps, 0.0), t);
                float hz = ripplePattern(wp + float2(0.0, eps), t);
                float3 normal = normalize(float3((h0 - hx) * 1.8, 1.0, (h0 - hz) * 1.8));

                float3 viewDir = normalize(_WorldSpaceCameraPos.xyz - i.worldPos);
                float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);

                // Radial edge factor (pond UV centered at 0.5, 0.5)
                float radial = length((i.uv - 0.5) * 2.0);
                float depthMask = saturate(1.0 - smoothstep(0.25, 0.96, radial));

                // Fresnel blend between shallow and deep tint + sky reflection
                float fresnel = pow(1.0 - saturate(dot(normal, viewDir)), 3.0);
                float3 waterCol = lerp(_ShallowColor.rgb, _DeepColor.rgb, depthMask * 0.75 + 0.15);
                waterCol = lerp(waterCol, unity_AmbientSky.rgb * 1.35 + _ShallowColor.rgb * 0.35, fresnel * 0.52);

                // Subtle caustic shimmer
                float caustic = smoothstep(0.28, 0.62, abs(h0));
                waterCol += _ShallowColor.rgb * caustic * 0.18;

                // Animated shoreline foam ring
                float shoreEdge = smoothstep(0.76, 0.94, radial + h0 * 0.09);
                float foamBand = shoreEdge * (1.0 - smoothstep(0.95, 1.0, radial));
                waterCol = lerp(waterCol, _FoamColor.rgb, foamBand * 0.68);

                // Sun specular sparkle
                float3 halfDir = normalize(lightDir + viewDir);
                float spec = pow(saturate(dot(normal, halfDir)), 72.0) * _SparkleStrength;
                waterCol += float3(1.0, 0.96, 0.85) * spec;

                float alpha = lerp(_ShallowColor.a, _DeepColor.a, depthMask);
                alpha *= 1.0 - smoothstep(0.92, 1.0, radial);

                fixed4 finalCol = fixed4(waterCol, saturate(alpha + foamBand * 0.25));
                UNITY_APPLY_FOG(i.fogCoord, finalCol);
                return finalCol;
            }
            ENDCG
        }
    }
    Fallback "Transparent/Diffuse"
}
