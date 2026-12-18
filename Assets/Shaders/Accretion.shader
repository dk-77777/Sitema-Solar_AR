Shader "Cosmic/Accretion" {
 Properties {_SimTime("Simulation time",Float)=0 _Glow("Glow",Float)=1}
 SubShader {Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent"} Pass {Blend SrcAlpha One ZWrite Off Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial) float _SimTime;float _Glow; CBUFFER_END
 struct A{float4 p:POSITION;float2 uv:TEXCOORD0;};struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;};V vert(A i){V o;o.p=TransformObjectToHClip(i.p.xyz);o.uv=i.uv;return o;}
 half4 frag(V i):SV_Target{float r=i.uv.y;float twist=i.uv.x*6.28318-r*9+_SimTime;float shear=_SimTime*(1.8/(.48+r)-1.25);twist+=shear;float waves=sin(7*twist+12*r)+.48*cos(13*twist+32*r-_SimTime);
 float filaments=sin(320*r+4*sin(twist*5)+twist*8);float bands=.65+.07*filaments+.18*sin(r*128+waves*2)+.12*sin(240*r+twist*5+waves)+.08*waves;float hot=pow(saturate(1-r),.65);float3 c=lerp(float3(.58,.12,.17),float3(1,.65,.15),hot);c=lerp(c,float3(1,.95,.8),pow(hot,8));float beaming=.75+.33*cos(i.uv.x*6.28318+.48)+.07*cos(twist);float edge=smoothstep(0,.05,r)*(1-smoothstep(.8,1,r));return half4(c*(.39+_Glow)*bands*beaming,edge*.85);}
 ENDHLSL
 }}}
