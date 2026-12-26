"""Original waterfront kit. Blender 5.2 background script. Args after --: blend path, mesh library path."""
import bpy, bmesh, math, sys, os
import numpy as np
sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(__file__))
from dock_export import export
from dock_surfaces import (surfaces, tiles, concrete, block, brick, olive, siding,
                           iron, tar, timber, zinc, putty)
from mathutils import Vector, Matrix
from collections import defaultdict

blend_path, library = sys.argv[sys.argv.index("--")+1:]
bpy.ops.wm.read_factory_settings(use_empty=True)
ink, steel, hull, trim = 0x172432, 0x394856, 0x254854, 0x8da7a9
red, rust, gold, cream, white = 0x954a38, 0x8b3a28, 0xbfa254, 0xc8c5b8, 0xd5cfc2
glass, teal, sky, lamp = 0x24303b, 0x33716e, 0x506375, 0xe5ddbb
parts = {}
materials = {}
def start(name):
    global shapes
    shapes = parts[name] = defaultdict(lambda: ([], []))

def solid(color, vertices, faces):
    v, f = shapes[color]
    base = len(v)
    v.extend(vertices)
    f.extend(tuple(base+i for i in face) for face in faces)

def loft(color, rings):
    n = len(rings[0])
    last = (len(rings)-1)*n
    faces = [tuple(reversed(range(n))), tuple(last+i for i in range(n))]
    for j in range(0, last, n):
        for i in range(n):
            a, b = j+i, j+(i+1)%n
            faces.append((a, b, b+n, a+n))
    solid(color, [v for r in rings for v in r], faces)

def box(c, x,y,z, w,d,h, angle=0):
    rot = Matrix.Rotation(angle,3,'Y')
    loft(c, [[Vector((x,y,z))+rot@Vector((a*w/2,b*d/2,t*h/2))
              for a,b in ((-1,-1),(1,-1),(1,1),(-1,1))] for t in (-1,1)])

def bar(c, p1, p2, r, n=8, r2=None):
    v = Vector(p2)-Vector(p1)
    m = v.to_track_quat('Z','Y').to_matrix()
    loft(c, [[Vector(p)+m@Vector((radius*math.cos(i*math.tau/n),radius*math.sin(i*math.tau/n),0))
              for i in range(n)] for p,radius in ((p1,r),(p2,r2 or r))])

def rail(p, q, count):
    a,b = Vector(p),Vector(q)
    for i in range(count+1):
        foot = a.lerp(b,i/count)
        bar(white,foot,foot+Vector((0,0,.68)),.035,6)
    for h in (.33,.68):
        up = Vector((0,0,h))
        bar(cream,a+up,b+up,.036,6)

