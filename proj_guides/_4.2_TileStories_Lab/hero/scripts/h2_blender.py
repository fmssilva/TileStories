"""H2 · the roofline falls. Blender 5.2, headless:  blender -b --factory-startup -P h2_blender.py -- <work_dir> <cellfracture_pkg_parent> [render|glb|all]
Units: 1 Blender unit = 1 cm on the wall. Wall plane = XZ, the viewer at -Y. Origin = the Roofline box centre.
"""
import bpy, bmesh, sys, os, math, random, json
from mathutils import Vector, Quaternion
TILT_KEEP = 0.35

argv = sys.argv[sys.argv.index("--") + 1:]
WORK, CFPKG = argv[0], argv[1]
MODE = argv[2] if len(argv) > 2 else "all"
random.seed(1755)

PXCM = 7.6                       # Lab photo px per cm (1280 px over 168.4 cm)
BX0, BY0, BX1, BY1 = 712, 588, 832, 636
CX, CY = (BX0 + BX1) / 2, (BY0 + BY1) / 2
W, H = (BX1 - BX0) / PXCM, (BY1 - BY0) / PXCM
T = 0.6                          # slab thickness, cm
GAP = 0.05                       # the slab stands this far proud of the wall
GROUND_Y_LAB = 695               # the street under the facade, Lab px
FPS, F0, F1 = 30, 1, 120         # simulated to 4 s; the clip ends at F_END, once every shard is still (round P9.4)
FRAME = dict(x0=682, y0=575, x1=862, y1=755)   # the render's window, Lab px (square)
N_X, N_Z = 8, 5                  # 40 seed points

def lab2bl(x, y):
    return ((x - CX) / PXCM, -(y - CY) / PXCM)

# ---------------- scene
bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
sc.name = "fall"
sc.render.fps = FPS
sc.frame_start, sc.frame_end = F0, F1
sc.unit_settings.system = 'METRIC'

# ---------------- the slab (front face at y = -GAP, back at y = -GAP+... into the viewer side: front y=-(GAP+T))
bm = bmesh.new()
yf, yb = -(GAP + T), -GAP
v = [bm.verts.new(p) for p in [(-W/2, yf, -H/2), (W/2, yf, -H/2), (W/2, yf, H/2), (-W/2, yf, H/2),
                               (-W/2, yb, -H/2), (W/2, yb, -H/2), (W/2, yb, H/2), (-W/2, yb, H/2)]]
faces = [(0, 1, 2, 3), (5, 4, 7, 6), (4, 0, 3, 7), (1, 5, 6, 2), (3, 2, 6, 7), (4, 5, 1, 0)]
for f in faces:
    bm.faces.new([v[i] for i in f])
bm.normal_update()
uv = bm.loops.layers.uv.new("UVMap")
for f in bm.faces:
    front = f.normal.y < -0.5
    f.material_index = 0 if front else 1
    for l in f.loops:
        co = l.vert.co
        l[uv].uv = ((co.x + W/2) / W, (co.z + H/2) / H)   # front projection for every face (interior ones use slot 1)
me = bpy.data.meshes.new("roofline")
bm.to_mesh(me); bm.free()
slab = bpy.data.objects.new("roofline", me)
sc.collection.objects.link(slab)

# ---------------- materials (render: emission, exact colour at frame 0, shaded as a shard turns)
img = bpy.data.images.load(os.path.join(WORK, "roofline_tex.png"))
img.colorspace_settings.name = 'sRGB'
L = Vector((-0.30, -1.0, 0.45)).normalized()
N0 = Vector((0, -1, 0))

