"""which shards still move at the end: blender -b <blend> -P h2_motion_check.py"""
import bpy
sc = bpy.context.scene
sh = [o for o in sc.objects if o.name.startswith("shard_")]
F1 = sc.frame_end
pos = {}
for f in range(F1 - 15, F1 + 1):
    sc.frame_set(f)
    pos[f] = {o.name: (o.matrix_world.translation.copy(), o.matrix_world.to_quaternion()) for o in sh}
for o in sh:
    d = []
    for f in range(F1 - 14, F1 + 1):
        a, qa = pos[f - 1][o.name]; b, qb = pos[f][o.name]
        d.append(((b - a).length, qa.rotation_difference(qb).angle))
    last = d[-1]
    if last[0] > 0.01 or last[1] > 0.01:
        print("MOVING", o.name, "per-frame move cm / rad over the last 15 frames:", [("%.2f/%.2f" % x) for x in d], "z", round(pos[F1][o.name][0].z, 2))
print("frame_end", F1, "shards", len(sh))
