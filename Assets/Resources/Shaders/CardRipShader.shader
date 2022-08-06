Shader "Sprites/CardRipShader" {
	Properties {
		_MainTex ("Color (RGB) Alpha (A)", 2D) = "white"		
		_Line ("ClipLine", Vector) = (1, 1, 0, 0)
		_ClipDir("ClipDirection", Float) = 1.0
	}

	SubShader {
		Tags { "Queue"="Transparent" "RenderType" = "Opaque" }
				
		CGPROGRAM
		#pragma surface surf Lambert alpha							

		sampler2D _MainTex;

		struct Input {
			float2 uv_MainTex;				
		};			

		half4 _Line;

		float _ClipDir;

		void surf (Input IN, inout SurfaceOutput o) {
			clip(_ClipDir * ((_Line.x * IN.uv_MainTex.x + _Line.y) - IN.uv_MainTex.y));
							
			fixed4 col = tex2D(_MainTex, IN.uv_MainTex);			
			o.Albedo = col;
			o.Alpha = col.a;				
		}
		ENDCG		
	}
}
