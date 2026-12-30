"""F1 take b · fire and smoke for the quake (D10); with MODE dust: the collapse's dust burst (act 2, $0): a Mantaflow gas sim, baked and rendered headless, one RGBA PNG a frame.
Blender 5.2:  blender -b --factory-startup -P f1_mantaflow.py -- <work_dir> <out_frames_dir> [res] [frames] [px] [fire|dust]
The draft ladder (pipelines.md §2.6): res 48-64, 48-64 frames, 256 px a frame; the final reruns at res 128-160.
Units: 1 Blender unit = 10 cm on the wall. Camera: orthographic, looking at +Y (the wall plane is XZ), transparent film.
The colour is the sim's own (blackbody flame + grey smoke); the posterise, 12 fps and brush pass is f1_sheet.py.
"""
import bpy, sys, os

argv = sys.argv[sys.argv.index("--") + 1:]
WORK, OUT = argv[0], argv[1]
RES = int(argv[2]) if len(argv) > 2 else 64
NF = int(argv[3]) if len(argv) > 3 else 64
PX = int(argv[4]) if len(argv) > 4 else 256
MODE = argv[5] if len(argv) > 5 else "fire"
WARM = 30 if MODE == "fire" else 2                                    # frames simulated before the first rendered one (the fire is up and burning)
os.makedirs(WORK, exist_ok=True); os.makedirs(OUT, exist_ok=True)

bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
sc.render.fps = 24
sc.frame_start, sc.frame_end = 1, WARM + NF

# the emitter: a low burning mound (a roof on fire), wider than tall
bpy.ops.mesh.primitive_uv_sphere_add(radius=0.35, location=(0, 0, 0.18))
em = bpy.context.active_object
em.scale = (1.6, 0.8, 0.35)
bpy.ops.object.transform_apply(scale=True)
fm = em.modifiers.new("Fluid", 'FLUID'); fm.fluid_type = 'FLOW'
fs = fm.flow_settings
fs.flow_type = 'BOTH'; fs.flow_behavior = 'INFLOW'; fs.flow_source = 'MESH'
fs.surface_distance = 0.6; fs.fuel_amount = 1.4; fs.temperature = 1.6; fs.density = 0.9
fs.use_initial_velocity = True; fs.velocity_normal = 0.4
fs.smoke_color = (0.22, 0.20, 0.20)
if MODE == "dust":                                 # a pale ochre burst at the foot of a falling wall, emitted for 8 frames only
    fs.flow_type = 'SMOKE'; fs.smoke_color = (0.78, 0.70, 0.56); fs.density = 1.0; fs.velocity_normal = 4.0; fs.temperature = 0.6
    for f, on in ((1, 1.0), (8, 1.0), (9, 0.0)):
        fs.density = on; fs.keyframe_insert("density", frame=f)
em.hide_render = True

# the domain: 2.4 wide, 3.6 tall (the column rises), open at the top
bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0, 1.8))
dm = bpy.context.active_object
dm.scale = (2.4, 1.2, 3.6)
bpy.ops.object.transform_apply(scale=True)
md = dm.modifiers.new("Fluid", 'FLUID'); md.fluid_type = 'DOMAIN'
ds = md.domain_settings
ds.domain_type = 'GAS'
ds.resolution_max = RES
ds.cache_directory = os.path.join(WORK, "cache_%d" % RES)
ds.cache_frame_start, ds.cache_frame_end = 1, WARM + NF
ds.cache_type = 'ALL'
ds.use_collision_border_top = False
ds.alpha = 1.2; ds.beta = 1.0                         # buoyancy: density, heat
ds.vorticity = 0.35
ds.burning_rate = 0.65; ds.flame_smoke = 1.2; ds.flame_vorticity = 0.6
ds.flame_max_temp = 3.0; ds.flame_ignition = 1.5
ds.use_dissolve_smoke = True; ds.dissolve_speed = 90 if MODE == "fire" else 60; ds.use_dissolve_smoke_log = True
if MODE == "dust": ds.alpha = 0.05; ds.beta = 0.35; ds.vorticity = 1.0   # dust billows out and up a little, then hangs and thins
ds.use_adaptive_domain = False

# the volume material: smoke density + blackbody flame
mat = bpy.data.materials.new("fire_smoke")
mat.use_nodes = True
nt = mat.node_tree; nt.nodes.clear()
out = nt.nodes.new("ShaderNodeOutputMaterial")
pv = nt.nodes.new("ShaderNodeVolumePrincipled")
pv.inputs["Density"].default_value = 6.0
pv.inputs["Color"].default_value = (0.16, 0.15, 0.15, 1) if MODE == "fire" else (0.80, 0.72, 0.58, 1)
pv.inputs["Blackbody Intensity"].default_value = 0.5
for name, val in (("Density Attribute", "density"), ("Temperature Attribute", "temperature")):
    if name in pv.inputs:
        pv.inputs[name].default_value = val
fl = nt.nodes.new("ShaderNodeAttribute"); fl.attribute_name = "flame"
mul = nt.nodes.new("ShaderNodeMath"); mul.operation = 'MULTIPLY'; mul.inputs[1].default_value = 5.0
nt.links.new(fl.outputs["Fac"], mul.inputs[0])
nt.links.new(mul.outputs[0], pv.inputs["Emission Strength"])
pv.inputs["Emission Color"].default_value = (1.0, 0.45, 0.12, 1)
nt.links.new(pv.outputs[0], out.inputs["Volume"])
dm.data.materials.append(mat)

# light: a warm key from below-front, a cool fill; the camera
bpy.ops.object.light_add(type='SUN', rotation=(1.2, 0, 0.3)); bpy.context.active_object.data.energy = 2.5
bpy.ops.object.light_add(type='POINT', location=(0, -1.5, 0.3)); pl = bpy.context.active_object.data
pl.energy = 250; pl.color = (1.0, 0.55, 0.25)
bpy.ops.object.camera_add(location=(0, -10, 1.8), rotation=(1.5708, 0, 0))
cam = bpy.context.active_object; cam.data.type = 'ORTHO'; cam.data.ortho_scale = 3.6
sc.camera = cam
world = bpy.data.worlds.new("w"); sc.world = world; world.use_nodes = True
world.node_tree.nodes["Background"].inputs["Strength"].default_value = 0.0

sc.render.engine = 'CYCLES'
sc.cycles.device = 'CPU'
sc.cycles.samples = 24
sc.cycles.use_denoising = False
sc.cycles.volume_bounces = 1
sc.render.film_transparent = True
sc.render.resolution_x = int(PX * 2.4 / 3.6); sc.render.resolution_y = PX
sc.render.image_settings.file_format = 'PNG'
sc.render.image_settings.color_mode = 'RGBA'
sc.view_settings.view_transform = 'Standard'

bpy.context.view_layer.objects.active = dm
dm.select_set(True)
with bpy.context.temp_override(object=dm, active_object=dm):
    bpy.ops.fluid.bake_all()
print("F1 baked", RES, flush=True)

for f in range(WARM + 1, WARM + NF + 1):
    sc.frame_set(f)
    sc.render.filepath = os.path.join(OUT, "f_%03d.png" % (f - WARM))
    bpy.ops.render.render(write_still=True)
print("F1 rendered", NF, flush=True)
