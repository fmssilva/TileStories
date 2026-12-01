"""The TileStories Lab's publish list: the files of one artifact, at the paths the page asks for (README.md, "Publish").

    python tools/publish.py                  the list's summary: each batch's files and size, the total
    python tools/publish.py --json <file>    also writes the files maps, one per publish: {"published/path": "absolute source path"}
    python tools/publish.py --stage <dir>    copies every file to <dir> at its published path (the published layout, for its proof)
Before it writes the maps or stages a file, it runs the build's checks (build.py's CHECKS: the JavaScript syntax check, the structure check, the Unity lint, the theme
ratchet) and refuses, writing nothing, when one fails: an upload is never prepared from a tree the build would fail.

The published layout (the page's relative URLs work from it and from tools/serve.py's folder, which has lab_src/ beside
voicebench/ and music/: the page tries "voicebench/..." and "music/..." first, then "../"):
    tilestories-lab.html                      lab_src/tilestories-lab.html (python build.py)
    assets/...                                lab_src/assets/ (the pictures; the mascot's thumbnails and its models as their
                                              <id>.glb.js scripts, build.py: the host serves no .glb, so the .glb files stay out)
    voicebench/out/voicesets.js, packs.js     the public voice sets (never out-private: Edge, this computer only)
    voicebench/out/<set>/pack-N.js            a set packed by voicebench/pack.py (its MP3s are not published: too many files); a set
                                              of more than PACK_OVER lines is packed here first when its packs are missing or older
                                              than its newest MP3 (packs_fresh: the packs are not in git, so a fresh worktree packs)
    voicebench/out/<set>/<line>.mp3           a set not packed: its files one by one
    music/tracks.js and its tracks            ../music
    sfx/sounds.js and the scenes' MP3s         ../sfx (the earthquake's five sounds: sfx/quake/)
    hero/...                                  ../hero (round P9.4): only the files the media records name (core/media.js, read by
                                              tools/media_check.js --files), never hero/source/ (the photos) nor the scripts; a GLB
                                              as its <name>.glb.js (the host serves no .glb), made in lab_src/stage_hero/ (git
                                              ignored), never written into hero/ (the asset maker's)
The Artifact tool's limits: 16 MB a file, 64 MB and 255 files a publish; more go in another publish to the same url, so the list
is split into batches in this order (the page and its pictures first). A file over 16 MB, one with an extension the host does not
serve (SERVED), or a page not built, fails the list."""
import base64, io, json, os, shutil, subprocess, sys

LAB = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))   # lab_src
sys.path.insert(0, LAB)
import build   # its CHECKS and run_checks(): the build's own checks, one list
ROOT = os.path.dirname(LAB)                                         # the Lab's folder: lab_src, voicebench, music, sfx
sys.path.insert(0, os.path.join(ROOT, 'voicebench'))
sys.dont_write_bytecode = True   # no __pycache__ left in voicebench/
import pack as voicepack   # voicebench/pack.py: a set's MP3s as a few scripts
HERO = os.path.join(ROOT, 'hero')                                   # the asset maker's: read only
HERO_JS = os.path.join(LAB, 'stage_hero')                           # the hero GLBs' scripts, made here
PACK_OVER = 100   # a set of more lines than this goes up as packs (a publish holds 255 files)
FILE_MAX, PUB_MAX, PUB_FILES = 16 * 10 ** 6, 64 * 10 ** 6, 255   # decimal MB: the safer reading of the limits
# the extensions the artifact host serves (no .glb under any type: the models go as their .glb.js scripts); any other fails the list
SERVED = {'.html', '.css', '.js', '.mjs', '.wasm', '.json', '.map', '.txt', '.md', '.csv', '.xml',
          '.png', '.jpg', '.jpeg', '.gif', '.webp', '.svg', '.avif', '.ico', '.woff', '.woff2', '.ttf', '.otf',
          '.mp3', '.wav', '.ogg', '.mp4', '.webm', '.pdf'}


