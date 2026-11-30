"""M0b, moves only: move every first-party file of move_map.csv with its .meta, create the target folders (with .meta files whose GUIDs
are stable: md5 of the folder path), add the .asmref files that keep today's assemblies whole, rewrite the USS url("/Assets/...")
paths of moved assets, and retire the old folders the move empties. A second phase adds the two new asmdefs (Services, DevTools).

Run with Unity CLOSED, from any folder:
    python move.py --dry-run                 print every action, change nothing
    python move.py                           phase 1: the moves (commit it on its own)
    python move.py --phase asmdefs           phase 2: TileStories.Services + TileStories.DevTools (commit it on its own)
Options: --keep-empty (do not retire the folders the move empties), --force-lock (ignore a stale Temp/UnityLockfile, ONLY when no
Unity.exe is running). The script stages its changes (git mv / git add / git rm); it never commits. It refuses to run when Unity looks
open (Temp/UnityLockfile, or a Unity.exe process) or when `git status` shows any change under the Unity project folder (--allow-dirty
accepts them, for phase 2 run on an uncommitted phase 1).
A log is written beside this script: move_log_<phase>_<time>.txt.
"""
import argparse, csv, datetime, hashlib, json, os, re, subprocess, sys

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.abspath(os.path.join(HERE, '..', '..'))          # .../TileStories (git root)
PROJ = os.path.join(REPO, 'TileStories')                          # the Unity project (Assets/ inside)
F = 'Assets/Framework/'

# ---------------------------------------------------------------- the assemblies
GUID = {
    'TileStories': '9684a9acb0ad15443a3df046d245f1cb',
    'TileStories.Editor': 'f91c6fc492df9514e8897b49a815f663',
    'TileStories.Editor.Tests': '770493e023a8cf8459fb48f904a9be76',
    'TileStories.Editor.Tests.Live': '1407a0c899e059d47af6c703238d9ffd',
    'TileStories.Tests.Runtime': '1913c4c85fd35aa47a898f3e503116e4',
}
SERVICES_ASMDEF = F + 'Services/Runtime/TileStories.Services.asmdef'
DEVTOOLS_ASMDEF = F + 'DevTools/TileStories.DevTools.asmdef'


def stable_guid(path):
    return hashlib.md5(('TileStories.M0b|' + path).encode('utf-8')).hexdigest()


GUID['TileStories.Services'] = stable_guid(SERVICES_ASMDEF)
GUID['TileStories.DevTools'] = stable_guid(DEVTOOLS_ASMDEF)

# phase 1: every folder that leaves an asmdef's tree joins its assembly of today by an .asmref (no assembly changes in phase 1)
ASMREFS_PHASE1 = {
    F + 'Services/Runtime': 'TileStories',                 # phase 2: replaced by the TileStories.Services asmdef
    F + 'Services/Runtime/Ui': 'TileStories',              # TileStories.Services.Ui is M0c's
    F + 'Services/Runtime/Words': 'TileStories',           # the word table names CardConfigData's CardStringEntry (allow-listed)
    F + 'Find/Runtime': 'TileStories',
    F + 'Card/Runtime': 'TileStories',
    F + 'AppShell/Runtime': 'TileStories',
    F + 'DevTools': 'TileStories',                         # phase 2: replaced by the TileStories.DevTools asmdef
    F + 'Wall/Dev': 'TileStories',                         # phase 2: -> TileStories.DevTools
    F + 'Find/Dev': 'TileStories',                         # phase 2: -> TileStories.DevTools
    F + 'Card/Dev': 'TileStories',                         # phase 2: -> TileStories.DevTools
    F + 'DevTools/NamedByRuntime': 'TileStories',          # dev code the runtime or the LivingRoom scene names (allow-listed)
    F + 'Wall/Dev/NamedByRuntime': 'TileStories',
    F + 'Find/Dev/NamedByRuntime': 'TileStories',
    F + 'Card/Dev/NamedByRuntime': 'TileStories',
    F + 'Services/Editor': 'TileStories.Editor',
    F + 'Wall/Editor': 'TileStories.Editor',
    F + 'Card/Editor': 'TileStories.Editor',
    F + 'AppShell/Editor': 'TileStories.Editor',
    F + 'Services/Tests/EditMode': 'TileStories.Editor.Tests',
    F + 'Wall/Tests/EditMode': 'TileStories.Editor.Tests',
    F + 'Find/Tests/EditMode': 'TileStories.Editor.Tests',
    F + 'Card/Tests/EditMode': 'TileStories.Editor.Tests',
    F + 'PoiEditor/Tests/EditMode': 'TileStories.Editor.Tests',
    F + 'AppShell/Tests/EditMode': 'TileStories.Editor.Tests',
    F + 'Services/Tests/PlayMode': 'TileStories.Tests.Runtime',
    F + 'Wall/Tests/PlayMode': 'TileStories.Tests.Runtime',
    F + 'Find/Tests/PlayMode': 'TileStories.Tests.Runtime',
    F + 'Card/Tests/PlayMode': 'TileStories.Tests.Runtime',
}

