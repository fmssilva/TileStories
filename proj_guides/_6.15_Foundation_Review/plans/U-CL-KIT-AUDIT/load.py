import yaml,sys,json
P=r"C:/Users/franc/Desktop/TileStories/TileStories/Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset"
def load():
    t=open(P,encoding='utf-8').read().split('\n')
    i=[k for k,l in enumerate(t) if l.startswith('MonoBehaviour:')][0]
    return yaml.safe_load('\n'.join(t[i:]))['MonoBehaviour']
if __name__=='__main__':
    m=load()
    print(m.keys())
    print([ (k.get('knob'),k.get('option'),k.get('style')) for k in m['knobs']][:80])
    k=[k for k in m['knobs'] if k.get('style')][0]
    print(json.dumps({x:(type(v).__name__) for x,v in k.items()}))
    print(json.dumps(k['modes'],default=str)[:1500])
    print(json.dumps(k['shared'],default=str)[:800])
    print([md['key'] for md in m['modes']]); print(json.dumps(m['modes'][0]['tokens'],default=str)[:600] if not isinstance(m['modes'][0]['tokens'],list) else m['modes'][0]['tokens'].keys() if isinstance(m['modes'][0]['tokens'],dict) else 'list')
