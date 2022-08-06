Shader "Sprites/DigestedItem" {
	Properties {			
		_MainTex ("Texture", 2D) = "white" {}
		_PerlinTex ("Perlin Noise", 2D) = "white" {}
		_Intensity ("Intensity", Range (0, 1)) = 1.0
		_Perlin ("Perlin", Range (0, 1)) = 1.0
	}

	SubShader {
		Tags { 
			"Queue"="Transparent"
             "IgnoreProjector"="True"
             "RenderType"="Transparent"
             "PreviewType"="Plane"
             "CanUseSpriteAtlas"="True"
		}
				
		Cull Off
        Lighting Off
        ZWrite Off
        Fog { Mode Off }
        Blend SrcAlpha OneMinusSrcAlpha								

		 Pass {
         CGPROGRAM
             #pragma vertex vert
             #pragma fragment frag
             #pragma multi_compile DUMMY PIXELSNAP_ON
             #include "UnityCG.cginc"
            
             struct appdata_t
             {
                 float4 vertex   : POSITION;
                 float4 color    : COLOR;
                 float2 texcoord : TEXCOORD0;
             };
  
             struct v2f
             {
                 float4 vertex   : SV_POSITION;
                 fixed4 color    : COLOR;
                 half2 texcoord  : TEXCOORD0;
             };
            
             fixed4 _Color;
  
             v2f vert(appdata_t IN)
             {
                 v2f OUT;
                 OUT.vertex = UnityObjectToClipPos(IN.vertex);
                 OUT.texcoord = IN.texcoord;
                 OUT.color = IN.color * _Color;
                 #ifdef PIXELSNAP_ON
                 OUT.vertex = UnityPixelSnap (OUT.vertex);
                 #endif
  
                 return OUT;
             }
  
             sampler2D _MainTex;
			 sampler2D _PerlinTex;
			 uniform float _Intensity;
			 uniform float _Perlin;
		
  
             fixed4 frag(v2f IN) : COLOR {
                 fixed4 col = tex2D(_MainTex, IN.texcoord);		
				 fixed4 perlinCol = tex2D(_PerlinTex, IN.texcoord * 2.5);

				 fixed3 sepiaCol = fixed3(
					 col.r * 0.393 + col.g * 0.769 + col.b * 0.189,
					 col.r * 0.349 + col.g * 0.686 + col.b * 0.168,
					 col.r * 0.272 + col.g * 0.543 + col.b * 0.131);
				 float sepiaVal = _Intensity * 0.4;
				 float perlinVal = _Perlin * _Intensity;

				 fixed3 lerpedSepiaCol = lerp(col, sepiaCol, sepiaVal);
				 fixed3 darkerLerpedSepia = lerp(col, sepiaCol, min(1.0, _Intensity * 0.6)) + fixed3(0.1, 0.1, 0.1);
				 float stain = sign(max(0, (perlinCol.r + perlinCol.g + perlinCol.b) / 3.0 - perlinVal));			

				 col.rgb = darkerLerpedSepia * (1.0 - stain) + lerpedSepiaCol * (stain);
				 return col;
             }
         ENDCG
         }			
	}
}