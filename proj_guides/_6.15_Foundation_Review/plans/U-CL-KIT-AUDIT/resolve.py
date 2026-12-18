import re,json
from load import load
USS=r"C:/Users/franc/Desktop/TileStories/TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss"
LOOK={'pl':('glass','light'),'pd':('glass','dark'),'yl':('balloons','light'),'yd':('balloons','dark')}
def blocks():
    t=open(USS,encoding='utf-8').read()
    for m in re.finditer(r'([^{}]+)\{([^}]*)\}',t):
        sel=m.group(1).strip().split('\n')[-1].strip(); body=m.group(2)
        if ' ' in sel: continue
        cls=set(c for c in sel.split('.') if c)
        dec=dict((a.strip(),b.strip()) for a,b in re.findall(r'(--[\w-]+)\s*:\s*([^;]+);',body))
        yield m.start(),cls,dec
def uss_look(lk):
    st,md=LOOK[lk]; allowed={'ts-app','ts-theme-default','ts-style-'+st,'ts-mode-'+md}
    bl=[(len(c),pos,d) for pos,c,d in blocks() if c<=allowed]
    bl.sort(key=lambda x:(x[0],x[1])); out={}
    for _,_,d in bl: out.update(d)
    # resolve var()
    def r(v,depth=0):
        if depth>12: return v
        return re.sub(r'var\((--[\w-]+)\)',lambda m:r(out.get(m.group(1),'?'+m.group(1)),depth+1),v)
    return {k:r(v) for k,v in out.items()}
def fmt_col(c,text=None):
    if text: return text
    return 'rgba(%d,%d,%d,%s)'%(round(c['r']*255),round(c['g']*255),round(c['b']*255),('%g'%round(c['a'],3)))
def fmt_sh(v):
    L=[]
    for l in v['layers']:
        s=('inset ' if l.get('inset') else '')+'%gpx %gpx %gpx %gpx '%(l['x'],l['y'],l['blur'],l['spread'])+fmt_col(l['colour'],l.get('colourText') or (('var('+l['colourRole']+')') if l.get('colourRole') else None))
        L.append(s)
    return ', '.join(L) if L else 'none'
def shadows(lk):
    st,md=LOOK[lk]; m=load(); out={}
    def take(tok):
        for s in (tok or {}).get('shadows',[]) or []: out[s['name']]=fmt_sh(s['value'])
    take(m['shared'])
    for x in m['modes']:
        if x['key']==md: take(x['tokens'])
    for s in m['styles']:
        if s['key']==st:
            take(s['shared'])
            for x in s['modes']:
                if x['key']==md: take(x['tokens'])
    return out
def unity(lk):
    u=uss_look(lk); sh=shadows(lk)
    for k,v in sh.items():
        v=re.sub(r'var\((--[\w-]+)\)',lambda m:u.get(m.group(1),'?'),v); u[k]=v
    return u
if __name__=='__main__':
    for lk in LOOK:
        u=unity(lk); print(lk,len(u),u.get('--ts-glass-panel'),'|',u.get('--ts-glass-volume'),'|',u.get('--ts-glass-drop'))
