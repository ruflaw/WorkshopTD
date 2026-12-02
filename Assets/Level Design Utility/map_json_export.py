
import bpy
import bmesh
import json
import os
import math

from mathutils import Vector

# --------------------------------------------------
# PREPARATION
# --------------------------------------------------

if bpy.context.object and bpy.context.object.mode != 'OBJECT':
    bpy.ops.object.mode_set(mode='OBJECT')

obj = bpy.context.active_object

if obj is None or obj.type != 'MESH':
    raise Exception("Please select a mesh object.")

blend_dir = bpy.path.abspath("//")
export_dir = os.path.join(blend_dir, "export")
os.makedirs(export_dir, exist_ok=True)

fbx_path = os.path.join(export_dir, f"{obj.name}.fbx")

bpy.ops.export_scene.fbx(
    filepath=fbx_path,
    use_selection=True,
    apply_scale_options='FBX_SCALE_ALL',
    axis_forward='Z',
    axis_up='Y',
    bake_space_transform=True
)

# --------------------------------------------------
# COORDINATE CONVERSION
# --------------------------------------------------

def blender_to_unity(v):
    return Vector((v.x, v.z, v.y))


def blender_to_unity_json(v):
    return {
        "x": round(v.x, 4),
        "y": round(v.z, 4),
        "z": round(v.y, 4)
    }


# --------------------------------------------------
# DIRECTION DEFINITIONS
# --------------------------------------------------

DIRECTIONS = [
    "N",
    "NE",
    "E",
    "SE",
    "S",
    "SW",
    "W",
    "NW"
]

DIRECTION_ANGLE = 45.0

# Unity world up and forward, expressed after
# converting Blender coordinates.
WORLD_UP = Vector((0, 1, 0))
WORLD_FORWARD = Vector((0, 0, 1))


# --------------------------------------------------
# MESH DATA
# --------------------------------------------------

bm = bmesh.new()
bm.from_mesh(obj.data)

bm.faces.ensure_lookup_table()
bm.verts.ensure_lookup_table()

bm.faces.index_update()
bm.verts.index_update()

world_matrix = obj.matrix_world

normal_matrix = (
    world_matrix.to_3x3().inverted().transposed()
)

# Assume the sphere is centered at the object's origin.
sphere_center = blender_to_unity(
    world_matrix.translation
)

faces = list(bm.faces)

face_centers = {}
face_normals = {}
face_vertices = {}

for face in faces:

    center_blender = world_matrix @ face.calc_center_median()

    normal_blender = (
        normal_matrix @ face.normal
    ).normalized()

    face_centers[face.index] = blender_to_unity(
        center_blender
    )

    face_normals[face.index] = blender_to_unity(
        normal_blender
    )

    face_vertices[face.index] = [
        vert.index for vert in face.verts
    ]


# --------------------------------------------------
# BUILD VERTEX -> FACES LOOKUP
# --------------------------------------------------

vertex_faces = {
    vert.index: set()
    for vert in bm.verts
}

for face in faces:

    for vert in face.verts:

        vertex_faces[vert.index].add(face.index)


# --------------------------------------------------
# BUILD FACE NEIGHBOR CANDIDATES
# --------------------------------------------------

topological_neighbors = {}

directional_neighbors = {}

for face in faces:

    face_id = face.index

    # ----------------------------------------------
    # A. Edge-sharing neighbors
    # ----------------------------------------------

    edge_neighbors = set()

    for edge in face.edges:

        for linked_face in edge.link_faces:

            if linked_face.index != face_id:

                edge_neighbors.add(linked_face.index)

    topological_neighbors[face_id] = sorted(
        edge_neighbors
    )

    # ----------------------------------------------
    # B. Vertex-sharing neighbors
    # ----------------------------------------------

    candidates = set()

    for vert in face.verts:

        candidates.update(
            vertex_faces[vert.index]
        )

    candidates.discard(face_id)

    # ----------------------------------------------
    # C. Create local tangent coordinate system
    # ----------------------------------------------

    center = face_centers[face_id]

    radial = (center - sphere_center).normalized()

    # Project world up onto the tangent plane.
    north = WORLD_UP - radial * WORLD_UP.dot(radial)

    # Near the poles, world up becomes parallel
    # to the radial direction. Use forward instead.
    if north.length < 0.0001:

        north = (
            WORLD_FORWARD
            - radial * WORLD_FORWARD.dot(radial)
        )

    north.normalize()

    # Unity handedness:
    # north cross radial gives east.
    east = north.cross(radial).normalized()

    # ----------------------------------------------
    # D. Assign candidates to directional sectors
    # ----------------------------------------------

    best_candidates = {
        direction: None
        for direction in DIRECTIONS
    }

    best_scores = {
        direction: float("inf")
        for direction in DIRECTIONS
    }

    for candidate_id in candidates:

        candidate_center = face_centers[candidate_id]

        # Direction from this face to candidate.
        delta = candidate_center - center

        # Project onto tangent plane.
        delta -= radial * delta.dot(radial)

        if delta.length < 0.0001:
            continue

        distance = delta.length

        delta.normalize()

        # Angle relative to local north.
        angle = math.degrees(
            math.atan2(
                delta.dot(east),
                delta.dot(north)
            )
        )

        angle = (angle + 360.0) % 360.0

        # Find closest of eight 45-degree sectors.
        sector_index = int(
            (angle + DIRECTION_ANGLE / 2.0)
            // DIRECTION_ANGLE
        ) % 8

        direction = DIRECTIONS[sector_index]

        # Angular deviation from the sector center.
        target_angle = sector_index * DIRECTION_ANGLE

        angle_difference = abs(
            (angle - target_angle + 180.0) % 360.0 - 180.0
        )

        # Prefer the candidate most closely aligned
        # with the desired direction.
        # Distance breaks ties.
        score = angle_difference + distance * 0.0001

        if score < best_scores[direction]:

            best_scores[direction] = score

            best_candidates[direction] = candidate_id

    # ----------------------------------------------
    # E. Store directional neighbors
    # ----------------------------------------------

    directional_neighbors[face_id] = {
        direction: (
            best_candidates[direction]
            if best_candidates[direction] is not None
            else -1
        )
        for direction in DIRECTIONS
    }


# --------------------------------------------------
# EXPORT FACE DATA
# --------------------------------------------------

faces_data = []

for face in faces:

    face_id = face.index

    center = face_centers[face_id]

    normal = face_normals[face_id]

    faces_data.append({

        "faceId": face_id,

        "typeIndex": face.material_index,

        "center": {
            "x": round(center.x, 4),
            "y": round(center.y, 4),
            "z": round(center.z, 4)
        },

        "normal": {
            "x": round(normal.x, 4),
            "y": round(normal.y, 4),
            "z": round(normal.z, 4)
        },

        "neighbors": directional_neighbors[face_id],

        "topologicalNeighbors": topological_neighbors[face_id]

    })


# --------------------------------------------------
# EXPORT JSON
# --------------------------------------------------

map_payload = {

    "meshName": obj.name,

    "faceCount": len(faces_data),

    "coordinateSystem": "Unity",

    "faces": faces_data

}

json_path = os.path.join(
    export_dir,
    f"{obj.name}.json"
)

with open(json_path, "w", encoding="utf-8") as f:

    json.dump(
        map_payload,
        f,
        indent=2
    )


# --------------------------------------------------
# CLEANUP
# --------------------------------------------------

bm.free()

print(
    f"Exported {obj.name}.fbx and {obj.name}.json "
    f"({len(faces_data)} faces)"
)