def packs_fresh():
    """every set of more than PACK_OVER MP3s packed, its packs newer than its newest MP3, and out/packs.js listing them all: the packs
    are made files (voicebench/pack.py, not in git), so a fresh worktree or a line recorded since the last pack is packed here"""
    vo = os.path.join(ROOT, 'voicebench', 'out')
    ids, stale = [], not os.path.isfile(os.path.join(vo, 'packs.js'))
    for s in sorted(d for d in os.listdir(vo) if os.path.isdir(os.path.join(vo, d))):
        sd = os.path.join(vo, s)
        mp3 = [os.path.join(sd, f) for f in os.listdir(sd) if f.endswith('.mp3')]
        if len(mp3) <= PACK_OVER:
            continue
        ids.append(s)
        packs = [os.path.join(sd, f) for f in os.listdir(sd) if f.startswith('pack-') and f.endswith('.js')]
        if not packs or min(map(os.path.getmtime, packs)) < max(map(os.path.getmtime, mp3)):
            stale = True
    if stale and ids:
        names = []
        for s in ids:
            names += voicepack.pack(s)[0]
        with open(os.path.join(vo, 'packs.js'), 'w', encoding='utf-8', newline='\n') as f:
            f.write('window.VOICEPACKS=' + json.dumps(names) + ';\n')


# voice sets kept on this computer only (the developer, 2026-11-27: only Ryan · Duarte is rendered and published from now on; the
# Lab version's 256 MiB): their packs stay home, and the published voicesets.js and packs.js leave them out
HOME_ONLY_SETS = {'azure-sonia-raquel'}


def home_only_dropped(src):
    """voicesets.js or packs.js without the HOME_ONLY_SETS, written beside the hero scripts (stage_hero/voice/, not in git); the file
    itself when nothing is dropped"""
    txt = io.open(src, encoding='utf-8').read()
    name = os.path.basename(src)
    if name == 'voicesets.js':
        a = txt.index('sets=') + len('sets=')
        z = txt.index(';sets.forEach')
        sets = json.loads(txt[a:z])
        keep = [s for s in sets if s.get('id') not in HOME_ONLY_SETS]
        if len(keep) == len(sets):
            return src
        txt = txt[:a] + json.dumps(keep, ensure_ascii=False) + txt[z:]
    else:
        a = txt.index('=') + 1
        names = json.loads(txt[a:].strip().rstrip(';'))
        keep = [n for n in names if n.split('/')[0] not in HOME_ONLY_SETS]
        if len(keep) == len(names):
            return src
        txt = txt[:a] + json.dumps(keep) + ';\n'
    dst = os.path.join(HERO_JS, 'voice', name)
    os.makedirs(os.path.dirname(dst), exist_ok=True)
    io.open(dst, 'w', encoding='utf-8', newline='\n').write(txt)
    return dst


def hero_glb_js(pub, glb):
    """the GLB's script at stage_hero/<its published path>.js, the build's form (build.py glb_scripts: it registers the bytes, base64, in
    window.AZ3D_GLB under the model's id, its file name; media/model.js modelClipBytes loads it when the .glb is not served)"""
    js = os.path.join(HERO_JS, *pub.split('/')) + '.js'
    if not os.path.exists(js) or os.path.getmtime(js) < os.path.getmtime(glb):
        os.makedirs(os.path.dirname(js), exist_ok=True)
        m = os.path.basename(glb)[:-len('.glb')]
        io.open(js, 'w', encoding='ascii', newline='\n').write('(window.AZ3D_GLB=window.AZ3D_GLB||{})["%s"]="%s";\n' % (m, base64.b64encode(open(glb, 'rb').read()).decode('ascii')))
    return js


def hero_files():
    """[(published path, source path)]: each hero/ file a media record names, a GLB as its script"""
    out = []
    names = json.loads(subprocess.check_output(['node', os.path.join(LAB, 'tools', 'media_check.js'), '--files'], cwd=LAB, text=True))
    for pub in names:
        rel = pub.split('/')[1:]
        if rel[0] in ('source', 'scripts'):
            sys.exit('%s: a record names a source photo or a script of hero/: they are never published' % pub)
        src = os.path.join(HERO, *rel)
        if not os.path.isfile(src):
            sys.exit('%s: a media record names it, and hero/ lacks it' % pub)
        out.append((pub + '.js', hero_glb_js(pub, src)) if pub.endswith('.glb') else (pub, src))
    return out