def boat(level, length, beam):
    start("boat"+str(level))
    w=beam/2
    aft=-length/2
    bow=length/2
    # Flared hull with a flat transom, knuckle, rubbing strake and raised forecastle.
    def section(height, width, stretch):
        outline=[(-.83,aft),(.83,aft),(1,aft+.85),(1,bow-1.15),(.88,bow+.35),
                 (.5,bow+1.92),(.08,bow+2.85),(-.08,bow+2.85),(-.5,bow+1.92),
                 (-.88,bow+.35),(-1,bow-1.15),(-1,aft+.85)]
        return [(x*width,y*stretch,height) for x,y in outline]
    for color,z0,z1,w0,w1,s0,s1 in [
            (rust,-1,.45,w-.81,w-.23,.91,.96),(red,.45,.64,w-.23,w-.18,.96,.97),
            (hull,.64,1.85,w-.18,w,.97,1),(ink,1.85,2.05,w+.09,w+.09,1,1),
            (cream,2.05,2.18,w,w,1,1),(steel,2.18,2.27,w,w,1,1)]:
        loft(color,[section(z0,w0,s0),section(z1,w1,s1)])
    for s in (-1,1):
        rail((s*(w-.18),aft+1,2.27),(s*(w-.18),bow-1.3,2.27),int(length/2))
        rail((s*(w-.18),bow-1.3,2.27),(s*(w*.81),bow+.4,2.27),2)
        rail((s*(w*.81),bow+.4,2.27),(0,bow+2.72,2.27),3)
        for i in range(4):
            y=aft+2+i*(length-4)/3
            bar(ink,(s*(w-.04),y,1.25),(s*(w+.22),y,1.25),.45,14)
            bar(steel,(s*(w+.21),y,1.25),(s*(w+.24),y,1.25),.22,14)
        for y in (aft+1.6,bow-1.25):
            bar(ink,(s*(w-.62),y,2.27),(s*(w-.62),y,2.72),.14)
            bar(gold,(s*(w-.62),y,2.68),(s*(w-.62),y,2.79),.22)
    y=aft+2.65
    box(cream,0,y,3.27,beam-2.35,4.15,2)
    box(red,0,y,2.48,beam-2.25,4.23,.32)
    box(white,0,y,4.28,beam-1.15,4.48,.23)
    box(white,0,y,4.98,beam-1.64,3.5,1.22)
    box(ink,0,y,5.6,beam-1,4.1,.16)
    box(cream,0,y,5.76,beam-.92,4.22,.16)
    for s in (-1,1):
        for i in range(5):
            x=(i-2)*(beam-2.04)/5
            box(glass,x,y+1.765*s,5.03,(beam-2.04)/5-.09,.08,.81)
            box(sky,x,y+1.812*s,5.32,(beam-2.04)/5-.09,.02,.07)
        for i in (-1,0,1):
            box(glass,s*(w-.8),y+i,5.02,.1,.83,.81)
            box(ink,s*(w-1.15),y+i,3.58,.15,.68,.53)
        box(steel,s*(w-1.08),y-1.61,3.2,.2,.73,1.76)
        bar(red if s<0 else teal,(s*(w-.65),y,5.84),(s*(w-.65),y,6.12),.16)
        if level>=4 or s==1:
            x = 1.85*s if level>=4 else 0
            bar(red,(x,y-1,5.8),(x,y-1.33,7.25),.53,10)
            bar(ink,(x,y-1.33,7.23),(x,y-1.43,7.61),.58,10)
            bar(cream,(x,y-1.24,6.85),(x,y-1.28,7.04),.55,10)
    bar(white,(0,y+.8,5.75),(0,y+.8,8.72),.102,8,.054)
    for h,width in [(6.42,3.2),(7.3,2.44),(8.31,1.65)]:
        box(white,0,y+.8,h,width,.13,.095)
    box(lamp,0,y+.8,8.8,.16,.16,.19)
    bar(steel,(0,bow+.3,2.26),(0,bow+.3,3.12),.44)
    bar(ink,(0,bow+.3,3.08),(0,bow+.3,3.24),.57)
    for s in (-1,1):
        box(gold,s*(w-1),bow+.08,2.41,.48,.56,.33)

for args in [(1,16,8),(3,21,8),(4,21,8),(5,26,10)]:
    boat(*args)

def fan(x,y,z,s):
    # Wall condenser with a steel grille, motor and coolant line.
    box(putty,x,y,z,1.35,.44,.89)
    bar(iron,(x-.18,y,z),(x-.18,y+s*.237,z),.334,16)
    for j in range(-4,5):
        box(zinc,x-.18,y+s*.242,z+j*.069,2*math.sqrt(.11-(j*.069)**2),.028,.024)
    bar(putty,(x-.18,y,z),(x-.18,y+s*.265,z),.114,10)
    for j in range(5):
        box(iron,x+.415,y+s*.223,z+.15-j*.058,.26,.018,.026)
    for t in (-1,1):
        box(iron,x+.54*t,y,z-.48,.08,.54,.088)

def high_light(x,y,z,s,w,h):
    # Shallow segmented head, recessed divided lights and projecting stone sill.
    def arch(c,width,depth,height,offset):
        profile=[(-width/2,0),(width/2,0)]
        for j in range(7):
            u=1-j/3
            profile.append((width*u/2,height-.21*u*u))
        loft(c, [[(x+a,y+s*offset+b,z+k) for a,k in profile] for b in (-depth/2,depth/2)])
    arch(iron,w+.14,.14,h+.08,0)
    arch(glass,w,.035,h,.075)
    for t in (-1,1):
        box(ink,x+t*w/6,y+s*.111,z+h*.47,.046,.042,h*.94)
    box(ink,x,y+s*.111,z+h*.58,w,.054,.051)
    box(block,x,y+s*.076,z-.04,w+.28,.32,.12)

