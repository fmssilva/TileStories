#!/bin/sh
# R3 capture batch under the shared heavy lock: sh tools/lockshoot.sh <jobs.json> <outdir>  (waits while another owner holds it)
L=C:/Users/franc/AppData/Local/Temp/ts_heavy.lock
until mkdir "$L" 2>/dev/null; do python -c "import time;time.sleep(10)"; done
echo "R3 ontap" > "$L/owner.txt"
node tools/shoot.js "$1" "$2"; rc=$?
rm -rf "$L"
exit $rc