def shade_nodes(nt, color_socket):
    geo = nt.nodes.new("ShaderNodeNewGeometry")
    dot = nt.nodes.new("ShaderNodeVectorMath"); dot.operation = 'DOT_PRODUCT'
    dot.inputs[1].default_value = L
    nt.links.new(geo.outputs["Normal"], dot.inputs[0])
    # shade = min(1, 0.5 + 0.5 * dot(N,L) / dot(N0,L))
    m1 = nt.nodes.new("ShaderNodeMath"); m1.operation = 'MULTIPLY_ADD'
    m1.inputs[1].default_value = 0.5 / N0.dot(L); m1.inputs[2].default_value = 0.5
    nt.links.new(dot.outputs["Value"], m1.inputs[0])
    m2 = nt.nodes.new("ShaderNodeMath"); m2.operation = 'MINIMUM'; m2.inputs[1].default_value = 1.0
    nt.links.new(m1.outputs[0], m2.inputs[0])
    m3 = nt.nodes.new("ShaderNodeMath"); m3.operation = 'MAXIMUM'; m3.inputs[1].default_value = 0.35
    nt.links.new(m2.outputs[0], m3.inputs[0])
    mul = nt.nodes.new("ShaderNodeMix"); mul.data_type = 'RGBA'; mul.blend_type = 'MULTIPLY'
    mul.inputs["Factor"].default_value = 1.0
    nt.links.new(color_socket, mul.inputs[6])
    nt.links.new(m3.outputs[0], mul.inputs[7])
    em = nt.nodes.new("ShaderNodeEmission")
    nt.links.new(mul.outputs[2], em.inputs["Color"])
    out = nt.nodes.new("ShaderNodeOutputMaterial")
    nt.links.new(em.outputs[0], out.inputs["Surface"])

mat_f = bpy.data.materials.new("tile_face"); mat_f.use_nodes = True
nt = mat_f.node_tree; nt.nodes.clear()
ti = nt.nodes.new("ShaderNodeTexImage"); ti.image = img; ti.interpolation = 'Cubic'; ti.extension = 'EXTEND'
shade_nodes(nt, ti.outputs["Color"])
mat_i = bpy.data.materials.new("tile_body"); mat_i.use_nodes = True
nt = mat_i.node_tree; nt.nodes.clear()
rgb = nt.nodes.new("ShaderNodeRGB"); rgb.outputs[0].default_value = (0.47, 0.36, 0.25, 1)   # the biscuit (clay) colour, linear
shade_nodes(nt, rgb.outputs[0])
me.materials.append(mat_f); me.materials.append(mat_i)

# ---------------- Cell Fracture (the add-on, loaded from its downloaded package without installing it)
sys.path.insert(0, CFPKG)
import importlib
cf = importlib.import_module("cell_fracture")
try:
    cf.register()
except Exception as e:
    print("register:", e)

pts = bpy.data.meshes.new("seeds")
bm = bmesh.new()
for i in range(N_X):
    for j in range(N_Z):
        x = -W/2 + (i + 0.5 + random.uniform(-0.38, 0.38)) * W / N_X
        z = -H/2 + (j + 0.5 + random.uniform(-0.38, 0.38)) * H / N_Z
        bm.verts.new((x, (yf + yb) / 2, z))
bm.to_mesh(pts); bm.free()
seeds = bpy.data.objects.new("seeds", pts)
sc.collection.objects.link(seeds)
seeds.parent = slab

bpy.context.view_layer.objects.active = slab
for o in sc.objects: o.select_set(False)
slab.select_set(True)
with bpy.context.temp_override(active_object=slab, selected_objects=[slab], selected_editable_objects=[slab], object=slab):
    r = bpy.ops.object.add_fracture_cell_objects(source={'VERT_CHILD'}, source_limit=100, source_noise=0.0,
        use_smooth_faces=False, use_sharp_edges=True, use_sharp_edges_apply=True, use_data_match=True,
        use_island_split=True, margin=0.03, material_index=1, use_interior_vgroup=False, mass_mode='VOLUME', mass=1.0,
        use_recenter=True, use_remove_original=True, collection_name="shards", use_debug_redraw=False)
print("cell fracture:", r)
shards = [o for o in sc.objects if o.type == 'MESH' and o.name.startswith("roofline") and o.name != "roofline"]
if bpy.data.objects.get("roofline"):
    bpy.data.objects.remove(bpy.data.objects["roofline"])
print("shards:", len(shards))
bpy.data.objects.remove(seeds)
if len(shards) < 10:
    raise SystemExit("fracture failed")
