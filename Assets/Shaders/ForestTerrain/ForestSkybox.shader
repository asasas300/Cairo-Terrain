Shader "CairoTerrain/ForestSkybox"
{
    Properties
    {
        _TopColor ("Zenith Color", Color) = (0.18, 0.42, 0.72, 1)
        _HorizonColor ("Horizon Color", Color) = (0.85, 0.88, 0.82, 1)
        _GroundColor ("Ground Color", Color) = (0.20, 0.24, 0.19, 1)
        _SunColor ("Sun Color", Color) = (1.0, 0.90, 0.68, 1)
        _SunSize ("Sun Disc Size", Range(0.005, 0.15)) = 0.032
        _CloudColor ("Cloud Color", Color) = (1.0, 0.97, 0.92, 1)
        _CloudCoverage ("Cloud Coverage", Range(0, 1)) = 0.45
        _CloudSpeed ("Cloud Speed", Float) = 0.012
        _StarIntensity ("Star Intensity", Range(0, 1)) = 0.0
        _HorizonExponent ("Horizon Sharpness", Range(0.5, 6.0)) = 2.2
    }

    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _TopColor;
            fixed4 _HorizonColor;
            fixed4 _GroundColor;
            fixed4 _SunColor;
            float _SunSize;
            fixed4 _CloudColor;
            float _CloudCoverage;
            float _CloudSpeed;
            float _StarIntensity;
            float _HorizonExponent;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 dir : TEXCOORD0;
            };

            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float noise2D(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = hash21(i);
                float b = hash21(i + float2(1.0, 0.0));
                float c = hash21(i + float2(0.0, 1.0));
                float d = hash21(i + float2(1.0, 1.0));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            float fbm(float2 p)
            {
                float v = 0.0;
                float amp = 0.5;
                for (int i = 0; i < 4; i++)
                {
                    v += amp * noise2D(p);
                    p = p * 2.04 + float2(17.1, 31.7);
                    amp *= 0.5;
                }
                return v;
            }

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = normalize(v.vertex.xyz);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 dir = normalize(i.dir);
                float y = dir.y;

                // Sky & ground gradient
                float skyFactor = pow(saturate(y), 1.0 / max(0.2, _HorizonExponent));
                float3 col = lerp(_HorizonColor.rgb, _TopColor.rgb, skyFactor);
                if (y < 0.0)
                {
                    float groundT = saturate(-y * 3.5);
                    col = lerp(_HorizonColor.rgb, _GroundColor.rgb, groundT);
                }

                // Sun disc & warm atmospheric halo from main directional light
                float3 sunDir = normalize(_WorldSpaceLightPos0.xyz);
                float sunDot = dot(dir, sunDir);
                float sunMask = smoothstep(1.0 - _SunSize * 0.15, 1.0 - _SunSize * 0.02, sunDot);
                float sunHalo = pow(saturate(sunDot), 10.0) * 0.42 + pow(saturate(sunDot), 64.0) * 0.55;
                float aboveHorizon = smoothstep(-0.08, 0.12, dir.y);
                col += _SunColor.rgb * (sunHalo * 0.75 + sunMask * 1.45) * aboveHorizon;

                // Soft moon opposite the sun at night
                if (_StarIntensity > 0.01 && y > -0.05)
                {
                    float3 moonDir = -sunDir;
                    float moonDot = dot(dir, moonDir);
                    float moonDisc = smoothstep(0.9982, 0.9992, moonDot);
                    float moonGlow = pow(saturate(moonDot), 32.0) * 0.25;
                    col += float3(0.82, 0.88, 1.0) * (moonDisc * 0.95 + moonGlow) * _StarIntensity * aboveHorizon;

                    // Crisp twinkling stars
                    float2 starUV = dir.xz / (y + 0.35) * 38.0;
                    float2 cell = floor(starUV);
                    float2 local = frac(starUV) - 0.5;
                    float rnd = hash21(cell);
                    if (rnd > 0.965)
                    {
                        float d = length(local);
                        float twinkle = 0.65 + 0.35 * sin(_Time.y * (2.5 + rnd * 5.0) + rnd * 40.0);
                        float star = smoothstep(0.16, 0.02, d) * twinkle * _StarIntensity * saturate(y * 3.0);
                        col += float3(0.95, 0.97, 1.0) * star;
                    }
                }

                // Soft stylized drifting clouds in upper hemisphere
                if (y > 0.02 && _CloudCoverage > 0.01)
                {
                    float2 cloudUV = dir.xz / (y + 0.22) * 1.45 + float2(_Time.y * _CloudSpeed, _Time.y * _CloudSpeed * 0.45);
                    float c = fbm(cloudUV);
                    float cloudMask = smoothstep(1.0 - _CloudCoverage, 1.0 - _CloudCoverage + 0.28, c);
                    cloudMask *= smoothstep(0.02, 0.26, y) * 0.78;
                    float3 litCloud = lerp(_CloudColor.rgb, _SunColor.rgb, pow(saturate(sunDot), 4.0) * 0.45);
                    col = lerp(col, litCloud, cloudMask);
                }

                return fixed4(col, 1.0);
            }
            ENDCG
        }
    }
    Fallback Off
}
