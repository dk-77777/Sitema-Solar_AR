Shader "Cosmic/Planet" {
 Properties { _Kind("Surface",Float)=0  _Earth("Oceans",Float)=0  _Saturn("Saturn",Float)=0  _MainTex("Day",2D)="white"{} _Night("Night",2D)="black"{} _Tint("Tint",Color)=(1,1,1,1) _Emission("Emission",Float)=0 }
 SubShader { Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"} Pass {
 HLSLPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex); TEXTURE2D(_Night); SAMPLER(sampler_Night);
 CBUFFER_START(UnityPerMaterial) float4 _Tint; float _Emission,_Saturn,_Earth,_Kind; CBUFFER_END
 float4 _RoomLight;float4 _MainTex_TexelSize;float4 _CosmicSun;float4 _CosmicMoon;float4 _CosmicEarth;float _CosmicTime,_Burst,_Detail;
 struct A {float4 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;};
 struct V {float4 p:SV_POSITION;float3 n:TEXCOORD0;float3 w:TEXCOORD1;float2 uv:TEXCOORD2;};
 V vert(A a){V o;
 if(_Kind>.5&&_Kind<2.5&&_Detail>.5){
    float3 albedo=SAMPLE_TEXTURE2D_LOD(_MainTex,sampler_MainTex,a.uv,3).rgb;
    float relief=clamp(dot(albedo,float3(.28,.58,.14))-.44,-.3,.3);
    a.p.xyz+=normalize(a.n)*relief*(_Kind==2?.005:.008);
 }o.w=TransformObjectToWorld(a.p.xyz);o.p=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(a.n);o.uv=a.uv;return o;}
 float occultation(float3 p,float3 light,float4 body){if(body.w<=0)return 1;float t=dot(body.xyz-p,light);float distanceToRay=length(body.xyz-p-light*t);return t>body.w*.2&&t<length(_CosmicSun.xyz-p)?smoothstep(body.w*.8,body.w,distanceToRay):1;}
 float4 lattice(float4 x,float4 y){
    // Compute from integer coordinates so adjacent cells share exactly the same corners.
    float4 a=frac(x*.1031);
    float4 b=frac(y*.11369);
    float4 c=frac((x+y)*.13787);
    float4 m=a*(b+31.32)+b*(c+31.32)+c*(a+31.32);
    return frac((a+b+2*m)*(c+m));
 }
 float grain(float2 p,float repeatX) {
 float2 f=frac(p);f=f*f*(3-2*f);
 float2 b=floor(p);
 float4 x=b.x+float4(0,1,0,1);
 x-=floor(x/repeatX)*repeatX;
 float4 h=lattice(x,b.y+float4(0,0,1,1));
 return lerp(lerp(h.x,h.y,f.x),lerp(h.z,h.w,f.x),f.y);
 }
 half4 frag(V i):SV_Target {float3 light=abs(i.w.x)>900?normalize(float3(-.8,.55,-.8)):normalize(_CosmicSun.xyz-i.w);float d=dot(normalize(i.n),light);float shadow=abs(i.w.x)>900?1:occultation(i.w,light,_CosmicMoon)*occultation(i.w,light,_CosmicEarth);float2 uv=i.uv+float2(_Emission>0?_CosmicTime*.002:0,0);
 if(_Kind>2.5){
    float k=_Kind==3?54:125;
    float band=sin(uv.y*k+.45*sin(uv.y*37));
    uv.x+=.0024*band*sin(_CosmicTime*.19+uv.y*12);
    uv.y+=.0007*sin(uv.x*37.699+band+_CosmicTime*.12);
 }
 float3 day=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv).rgb*_Tint.rgb;float3 night=SAMPLE_TEXTURE2D(_Night,sampler_Night,i.uv).rgb;
 if(_Kind>0&&_Kind<2.5&&_Detail>.5){
    // Restrained luminance-derived relief for the rocky bodies.
    float2 texel=_MainTex_TexelSize.xy;
    float3 lum=float3(.24,.64,.12);
    float dx=dot(lum,SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv+float2(texel.x,0)).rgb-day);
    float dy=dot(lum,SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv+float2(0,texel.y)).rgb-day);
    float3 east=cross(TransformObjectToWorldDir(float3(0,1,0)),normalize(i.n));
    float3 north=cross(i.n,east);
    float strength=_Kind==2?.63:.94;
    d=dot(normalize(i.n-strength*(east*dx+north*dy)),light);
 }
 if(_Kind>=3&&_Detail>.5){
    float ripple=grain(float2(uv.x*22+_CosmicTime*.03,uv.y*106),22);
    float f=sin(uv.y*198+2.4*ripple+.55*sin(uv.x*18.85)+1.25*sin(uv.y*72));
    if(_Kind==3){
        float cover=grain(float2(uv.x*17-_CosmicTime*.06,uv.y*47)+ripple*.47,17);
        day*=.945+.11*cover;
    }else if(_Kind==4){
        day*=.96+.08*ripple+.018*f;
    }else{
        float storm=smoothstep(.65,.96,grain(float2(uv.x*19+_CosmicTime*.042,uv.y*53)+ripple*.23,19));
        day=day*(.978+.04*ripple+(_Kind==5?.009:.015)*f)+float3(.055,.08,.11)*storm*(_Kind==5?.24:.85);
    }
 }
 if(_Saturn>.5){
 float3 p=TransformWorldToObject(i.w), l=TransformWorldToObjectDir(light);
 float3 normal=float3(0,1,0);
 float t=-dot(p,normal)/(dot(l,normal)+.00001);
 float r=length(p+t*l);
 if(t>0)shadow*=1-.57*smoothstep(.65,.7,r)*(1-smoothstep(1.11,1.15,r));
 }
 if(_Emission>1&&_Detail>.5){
 float g=grain(i.uv*float2(120,60)+_CosmicTime*.5,120);
 if(_Detail>1.5)g=.6*g+.4*grain(i.uv*float2(300,150)-_CosmicTime,300);
 float flow=grain(uv*float2(17,9)+_CosmicTime*.06,17);float filament=grain(uv*float2(58,29)+g*.65+flow*.85-_CosmicTime*.19,58);
 day*=.60+.39*g+.32*filament+.12*smoothstep(.55,.83,flow);
 }
 if(_Emission>0){
    float facing=saturate(dot(normalize(i.n),normalize(_WorldSpaceCameraPos-i.w)));
    float3 radiance=day*float3(1.12,.94,.85)*_Emission*(.76+.24*facing);
    return half4(radiance,1);
 }
 float3 n=normalize(i.n);
 float3 view=normalize(_WorldSpaceCameraPos-i.w);
 float rim=pow(1-saturate(dot(n,view)),3);
 float sunlit=pow(saturate((d+.065)*.945),.58);
 float3 lightColor=lerp(float3(.92,.96,1),float3(1.1,1.06,1.03),sunlit);
 float3 color=day*(.19+sunlit*shadow*(1.02+_Burst))*lightColor;
 color+=float3(.36,.49,.67)*rim*(.15+.32*sunlit)*saturate(dot(day,float3(1,1,1))*4);
 if(_Earth>.5){
    float ocean=smoothstep(.045,.17,day.b-day.r);
    float glint=pow(saturate(dot(normalize(view+light),n)),52);
    color+=float3(1,.90,.74)*glint*ocean*.34*shadow;
    color+=night*float3(1.25,1.03,.74)*smoothstep(.02,.28,-d);
    color+=float3(.13,.30,.55)*rim*(.32+.64*sunlit);
 }
 color*=lerp(float3(1,1,1),clamp(_RoomLight.rgb,.68,1.14),.66);
 return half4(color,1);}
 ENDHLSL
 } } }