for i, o in enumerate(sorted(shards, key=lambda o: (-round(o.location.z, 1), o.location.x))):
    o.name = "shard_%02d" % i

# ---------------- rigid bodies
bpy.ops.rigidbody.world_add()
rw = sc.rigidbody_world
rw.substeps_per_frame = 30
rw.solver_iterations = 60
rw.point_cache.frame_start, rw.point_cache.frame_end = F0, F1
sc.gravity = (0, 0, -10.3)    # 1 cm on the wall ~ 0.95 m of the painted city: the fall reads at building scale
rbcol = bpy.data.collections.new("RigidBodyWorld")
rw.collection = rbcol

def add_rb(o, kind, shape):
    rbcol.objects.link(o)
    o.rigid_body.type = kind
    o.rigid_body.collision_shape = shape
    o.rigid_body.friction = 0.7
    o.rigid_body.restitution = 0.12
    o.rigid_body.use_margin = True
    o.rigid_body.collision_margin = 0.0

top_z = H/2 - H / N_Z * 1.0
top = [o for o in shards if o.location.z > top_z]
for o in shards:
    add_rb(o, 'ACTIVE', 'CONVEX_HULL')
    o.rigid_body.mass = max(0.05, o.dimensions.x * o.dimensions.z * T)
    o.rigid_body.linear_damping = 0.05
    o.rigid_body.angular_damping = 0.3
    # held in place (kinematic) until the crack reaches it: from the middle outwards, the top row last
    rel = F0 + 5 + int(9 * abs(o.location.x) / (W / 2)) + random.randint(0, 3)
    if o in top:
        rel += 2
    o.rigid_body.kinematic = True
    o.rigid_body.keyframe_insert("kinematic", frame=rel - 1)
    o.rigid_body.kinematic = False
    o.rigid_body.keyframe_insert("kinematic", frame=rel)
    o["release"] = rel

# the top row is stiff: fixed constraints along it, breakable
top.sort(key=lambda o: o.location.x)
cons = []
for a, b in zip(top, top[1:]):
    e = bpy.data.objects.new("con_%s_%s" % (a.name, b.name), None)
    sc.collection.objects.link(e)
    e.location = (a.location + b.location) / 2
    bpy.context.view_layer.objects.active = e
    with bpy.context.temp_override(object=e, active_object=e):
        bpy.ops.rigidbody.constraint_add(type='FIXED')
    c = e.rigid_body_constraint
    c.object1, c.object2 = a, b
    c.use_breaking = True
    c.breaking_threshold = 6.0
    cons.append(e)

# keep the painted faces mostly toward the viewer: each shard may spin freely in the wall's plane (about Y)
# but tilt at most ~40 degrees out of it (a Generic constraint to a static anchor)
anc_me = bpy.data.meshes.new("anchor")
bm = bmesh.new(); bmesh.ops.create_cube(bm, size=0.1); bm.to_mesh(anc_me); bm.free()
anchor = bpy.data.objects.new("anchor", anc_me); sc.collection.objects.link(anchor)
anchor.location = (0, 4, 0)   # close behind the wall: short lever arms keep the constraint stable; anchor.hide_render = True
rbcol.objects.link(anchor); anchor.rigid_body.type = 'PASSIVE'
USE_TILT = False   # Generic constraints made Bullet unstable here; the tilt is eased at the bake instead (TILT_KEEP)
for o in (shards if USE_TILT else []):
    e = bpy.data.objects.new("tilt_%s" % o.name, None)
    sc.collection.objects.link(e)
    e.location = o.location
    bpy.context.view_layer.objects.active = e
    with bpy.context.temp_override(object=e, active_object=e):
        bpy.ops.rigidbody.constraint_add(type='GENERIC')
    c = e.rigid_body_constraint
    c.object1, c.object2 = anchor, o
    c.use_limit_ang_x = c.use_limit_ang_z = True
    c.limit_ang_x_lower, c.limit_ang_x_upper = -0.7, 0.7
    c.limit_ang_z_lower, c.limit_ang_z_upper = -0.7, 0.7
    c.use_limit_ang_y = False
    c.use_limit_lin_x = c.use_limit_lin_y = c.use_limit_lin_z = False
    cons.append(e)

