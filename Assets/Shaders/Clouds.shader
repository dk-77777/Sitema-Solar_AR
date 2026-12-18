Shader "Cosmic/Clouds" {Properties{_MainTex("Clouds",2D)="white"{}} SubShader{Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"} Pass{Blend SrcAlpha OneMinusSrcAlpha ZWrite Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
 float4 _CosmicSun;
 struct A{float4 p:POSITION;float2 uv:TEXCOORD0;float3 n:NORMAL;};struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float d:TEXCOORD1;};V vert(A a){V o;o.p=TransformObjectToHClip(a.p.xyz);o.uv=a.uv;o.d=dot(TransformObjectToWorldNormal(a.n),normalize(_CosmicSun.xyz-TransformObjectToWorld(a.p.xyz)));return o;}half4 frag(V i):SV_Target{half c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).r;float l=saturate(.19+sqrt(saturate(i.d)));float shade=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv+float2(.0017,-.001)).r;return half4(l*.99,l,l*1.04,saturate(c*.91+.04*shade)*smoothstep(-.25,.21,i.d));}
 ENDHLSL
 }}}
