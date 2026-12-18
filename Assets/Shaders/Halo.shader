Shader "Cosmic/Halo" {
 Properties { _Mode("Black hole",Float)=0 _Power("Brightness",Float)=1 _Phase("Phase",Float)=0 }
 SubShader{ Tags {"Queue"="Transparent-5" "RenderPipeline"="UniversalPipeline"}
 Pass { Blend SrcAlpha One ZWrite Off Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float _Mode,_Power,_Phase;
 CBUFFER_END
 float _Detail;struct A{float4 p:POSITION;float2 uv:TEXCOORD0;};
 struct V{float4 p:SV_POSITION;float2 xy:TEXCOORD0;};
 V vert(A i){V o;o.p=TransformObjectToHClip(i.p.xyz);o.xy=(i.uv-.5)*5;return o;}
 half4 frag(V i):SV_Target{
 float2 p=i.xy;
 float r=length(p);
 float a=atan2(p.y,p.x);
 float halo=exp(-4.3*max(0,r-.97))*(1-smoothstep(1.7,2.45,r));
 if(_Mode<.5){
 float ray=sin(a*23+sin(8*a+_Phase))+sin(a*45-_Phase)+sin(a*73+_Phase*.5);
 float core=exp(-12*abs(r-1));
 float strand=abs(r-1.08-.085*sin(9*a+_Phase)-.038*cos(23*a-_Phase));
 core+=.44*exp(-51*strand)*(.5+.5*sin(a*18+_Phase));
 return half4(1,.47+.24*core,.07,(_Power*.45*halo*(1+.15*ray)+.3*core)*smoothstep(.9,1,r));
 }
 float rim=exp(-55*abs(r-1.04));
 float bend=length(p*float2(.84,1.0))-(p.y>0?1.17:1.1);
 float lens=exp(-12*abs(bend))*(.68+.32*cos(120*bend+_Phase+2*a));
 float beaming=.7+.3*cos(a+.45);
 float2 source=p*(1-.96/max(.9,r*r));
 float2 grid=source*(_Detail>1.5?17:11);
 float hash=frac(sin(dot(floor(grid),float2(57,127)))*4375.54);
 float star=(1-smoothstep(.015,.085,length(frac(grid)-.5)))*step(.8,hash);
 star*=smoothstep(1.04,1.24,r)*(1-smoothstep(1.9,2.36,r));
 float glow=(_Power+.2)*beaming*(rim+.82*lens+.29*halo);
 return half4(lerp(float3(1,.44+.38*rim,.19+.27*rim),float3(.56,.69,1),star),glow*smoothstep(.98,1.02,r)+star*.8*_Power);
 }
 ENDHLSL
 }}}
