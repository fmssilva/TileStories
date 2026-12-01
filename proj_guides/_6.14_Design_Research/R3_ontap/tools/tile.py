# quick look (not a print): python tools/tile.py <out.png> <frame.png>... frames side by side
import sys
from PIL import Image
ims = [Image.open(f).convert('RGB') for f in sys.argv[2:]]
s = Image.new('RGB', (sum(i.width for i in ims), max(i.height for i in ims)))
x = 0
for i in ims:
    s.paste(i, (x, 0)); x += i.width
s.save(sys.argv[1])
