Shader "Custom/XRayOutline"
{
    Properties
    {
        _Color ("Outline Color", Color) = (1, 1, 1, 1)
        _OutlineWidth ("Outline Width", Range(0.0, 0.1)) = 0.01 // Perkecil lebarnya
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        
        // Tembus Pandang
        ZTest Always
        ZWrite Off
        Cull Front // Hanya render bagian dalam/belakang untuk outline

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; };
            struct v2f { float4 pos : SV_POSITION; };

            float4 _Color;
            float _OutlineWidth;

            v2f vert (appdata v)
            {
                v2f o;
                // Melebarkan model sedikit ke luar
                v.vertex.xyz += v.normal * _OutlineWidth;
                o.pos = UnityObjectToClipPos(v.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target { return _Color; }
            ENDCG
        }
    }
}