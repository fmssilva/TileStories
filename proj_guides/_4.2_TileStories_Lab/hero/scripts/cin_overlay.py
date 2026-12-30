import cv2, numpy as np, sys, os
S=sys.argv[1]; w=cv2.imread(sys.argv[2]); H,W=w.shape[:2]
hsv=cv2.cvtColor(w,cv2.COLOR_BGR2HSV)
ink=((hsv[...,1]>90)&(hsv[...,2]<170)).astype(np.uint8)*255   # the cobalt drawing
ink[:140]=0
ink=cv2.morphologyEx(ink,cv2.MORPH_OPEN,np.ones((2,2),np.uint8))
cv2.imwrite(os.path.join(S,'cin','ink.png'),ink)
for f in ['s2_painted_1700_a','s3_cinema_1700_a','s3_cinema_1756_a','s3_cinema_1700_b']:
    o=cv2.resize(cv2.imread(os.path.join(S,'cin',f+'.png')),(W,H),interpolation=cv2.INTER_AREA)
    g=cv2.cvtColor(cv2.cvtColor(o,cv2.COLOR_BGR2GRAY),cv2.COLOR_GRAY2BGR)
    g=(g*0.6).astype(np.uint8)
    g[ink>0]=(40,40,255)
    cv2.imwrite(os.path.join(S,'cin',f+'_ink.jpg'),g)
