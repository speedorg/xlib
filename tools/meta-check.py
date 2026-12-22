#!/usr/bin/env python3
"""Every file or folder needs its .meta, every .meta its file.
    meta-check.py <base> <head>
    meta-check.py --tree <ref>"""
import subprocess, sys, posixpath

def git(*a): return subprocess.run(['git', '-c', 'core.quotePath=false', *a], capture_output=True, text=True, encoding='utf-8', check=True).stdout

def ignored(p):   # Unity skips these names: hidden, ~-suffixed, cvs, .tmp (no .meta); StreamingAssets keeps dot names
    sa = p.startswith('Assets/StreamingAssets/')
    return any((n.startswith('.') and not sa) or n.endswith('~') or n.lower() == 'cvs' or n.endswith('.tmp') for n in p.split('/'))

def tree(ref):
    files = set(f for f in git('ls-tree', '-r', '--name-only', ref, '--', 'Assets').splitlines() if not ignored(f))
    dirs = set()
    for f in files:
        d = posixpath.dirname(f)
        while d and d != 'Assets': dirs.add(d); d = posixpath.dirname(d)
    return files, dirs

def problems(head, paths=None):
    files, dirs = tree(head); out = []
    assets = (files | dirs)
    for p in sorted(paths if paths is not None else assets):
        if ignored(p) or not p.startswith('Assets/'): continue
        if p.endswith('.meta'):
            a = p[:-5]
            if p in files and a not in assets and 'folderAsset: yes' not in git('show', f'{head}:{p}'):   # an empty folder keeps its .meta
                out.append(f'orphan .meta (no asset): {p}')
        elif p in assets and p + '.meta' not in files: out.append(f'missing .meta: {p}.meta')
        elif p not in assets and p + '.meta' in files and 'folderAsset: yes' not in git('show', f'{head}:{p}.meta'):
            out.append(f'asset deleted, .meta kept: {p}.meta')
    return out

if __name__ == '__main__':
    if sys.argv[1] == '--tree': bad = problems(sys.argv[2])
    else:
        base, head = sys.argv[1], sys.argv[2]
        ch = [l.split('\t') for l in git('diff', '--name-status', '--no-renames', base, head, '--', 'Assets').splitlines()]
        paths = set()
        for st, p in ((c[0], c[-1]) for c in ch):
            paths.add(p)
            paths.add(p[:-5] if p.endswith('.meta') else p + '.meta')   # a .meta deleted alone leaves its asset without one
            d = posixpath.dirname(p)   # a new folder needs its own .meta
            while d and d != 'Assets': paths.add(d); d = posixpath.dirname(d)
        bad = problems(head, paths)
    for b in bad: print(b)
    sys.exit(1 if bad else 0)
