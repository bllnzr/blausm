Shader "Sprites/SolidColorCutout" {
	Properties {
		_Color ("Color", Color) = (1,1,1,1)
		_MainTex ("Color (RGB) Alpha (A)", 2D) = "white"		
	}

	SubShader {
		Tags { "Queue"="Transparent" "RenderType" = "Opaque" }
				
		CGPROGRAM
		#pragma surface surf Lambert alpha							

		sampler2D _MainTex;

		struct Input {
			float2 uv_MainTex;
			float4 color : COLOR;
		};			
		
		fixed4 _Color;

		void surf (Input IN, inout SurfaceOutput o) {										
			fixed4 col = tex2D(_MainTex, IN.uv_MainTex);		
			o.Albedo = _Color;
			o.Alpha = col.a * _Color.a * IN.color.a;
		}
		ENDCG		
	}
}