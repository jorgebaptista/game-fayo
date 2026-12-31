Shader "Fayo/Scenery Fade"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        [HideInInspector] _RendererColor ("Renderer Color", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
        _Top ("Top feather (UV)", Range(0, .2)) = 0
        _Bottom ("Bottom feather (UV)", Range(0, .2)) = 0
        _Right ("Right feather (UV)", Range(0, .2)) = 0
        [Toggle] _Canopy ("Fade on descent", Float) = 0
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment SceneryFrag
            #include "UnitySprites.cginc"

            float _Top, _Bottom, _Right, _Canopy;

            fixed4 SceneryFrag(v2f input) : SV_Target
            {
                // These full, unpacked sprites overlap at the cave mouth.
                float y = input.texcoord.y;
                float alpha = smoothstep(0, max(_Top, .00001), 1 - y)
                            * smoothstep(0, max(_Bottom, .00001), y)
                            * smoothstep(0, max(_Right, .00001), 1 - input.texcoord.x);
                // The forest floor sits at the bottom of the view until the drop begins.
                alpha *= lerp(1, smoothstep(-2.8, -1.15, _WorldSpaceCameraPos.y), _Canopy);
                return SpriteFrag(input) * alpha;
            }
            ENDCG
        }
    }
}
