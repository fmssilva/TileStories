import cv2, numpy as np, onnxruntime as ort, sys, os
S=sys.argv[1]; names=sys.argv[2:]
sess=ort.InferenceSession(os.path.join(S,'model','da2s.onnx'),providers=['CPUExecutionProvider']); inp=sess.get_inputs()[0].name
def run(img,size):
    h,w=img.shape[:2]; sc=size/max(h,w); nh,nw=int(round(h*sc/14))*14,int(round(w*sc/14))*14
    x=cv2.resize(cv2.cvtColor(img,cv2.COLOR_BGR2RGB),(nw,nh),interpolation=cv2.INTER_CUBIC).astype(np.float32)/255
    x=((x-[0.485,0.456,0.406])/[0.229,0.224,0.225]).transpose(2,0,1)[None].astype(np.float32)
    d=sess.run(None,{inp:x})[0][0]; return cv2.resize(d,(w,h),interpolation=cv2.INTER_CUBIC)
for n in names:
    im=cv2.resize(cv2.imread(os.path.join(S,'cin',n+'.png')),(1600,900),interpolation=cv2.INTER_AREA)
    im=im[140:]   # the panel only
    a=run(im,518); b=run(im,798)
    d=0.5*(a-a.min())/(np.ptp(a)+1e-6)+0.5*(b-b.min())/(np.ptp(b)+1e-6)
    np.save(os.path.join(S,'cin',n+'_depth.npy'),d.astype(np.float32))
    cv2.imwrite(os.path.join(S,'cin',n+'_depth.png'),cv2.applyColorMap((d*255).astype(np.uint8),cv2.COLORMAP_INFERNO))
    print(n,d.shape)