def hall(name,w,d,h,wall,opening,saws=0):
    start(name)
    # All gameplay clearances are between these walls. No floor over the concrete apron.
    a,b = w/2,d/2
    if saws:
        run=w/saws
        rise=1.27
        angle=math.atan(rise/run)
        for i in range(saws):
            x=-a+run*i
            for s in (-1,1):
                loft(wall,[[(x,b*s+j,h),(x+run,b*s+j,h),(x,b*s+j,h+rise)]
                           for j in (-.087,.087)])
                box(iron,x+run/2,s*(b+.16),h+rise/2+.08,math.hypot(run,rise)+.24,.105,.13,angle)
            box(iron,x,0,h+rise/2,.15,d,rise)
            if i:
                box(glass,x-.08,0,h+.62,.042,d-.4,.95)
                for j in range(1,int(d)):
                    box(iron,x-.116,j-b,h+.62,.055,.059,1.08)
            box(tar,x+run/2,0,h+rise/2+.07,math.hypot(run,rise)+.24,d+.25,.135,angle)
    else:
        rise=1.03
        for s in (-1,1):
            loft(wall, [[(-a,b*s+j,h),(a,b*s+j,h),(0,b*s+j,h+rise)] for j in (-.095,.095)])
            span = math.hypot(a,rise)+.32
            angle = s*math.atan(rise/a)
            box(siding,s*a/2,0,h+rise/2+.095,span,d+.61,.16,angle)
            box(iron,s*(a+.25),0,h+.01,.13,d+.67,.18)
            for t in (-1,1):
                box(iron,s*a/2,t*(b+.27),h+rise/2+.045,span,.12,.17,angle)
            box(iron,0,s*(b+.117),h+.415,1.54,.11,.48)
            for j in range(5):
                box(zinc,0,s*(b+.187),h+.251+j*.082,1.5,.057,.025)
        box(siding,0,0,h+rise+.176,.29,d+.65,.09)
    for s in (-1,1):
        # Side elevation, concrete footing and drainpipes.
        box(wall,s*(a-.1),0,h/2,.2,d,h)
        box(block,s*(a-.1),0,.27,.28,d,.54)
        box(iron,s*(a-.1),0,.575,.29,d,.07)
        for t in (-1,1):
            x,y=s*(a+.13),t*(b-.3)
            bar(iron,(x,y,.14),(x,y,h),.082,9)
            for k in (.38,h*.53,h-.33):
                bar(zinc,(x,y,k),(x,y,k+.052),.106)
            bar(iron,(x,y,.17),(x+s*.126,y,.06),.081)
        for j in range(3):
            y=(j-1)*(d-.75)/3
            width=(d-.75)/3-.26
            box(iron,s*a,y,h-1,.15,width,1.19)
            box(glass,s*(a+.082),y,h-1,.039,width-.11,1.065)
            box(iron,s*(a+.113),y,h-.99,.046,width,.05)
            for t in (-1,1):
                box(iron,s*(a+.114),y+t*width/6,h-1,.036,.046,1.09)
        # Trusses and two shelf runs with open space between the loads.
        for y in (-b+.53,0,b-.53):
            box(iron,s*(a-.27),y,h*.5,.18,.18,h)
            bar(iron,(s*(a-.34),y,h-1.53),(s*(a-1.91),y,h-.15),.09,6)
        x=s*(a-1.62)
        for j in range(4):
            y=(d-3)*(j/3-.5)
            for u in (-1,1):
                box(iron,x+u*1.15,y,1.32,.103,.102,2.64)
        for z in (.14,1.38,2.56):
            box(timber,x,0,z,2.36,d-3,.12)
            for u in (-1,1):
                box(rust,x+u*1.17,0,z-.06,.062,d-3,.094)
        # Recessed loading portals with a rolled shutter and small weather hood.
        y=b*s
        box(wall,0,y-.1*s,(h+opening)/2,w,.2,h-opening)
        for t in (-1,1):
            span=a-2.5
            x=(a-span/2)*t
            box(wall,x,y-.1*s,opening/2,span,.2,opening)
            box(block,x,y-.06*s,.25,span,.3,.5)
            box(iron,t*2.53,y-.02*s,opening/2,.18,.41,opening)
            box(iron,t*2.655,y+s*.075,1.09,.103,.19,2.18)
            for xx in (a-.15,2.83):
                box(wall,t*xx,y+.045*s,h/2,.31,.22,h)
            if saws:
                high_light(x,y,h-1.87,s,min(span-.78,3.85),1.44)
                if span>4:
                    high_light(x,y,1.12,s,3.85,2.35)
                    box(wall,x+t*2.55,y+.036*s,h/2,.32,.24,h)
            elif s==t:
                fan(x,y+.21*s,2.26,s)
                bar(iron,(x+.61,y+.13*s,.34),(x+.61,y+.13*s,1.94),.032)
            else:
                box(iron,x,y+s*.063,1.21,1.49,.2,2.42)
                box(0x395265,x,y+s*.166,1.15,1.315,.057,2.3)
                box(glass,x,y+s*.213,1.74,.91,.044,.62)
                box(putty,x-.427,y+s*.217,1.01,.2,.053,.05)
        box(iron,0,y,opening+.24,5.47,.39,.5)
        for j in range(6):
            box(0x787d82,0,y+.212*s,opening+.039+j*.078,5.19,.057,.059)
        box(iron,0,y+s*.33,opening+.59,5.85,.85,.127)
        box(putty,0,y+s*.225,opening+.48,1.73,.23,.138)
        box(lamp,0,y+s*.28,opening+.404,1.57,.14,.05)
        box(iron,-s*2.93,y+.2*s,1.37,.21,.17,.36)
        box(rust,-s*2.93,y+.295*s,1.41,.096,.04,.087)
        box(iron,0,y-s*.46,h-.09,w-.4,.16,.19)

