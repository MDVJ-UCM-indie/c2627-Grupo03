Shader "Sprites/OutlineGlow"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        [Header(Outline)]
        _OutlineColorInner ("Outline Color (Inner / Yellow)", Color) = (1, 1, 0, 1)
        _OutlineColorOuter ("Outline Color (Outer / White)", Color) = (1, 1, 1, 1)
        _OutlineThickness ("Outline Thickness (pixels)", Range(1, 32)) = 6
        _OutlineAlpha ("Outline Alpha", Range(0, 1)) = 1
        _GradientPower ("Gradient Falloff", Range(0.1, 8)) = 1.5

        [Header(Glow)]
        _GlowIntensity ("Glow Intensity", Range(0, 4)) = 1.2

        [Header(Mask)]
        _AlphaCutoff ("Sprite Alpha Cutoff", Range(0, 1)) = 0.1
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha   // premultiplied alpha (Sprite default)

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv     : TEXCOORD0;
                float4 color  : COLOR;
            };

            struct v2f
            {
                float4 pos    : SV_POSITION;
                float2 uv     : TEXCOORD0;
                float4 color  : COLOR;
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float4 _Color;

            float4 _OutlineColorInner;
            float4 _OutlineColorOuter;
            float  _OutlineThickness;
            float  _OutlineAlpha;
            float  _GradientPower;
            float  _GlowIntensity;
            float  _AlphaCutoff;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color * _Color;
                return o;
            }

            // Sample sprite alpha at a UV offset
            float SampleAlpha(float2 uv)
            {
                return tex2D(_MainTex, uv).a;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Sprite itself
                float4 sprite = tex2D(_MainTex, i.uv) * i.color;

                // --- Outline detection: sample a ring around the pixel ---
                // texel size is in UV space; multiply by thickness for pixel radius
                float2 texel = _MainTex_TexelSize.xy * _OutlineThickness;

                // Distance to nearest opaque neighbor, 0 = on the edge
                float maxAlpha = 0.0;
                float edgeDist = 1.0;

                // 8-direction sampling (cheap, decent quality)
                // Track which ring we hit so we can build a gradient
                const int SAMPLES = 8;
                float2 dirs[8] = {
                    float2( 1,  0), float2(-1,  0),
                    float2( 0,  1), float2( 0, -1),
                    float2( 1,  1), float2(-1,  1),
                    float2( 1, -1), float2(-1, -1)
                };

                // Multi-step ring scan to get a distance value
                const int STEPS = 4; // 4 concentric rings, each sampled in 8 dirs
                float nearest = 1.0;

                [unroll]
                for (int s = 1; s <= STEPS; s++)
                {
                    float stepFrac = (float)s / STEPS;           // 0..1
                    float2 offset = texel * stepFrac;
                    float ringHit = 0.0;

                    [unroll]
                    for (int d = 0; d < SAMPLES; d++)
                    {
                        float a = SampleAlpha(i.uv + dirs[d] * offset);
                        ringHit = max(ringHit, a);
                    }

                    // First ring that finds opaque pixels defines the gradient distance
                    if (ringHit > _AlphaCutoff)
                    {
                        nearest = stepFrac;
                        break;
                    }
                }

                // Outline is drawn only where the sprite itself is transparent
                float isInsideSprite = step(_AlphaCutoff, sprite.a);
                float outlineMask = (1.0 - isInsideSprite) * step(nearest, 0.999) * _OutlineAlpha;

                // Build the yellow -> white gradient based on distance
                // nearest == 0   -> right at edge  -> inner color (yellow)
                // nearest == 1   -> outer ring     -> outer color (white)
                float grad = pow(saturate(nearest), _GradientPower);
                float4 outlineColor = lerp(_OutlineColorInner, _OutlineColorOuter, grad);

                // Emissive boost
                outlineColor.rgb *= _GlowIntensity;
                outlineColor.a *= outlineMask;

                // Composite (premultiplied alpha, since blend mode is One OneMinusSrcAlpha)
                float4 spriteCol = sprite;
                spriteCol.rgb *= spriteCol.a;

                float4 outlineCol = outlineColor;
                outlineCol.rgb *= outlineCol.a;

                float4 final = spriteCol + outlineCol * (1.0 - spriteCol.a);
                return final;
            }
            ENDCG
        }
    }
}