# phase 2
PHASE2_DELETE_ASMREFS = [F + 'Services/Runtime', F + 'DevTools']          # an asmdef takes their place in the same folder
PHASE2_RETARGET_ASMREFS = {F + 'Wall/Dev': 'TileStories.DevTools', F + 'Find/Dev': 'TileStories.DevTools', F + 'Card/Dev': 'TileStories.DevTools'}
PHASE2_ASMDEFS = {
    SERVICES_ASMDEF: {
        'name': 'TileStories.Services', 'rootNamespace': 'TileStories', 'references': [],
        'includePlatforms': [], 'excludePlatforms': [], 'allowUnsafeCode': False, 'overrideReferences': False, 'precompiledReferences': [],
        'autoReferenced': True, 'defineConstraints': [], 'versionDefines': [], 'noEngineReferences': False,
    },
    DEVTOOLS_ASMDEF: {
        'name': 'TileStories.DevTools', 'rootNamespace': 'TileStories',
        'references': ['GUID:' + GUID['TileStories'], 'TileStories.Services', 'TileStories.LookKit', 'Unity.InputSystem', 'Immersal.Core', 'Unity.TextMeshPro'],
        'includePlatforms': [], 'excludePlatforms': [], 'allowUnsafeCode': False, 'overrideReferences': False, 'precompiledReferences': [],
        'autoReferenced': False, 'defineConstraints': ['UNITY_EDITOR || DEVELOPMENT_BUILD'], 'versionDefines': [], 'noEngineReferences': False,
    },
}
PHASE2_FILES = {
    F + 'DevTools/AssemblyInfo.cs': (
        'using System.Runtime.CompilerServices;\n\n'
        '// The test assemblies read the dev harnesses\' internal seams (OrientationGalleryTests -> OrientationGalleryHarness.SpawnEntry), as they\n'
        '// read the runtime\'s (Wall/Runtime/AssemblyInfo.cs): the same three grants.\n'
        '[assembly: InternalsVisibleTo("TileStories.Editor.Tests")]\n'
        '[assembly: InternalsVisibleTo("TileStories.Editor.Tests.Live")]\n'
        '[assembly: InternalsVisibleTo("TileStories.Tests.Runtime")]\n'),
}
PHASE2_ADD_REFERENCES = {
    F + 'Wall/Runtime/TileStories.asmdef': ['TileStories.Services'],
    F + 'PoiEditor/Editor/TileStories.Editor.asmdef': ['TileStories.Services', 'TileStories.DevTools'],
    F + 'TestKit/EditMode/TileStories.Editor.Tests.asmdef': ['TileStories.Services', 'TileStories.DevTools'],
    F + 'Card/Tests/Live/TileStories.Editor.Tests.Live.asmdef': ['TileStories.Services', 'TileStories.DevTools'],
    F + 'TestKit/PlayMode/TileStories.Tests.asmdef': ['TileStories.Services', 'TileStories.DevTools'],
    'Assets/Apps/LivingRoom/Tests/EditMode/TileStories.LivingRoom.Editor.Tests.asmdef': ['TileStories.Services'],
    'Assets/Apps/LivingRoom/Tests/PlayMode/TileStories.LivingRoom.Tests.asmdef': ['TileStories.Services', 'TileStories.DevTools'],
}
OLD_ROOTS = ['Assets/Framework/Runtime', 'Assets/Framework/Editor', 'Assets/Framework/Tests', 'Assets/Dev']
TEXT_REWRITE_EXT = ('.uss', '.uxml', '.tss')

# ---------------------------------------------------------------- meta templates
META_FOLDER = ('fileFormatVersion: 2\nguid: {g}\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {{}}\n  userData: \n'
               '  assetBundleName: \n  assetBundleVariant: \n')
META_ASMREF = ('fileFormatVersion: 2\nguid: {g}\nAssemblyDefinitionReferenceImporter:\n  externalObjects: {{}}\n  userData: \n'
               '  assetBundleName: \n  assetBundleVariant: \n')
