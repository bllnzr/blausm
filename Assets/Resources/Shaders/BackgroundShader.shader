// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Custom/BackgroundShader" {
	Properties {
		_MainTex ("", 2D) = "white" {}						
	}
	 
	SubShader {
	 
		ZTest Always Cull Off ZWrite Off Fog { Mode Off } //Rendering settings
	 
	 	Pass{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			//#include "UnityCG.cginc"
			//we include "UnityCG.cginc" to use the appdata_img struct			

			#define PI 3.14

			struct appdata_t {
				float4 vertex   : POSITION;
				float2 texcoord : TEXCOORD0;
				float4 color    : COLOR;
            };

			struct v2f {
				float4 pos   : POSITION;
				half2 uv	 : TEXCOORD0;
				float4 color : COLOR;
			};
	   			
			v2f vert (appdata_t v) {
				v2f o;
				o.pos = UnityObjectToClipPos (v.vertex);
				o.uv = v.texcoord.xy;
				o.color = v.color;

				return o;
			}

			sampler2D _MainTex;

			float hash1_2(in float2 x) {
 				return frac(sin(dot(x, float2(52.127f, 61.2871f))) * 521.582f);
			}

			float2 hash2_2(in float2 x) {
				matrix <float, 2, 2> mat = {
					20.52f, 24.1994f, 
					70.291f, 80.171f};
				return frac(sin(mul(x, mat)) * 492.194f);
			}

			float2 noise2_2(float2 uv) {				
				float2 f = smoothstep(0.0f, 1.0f, frac(uv));
    
 				float2 uv00 = floor(uv);
				float2 uv01 = uv00 + float2(0.0f, 1.0f);
				float2 uv10 = uv00 + float2(1.0f, 0.0f);
				float2 uv11 = uv00 + 1.0f;
				float2 v00 = hash2_2(uv00);
				float2 v01 = hash2_2(uv01);
				float2 v10 = hash2_2(uv10);
				float2 v11 = hash2_2(uv11);
    
				float2 v0 = lerp(v00, v01, f.y);
				float2 v1 = lerp(v10, v11, f.y);
				float2 v = lerp(v0, v1, f.x);
    
				return v;
			}

			//Simple interpolated noise
			float noise1_2(float2 uv) {
				float2 f = frac(uv);				
    
 				float2 uv00 = floor(uv);
				float2 uv01 = uv00 + float2(0,1);
				float2 uv10 = uv00 + float2(1,0);
				float2 uv11 = uv00 + 1.0;
    
				float v00 = hash1_2(uv00);
				float v01 = hash1_2(uv01);
				float v10 = hash1_2(uv10);
				float v11 = hash1_2(uv11);
    
				float v0 = lerp(v00, v01, f.y);
				float v1 = lerp(v10, v11, f.y);
				float v = lerp(v0, v1, f.x);
    
				return v;
			}

			float layeredNoise1_2(float2 movDir, float2 uv, float sizeMod, float alphaMod, int layers, float animation) { 				
				float movSpeed = 1.0f;

				float noise = 0.0;
				float alpha = 1.0;
				float size = 1.0;
				float2 offset;				

				for (int i = 0; i < layers; i++) {
					offset += hash2_2(float2(alpha, size)) * 10.0f;
        
					//Adding noise with movement
     				noise += noise1_2(uv * size + _Time * 0.3f * animation * 8.0 * movDir * movSpeed + offset) * alpha;
					alpha *= alphaMod;
					size *= sizeMod;
				}
    
				noise *= (1.0 - alphaMod)/(1.0 - pow(alphaMod, float(layers)));
				return noise;
			}

			float2 rotate(float2 v, float a) {
				float s = sin(a);
				float c = cos(a);
				
				matrix<float, 2, 2> m = {c, -s, s, c};

				return mul(m, v);
			}

			float circle(float2 pos, float radius, float angle) {
				pos -= float2(0.5f, 0.5f);
				pos = rotate(pos, angle);
				pos += float2(0.5f, 0.5f);

				float aliasing = 0.00118f;
				float2 alignedPos = pos - float2(0.5f, 0.5f);				

				float2 dist = alignedPos;

				dist.y -= sign(alignedPos.y) * 0.2f;

				float2 circle = 1.0f - smoothstep(
					radius - aliasing,
					radius,
					dot(dist, dist) 
				);								

				float2 squareDim = float2(0.314f, 0.6f);
				float boxAliasing = 0.01f;
				squareDim = float2(0.5f, 0.5f) - squareDim * 0.5f;
				float2 square = 
					smoothstep(
						squareDim,
						squareDim + boxAliasing,
						pos) * 
					smoothstep(
						squareDim,
						squareDim + boxAliasing,
						1.0f - pos);
				float squareOut = square.x * square.y;

				float cutout = 0.28f;
				float edge = step(pos.y, cutout) + step(1.0f - pos.y, cutout);

				return squareOut * (1.0f - edge) + circle * edge;
			}

			float rand(float x) {
				return frac(sin(x) * (100000.0f));
			}

			float vertNoise(float pos) {
				float i = floor(pos);
				float f = frac(pos);

				return lerp(rand(i), rand(i + 1.0f), smoothstep(0.f, 1.f, f));
			}

			//Our Fragment Shader
			fixed4 frag (v2f i) : COLOR {										

				float4 colorBG = i.color;
				float4 colorEdge = lerp(colorBG, float4(0.0f, 0.0f, 0.0f, 1.0f), 0.4f);
				float4 colorBGShade = lerp(colorBG, float4(0.0f, 0.0f, 0.0f, 1.0f), 0.05f);

				
				//TODO: normalize UV
				float2 uvv = float2(i.uv.x * 5.0f, i.uv.y * 10.0f);				
				float2 uv = i.uv;
				uv = rotate(uv, -3.14f * 0.05f);

				float4 smoke = layeredNoise1_2(float2(-0.3f, 1.0f), uvv, 1.5f, 1.2f, 6, 0.1f);
				smoke = pow(smoke, 1.3f);				

				float2 patchesUUV = float2(i.uv.x * 3.0f, i.uv.y * 6.0f);
				float4 bigPatches = layeredNoise1_2(float2(1.3f, 0.0f), patchesUUV, 1.0f, 1.1f, 2, 0.2f);
				bigPatches = pow(bigPatches, 1.3f);				

				float gt = (smoothstep(0.7f, 1.0f, uv.y - 0.0f)) * smoke * 15.0f;
				gt = smoothstep(0.4f, 0.41f, gt);

				float bt = (1.0f - smoothstep(0.2f, 0.5f, uv.y + 0.39f)) * smoke * 15.0f;				
				bt = smoothstep(0.4f, 0.41f, bt);
				
				float4 color = lerp(i.color, colorBGShade, smoothstep(0.370f, 0.38f, bigPatches.r));

				return lerp(color, colorEdge, gt + bt);
												

				/*
				float2 scaledUV = i.uv * 30.0f;
				float2 modUV = floor(scaledUV);

				float dY = atan2(vertNoise(scaledUV.y + 0.1f) - vertNoise(scaledUV.y), 0.1f);
				scaledUV.x += vertNoise(scaledUV.y) * 3.0f;			


				float2 noisedID = floor(scaledUV);				
				float2 div = frac(scaledUV);

				//div.x += vertNoise(modUV.y * 0.5f) * 1.0f - 1.0f;


				float col = circle(div, 0.01f, -PI * 2.0f * dY);
				col *= step(8, noisedID.x) - step(9, noisedID.x);

				return colorBG + 
					colorEdge * col;
					*/
			}
			ENDCG
		}
	}
	
	FallBack "Diffuse"
}
