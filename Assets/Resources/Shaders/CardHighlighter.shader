 Shader "Sprites/CardHighlighter" {
	Properties {
		_Color ("Color", Color) = (1,1,1,1)
		_MainTex ("Color (RGB) Alpha (A)", 2D) = "white"		
		_Line ("ClipLine", Vector) = (1, 1, 0, 0)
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

		half4 _Line;

		fixed4 _Color;

		void surf (Input IN, inout SurfaceOutput o) {			
			float tan = sin(_Line.z + 1.570796) / (cos(_Line.z + 1.570796) + 0.0001f);
			float x = IN.uv_MainTex.x + _Line.x;
			float y = IN.uv_MainTex.y + _Line.y;

			float clip = ((tan * x) - y) * sign(_Line.z) + sin((IN.uv_MainTex.y) * 3.14f) * 0.4f;
			
			float highlightVal = 1.0 - sign(max(0, clip)) * 0.9;

			fixed4 col = tex2D(_MainTex, IN.uv_MainTex);			
			o.Albedo = col;//lerp(col, IN.color, highlightVal);
			o.Alpha = col.a;// * highlightVal;//smoothstep(0.4f, 0.6f, col.a);//1.0f;//col.a;				
		}
		ENDCG		
	}
}
