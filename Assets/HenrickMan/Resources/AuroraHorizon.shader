Shader "Aurora/Horizonte" {
Properties {
    _Horizon ("Horizon", Color) = (.42,.66,.82,1)
    _Zenith ("Zenith", Color) = (.09,.36,.71,1)
    _Night ("Night", Range(0,1)) = 0
}
SubShader {
    Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
    Cull Off ZWrite Off
    Pass {
        CGPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "UnityCG.cginc"
        struct v2f { float4 position : SV_POSITION; float3 direction : TEXCOORD0; };
        float4 _Horizon, _Zenith;
        float _Night;
        v2f vert(float4 vertex : POSITION) {
            v2f o; o.position = UnityObjectToClipPos(vertex); o.direction = vertex.xyz; return o;
        }
        fixed4 frag(v2f i) : SV_Target {
            float3 dir = normalize(i.direction);
            float height = smoothstep(-.12, .78, dir.y);
            float3 sky = lerp(_Horizon.rgb, _Zenith.rgb, height);
            float3 cell = dir * 105.0;
            float seed = frac(sin(dot(floor(cell), float3(12.99,78.23,37.41))) * 43758.5);
            float star = (1.0 - smoothstep(.05,.22,length(frac(cell)-.5))) * step(.93,seed);
            return fixed4(sky + star * height * _Night * .85, 1);
        }
        ENDCG
    }
}
}
