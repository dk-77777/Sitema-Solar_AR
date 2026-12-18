Shader "Cosmic/Footprint" {
 Properties { _Cast("Light projection",Vector)=(0,0,0,0) _Axis("Ring normal",Vector)=(0,0,1,0)  _Visibility("Visibility",Float)=1 _Grip("Handle",Vector)=(0,0,0,0)  _Strength("Opacity",Float)=.35 _Falloff("Falloff",Float)=5 _Progress("Hold",Float)=0 _Ring("Rings",Float)=0  _Mode("Preview",Float)=0 _Tint("Color",Color)=(1,1,1,1) }
 SubShader {Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-20"} Pass {Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial) float4 _Tint,_Grip,_Cast,_Axis;float _Visibility,_Mode,_Strength,_Falloff,_Progress,_Ring; CBUFFER_END
 struct V{float4 p:SV_POSITION;float2 xy:TEXCOORD0;};
 V vert(float4 p:POSITION){V o;o.p=TransformObjectToHClip(p.xyz);o.xy=p.xy*2.16;return o;}
 half4 frag(V i):SV_Target{
    float r=length(i.xy);
    if(_Mode<.5){
        float2 q=i.xy-_Cast.xy;float baseAlpha=_Strength*(.32*exp(-10*r*r)+.68*exp(-_Falloff*dot(q,q)))*(1-smoothstep(.85,1.07,r));
        float ringR=sqrt(dot(q,q)+dot(q,_Axis.xy)*dot(q,_Axis.xy)/max(.12,_Axis.z*_Axis.z));float rings=_Ring*.17*exp(-65*(ringR-.68)*(ringR-.68));
        float2 facing=_Grip.xy/max(.0001,length(_Grip.xy));
        float outward=dot(i.xy,facing);
        float across=dot(i.xy,float2(-facing.y,facing.x));
        float radius=length(_Grip.xy);
        float d=length(float2(max(0,abs(across)-.11),outward-radius+.32*across*across));
        float arc=step(.001,_Progress)*step(atan2(across,-outward)*.159155+.5,_Progress);
        float hold=arc*(1-smoothstep(.004,.015,abs(r-radius)));
        float capsule=1-smoothstep(.011,.021,d);
        float outline=1-smoothstep(.027,.039,d);
        float gold=max(hold,capsule);
        float alpha=saturate(baseAlpha+rings+_Visibility*(.54*outline+.85*gold));
        return half4(lerp(float3(.022,.03,.05),float3(1,.8,.53),gold*_Visibility),alpha);
    }
    float a=atan2(i.xy.y,i.xy.x);
    float w=clamp(fwidth(r),.002,.035);
    float band=1-smoothstep(.006,.009+w,abs(r-1));
    float edge=1-smoothstep(.018,.024+w,abs(r-1));
    float ticks=step(.987,cos(32*a))*smoothstep(.92,.938,r)*(1-smoothstep(.99,1,r));
    float arc=step(.86,cos(4*a))*(1-smoothstep(.012,.012+w,abs(r-.976)));
    float center=(1-smoothstep(.028,.036+w,r))+(1-smoothstep(.004,.006+w,abs(r-.108)));
    float mark=saturate(band*.72+ticks*.68+arc+center);
    return half4(lerp(float3(.025,.055,.09),_Tint.rgb,mark),saturate(.17*(1-smoothstep(.99,1.04,r))+edge*.65+mark));
 }
 ENDHLSL
 }}}