META_ASMDEF = ('fileFormatVersion: 2\nguid: {g}\nAssemblyDefinitionImporter:\n  externalObjects: {{}}\n  userData: \n'
               '  assetBundleName: \n  assetBundleVariant: \n')
META_CS = ('fileFormatVersion: 2\nguid: {g}\nMonoImporter:\n  externalObjects: {{}}\n  serializedVersion: 2\n  defaultReferences: []\n'
           '  executionOrder: 0\n  icon: {{instanceID: 0}}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')


class Runner:
    def __init__(self, dry, log_path):
        self.dry = dry
        self.lines = []
        self.log_path = log_path

    def note(self, s):
        print(s)
        self.lines.append(s)

    def git(self, *args):
        self.note('git ' + ' '.join('"%s"' % a if ' ' in a else a for a in args))
        if not self.dry:
            r = subprocess.run(['git'] + list(args), cwd=PROJ, capture_output=True, text=True)
            if r.returncode != 0:
                self.note('  FAILED: ' + r.stderr.strip())
                self.flush()
                sys.exit('git failed; see the log. Undo with: git reset --hard HEAD (after reading the log)')

    def git_chunked(self, verb, paths, size=60):
        for i in range(0, len(paths), size):
            self.git(verb, '--', *paths[i:i + size])

    def write(self, rel, text):
        self.note('write ' + rel)
        if not self.dry:
            with open(os.path.join(PROJ, rel), 'w', encoding='utf-8', newline='\n') as fh:
                fh.write(text)

    def flush(self):
        if not self.dry:
            with open(self.log_path, 'w', encoding='utf-8') as fh:
                fh.write('\n'.join(self.lines) + '\n')


def abs_(rel):
    return os.path.join(PROJ, rel.replace('/', os.sep))


def preflight(dry, force_lock, allow_dirty=False):
    problems = []
    if os.path.exists(os.path.join(PROJ, 'Temp', 'UnityLockfile')) and not force_lock:
        problems.append('Unity looks open: %s exists (close Unity; delete a stale lockfile only if no Unity.exe runs)' % os.path.join(PROJ, 'Temp', 'UnityLockfile'))
    try:
        tl = subprocess.run(['tasklist', '/FI', 'IMAGENAME eq Unity.exe'], capture_output=True, text=True).stdout
        if 'Unity.exe' in tl:
            problems.append('a Unity.exe process is running')
    except OSError:
        pass
    st = subprocess.run(['git', 'status', '--porcelain', '--untracked-files=all', '--', '.'], cwd=PROJ, capture_output=True, text=True).stdout.strip()
    if st and allow_dirty:
        print('# --allow-dirty: %d changed path(s) under the project accepted (the block\'s own uncommitted phase 1)' % len(st.splitlines()))
    elif st:
        problems.append('git status is not clean under %s:\n    %s' % (PROJ, '\n    '.join(st.splitlines()[:20])))
    for p in problems:
        print(('WOULD REFUSE: ' if dry else 'REFUSED: ') + p)
    if problems and not dry:
        sys.exit(1)
    return problems


def read_map():
    with open(os.path.join(HERE, 'move_map.csv'), encoding='utf-8') as fh:
        rows = list(csv.DictReader(fh))
    moves = [(r['from'], r['to']) for r in rows if r['action'] == 'move']
    with open(os.path.join(HERE, 'folders.txt'), encoding='utf-8') as fh:
        folders = [l.strip() for l in fh if l.strip()]
    return rows, moves, folders


def asmref_name(folder):
    return folder[len(F):].replace('/', '.') + '.asmref'


def existing_guids():
    out = set()
    for root, _, files in os.walk(os.path.join(PROJ, 'Assets')):
        for f in files:
            if f.endswith('.meta'):
                try:
                    m = re.search(r'guid: ([0-9a-f]{32})', open(os.path.join(root, f), encoding='utf-8', errors='ignore').read())
                    if m:
                        out.add(m.group(1))
                except OSError:
                    pass
    return out


def new_meta(run, rel, template, guids):
    g = stable_guid(rel)
    if g in guids:
        sys.exit('GUID collision for %s (%s): pick another seed' % (rel, g))
    guids.add(g)
    run.write(rel + '.meta', template.format(g=g))
    return g