def files():
    """[(published path, source path)] in publish order"""
    packs_fresh()
    out = []
    page = os.path.join(LAB, 'tilestories-lab.html')
    if not os.path.isfile(page):
        sys.exit('The page is not built: python build.py')
    out.append(('tilestories-lab.html', page))
    for base, _, fs in sorted(os.walk(os.path.join(LAB, 'assets'))):
        for f in sorted(fs):
            if f.endswith('.glb'):   # the host serves no .glb: its <id>.glb.js goes instead (build.py)
                continue
            src = os.path.join(base, f)
            out.append(('assets/' + os.path.relpath(src, os.path.join(LAB, 'assets')).replace('\\', '/'), src))
    vo = os.path.join(ROOT, 'voicebench', 'out')
    for f in ('voicesets.js', 'packs.js'):
        if os.path.isfile(os.path.join(vo, f)):
            out.append(('voicebench/out/' + f, home_only_dropped(os.path.join(vo, f))))
    for s in sorted(d for d in os.listdir(vo) if os.path.isdir(os.path.join(vo, d)) and d not in HOME_ONLY_SETS):
        sd = os.path.join(vo, s)
        packs = sorted(f for f in os.listdir(sd) if f.startswith('pack-') and f.endswith('.js'))
        for f in packs or sorted(os.listdir(sd)):
            if os.path.isfile(os.path.join(sd, f)):
                out.append(('voicebench/out/%s/%s' % (s, f), os.path.join(sd, f)))
    mu = os.path.join(ROOT, 'music')
    for f in sorted(os.listdir(mu)):
        if os.path.isfile(os.path.join(mu, f)):
            out.append(('music/' + f, os.path.join(mu, f)))
    sf = os.path.join(ROOT, 'sfx')   # the scenes' sounds: sounds.js, each scene's MP3s and the UI cues' WAVs (sfx/ui/) (its sfx.json, the generation log, stays home)
    for base, _, fs in sorted(os.walk(sf)):
        for f in sorted(fs):
            if f == 'sounds.js' or f.endswith('.mp3') or f.endswith('.wav'):
                src = os.path.join(base, f)
                out.append(('sfx/' + os.path.relpath(src, sf).replace('\\', '/'), src))
    out += hero_files()
    return out


def batches(fl):
    """the list in publishes of at most PUB_MAX bytes and PUB_FILES files, in order"""
    out, cur, size = [], [], 0
    for pub, src in fl:
        n = os.path.getsize(src)
        if os.path.splitext(pub)[1].lower() not in SERVED:
            sys.exit('%s: the artifact host does not serve %s files (it serves %s)' % (pub, os.path.splitext(pub)[1] or 'extensionless', ' '.join(sorted(SERVED))))
        if n > FILE_MAX:
            sys.exit('%s is %.1f MB: over the 16 MB a file' % (pub, n / 1e6))
        if cur and (size + n > PUB_MAX or len(cur) >= PUB_FILES):
            out.append(cur)
            cur, size = [], 0
        cur.append((pub, src))
        size += n
    if cur:
        out.append(cur)
    return out


def mb(fl):
    return sum(os.path.getsize(s) for _, s in fl) / 1e6


if __name__ == '__main__':
    if '--json' in sys.argv or '--stage' in sys.argv:
        failed = build.run_checks()
        if failed:
            sys.exit('publish: refused, nothing staged: %s failed (python build.py shows why)' % ', '.join(failed))
    fl = files()
    bs = batches(fl)
    assert not any('out-private' in s for _, s in fl)
    for i, b in enumerate(bs):
        groups = {}
        for pub, src in b:
            g = pub.split('/')[0] if '/' in pub else pub
            if pub.startswith('voicebench/out/') and pub.count('/') > 2:
                g = 'voicebench/out/' + pub.split('/')[2]
            groups.setdefault(g, []).append((pub, src))
        print('publish %d: %d files, %.1f MB' % (i + 1, len(b), mb(b)))
        for g, l in groups.items():
            print('  %-58s %4d files %7.2f MB' % (g, len(l), mb(l)))
    print('total: %d files, %.1f MB, in %d publish(es) to the same url (limits: 16 MB a file, 64 MB and 255 files a publish)' % (len(fl), mb(fl), len(bs)))
    if '--json' in sys.argv:
        p = sys.argv[sys.argv.index('--json') + 1]
        json.dump([{pub: os.path.abspath(src) for pub, src in b} for b in bs], open(p, 'w', encoding='utf-8'), indent=1)
        print('files maps: ' + p)
    if '--stage' in sys.argv:
        d = sys.argv[sys.argv.index('--stage') + 1]
        for pub, src in fl:
            dst = os.path.join(d, *pub.split('/'))
            os.makedirs(os.path.dirname(dst), exist_ok=True)
            shutil.copy2(src, dst)
        print('staged in ' + d)
