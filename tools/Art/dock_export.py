"""Write the current, optionally hand-edited Blender scene to DockKit.gz.

Keep each actor's named empty as its pivot. Its direct mesh children use
one six-hex-digit paint material each and an active UV map. The runtime
supplies colliders and motion. Parent layout in the work scene is ignored.
"""
import gzip
import math
import os
import struct
import sys

import bpy

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(__file__))
from dock_surfaces import surfaces, tiles


def export(library):
    payload = bytearray()

    def write(fmt, *args):
        payload.extend(struct.pack("<" + fmt, *args))

    write("II", 0x324b4344, len(surfaces))  # DCK2
    for label, pixels in tiles():
        colors = surfaces[label][1]
        write("II", len(pixels), len(colors))
        write("I"*len(colors), *colors)
        payload.extend(pixels.tobytes())

    objects = bpy.context.scene.collection.all_objects
    actors = {o: [] for o in objects if o.type == 'EMPTY' and not o.parent}
    for obj in objects:
        if obj.type == 'MESH' and obj.parent in actors:
            actors[obj.parent].append(obj)
    graph = bpy.context.evaluated_depsgraph_get()
    write("I", len(actors))
    triangles = 0
    for actor, children in actors.items():
        key = actor.name.encode("ascii")
        if not children or len(key) >= 128:
            raise ValueError(f"Invalid or empty Dock part: {actor.name}")
        write("B", len(key))
        payload.extend(key)
        write("I", len(children))
        for child in children:
            obj = child.evaluated_get(graph)
            mesh = obj.data
            if len(mesh.materials) != 1 or mesh.materials[0] is None or not mesh.uv_layers.active:
                raise ValueError(f"{child.name} needs one paint material and a UV map")
            paint = mesh.materials[0].name
            if len(paint) != 6 or not all(c in "0123456789abcdefABCDEF" for c in paint):
                raise ValueError(f"Use a six-digit hex material name on {child.name}")
            transform = obj.matrix_local
            mirrored = transform.to_3x3().determinant() < 0
            mesh.calc_loop_triangles()
            count = len(mesh.loop_triangles)
            if not 0 < count*3 < 65535:
                raise ValueError(f"Split or simplify {child.name} before export ({count} triangles)")
            write("II", int(paint, 16), count*3)
            triangles += count
            uv = mesh.uv_layers.active
            for tri in mesh.loop_triangles:
                if tri.area <= 1e-8:
                    raise ValueError(f"Degenerate face in {child.name}")
                # Swapping Y and Z reverses winding unless a mirror already did.
                for index in tri.loops if mirrored else reversed(tri.loops):
                    x,y,z = transform @ mesh.vertices[mesh.loops[index].vertex_index].co
                    values = (x,z,y,*uv.data[index].uv)
                    if not all(map(math.isfinite, values)):
                        raise ValueError(f"Invalid vertex or UV on {child.name}")
                    write("fffff", *values)
    if not triangles:
        raise ValueError("No Dock meshes in this scene")
    packed = gzip.compress(payload, compresslevel=9, mtime=0)
    with open(library, "wb") as output:
        output.write(packed)
    print("Dock library", len(actors), "parts", triangles, "triangles")


if __name__ == "__main__":
    export(sys.argv[sys.argv.index("--")+1])
