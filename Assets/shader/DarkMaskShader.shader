Shader "Custom/DarkMaskShader"
{
    Properties
    {
        _Size ("Hole Size", Range(0,1)) = 0.15
        _Softness ("Softness", Range(0,1)) = 0.2
        _Position ("Position", Vector) = (0.5,0.5,0,0)
        _Color ("Color", Color) = (0,0,0,1)
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
        }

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

            float _Size;
            float _Softness;
            float4 _Position;
            fixed4 _Color;

            v2f vert (appdata v)
            {
                v2f o;

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;

                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 uv = i.uv;

                // 画面比率補正
                float aspect = _ScreenParams.x / _ScreenParams.y;

                float2 pos = uv - _Position.xy;

                pos.x *= aspect;

                float dist = length(pos);

                // サイズとぼかし完全分離
                float inner = _Size - (_Softness * 0.5);
                float outer = _Size + (_Softness * 0.5);

                float t = smoothstep(inner, outer, dist);

                // ぼかしを柔らかく
                float alpha = pow(t, 0.7);

                return fixed4(_Color.rgb, alpha);
            }

            ENDCG
        }
    }
}