def phase_moves(run, keep_empty):
    rows, moves, folders = read_map()
    run.note('# phase 1, moves: %d files (+ their .meta), %d folders to create, %d stay' % (len(moves), len(folders), len(rows) - len(moves)))
    # checks before any change
    bad = [a for a, b in moves if not os.path.exists(abs_(a)) or not os.path.exists(abs_(a) + '.meta')]
    clash = [b for a, b in moves if os.path.exists(abs_(b))]
    renamed = [(a, b) for a, b in moves if a.rsplit('/', 1)[1] != b.rsplit('/', 1)[1]]
    if bad or clash or renamed:
        sys.exit('map check failed: missing %s, target taken %s, renamed %s' % (bad[:5], clash[:5], renamed[:5]))
    guids = existing_guids()
    # 1. folders, parents first, each with its .meta
    for f in folders:
        if os.path.isdir(abs_(f)):
            continue
        run.note('mkdir ' + f)
        if not run.dry:
            os.makedirs(abs_(f))
        new_meta(run, f, META_FOLDER, guids)
    # 2. moves, grouped by target folder (names never change), each file with its .meta
    groups = {}
    for a, b in moves:
        groups.setdefault(b.rsplit('/', 1)[0], []).append(a)
    for dest in sorted(groups):
        srcs = groups[dest]
        for i in range(0, len(srcs), 40):
            chunk = srcs[i:i + 40]
            args = []
            for s in chunk:
                args += [s, s + '.meta']
            run.git('mv', *args, dest + '/')
    # 3. the .asmref files that keep today's assemblies whole
    for folder, asm in ASMREFS_PHASE1.items():
        rel = folder + '/' + asmref_name(folder)
        if not run.dry and not os.path.isdir(abs_(folder)):
            run.note('skip asmref (no folder) ' + folder)
            continue
        run.write(rel, json.dumps({'reference': 'GUID:' + GUID[asm]}, indent=4) + '\n')
        new_meta(run, rel, META_ASMREF, guids)
    # 4. USS / UXML / TSS paths to moved assets (url("/Assets/...") and the generated theme's header)
    old_to_new = dict(moves)
    for a, b in moves:
        if not b.endswith(TEXT_REWRITE_EXT):
            continue
        src = abs_(a if run.dry else b)
        text = open(src, encoding='utf-8-sig').read()
        new = text
        for path in sorted(set(re.findall(r'Assets/[^"\)\n]*?\.(?:png|jpg|asset|uss|ttf|tss)', text))):
            if path in old_to_new:
                new = new.replace(path, old_to_new[path])
                run.note('rewrite %s: %s -> %s' % (b, path, old_to_new[path]))
        if new != text and not run.dry:
            with open(abs_(b), 'w', encoding='utf-8', newline='') as fh:
                fh.write(new)
    # 5. stage the new files
    run.git_chunked('add', sorted(set([f + '.meta' for f in folders] +
                                      [fo + '/' + asmref_name(fo) for fo in ASMREFS_PHASE1] +
                                      [fo + '/' + asmref_name(fo) + '.meta' for fo in ASMREFS_PHASE1] +
                                      [b for a, b in moves if b.endswith(TEXT_REWRITE_EXT)])))
    # 6. retire the old folders the move emptied (their .meta files are tracked)
    if keep_empty:
        run.note('# --keep-empty: old folders left in place')
    else:
        retire_empty(run, {a for a, b in moves})
    run.note('# phase 1 done. Next: open Unity, let it reimport and compile, run the checks (README), commit, then --phase asmdefs')


def retire_empty(run, moved):
    # a folder is retired when no file stays under it (bottom-up, so a child's .meta goes before its parent is judged)
    tracked = [t for t in subprocess.run(['git', 'ls-files', '--'] + OLD_ROOTS + [r + '.meta' for r in OLD_ROOTS], cwd=PROJ, capture_output=True, text=True).stdout.split('\n') if t]
    staying = [t for t in tracked if not t.endswith('.meta') and t not in moved]
    # git mv / git rm delete a folder they empty but leave that folder's .meta beside it: retire those first (repeat, since each
    # git rm can empty the parent in turn), so the walk below finds only folders that still exist
    changed = not run.dry
    while changed:
        changed = False
        for t in tracked:
            if t.endswith('.meta') and os.path.exists(abs_(t)) and not os.path.exists(abs_(t[:-5])):
                run.git('rm', '-q', '--', t)
                run.note('retired (git removed the folder) ' + t[:-5])
                changed = True
    for root in OLD_ROOTS:
        dirs = []
        for d, sub, files in os.walk(abs_(root)):
            dirs.append(os.path.relpath(d, PROJ).replace(os.sep, '/'))
        for d in sorted(dirs, key=lambda x: -x.count('/')):
            if run.dry:
                if any(t.startswith(d + '/') for t in staying):
                    run.note('KEPT (files stay) ' + d)
                else:
                    run.note('retire (empty after the moves) ' + d)
                continue
            if os.path.isdir(abs_(d)) and not os.listdir(abs_(d)):
                os.rmdir(abs_(d))
                meta = d + '.meta'
                if meta in tracked:
                    run.git('rm', '-q', '--', meta)
                elif os.path.exists(abs_(meta)):
                    os.remove(abs_(meta))
                run.note('retired ' + d)
            elif os.path.isdir(abs_(d)):
                run.note('KEPT (not empty) %s: %s' % (d, os.listdir(abs_(d))[:5]))


