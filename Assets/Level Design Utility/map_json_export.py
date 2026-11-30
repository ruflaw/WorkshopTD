import bpy
import bmesh
import json
import os

# 1. Ensure Object Mode
if bpy.context.object and bpy.context.object.mode != 'OBJECT':
    bpy.ops.object.mode_set(mode='OBJECT')

# Grab the single object in the scene
obj = bpy.context.scene.objects[0]

# 2. Prepare the "export" subfolder
blend_dir = bpy.path.abspath("//")
export_dir = os.path.join(blend_dir, "export")
os.makedirs(export_dir, exist_ok=True)

# 3. Export FBX (with Unity-friendly scale)
fbx_path = os.path.join(export_dir, f"{obj.name}.fbx")
bpy.ops.export_scene.fbx(
    filepath=fbx_path,
    apply_scale_options='FBX_SCALE_ALL'
)

# 4. Extract Face & Neighbor Data via BMesh
bm = bmesh.new()
bm.from_mesh(obj.data)
bm.faces.ensure_lookup_table()
    
# Map material indices to readable names (adjust if your slot order differs)
tile_types = {
    0: "placeable",
    1: "walkable",
    2: "unplaceable"
}

faces_data = []

for face in bm.faces:
    # Find neighboring faces that share an edge with this face
    neighbors = set()
    for edge in face.edges:
        for linked_face in edge.link_faces:
            if linked_face.index != face.index:
                neighbors.add(linked_face.index)
                
    # Calculate center and normal in Unity coordinates (Blender X, Z, Y)
    c = face.calc_center_median()
    n = face.normal
    
    mat_idx = face.material_index
    
    faces_data.append({
        "id": face.index,
        "materialIndex": mat_idx,
        "type": tile_types.get(mat_idx, "unknown"),
        "center": {"x": round(c.x, 4), "y": round(c.z, 4), "z": round(c.y, 4)},
        "normal": {"x": round(n.x, 4), "y": round(n.z, 4), "z": round(n.y, 4)},
        "neighbors": sorted(list(neighbors))
    })

bm.free()

# 5. Write JSON file
map_payload = {
    "meshName": obj.name,
    "faceCount": len(faces_data),
    "faces": faces_data
}

json_path = os.path.join(export_dir, f"{obj.name}.json")
with open(json_path, "w", encoding="utf-8") as f:
    json.dump(map_payload, f, indent=2)

print(f"Exported {obj.name}.fbx and {obj.name}.json ({len(faces_data)} faces)")
