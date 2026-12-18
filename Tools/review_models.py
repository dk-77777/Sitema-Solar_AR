"""Run with Blender --background --factory-startup --python Tools/review_models.py."""
import bpy,json
from pathlib import Path
base=Path(__file__).resolve().parents[1]
target=base/'Assets/Models'
docs=base/'Documentation/Modeling'
bpy.ops.wm.read_factory_settings(use_empty=True)
report={}
def review(obj):
    m=obj.data
    if any(len(f.vertices)>4 for f in m.polygons):
        import bmesh
        bm=bmesh.new()
        bm.from_mesh(m)
        bmesh.ops.triangulate(bm,faces=list(bm.faces))
        bm.to_mesh(m)
        bm.free()
        m.update()
    m.calc_loop_triangles()
    if m.uv_layers: m.calc_tangents()
    return dict(triangles=len(m.loop_triangles), dimensions=list(obj.dimensions),
                uv=len(m.uv_layers), pivot=list(obj.location), normals=min(v.normal.length for v in m.vertices))
for f in sorted(target.glob('Primitive_*.fbx')):
    bpy.ops.import_scene.fbx(filepath=str(f),use_anim=False)
    report[f.stem]=[review(o) for o in bpy.context.selected_objects if o.type=='MESH']
bpy.ops.wm.read_factory_settings(use_empty=True)
for name,n in [('PlanetNear',64),('PlanetFar',24),('Rock',0)]:
    bpy.ops.object.select_all(action='DESELECT')
    if n:
        bpy.ops.mesh.primitive_uv_sphere_add(segments=n,ring_count=n//2,radius=.5)
        bpy.ops.object.shade_smooth()
    else:
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1,radius=.5)
        for v in bpy.context.object.data.vertices:v.co*=.8+.25*((v.index*7)%11)/10
    obj=bpy.context.object
    obj.name=obj.data.name=name
    report[name]=[review(obj)]
    if n:
        mesh=obj.data
        uv=mesh.uv_layers.active.data
        for face in mesh.polygons:
            u=[uv[k].uv.x for k in face.loop_indices]
            assert max(u)-min(u)<.1
        assert all(v.co.dot(v.normal)>.48 for v in mesh.vertices)
    bpy.ops.export_scene.fbx(filepath=str(target/(name+'.fbx')),use_selection=True,axis_forward='-Z',axis_up='Y',bake_space_transform=True,use_tspace=True,bake_anim=False)
    obj.location.x=len(report)-8
(docs/'mesh-audit.json').write_text(json.dumps(report,indent=2))
bpy.ops.wm.save_as_mainfile(filepath=str(docs/'Cosmic.blend'))
