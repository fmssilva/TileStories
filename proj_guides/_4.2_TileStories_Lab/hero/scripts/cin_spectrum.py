# the spectrum frames from the wall crop + the AI plates: S1 tinted (derived in code: the wall's light x the plate's colour), joints from the real wall,
# the continuous ramp across the wall (per tile, joint-snapped) and the per-region canvas (cinema on the riverside zone only).
import cv2, numpy as np, sys, os
S=sys.argv[1]; WALL=sys.argv[2]; C=os.path.join(S,'cin')
COLS=[18,112,208,299,394,490,585,680,765,851,947,1041,1138,1232,1327,1422,1516,1599]; ROWS=[0,94,190,285,380,476,571,665,759]
wall=cv2.imread(WALL)
def plate(n): return cv2.resize(cv2.imread(os.path.join(C,n+'.png')),(1600,900),interpolation=cv2.INTER_AREA)
P=wall[140:].astype(np.float32)
g=cv2.cvtColor(wall,cv2.COLOR_BGR2GRAY).astype(np.float32)[140:]
hp=g-cv2.GaussianBlur(g,(0,0),6)
near=np.zeros_like(g,bool)
for c in COLS: near[:,max(0,c-4):c+5]=True
for r in ROWS: near[max(0,r-4):r+5,:]=True
joint=np.clip(-hp/25,0,1)*near                       # the real grout, only on the joint lines
def with_joints(img,k=0.55):
    o=img.astype(np.float32); o[140:]*= (1-k*joint)[...,None]; return o.clip(0,255).astype(np.uint8)
def tinted(paint):
    lab_w=cv2.cvtColor(wall,cv2.COLOR_BGR2LAB).astype(np.float32); lab_p=cv2.cvtColor(cv2.GaussianBlur(paint,(0,0),3),cv2.COLOR_BGR2LAB).astype(np.float32)
    out=lab_w.copy(); out[...,1:]=128+(lab_p[...,1:]-128)*1.15
    out[...,0]=lab_w[...,0]*0.8+lab_p[...,0]*0.2
    o=cv2.cvtColor(out.clip(0,255).astype(np.uint8),cv2.COLOR_LAB2BGR); o[:140]=wall[:140]; return o
s0=wall.copy(); s2=with_joints(plate('s2_painted_1700_a')); s3=with_joints(plate('s3_cinema_1700_a'),0.4)
s1=tinted(plate('s2_painted_1700_a'))
for n,im in [('cin_s0_tiles',s0),('cin_s1_tinted',s1),('cin_s2_painted',s2),('cin_s3_cinema',s3)]: cv2.imwrite(os.path.join(C,n+'.jpg'),im,[cv2.IMWRITE_JPEG_QUALITY,90])
levels=[s0,s1,s2,s3]
def at(t):                                           # continuous: t in [0,3], the image at that point
    i=int(min(np.floor(t),2)); f=t-i; return cv2.addWeighted(levels[i],1-f,levels[i+1],f,0)
# ramp: tile column c gets t = 3*c/16 (+ a little per-tile scatter); every tile is one value, the joints never move
rng=np.random.default_rng(3); ramp=wall.copy()
cache={}
for ci in range(len(COLS)-1):
    for ri in range(len(ROWS)-1):
        t=float(np.clip(3*ci/(len(COLS)-2)+rng.normal(0,0.18),0,3)); t=round(t*20)/20
        if t not in cache: cache[t]=at(t)
        x0,x1,y0,y1=COLS[ci],COLS[ci+1],ROWS[ri]+140,ROWS[ri+1]+140
        ramp[y0:y1,x0:x1]=cache[t][y0:y1,x0:x1]
ramp[140:,:COLS[0]]=s0[140:,:COLS[0]]
cv2.imwrite(os.path.join(C,'cin_ramp.jpg'),with_joints(ramp,0.3),[cv2.IMWRITE_JPEG_QUALITY,90])
# region: cinema where the cinema plate's depth says "near" (the quay, the river, the tower), tile-snapped, one tile of feather
d=np.load(os.path.join(C,'s3_cinema_1700_a_depth.npy')); m=np.zeros((760,1600),np.float32)
for ci in range(len(COLS)-1):
    for ri in range(len(ROWS)-1):
        x0,x1,y0,y1=COLS[ci],COLS[ci+1],ROWS[ri],ROWS[ri+1]
        m[y0:y1,x0:x1]=1.0 if d[y0:y1,x0:x1].mean()>0.42 else 0.0
m=cv2.GaussianBlur(m,(0,0),22); M=np.zeros((900,1600),np.float32); M[140:]=m
reg=(s3.astype(np.float32)*M[...,None]+s0.astype(np.float32)*(1-M[...,None])).astype(np.uint8)
cv2.imwrite(os.path.join(C,'cin_region.jpg'),with_joints(reg,0.3),[cv2.IMWRITE_JPEG_QUALITY,90])
# 1756 rebuild: full cinema and the mid point (painted mosaic, t=2.4 of its own ladder: tinted by the 1756 plate, then 60 % cinema)
r3=with_joints(plate('s3_cinema_1756_a'),0.4); r1=tinted(plate('s3_cinema_1756_a'))
cv2.imwrite(os.path.join(C,'cin_1756_cinema.jpg'),r3,[cv2.IMWRITE_JPEG_QUALITY,90])
cv2.imwrite(os.path.join(C,'cin_1756_mid.jpg'),with_joints(cv2.addWeighted(r1,0.45,plate('s3_cinema_1756_a'),0.55,0),0.45),[cv2.IMWRITE_JPEG_QUALITY,90])
print('ok')
