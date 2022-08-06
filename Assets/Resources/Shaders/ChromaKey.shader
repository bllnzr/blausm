// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Custom/ChromaKey" {
    Properties {        
        //_MainTex ("Tint Color (RGB)", 2D) = "white" {}        
        _KeyedColor("KeyedColor", Color) = (0., 0., 0., 1.)
        _Tolerancy("Tolerancy", Range(0, 1.0)) = 0.0
    }
   
    Category {
   
        // We must be transparent, so other objects are drawn before this one.
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Opaque" }
   
   
        SubShader {
       
            // Horizontal blur
            GrabPass {                     
                Tags { "LightMode" = "Always" }
            }
            Pass {
                Tags { "LightMode" = "Always" }
               
                CGPROGRAM
                #pragma vertex vert
                #pragma fragment frag
                #pragma fragmentoption ARB_precision_hint_fastest
                #include "UnityCG.cginc"
               
                struct appdata_t {
                    float4 vertex : POSITION;
                    float2 texcoord: TEXCOORD0;
					float4 color    : COLOR;
                };
               
                struct v2f {
                    float4 vertex : POSITION;
                    float4 uvgrab : TEXCOORD0;
					half2 uv : TEXCOORD1;
					float4 color    : COLOR;
                };
               
                v2f vert (appdata_t v) {
                    v2f o;
                    o.vertex = UnityObjectToClipPos(v.vertex);
                    #if UNITY_UV_STARTS_AT_TOP
                    float scale = -1.0;
                    #else
                    float scale = 1.0;
                    #endif
                    o.uvgrab.xy = (float2(o.vertex.x, o.vertex.y*scale) + o.vertex.w) * 0.5;
                    o.uvgrab.zw = o.vertex.zw;

					o.uv = v.texcoord.xy;
					o.color = v.color;

                    return o;
                }
               
                sampler2D _MainTex;
                sampler2D _GrabTexture;		
				float4 _Color;
				float4 _KeyedColor;
				float _Tolerancy;
               
                half4 frag( v2f i ) : COLOR {
                    #define GRABPIXEL tex2Dproj(_GrabTexture, UNITY_PROJ_COORD(float4(i.uvgrab.x, i.uvgrab.y, i.uvgrab.z, i.uvgrab.w)))
					
					float4 bgPix = GRABPIXEL;		
					fixed4 fgPix = tex2D(_MainTex, i.uv);			

                    float4 tolerancy = float4(_Tolerancy, _Tolerancy, _Tolerancy, 1.0f);
                    float4 smstep = sign(frac(smoothstep(_KeyedColor - tolerancy,_KeyedColor + tolerancy, fgPix)));
                    float val = 1.0f - (smstep.r * smstep.g * smstep.b);                     
 
					return lerp(bgPix, fgPix, val);
                }
                ENDCG
            }
 
            // Vertical blur
            /*
            GrabPass {                         
                Tags { "LightMode" = "Always" }
            }
            Pass {
                Tags { "LightMode" = "Always" }
               
                CGPROGRAM
                #pragma vertex vert
                #pragma fragment frag
                #pragma fragmentoption ARB_precision_hint_fastest
                #include "UnityCG.cginc"
               
                struct appdata_t {
                    float4 vertex : POSITION;
                    float2 texcoord: TEXCOORD0;
					float4 color    : COLOR;
                };
               
                struct v2f {
                    float4 vertex : POSITION;
                    float4 uvgrab : TEXCOORD0;
					half2 uv : TEXCOORD1;
					float4 color    : COLOR;
                };
               
                v2f vert (appdata_t v) {
                    v2f o;
                    o.vertex = UnityObjectToClipPos(v.vertex);
                    #if UNITY_UV_STARTS_AT_TOP
                    float scale = -1.0;
                    #else
                    float scale = 1.0;
                    #endif

                    o.uvgrab.xy = (float2(o.vertex.x, o.vertex.y*scale) + o.vertex.w) * 0.5;
                    o.uvgrab.zw = o.vertex.zw;
					o.uv = v.texcoord.xy;
					o.color = v.color;

                    return o;
                }
               
                sampler2D _GrabTexture;				
                float4 _GrabTexture_TexelSize;
                float _Size;
				float4 _Color;
               
                half4 frag( v2f i ) : COLOR {                   
                    half4 sum = half4(0,0,0,0);
 
                    #define GRABPIXEL(weight,kernely) tex2Dproj( _GrabTexture, UNITY_PROJ_COORD(float4(i.uvgrab.x, i.uvgrab.y + _GrabTexture_TexelSize.y * kernely*_Size, i.uvgrab.z, i.uvgrab.w))) * weight                    
                   
				    float4 thisPix = GRABPIXEL(1.0, 0.0);					

                    sum += GRABPIXEL(0.05, -4.0);
                    sum += GRABPIXEL(0.09, -3.0);
                    sum += GRABPIXEL(0.12, -2.0);
                    sum += GRABPIXEL(0.15, -1.0);
                    sum += thisPix * 0.18f;
                    sum += GRABPIXEL(0.15, +1.0);
                    sum += GRABPIXEL(0.12, +2.0);
                    sum += GRABPIXEL(0.09, +3.0);
                    sum += GRABPIXEL(0.05, +4.0);
                   
                    return lerp(sum, thisPix, 1.0f - (i.color.a));					
                }
                ENDCG
            }            
            */               
        }
    }
}
 