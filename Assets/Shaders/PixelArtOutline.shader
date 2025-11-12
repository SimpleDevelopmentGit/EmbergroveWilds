Shader "Custom/PixelArtOutline"
{
    Properties
    {
        _MainTex("Sprite Texture", 2D) = "white" {}
        _OutlineColor("Outline Color", Color) = (0,0,0,1)
        _OutlineThickness("Outline Thickness", Range(1,8)) = 1
    }

        SubShader
        {
            Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "IgnoreProjector" = "True" "PreviewType" = "Sprite" }
            LOD 100

            Blend SrcAlpha OneMinusSrcAlpha
            Cull Off
            Lighting Off
            ZWrite Off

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
                float4 _MainTex_TexelSize; // x = 1/width, y = 1/height
                float4 _OutlineColor;
                float _OutlineThickness;

                v2f vert(appdata v)
                {
                    v2f o;
                    o.vertex = UnityObjectToClipPos(v.vertex);
                    o.uv = v.uv;
                    return o;
                }

                fixed4 frag(v2f i) : SV_Target
                {
                    fixed4 col = tex2D(_MainTex, i.uv);

                    if (col.a == 0) // transparent pixel
                    {
                        // Check surrounding pixels
                        float2 offsets[4] = {
                            float2(_MainTex_TexelSize.x * _OutlineThickness, 0),
                            float2(-_MainTex_TexelSize.x * _OutlineThickness, 0),
                            float2(0, _MainTex_TexelSize.y * _OutlineThickness),
                            float2(0, -_MainTex_TexelSize.y * _OutlineThickness)
                        };

                        for (int n = 0; n < 4; n++)
                        {
                            fixed4 sample = tex2D(_MainTex, i.uv + offsets[n]);
                            if (sample.a > 0.001)
                            {
                                return _OutlineColor;
                            }
                        }
                    }

                    return col;
                }
                ENDCG
            }
        }
}