# colliders: the wall behind, the street below (neither rendered nor exported)
def box(name, loc, dims):
    me = bpy.data.meshes.new(name)
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o)
    o.location = loc; o.scale = dims
    o.hide_render = True
    add_rb(o, 'PASSIVE', 'BOX')
    o.rigid_body.friction = 0.9
    return o
gx, gz = lab2bl(0, GROUND_Y_LAB)
wall = box("collider_wall", (0, 1.0, 0), (80, 2.0, 80))           # its front face at y = 0
street = box("collider_street", (0, -10, gz - 1.0), (80, 20, 2.0))  # its top at the street line
street.scale = (80, 60, 2.0); street.location.y = -30
wall.rigid_body.friction = 0.05     # nothing may hang on the wall's face
front = box("collider_front", (0, -7.0, 0), (80, 2.0, 80))   # its back face at y = -6: no shard flies more than 6 cm off the wall
front.rigid_body.friction = 0.05
colliders = [wall, street, anchor, front]

def fcurves_of(action):
    try:
        return list(action.fcurves)
    except AttributeError:
        out = []
        for layer in action.layers:
            for strip in layer.strips:
                for cb in strip.channelbags:
                    out += list(cb.fcurves)
        return out

# the quake's shove: kinematic pushers come out of the wall behind the slab as each part is released,
# spinning, so the shards tumble and separate instead of falling as one sheet (hidden, not exported)
PUSH = [(-5.6, -1.2, 0.8), (-2.0, 1.0, 1.1), (1.8, -1.4, 0.9), (5.4, 0.6, 1.2), (0.0, 0.0, 0.8)]
for k, (px, pz, spd) in enumerate(PUSH):
    me = bpy.data.meshes.new("pusher%d" % k)
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new("pusher%d" % k, me); sc.collection.objects.link(o)
    o.scale = (2.4, 1.0, 2.4); o.hide_render = True
    rbcol.objects.link(o)
    o.rigid_body.type = 'ACTIVE'; o.rigid_body.kinematic = True; o.rigid_body.collision_shape = 'BOX'
    o.rigid_body.friction = 0.9
    # start only once every shard it can reach is dynamic (moving into a still-kinematic shard overlaps it and launches it)
    reach = [o["release"] for o in shards if (Vector((o.location.x, o.location.z)) - Vector((px, pz))).length < 3.2]
    fs = (max(reach) if reach else F0 + 5) + 1
    o.rotation_mode = 'XYZ'
    def key(f, y, ry, rx, x=px, z=pz, sc_=1.0):
        o.location = (x, y, z); o.rotation_euler = (math.radians(rx), math.radians(ry), 0)
        o.scale = (2.4 * sc_, 1.0 * sc_, 2.4 * sc_)
        o.keyframe_insert("location", frame=f); o.keyframe_insert("rotation_euler", frame=f); o.keyframe_insert("scale", frame=f)
    sgn = 1 if k % 2 == 0 else -1
    key(F0, 0.7, 45, 0); key(fs, 0.7, 45, 0)
    key(fs + 3, 0.7 - 1.3 * spd, 45 + sgn * 55 * spd, 6 * sgn)
    # then it slides back into the wall, slowly (a kinematic body's scale is not followed by Bullet, so shrinking it left a shelf)
    key(fs + 13, 2.2, 45 + sgn * 55 * spd, 0)
    for fc in fcurves_of(o.animation_data.action):
        for kp in fc.keyframe_points: kp.interpolation = 'LINEAR'
    colliders.append(o)

# ---------------- simulate and bake to keyframes
with bpy.context.temp_override(scene=sc, point_cache=rw.point_cache):
    bpy.ops.ptcache.bake(bake=True)
# Bake to Keyframes, by hand (the operator needs a UI context): every frame, the simulated world matrix
track = {o.name: [] for o in shards}
for f in range(F0, F1 + 1):
    sc.frame_set(f)
    for o in shards:
        track[o.name].append(o.matrix_world.copy())
