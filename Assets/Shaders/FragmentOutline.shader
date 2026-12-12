Shader "Custom/SpriteOutline"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "yellow" {}
        _OutlineColor ("Outline Color", Color) = (1,1,1,1)
        _OutlineThickness ("Outline Thickness", Range(0, 50)) = 25.0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _OutlineColor;
            float _OutlineThickness;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                
                // If the pixel itself is opaque, return the original color directly
                if (col.a > 0.1)
                    return col;

                // Check the alpha values of the 8 surrounding directions
                float2 offsets[8] = {
                    float2(-1, -1), float2(-1, 1), float2(1, -1), float2(1, 1),
                    float2(0, -1), float2(-1, 0), float2(1, 0), float2(0, 1)
                };
                
                float maxAlpha = 0;
                for (int j = 0; j < 8; j++)
                {
                    float2 sampleUV = i.uv + offsets[j] * _OutlineThickness * 0.002;
                    maxAlpha = max(maxAlpha, tex2D(_MainTex, sampleUV).a);
                }

                // If a surrounding pixel is opaque, this pixel is drawn as the outline color
                if (maxAlpha > 0.1)
                    return _OutlineColor;

                return fixed4(0,0,0,0);
            }
            ENDCG
        }
    }
}