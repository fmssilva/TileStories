# peek-inside mock, "diorama": the plate re-projected from the painter's eye onto a ground (the river/quay floor, flush with the panel's bottom edge)
# + a far backdrop; standing things (tower, ships, houses) get the ground depth of their foot through the depth map calibrated on the ground rows.
# Seen through the panel as a window (stencil) from 3 eyes. Points splatted (mock of a displaced grid mesh).
import cv2, numpy as np, sys, os
S=sys.argv[1]; n=sys.argv[2]; YH=float(sys.argv[3]) if len(sys.argv)>3 else 0.18
UP=2
COLS=[18,112,208,299,394,490,585,680,765,851,947,1041,1138,1232,1327,1422,1516,1599]; ROWS=[0,94,190,285,380,476,571,665,759]
img=cv2.resize(cv2.imread(os.path.join(S,'cin',n+'.png')),(1600,900),interpolation=cv2.INTER_AREA)[140:]
d=np.load(os.path.join(S,'cin',n+'_depth.npy'))
d=cv2.GaussianBlur(cv2.medianBlur((d*255).astype(np.uint8),11).astype(np.float32)/255,(0,0),1.0)
img=cv2.resize(img,None,fx=UP,fy=UP,interpolation=cv2.INTER_CUBIC); d=cv2.resize(d,(img.shape[1],img.shape[0]))
H,W=d.shape; WW,WH,D0,ZB=2.40,1.14,2.0,14.0
xs=(np.arange(W)+0.5)/W*WW-WW/2; ys=WH/2-(np.arange(H)+0.5)/H*WH
X,Y=np.meshgrid(xs,ys); e0=np.array([0,YH,-D0])
g=-WH/2                                           # the ground: the panel's bottom edge, flush with the wall there
dy=Y-YH; s_ground=np.where(dy<-1e-4,(g-YH)/np.minimum(dy,-1e-4),1e9); s_back=(ZB+D0)/D0
s_geo=np.minimum(s_ground,s_back)
# calibrate depth -> s on the rows below the horizon (median per row), monotonic by sorting
rows=np.where(ys<YH-0.03)[0]
dr=np.array([np.median(d[r]) for r in rows]); sr=s_geo[rows,0]
o=np.argsort(dr); dr,sr=dr[o],np.maximum.accumulate(sr[o][::-1])[::-1]
s_d=np.interp(d,dr,sr,left=s_back,right=1.0)
s=np.clip(np.minimum(s_d,s_geo*1.0+0),1.0,s_back)    # never in front of the wall, never below the ground
P=(e0+s[...,None]*(np.stack([X,Y,np.zeros_like(X)],-1)-e0)).reshape(-1,3); C=img.reshape(-1,3)
def render(eye,look,fov=62,OW=1200,OH=700):
    eye=np.array(eye,float); f=np.array(look,float)-eye; f/=np.linalg.norm(f); r=np.cross([0,1,0],f); r/=np.linalg.norm(r); u=np.cross(f,r)
    fl=OW/2/np.tan(np.radians(fov/2)); v=P-eye; z=v@f; px=OW/2+fl*(v@r)/z; py=OH/2-fl*(v@u)/z
    t=(0-eye[2])/(P[:,2]-eye[2]); hx=eye[0]+t*(P[:,0]-eye[0]); hy=eye[1]+t*(P[:,1]-eye[1])
    ok=(z>0.05)&(abs(hx)<=WW/2+1e-3)&(abs(hy)<=WH/2+1e-3)&(px>=0)&(px<OW-2)&(py>=0)&(py<OH-2)
    oo=np.argsort(-z[ok]); ix=px[ok][oo].astype(int); iy=py[ok][oo].astype(int); cc=C[ok][oo]
    out=np.zeros((OH,OW,3),np.uint8); m=np.zeros((OH,OW),np.uint8)
    for a in (0,1):
        for b in (0,1): out[iy+b,ix+a]=cc; m[iy+b,ix+a]=255
    cor=np.array([[-WW/2,WH/2,0],[WW/2,WH/2,0],[WW/2,-WH/2,0],[-WW/2,-WH/2,0]]); v=cor-eye; zc=v@f
    poly=np.stack([OW/2+fl*(v@r)/zc,OH/2-fl*(v@u)/zc],1).astype(np.int32)
    win=np.zeros((OH,OW),np.uint8); cv2.fillPoly(win,[poly],255)
    out=cv2.inpaint(out,((win>0)&(m==0)).astype(np.uint8)*255,3,cv2.INPAINT_TELEA)
    out=np.where(win[...,None]>0,out,np.full_like(out,(52,46,44)))
    # the real joints stay ON the wall plane: the grout becomes the window's mullions, the city goes behind them
    lay=out.copy()
    for cx in COLS:
        X0=cx/1600*WW-WW/2; a=np.array([[X0,WH/2,0],[X0,-WH/2,0]])-eye; za=a@f
        q=np.stack([OW/2+fl*(a@r)/za,OH/2-fl*(a@u)/za],1).astype(np.int32); cv2.line(lay,tuple(q[0]),tuple(q[1]),(196,206,212),1,cv2.LINE_AA)
    for ry in ROWS:
        Y0=WH/2-ry/760*WH; a=np.array([[-WW/2,Y0,0],[WW/2,Y0,0]])-eye; za=a@f
        q=np.stack([OW/2+fl*(a@r)/za,OH/2-fl*(a@u)/za],1).astype(np.int32); cv2.line(lay,tuple(q[0]),tuple(q[1]),(196,206,212),1,cv2.LINE_AA)
    out=cv2.addWeighted(lay,0.45,out,0.55,0)
    cv2.polylines(out,[poly],True,(205,220,235),3,cv2.LINE_AA)
    return out
views=[('front',[0,YH,-2.0],[0,YH,0]),('closer_up',[0,0.75,-2.1],[0,-0.2,0.8]),('above',[0,1.45,-2.3],[0,-0.5,1.0])]
for k,e,l in views: cv2.imwrite(os.path.join(S,'cin','%s_peek_%s.jpg'%(n,k)),render(e,l))
print('ok')
