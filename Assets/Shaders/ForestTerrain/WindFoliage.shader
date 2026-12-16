Shader "CairoTerrain/WindFoliage"
{
    Properties
    {
        _Color ("Color", Color) = (0.20, 0.42, 0.19, 1)
        _TipColor ("Sunlit Tip Tint", Color) = (0.34, 0.56, 0.24, 1)
        _Glossiness ("Smoothness", Range(0, 1)) = 0.12
        _WindSpeed ("Wind Speed", Float) = 1.6
        _WindStrength ("Wind Strength", Float) = 0.08
        _WindScale ("Wind Turbulence", Float) = 0.35
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows vertex:vert addshadow
        #pragma target 3.0

        fixed4 _Color;
        fixed4 _TipColor;
        half _Glossiness;
        float _WindSpeed;
        float _WindStrength;
        float _WindScale;

        struct Input
        {
            float heightGrad;
        };

        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
            float heightMask = saturate(v.vertex.y);
            float phase = _Time.y * _WindSpeed + (worldPos.x + worldPos.z) * _WindScale;
            float swayX = sin(phase) * _WindStrength * heightMask;
            float swayZ = cos(phase * 0.83 + 1.1) * (_WindStrength * 0.65) * heightMask;
            v.vertex.x += swayX;
            v.vertex.z += swayZ;
            o.heightGrad = heightMask;
        }

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 c = lerp(_Color, _TipColor, saturate(IN.heightGrad * 0.85));
            o.Albedo = c.rgb;
            o.Metallic = 0.0;
            o.Smoothness = _Glossiness;
            o.Alpha = 1.0;
        }
        ENDCG
    }
    FallBack "Standard"
}
