Shader "Cosmic/Atmosphere" {
 Properties {_Tint("Color",Color)=(0.2,0.55,1,0.5)}
 SubShader {Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent"} Pass {Blend SrcAlpha One ZWrite Off Cull Back
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial) float4 _Tint; CBUFFER_END
 float4 _CosmicSun;
 struct A{float4 p:POSITION;float3 n:NORMAL;};struct V{float4 p:SV_POSITION;float3 n:TEXCOORD0;float3 w:TEXCOORD1;};
 V vert(A i){V o;o.w=TransformObjectToWorld(i.p.xyz);o.p=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(i.n);return o;}
 half4 frag(V i):SV_Target{float v=saturate(dot(normalize(i.n),normalize(_WorldSpaceCameraPos-i.w)));float f=smoothstep(0,.23,v)*(1-smoothstep(.23,.52,v))*(.45+saturate(dot(normalize(i.n),normalize(_CosmicSun.xyz-i.w))+.42));return half4(_Tint.rgb,f*_Tint.a);}
 ENDHLSL
 }}}