for e in cons:
    bpy.data.objects.remove(e)
for o in colliders:
    bpy.data.objects.remove(o)
for o in list(rbcol.objects):
    rbcol.objects.unlink(o)
if sc.rigidbody_world:
    with bpy.context.temp_override(scene=sc):
        bpy.ops.rigidbody.world_remove()
poses = {}
for o in shards:
    P = []
    for k in range(F1 - F0 + 1):
        loc, rot, scl = track[o.name][k].decompose()
        # keep the painted face toward the viewer: the spin in the wall's plane (twist about Y) is kept whole,
        # the tilt out of the plane (swing) is eased to TILT_KEEP of the simulated angle
        swing, tw = rot.to_swing_twist('Y')
        rot = Quaternion(swing.axis, swing.angle * TILT_KEEP) @ Quaternion((0, 1, 0), tw) if swing.angle > 1e-6 else Quaternion((0, 1, 0), tw)
        P.append((loc.copy(), rot.copy()))
    poses[o.name] = P
# the settle (round P9.4): once a shard is down on the street and barely moving (creeping, rocking), its last motion eases out to
# rest over a few frames and it holds still; the clip ends when the last shard is still (F_END), so nothing settles on the last frame
gz_street = lab2bl(0, GROUND_Y_LAB)[1]
def dq(qa, qb):
    d = qb @ qa.inverted()
    if d.w < 0: d.negate()
    return d
settle = {}
for o in shards:
    P = poses[o.name]; rel = o.get("release", F0) - F0; ff = None
    for k in range(rel + 8, len(P) - 6):
        if P[k][0].z > gz_street + 3.5: continue
        if all((P[g + 1][0] - P[g][0]).length < 0.14 and dq(P[g][1], P[g + 1][1]).angle < 0.3 for g in range(k, k + 5)):
            ff = k; break
    if ff is None:
        ff = len(P) - 13; print("NO SETTLE", o.name, "forced at frame", F0 + ff)
    v = P[ff][0] - P[ff - 1][0]; d = dq(P[ff - 1][1], P[ff][1])
    acc = 0.0
    for k in range(ff + 1, len(P)):
        acc += math.exp(-(k - ff) / 2.5) if k - ff <= 10 else 0.0
        P[k] = (P[ff][0] + v * acc, Quaternion(d.axis, d.angle * acc) @ P[ff][1] if d.angle > 1e-6 else P[ff][1].copy())
    settle[o.name] = F0 + ff
F_END = max(F0 + 74, max(settle.values()) + 12)
F_END = min(F_END, F1)
sc.frame_end = F_END
print("settle frames:", sorted(settle.values()), "clip ends at", F_END)
for o in shards:
    o.animation_data_clear()
    o.rotation_mode = 'QUATERNION'
    for k, f in enumerate(range(F0, F_END + 1)):
        loc, rot = poses[o.name][k]
        o.location = loc; o.rotation_quaternion = rot
        o.keyframe_insert("location", frame=f)
        o.keyframe_insert("rotation_quaternion", frame=f)
for o in shards:
    tr = [m.translation for m in track[o.name]]
    for k in range(1, len(tr)):
        if (tr[k] - tr[k - 1]).length > 1.5:
            print("JUMP", o.name, "frame", F0 + k, "dist %.2f" % (tr[k] - tr[k - 1]).length, "release", o.get("release")); break
print("baked to keyframes:", len(shards), "objects x", F_END - F0 + 1, "frames")

# end-state stats
sc.frame_set(F_END)
end = [(o.name, round(o.matrix_world.translation.z, 2)) for o in shards]
fallen = sum(1 for o in shards if o.matrix_world.translation.z < -H)
print("fallen below the box at the end:", fallen, "of", len(shards))
print("not fallen:", [(o.name, round(o.matrix_world.translation.y, 2), round(o.matrix_world.translation.z, 2), o.get("release")) for o in shards if o.matrix_world.translation.z >= -H])
sc.frame_set(F0)