hall("Freight",12,10,5.35,olive,3.91)
hall("Service",10,7,5.24,brick,3.48,2)
hall("Terminal",20,9,6.45,0x896859,4.15,4)

# Steel pickets and concrete caps keep a view out to the water.
def fence(p,q):
    a,b=Vector(p),Vector(q)
    if (b-a).length<.3: return
    for spacing,radius in ((1.85,.044),(.22,.016)):
        n=math.ceil((b-a).length/spacing)
        for j in range(n+1):
            k=a.lerp(b,j/n)
            bar(iron,k,k+Vector((0,0,.96)),radius,6)
    for z in (.16,.81,.964):
        up=Vector((0,0,z))
        bar(iron,a+up,b+up,.034 if z<.9 else .049,7)

def seawall(p,q):
    a,b=Vector(p),Vector(q)
    along_y=p[0]==q[0]
    x,y,z=(a+b)/2
    size=(b-a).length
    box(block,x,y,-1.83,.31 if along_y else size,size if along_y else .31,3.1)
    box(concrete,x,y,-.116,.52 if along_y else size,size if along_y else .52,.215)
    n=math.ceil(size/2.26)
    for i in range(n+1):
        u,v,_=a.lerp(b,i/n)
        box(0x846251,u,v,-1.88,.395,.392,3.29)
        box(iron,u,v,-.56,.425,.414,.12)

start("bridge")
box(concrete,0,0,-.225,6,8,.45)
for s in (-1,1):
    x=s*2.9
    seawall((x,-4,0),(x,4,0))
    fence((x,-4,0),(x,4,0))
    box(block,x,0,.075,.22,8,.15)
    for y in (-3.85,3.85):
        box(iron,x,y,.55,.165,.16,1.1)
        box(putty,x,y,1.045,.185,.18,.067)

for level,west,east,end in [(1,-43,-35,204),(2,-48,-34,208),(3,-56,-30,212),(5,-64,-28,214),(6,-64,-28,222)]:
    start("apron"+str(level))
    w,d=east-west,end-186
    a,b=w/2,d/2
    box(concrete,0,0,-.225,w,d,.45)
    for s in (-1,1):
        seawall((s*(a-.13),-b,0),(s*(a-.13),b,0))
        seawall((-a,s*(b-.13),0),(a,s*(b-.13),0))
        for j in range(0,d-1,4):
            y = -b+1+j
            x = (a-.81)*s
            box(iron,x,y,.006,.39,1.04,.012)
            for k in range(7):
                box(ink,x,y-.39+k*.13,.013,.3,.053,.008)
    x=-39-(west+east)/2
    fence((-a,b-.1,0),(a-.1,b-.1,0))
    fence((a-.1,-b+.1,0),(a-.1,b-.1,0))
    fence((-a,-b+.1,0),(x-3,-b+.1,0))
    fence((x+3,-b+.1,0),(a-.1,-b+.1,0))

start("bollard")
box(iron,0,0,.06,.48,.56,.12)
bar(iron,(0,0,0),(0,0,.54),.19,12,.155)
bar(iron,(0,0,.5),(0,0,.613),.26,12)
bar(0x846251,(0,0,.614),(0,0,.638),.24,12)
for s in (-1,1):
    for t in (-1,1):
        bar(steel,(s*.185,t*.21,.1),(s*.185,t*.21,.162),.032,6)

