Shader "Cosmic/Space" {
 SubShader {Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Background"} Pass {ZWrite Off Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;};
 V vert(float4 p:POSITION){V o;o.p=float4(p.xy*2,UNITY_RAW_FAR_CLIP_VALUE,1);o.uv=p.xy;return o;}
 float hash(float2 p){float3 v=frac(float3(p.xyx)*float3(.1031,.103,.0973));v+=dot(v,v.yzx+33.33);return frac((v.x+v.y)*v.z);}
 float stars(float2 uv,float scale,float fill){
    float2 p=uv*scale;
    float2 cell=floor(p);
    float r=hash(cell);
    float2 d=frac(p)-.18-.64*float2(hash(cell+2),hash(cell-5));
    float size=scale/_ScreenParams.y;
    return step(fill,r)*(.28+.72*hash(cell+8))*(1-smoothstep(0,size*1.65,length(d)));
 }
 half4 frag(V i):SV_Target{
    float2 uv=i.uv*float2(_ScreenParams.x/_ScreenParams.y,1);
    float halo=exp(-length(uv+float2(.11,-.06))*6);
    float3 sky=float3(.014,.022,.052)+halo*float3(.044,.146,.246);
    float s=stars(uv,105,.908)*.46+stars(uv+11,38,.9)*.84;
    return half4(sky+s*float3(.85,.92,1),1);
 }
 ENDHLSL
 }}}
