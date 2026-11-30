import bpy
import bmesh
import json
import os

if bpy.context.object and bpy.context.object.mode != 'OBJECT':
    bpy.ops.object.mode_set(mode='OBJECT')

# Get active object
obj = bpy.context.scene.objects[0]

blend_dir = bpy.path.abspath("//")
export_dir = os.path.join(blend_dir, "export")
os.makedirs(export_dir, exist_ok=True)

fbx_path = os.path.join(export_dir, f"{obj.name}.fbx")

bpy.ops.export_scene.fbx(
    filepath=fbx_path,
    use_selection=False,
    apply_scale_options='FBX_SCALE_ALL',
    axis_forward='Z',
    axis_up='Y',
    bake_space_transform=True
)

def blender_to_unity(v):
    return {
        "x": round(v.x, 4),
        "y": round(v.z, 4),
        "z": round(v.y, 4)
    }

bm = bmesh.new()
bm.from_mesh(obj.data)

bm.faces.ensure_lookup_table()

# Blender object -> world transform
world_matrix = obj.matrix_world

# Correct normal transformation, including non-uniform scale
normal_matrix = world_matrix.to_3x3().inverted().transposed()

tile_types = {
    0: "placeable",
    1: "walkable",
    2: "unplaceable"
}

faces_data = []

for face in bm.faces:

    # Find neighboring faces
    neighbors = set()

    for edge in face.edges:
        for linked_face in edge.link_faces:
            if linked_face.index != face.index:
                neighbors.add(linked_face.index)

    # Face center in Blender world coordinates
    center_blender = world_matrix @ face.calc_center_median()

    # Face normal in Blender world coordinates
    normal_blender = (
        normal_matrix @ face.normal
    ).normalized()

    mat_idx = face.material_index

    faces_data.append({
        "id": face.index,
        "materialIndex": mat_idx,
        "type": tile_types.get(mat_idx, "unknown"),
        "center": blender_to_unity(center_blender),
        "normal": blender_to_unity(normal_blender),
        "neighbors": sorted(neighbors)
    })

bm.free()

map_payload = {
    "meshName": obj.name,
    "faceCount": len(faces_data),
    "coordinateSystem": "Unity",
    "faces": faces_data
}

json_path = os.path.join(export_dir, f"{obj.name}.json")

with open(json_path, "w", encoding="utf-8") as f:
    json.dump(map_payload, f, indent=2)

print(
    f"Exported {obj.name}.fbx and {obj.name}.json "
    f"({len(faces_data)} faces)"
)
