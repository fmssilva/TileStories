# S-WL-IMMERSIVE contact sheet: 4 rows of the frames imm_views.py makes, each with a caption; red captions = a defect or a limit the frame proves.
import cv2, numpy as np, os, sys
D = os.path.join(sys.argv[1], 'immersive'); W, H = 480, 280
ROWS = [
    ('Recommended (L2 diorama + L3 river skirt, depth eased by distance and angle, 4 m stage)', [
        ('rec_5m', '5 m: a painting (depth 0.15)', 0), ('rec_2m', '2 m: depth, boat sails out', 0), ('rec_05m', '0.5 m: looking down on the quay', 0),
        ('rec_side45', '45 deg: the river in front of the wall', 0), ('rec_low', 'lying: weakest - sky, mirror pad, fish placeholder', 1), ('rec_high', 'high: 2.5D limit, smears (no plan view)', 1)]),
    ('Why the eases and the 4 m stage (true 14 m panorama, no ease)', [
        ('rec_5m_zb14', '5 m true depth: backdrop zooms x2, crops', 1), ('rec_side45_zb14', '45 deg, 14 m: purple = nothing painted', 1), ('rec_low_zb14', 'lying, 14 m: all sky void', 1),
        ('enter_inside', 'eye inside the diorama: melts', 1), ('nocards_05m', 'no cards: the tower smears', 1), ('joints_off_05m', 'SP6: joints off at 0.5 m (compare rec_05m)', 0)]),
    ('The ladder at one eye (2 m, left, a bit high) + the wall opening (S3 front first, then depth 0 > 0.5 > 1)', [
        ('ladder_L0', 'L0 flat plate', 0), ('ladder_L1', 'L1 layered planes (5 layers)', 0), ('ladder_L2', 'L2 depth mesh + 3 cards', 0),
        ('ladder_L3', 'L3 = L2 + river skirt', 0), ('open_00', 'opens: depth 0 (= the plate)', 0), ('open_05', 'opens: depth 0.5', 0)]),
    ('Parallax pair (dev 15:30): same act, eyes 0.8 m apart at 1.8 m', [
        ('parallax_L1_left', 'L1 planes, left eye', 0), ('parallax_L1_right', 'L1 planes, right eye: cut edges', 0), ('parallax_L2_left', 'L2 mesh, left eye', 0),
        ('parallax_L2_right', 'L2 mesh, right eye: continuous', 0), ('open_10', 'opens: depth 1 at 45 deg', 0), ('layers_masks', 'cards cut + background fill (mock)', 0)]),
]
out = []
for title, cells in ROWS:
    band = np.full((30, W * 6, 3), 24, np.uint8); cv2.putText(band, title, (8, 21), cv2.FONT_HERSHEY_SIMPLEX, 0.6, (235, 235, 235), 1, cv2.LINE_AA); out.append(band)
    row = []
    for n, cap, red in cells:
        im = cv2.resize(cv2.imread(os.path.join(D, n + '.jpg')), (W, H), interpolation=cv2.INTER_AREA)
        cv2.rectangle(im, (0, H - 26), (W, H), (20, 20, 20), -1)
        cv2.putText(im, '%s - %s' % (n, cap), (6, H - 8), cv2.FONT_HERSHEY_SIMPLEX, 0.42, (90, 90, 255) if red else (235, 235, 235), 1, cv2.LINE_AA)
        cv2.rectangle(im, (0, 0), (W - 1, H - 1), (24, 24, 24), 2); row.append(im)
    out.append(np.hstack(row))
cv2.imwrite(os.path.join(D, 'contact.jpg'), np.vstack(out), [cv2.IMWRITE_JPEG_QUALITY, 88]); print('ok')