# ---------------- camera: orthographic, the wall plane, the square window
fx, fz = lab2bl((FRAME["x0"] + FRAME["x1"]) / 2, (FRAME["y0"] + FRAME["y1"]) / 2)
cam_d = bpy.data.cameras.new("cam"); cam_d.type = 'ORTHO'
cam_d.ortho_scale = (FRAME["x1"] - FRAME["x0"]) / PXCM
cam_d.clip_start, cam_d.clip_end = 1, 200
cam = bpy.data.objects.new("cam", cam_d); sc.collection.objects.link(cam)
cam.location = (fx, -100, fz); cam.rotation_euler = (math.radians(90), 0, 0)
sc.camera = cam

sc.render.engine = 'CYCLES'
sc.cycles.device = 'CPU'
sc.cycles.samples = 24
sc.cycles.use_denoising = False
sc.cycles.max_bounces = 0
sc.cycles.use_adaptive_sampling = False
sc.render.film_transparent = True
sc.render.use_motion_blur = True
sc.render.motion_blur_shutter = 0.5
sc.render.resolution_x = sc.render.resolution_y = 720
sc.render.resolution_percentage = 100
sc.render.threads_mode = 'FIXED'; sc.render.threads = 4
sc.view_settings.view_transform = 'Standard'
sc.view_settings.look = 'None'
sc.view_settings.exposure = 0; sc.view_settings.gamma = 1
sc.render.image_settings.file_format = 'PNG'
sc.render.image_settings.color_mode = 'RGBA'
sc.render.image_settings.color_depth = '8'
sc.world = bpy.data.worlds.new("w")

info = dict(shards=len(shards), fallen_at_end=fallen, release_frames={o.name: o.get("release") for o in shards},
            top_row=[o.name for o in top], frame_window_lab_px=FRAME, box_lab_px=dict(x0=BX0, y0=BY0, x1=BX1, y1=BY1),
            px_per_lab_px=720 / (FRAME["x1"] - FRAME["x0"]), fps=FPS, frames=F_END - F0 + 1, settle_frames=settle)
json.dump(info, open(os.path.join(WORK, "sim_info.json"), "w"), indent=1)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(WORK, "h2_fall.blend"))

if MODE == "preview":
    sc.render.resolution_percentage = 50; sc.cycles.samples = 4
    for f in (1, 10, 16, 22, 28, 36, 46, 60, 75):
        sc.frame_set(f); sc.render.filepath = os.path.join(WORK, "prev", "p_%02d.png" % f)
        bpy.ops.render.render(write_still=True)

if MODE in ("render", "all"):
    os.makedirs(os.path.join(WORK, "seq"), exist_ok=True)
    sc.render.filepath = os.path.join(WORK, "seq", "f_")
    bpy.ops.render.render(animation=True)

if MODE in ("glb", "all"):
    # glTF materials: unlit (Background shader -> KHR_materials_unlit), so frame 0 matches the wall under any light
    for m, col in ((mat_f, None), (mat_i, (0.47, 0.36, 0.25, 1))):
        nt = m.node_tree; nt.nodes.clear()
        out = nt.nodes.new("ShaderNodeOutputMaterial")
        bg = nt.nodes.new("ShaderNodeBackground")
        if col is None:
            t = nt.nodes.new("ShaderNodeTexImage"); t.image = img
            nt.links.new(t.outputs["Color"], bg.inputs["Color"])
        else:
            bg.inputs["Color"].default_value = col
        nt.links.new(bg.outputs[0], out.inputs["Surface"])
    for o in sc.objects: o.select_set(o in shards)
    bpy.ops.export_scene.gltf(filepath=os.path.join(WORK, "roofline_fall.glb"), export_format='GLB', use_selection=True,
        export_animations=True, export_animation_mode='SCENE', export_frame_range=True, export_force_sampling=True,
        export_optimize_animation_size=True, export_image_format='JPEG', export_image_quality=88,
        export_apply=False, export_yup=True, export_cameras=False, export_lights=False)
print("H2 DONE")
