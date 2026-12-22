#!/usr/bin/env bash
T=$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd); W=$(mktemp -d); fails=0; cd "$W" || exit 1
ok() { if eval "$2" >/dev/null; then echo "ok   $1"; else echo "FAIL $1"; fails=$((fails+1)); fi; }
c() { git add -A && git -c user.name=t -c user.email=t@t commit -q -m "$1"; git rev-parse HEAD; }
git init -q -b main .; mkdir -p Assets/A; echo x > Assets/A/a.cs; echo m > Assets/A/a.cs.meta; echo m > Assets/A.meta; B=$(c base)
mkdir -p Assets/A/New; echo y > Assets/A/New/b.cs; echo m > Assets/A/New/b.cs.meta; echo m > Assets/A/New.meta; H=$(c good)
ok "new file + folder with .meta passes" "python $T/meta-check.py $B $H"
git checkout -q -b nometa $B; echo y > Assets/A/c.cs; H=$(c nometa)
ok "new file without .meta refused" "! python $T/meta-check.py $B $H"
git checkout -q -b nodir $B; mkdir -p Assets/A/D; echo y > Assets/A/D/d.cs; echo m > Assets/A/D/d.cs.meta; H=$(c nodir)
ok "new folder without .meta refused" "! python $T/meta-check.py $B $H"
git checkout -q -b orphan $B; git rm -q Assets/A/a.cs; H=$(c orphan)
ok "deleted asset with kept .meta refused" "! python $T/meta-check.py $B $H"
git checkout -q -b gone $B; git rm -q Assets/A/a.cs Assets/A/a.cs.meta Assets/A.meta; H=$(c gone)
ok "asset deleted with its .meta passes" "python $T/meta-check.py $B $H"
git checkout -q -b hidden $B; mkdir -p Assets/A/.x Assets/A/t~; echo 1 > Assets/A/.x/f; echo 1 > Assets/A/t~/f; H=$(c hidden)
ok "hidden and ~ folders need no .meta" "python $T/meta-check.py $B $H"
git checkout -q -b metaonly $B; git rm -q Assets/A/a.cs.meta; H=$(c metaonly)
ok "a .meta deleted alone refused" "! python $T/meta-check.py $B $H"
git checkout -q -b emptydir $B; printf 'fileFormatVersion: 2\nfolderAsset: yes\n' > Assets/A/Empty.meta; H=$(c emptydir)
ok "an empty folder's .meta passes" "python $T/meta-check.py $B $H"
cd / && rm -rf "$W"
[ $fails = 0 ] && echo "meta-check-test VERDICT Passed" || { echo "meta-check-test VERDICT Failed ($fails)"; exit 1; }
