Shader "Custom/Life Scene"
{
    Properties
    {
        _AliveColor ("Alive Color", Color) = (1,0,0,1)
        _DeadColor ("Dead Color", Color) = (0,0,0,1)
        _PreviewColor ("Preview Color", Color) = (0,1,0,1)
        _SceneColor ("Scene Color", Color) = (0,0,0,0)
        _CellTex ("Cell Texture", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Opaque" }
        Cull Off
        ZWrite On

        Pass
        {
            CGPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            StructuredBuffer<int> _CurrentState;
            StructuredBuffer<int> _CursorState;
            sampler2D _CellTex;
            float4 _AliveColor;
            float4 _DeadColor;
            float4 _PreviewColor;
            float4 _SceneColor;
            int _Width;
            int _Height;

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

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 sceneUV = i.uv * float2(_Width, _Height);
                float2 cellUV = frac(sceneUV);

                int cellX = (int)sceneUV.x;
                int cellY = (int)sceneUV.y;

                if (cellX >= _Width)
                    cellX = _Width - 1;

                if (cellY >= _Height)
                    cellY = _Height - 1;

                float alive = 0.0;
                float preview = 0.0;
                if (cellX >= 0 && cellX < _Width && cellY >= 0 && cellY < _Height)
                {
                    int index = cellY * _Width + cellX;
                    if (_CurrentState[index] != 0)
                        alive = 1.0;

                    if (_CursorState[index] != 0)
                        preview = 1.0;
                }

                float sceneUnitsPerPixel = max(fwidth(sceneUV.x), fwidth(sceneUV.y));
                float cellPixelSize = 1.0 / sceneUnitsPerPixel; 
                fixed4 cellTextureColor = tex2D(_CellTex, sceneUV);

                fixed4 baseColor = _DeadColor;
                if (alive > 0.5)
                {
                    fixed4 cellColor = cellTextureColor * _AliveColor;
                    baseColor = lerp(_DeadColor, cellColor, cellColor.a);
                }

                if (preview > 0.5)
                {
                    fixed4 previewColor = cellTextureColor * _PreviewColor;
                    if (alive > 0.0)
                        baseColor = saturate(baseColor + previewColor);
                    else
                        baseColor = lerp(_DeadColor, previewColor, previewColor.a);
                }

                float lineVisible = smoothstep(6.0, 12.0, cellPixelSize);
                float lineWidth = 0.025;
                float distanceToVerticalEdge = min(cellUV.x, 1.0 - cellUV.x);
                float distanceToHorizontalEdge = min(cellUV.y, 1.0 - cellUV.y);
                float distanceToEdge = min(distanceToVerticalEdge, distanceToHorizontalEdge);
                float edge = 1.0 - smoothstep(lineWidth, lineWidth + sceneUnitsPerPixel, distanceToEdge);
                float gridBlend = edge * _SceneColor.a * lineVisible;

                return lerp(baseColor, _SceneColor, gridBlend);
            }
            ENDCG
        }
    }
}
