Shader "Cosmic/Rings" {
 Properties {_MainTex("Ring alpha",2D)="white"{} _Tint("Color",Color)=(0.8,0.7,0.5,0.8)}
 SubShader {Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent"} Pass {Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);CBUFFER_START(UnityPerMaterial) float4 _Tint; CBUFFER_END
 float4 _CosmicSun;struct A{float4 p:POSITION;float2 uv:TEXCOORD0;};struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float3 pos:TEXCOORD1;};V vert(A i){V o;o.p=TransformObjectToHClip(i.p.xyz);o.uv=i.uv;o.pos=i.p.xyz;return o;}
 half4 frag(V i):SV_Target{half4 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,float2(i.uv.y,0.5));float3 w=TransformObjectToWorld(i.pos);
 float3 dir=TransformWorldToObjectDir(abs(w.x)>900?normalize(float3(-.8,.55,-.8)):normalize(_CosmicSun.xyz-w));
 float t=max(0,dot(-i.pos,dir));
 c.rgb*=.28+.72*smoothstep(.46,.52,length(i.pos+t*dir));c.rgb=lerp(c.rgb,sqrt(saturate(c.rgb)),.85);c.a=saturate(c.a*1.48);float r=i.uv.y;
 float split=1-.74*(1-smoothstep(.002,.014,abs(r-.71)));
 float fine=.95+.05*sin(379*r+sin(52*r));
 c.rgb*=fine;
 c.a*=split*(.96+.04*sin(190*r));
 return c*float4(1,.92,.8,.96);}
 ENDHLSL
 }}}
