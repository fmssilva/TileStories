import json,re,sys
from resolve import unity,LOOK
V=r"C:/Users/franc/Desktop/TileStories/proj_guides/_4.2_TileStories_Lab/design_review/at1/v12/v12_tokens.js"
t=open(V,encoding='utf-8').read().split('\n')
def js(i,p): return json.loads(t[i][len(p):].rstrip(';'))
TK=js(1,'window.TK=');A=js(4,'window.TK_V10A=');D=js(6,'window.TK_V12D=');E=js(8,'window.TK_AT253=')
def mock(lk):
    o=dict(TK[lk]); [o.update(L.get(lk,{})) for L in (A,D,E)]; return o
FAM=re.compile(r'glass|volume|drop|rim|glint|hand|outline|-line|edge|nested|well|lip|shadow|elevation|glow|halo|chip|field|button|control|navbar|-bar|cta|live|frost|accent|face|period|subrow|chevron|knob|track|seg|plate|stage|solid|stack|thread|sheet|chrome|tape|balloon|mat-|wobble|ink')
def norm(v):
    v=v.strip().lower().replace(' ','')
    v=re.sub(r'(\d)\.0+(?=\D|$)',r'\1',v); v=re.sub(r'(?<![\d.])0\.(\d)',r'.\1',v)
    v=re.sub(r'(\.\d*?)0+(?=\D|$)',r'\1',v); v=v.replace('.)',')')
    m=re.fullmatch(r'rgb\((\d+),(\d+),(\d+)\)',v)
    if m: v='rgba(%s,%s,%s,1)'%m.groups()
    m=re.fullmatch(r'#([0-9a-f]{6})',v)
    if m: h=m.group(1); v='rgba(%d,%d,%d,1)'%(int(h[0:2],16),int(h[2:4],16),int(h[4:6],16))
    return v
rows=[]
for lk in LOOK:
    U=unity(lk); M=mock(lk)
    for k in sorted(set(U)|set(M)):
        if not FAM.search(k) or k.startswith('--ts-pal-'): continue
        u=U.get(k); m=M.get(k)
        if u is None: st='unity-missing'
        elif m is None: st='no-mock'
        elif norm(u)==norm(m): st='equal'
        else: st='differs'
        rows.append((k,lk,st,u,m))
import csv
OUTF="parity_after.tsv" if "--after" in sys.argv else "parity_before.tsv"
if "--after" in sys.argv:
    import decide; rows=decide.classify(rows)
with open(OUTF,"w",newline="",encoding="utf-8") as f:
    w=csv.writer(f,delimiter="\t"); w.writerow(["token","look","state","unity","mock"]); w.writerows(rows)
from collections import Counter
print(Counter((r[2]) for r in rows))
for r in rows:
    if r[2] in('differs','unity-missing'): print(r[2],r[1],r[0],'| U:',(r[3] or '')[:110],'| M:',(r[4] or '')[:110])
