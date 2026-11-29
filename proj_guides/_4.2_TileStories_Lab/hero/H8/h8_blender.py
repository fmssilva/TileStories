"""H8 step 4 (Blender 5.2, in the background): today's city from the painter's eye, as a ceramic model: white glaze, cobalt edges.

The mesh comes already through the painter's eye (h8_project.js: each corner at its wall spot x, y, and its distance inland d as the depth),
so one orthographic camera straight at the wall's plane renders the strip camera's view: a corner nearer the river hides one behind it.
The render is the wall's whole plane (640 x 441.5 units) at SCALE pixels a unit, transparent where no building stands (its alpha is the
mask the page's rise reveals along the tile grid). Lines: Freestyle (silhouettes, creases, borders) in cobalt.
    "C:/Program Files/Blender Foundation/Blender 5.2/blender.exe" -b --factory-startup -t 2 -P h8_blender.py -- <take>
writes takes/city3d_take<take>.png (take 1: a cool glaze, a sun from the upper left; take 2: a warmer glaze, a lower sun from the right)
"""
import bpy, json, math, os, sys

HERE = os.path.dirname(os.path.abspath(__file__))
TAKE = int(sys.argv[sys.argv.index('--') + 1]) if '--' in sys.argv else 1
SCALE = 4.0
DEPTH_K = 0.05     # the depth's scale (only the order matters: a corner nearer the river is nearer the camera)
LOOKS = {1: dict(glaze=(0.95, 0.955, 0.97), line=(0.08, 0.20, 0.62), sun=(math.radians(52), 0, math.radians(-38)), sun_e=3.2),
         2: dict(glaze=(0.97, 0.95, 0.91), line=(0.10, 0.22, 0.60), sun=(math.radians(64), 0, math.radians(42)), sun_e=3.6)}

M = json.load(open(os.path.join(HERE, 'source', 'massing_wall.json')))
W, H = M['plane']['w'], M['plane']['h']
L = LOOKS.get(TAKE, LOOKS[1])

bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
# Cycles on the CPU, few samples (a draft; two threads keep the computer free); EEVEE in the background gave a see-through surface
sc.render.engine = 'CYCLES'
sc.cycles.device = 'CPU'
sc.cycles.samples = 24
sc.cycles.use_denoising = False
sc.render.resolution_x, sc.render.resolution_y = int(round(W * SCALE)), int(round(H * SCALE))
sc.render.resolution_percentage = 100
sc.render.film_transparent = True
sc.render.image_settings.file_format = 'PNG'
sc.render.image_settings.color_mode = 'RGBA'
sc.view_settings.view_transform = 'Standard'

# the mesh, in the wall's space: x right, y up (the plane's y runs down), z toward the camera (nearer the river)
me = bpy.data.meshes.new('city')
me.from_pydata([(v[0], -v[1], -v[2] * DEPTH_K) for v in M['verts']], [], M['faces'])
me.validate()
me.update()
ob = bpy.data.objects.new('city', me)
sc.collection.objects.link(ob)
mat = bpy.data.materials.new('glaze')
mat.use_nodes = True
bs = mat.node_tree.nodes.get('Principled BSDF')
bs.inputs['Base Color'].default_value = L['glaze'] + (1,)
bs.inputs['Roughness'].default_value = 0.28
for k in ('Coat Weight', 'Clearcoat'):
    if k in bs.inputs:
        bs.inputs[k].default_value = 0.6
        break
me.materials.append(mat)

# the camera straight at the plane, its frame the plane
cam = bpy.data.cameras.new('cam')
cam.type = 'ORTHO'
cam.ortho_scale = W
cam.clip_start, cam.clip_end = 0.1, 5000
co = bpy.data.objects.new('cam', cam)
co.location = (W / 2, -H / 2, 1000)
sc.collection.objects.link(co)
sc.camera = co

# the light: a sun from the upper left (take 1) and a soft sky
sun = bpy.data.lights.new('sun', 'SUN')
sun.energy = L['sun_e']
so = bpy.data.objects.new('sun', sun)
so.rotation_euler = L['sun']
sc.collection.objects.link(so)
wo = bpy.data.worlds.new('sky')
wo.use_nodes = True
wo.node_tree.nodes['Background'].inputs['Color'].default_value = (0.82, 0.86, 0.95, 1)
wo.node_tree.nodes['Background'].inputs['Strength'].default_value = 0.9
sc.world = wo

# cobalt lines (Freestyle): silhouettes, borders and creases
sc.render.use_freestyle = True
sc.render.line_thickness_mode = 'ABSOLUTE'
sc.render.line_thickness = 1.3
vl = sc.view_layers[0]
vl.use_freestyle = True
fs = vl.freestyle_settings
fs.crease_angle = math.radians(120)
ls = fs.linesets[0] if len(fs.linesets) else fs.linesets.new('lines')
ls.select_by_visibility = True
ls.select_by_edge_types = True
ls.select_silhouette = ls.select_border = ls.select_crease = True
if ls.linestyle is None:
    ls.linestyle = bpy.data.linestyles.new('cobalt')
ls.linestyle.color = L['line']
ls.linestyle.thickness = 1.3

os.makedirs(os.path.join(HERE, 'takes'), exist_ok=True)
sc.render.filepath = os.path.join(HERE, 'takes', 'city3d_take%d.png' % TAKE)
bpy.ops.render.render(write_still=True)
print('[H8] take %d from %s: %s' % (TAKE, M['source'], sc.render.filepath))