def phase_asmdefs(run):
    guids = existing_guids()
    run.note('# phase 2, the two new asmdefs: TileStories.Services (%s), TileStories.DevTools (%s)' % (GUID['TileStories.Services'], GUID['TileStories.DevTools']))
    for folder in PHASE2_DELETE_ASMREFS:
        rel = folder + '/' + asmref_name(folder)
        run.git('rm', '-q', '-f', '--', rel, rel + '.meta')     # -f: phase 1's own .asmref, staged and not yet committed
    for folder, asm in PHASE2_RETARGET_ASMREFS.items():
        run.write(folder + '/' + asmref_name(folder), json.dumps({'reference': 'GUID:' + GUID[asm]}, indent=4) + '\n')
    for rel, body in PHASE2_ASMDEFS.items():
        run.write(rel, json.dumps(body, indent=4) + '\n')
        g = GUID['TileStories.Services' if rel == SERVICES_ASMDEF else 'TileStories.DevTools']
        if g in guids:
            sys.exit('GUID collision for ' + rel)
        run.write(rel + '.meta', META_ASMDEF.format(g=g))
    for rel, text in PHASE2_FILES.items():
        run.write(rel, text)
        new_meta(run, rel, META_CS, guids)
    back = {b: a for a, b in read_map()[1]}
    for rel, refs in PHASE2_ADD_REFERENCES.items():
        path = abs_(rel)
        if run.dry and not os.path.exists(path) and rel in back:
            path = abs_(back[rel])          # a dry run before phase 1: read the asmdef where it is today
        raw = open(path, encoding='utf-8-sig').read()
        data = json.loads(raw)
        added = [r for r in refs if r not in data['references']]
        data['references'] += added
        run.note('references + %s in %s' % (added, rel))
        if not run.dry:
            nl = '\r\n' if '\r\n' in raw else '\n'
            with open(path, 'w', encoding='utf-8', newline='') as fh:
                fh.write(json.dumps(data, indent=4).replace('\n', nl))
    run.git('add', '--', *([f + '/' + asmref_name(f) for f in PHASE2_RETARGET_ASMREFS] + list(PHASE2_ASMDEFS) + [r + '.meta' for r in PHASE2_ASMDEFS]
                          + list(PHASE2_FILES) + [r + '.meta' for r in PHASE2_FILES] + list(PHASE2_ADD_REFERENCES)))
    run.note('# phase 2 done. Next: open Unity, compile (0 error CS, assemblies fresh), the gates, commit')


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument('--dry-run', action='store_true')
    ap.add_argument('--phase', choices=['moves', 'asmdefs'], default='moves')
    ap.add_argument('--keep-empty', action='store_true')
    ap.add_argument('--force-lock', action='store_true')
    ap.add_argument('--allow-dirty', action='store_true', help='phase 2 on an uncommitted phase 1: accept the block\'s own changes')
    a = ap.parse_args()
    stamp = datetime.datetime.now().strftime('%Y%m%d_%H%M%S')
    run = Runner(a.dry_run, os.path.join(HERE, 'move_log_%s_%s.txt' % (a.phase, stamp)))
    run.note('# M0b move.py %s%s, project %s' % (a.phase, ' (DRY RUN: nothing changes)' if a.dry_run else '', PROJ))
    problems = preflight(a.dry_run, a.force_lock, a.allow_dirty)
    if a.phase == 'moves':
        phase_moves(run, a.keep_empty)
    else:
        phase_asmdefs(run)
    if a.dry_run and problems:
        run.note('# DRY RUN: a real run would refuse now (%d problem(s) above)' % len(problems))
    run.flush()


if __name__ == '__main__':
    main()