start("crane")
for s in (-1,1):
    for t in (-1,1):
        box(gold,s*.68,t*.68,5.91,.168,.168,8.12)
    for j in range(6):
        z=2.02+j*1.27
        u=(-1)**j*.68
        bar(gold,(s*.68,u,z),(s*.68,-u,z+1.27),.069,6)
        bar(gold,(u,s*.68,z),(-u,s*.68,z+1.27),.069,6)
    box(iron,.296*s,-.778,5.79,.053,.055,7.57)
for j in range(22):
    box(iron,0,-.782,2.16+j*.335,.59,.072,.046)
box(iron,-.683,0,7.16,3.49,2.306,.159)
box(gold,-1.5,0,7.543,1.682,1.96,.653)
box(glass,-1.5,0,8.345,1.627,1.862,1.011)
box(gold,-1.5,0,8.892,1.897,2.142,.156)
for s in (-1,1):
    for t in (-1,1):
        box(iron,-1.5+s*.79,t*.912,8.34,.082,.083,1)

start("jib")
for s in (-1,1):
    for t in (-1,1):
        box(gold,0,t*.54,s*.44,18,.104,.104)
    for j in range(18):
        bar(gold,(-9+j,s*.54,(-1)**j*.44),(-8+j,s*.54,(-1)**(j+1)*.44),.071,6)
    bar(steel,(-8,s*.45,0),(4,s*.24,3.6),.044,6)
    bar(steel,(4,s*.24,3.6),(8,s*.45,.25),.05,6)
    bar(gold,(4+s*.66,0,0),(4,0,3.6),.11,6)

# Joined by material for instancing. The runtime consumes a small, compressed
# flat-shaded triangle library. The blend keeps named, editable mesh parts.
textures = {}
for label, pixels in tiles():
    span, colors = surfaces[label]
    size = len(pixels)
    image = bpy.data.images.new(label, width=size, height=size, alpha=False)
    rgba = np.ones((size, size, 4), dtype=np.float32)
    rgba[:, :, :3] = pixels[:, :, None] / 255
    image.pixels.foreach_set(rgba.ravel())
    image.pack()
    for rgb in colors:
        textures[rgb] = (image, span)

for index,(name,colors) in enumerate(parts.items()):
    parent=bpy.data.objects.new(name,None)
    bpy.context.scene.collection.objects.link(parent)
    parent.location=((index%5)*43,(index//5)*45,0)
    for color,(verts,faces) in colors.items():
        mesh=bpy.data.meshes.new(name+"_%06x"%color)
        mesh.from_pydata(verts,[],faces)
        assert not mesh.validate(),name
        bm=bmesh.new()
        bm.from_mesh(mesh)
        bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
        assert all(e.is_manifold for e in bm.edges),name
        bm.to_mesh(mesh)
        bm.free()
        mesh.update()
        # Keep the same texel density on adjoining wall panels and rotated end caps.
        uv = mesh.uv_layers.new(name="Metres")
        scale = textures[color][1] if color in textures else 2
        for poly in mesh.polygons:
            normal = list(map(abs, poly.normal))
            axis = normal.index(max(normal))
            for loop in poly.loop_indices:
                x,y,z = mesh.vertices[mesh.loops[loop].vertex_index].co
                u,v = ((y,z),(x,z),(x,y))[axis]
                uv.data[loop].uv = (u/scale, v/scale)
        obj=bpy.data.objects.new(mesh.name,mesh)
        bpy.context.scene.collection.objects.link(obj)
        obj.parent=parent
        if color not in materials:
            mat=bpy.data.materials.new("%06x"%color)
            mat.diffuse_color=tuple(((color>>b & 255)/255)**2.2 for b in (16,8,0))+(1,)
            mat.use_nodes=True
            nodes, links = mat.node_tree.nodes, mat.node_tree.links
            shader=nodes.get("Principled BSDF")
            shader.inputs["Roughness"].default_value=.81
            shader.inputs["Base Color"].default_value=mat.diffuse_color
            if color in textures:
                tex=nodes.new("ShaderNodeTexImage")
                tex.image=textures[color][0]
                tex.location=(-720,250)
                tint=nodes.new("ShaderNodeMixRGB")
                tint.blend_type='MULTIPLY'
                tint.inputs[0].default_value=1
                tint.inputs[1].default_value=mat.diffuse_color
                tint.location=(-375,250)
                links.new(tex.outputs["Color"],tint.inputs[2])
                links.new(tint.outputs[0],shader.inputs["Base Color"])
            materials[color]=mat
        mesh.materials.append(materials[color])
bpy.ops.wm.save_as_mainfile(filepath=blend_path,compress=True)
export(library)
