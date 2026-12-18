Shader "Cosmic/Ghost" {
 SubShader {Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent"} Pass {
 Blend SrcAlpha OneMinusSrcAlpha ZWrite Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V {float4 p:SV_POSITION; float3 n:TEXCOORD0;float3 w:TEXCOORD1; float3 local:TEXCOORD2;};
 V vert(float4 pos:POSITION,float3 n:NORMAL){V o;o.local=pos.xyz;o.p=TransformObjectToHClip(pos.xyz);o.n=TransformObjectToWorldNormal(n);o.w=TransformObjectToWorld(pos.xyz);return o;}
 half4 frag(V i):SV_Target{
 float rim=pow(1-saturate(dot(normalize(i.n),normalize(_WorldSpaceCameraPos-i.w))),2);
 float lat=abs(frac(i.local.y*7+.5)-.5);
 float meridian=abs(frac(atan2(i.local.x,i.local.z)*1.91+.5)-.5);
 float grid=1-smoothstep(.005,.024,min(lat,meridian));
 return half4(lerp(float3(.045,.16,.21),float3(.55,.98,.87),saturate(rim*2+grid)),.14+rim*.52+grid*.25);}
 ENDHLSL
 }}}
