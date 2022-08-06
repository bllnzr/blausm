// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Custom/SineWave" {
	Properties {
		_MainTex ("", 2D) = "white" {}
		
		_Intensity ("Intensity", Float) = 1
	}
	 
	SubShader {
	 
		ZTest Always Cull Off ZWrite Off Fog { Mode Off } //Rendering settings
	 
	 	Pass{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			//we include "UnityCG.cginc" to use the appdata_img struct
			
			float _Intensity;			

			struct v2f 
			{
				float4 pos : POSITION;
				half2 uv : TEXCOORD0;
			};
	   
			//Our Vertex Shader
			v2f vert (appdata_img v)
			{
				v2f o;
				o.pos = UnityObjectToClipPos (v.vertex);
				o.uv = v.texcoord.xy;

				//o.uv = MultiplyUV (UNITY_MATRIX_TEXTURE0, v.texcoord.xy);
				//if (_ProjectionParams.x < 0)
				//	o.uv.y = 1 - o.uv.y;
					
				return o;
			}

			sampler2D _MainTex; //Reference in Pass is necessary to let us use this variable in shaders	

			//Our Fragment Shader
			fixed4 frag (v2f i) : COLOR {
				float2 uv = i.uv;
				//float2 uv = (mul((float3x3)UNITY_MATRIX_V, i.uv));
								
				float time = _Time * (-20.0f);				
				float2 center = float2(
					0.5f + sin(time) * 0.4f * _Intensity, 
					0.5f + cos(time) * 0.2f * _Intensity);

				float x = uv.x - center.x;
				float y = uv.y - center.y;
								
				float q = atan2(y, x) + sin(time) * (max(0.4f, _Intensity) - 0.4f) * 0.2f;
				float r = sqrt(pow(x, 2) + pow(y, 2));

				r = r + sin(r * 30 + time) * 0.015f * _Intensity;

				return tex2D(
					_MainTex, 
					float2(
						r * cos(q) + center.x, 
						r * sin(q) + center.y));
			}
			ENDCG
		}
	}
	
	FallBack "Diffuse"
}
