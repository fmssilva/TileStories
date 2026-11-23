# The self-test, headless: powershell -ExecutionPolicy Bypass -File tests/runtest8.ps1 [-tabs guide,words] [-single] [-minutes 20]
# No -tabs: every tab, as four walks ONE AFTER ANOTHER (card / guide / places,global,app,library,exp / words, whose walk also works every
# tab's texts: the longest, in an Edge of its own), summed (each tab starts from
# the same state, so the sum is the one walk's result; one walk of every tab, -single, is many times slower: each control costs more the
# longer a walk runs). The walks never run side by side: three headless Edges at once took a 16 GB laptop into swap until it froze.
# -tabs walks only those (the texts come with "words"), each tab list in its own Edge profile and files (dom_<tabs>.txt,
# selftest_<tabs>.json). -hash opens another route instead. The page is opened over the Lab's local http server (tools/serve.py,
# started first if it is not running).
# The page is driven by tests/selftest_walk.js (Playwright, the installed Edge, headless, the walk's own profile): the walk runs in slices
# (editor/selftest.js), so the driver waits for its JSON rather than dumping the page after a fixed virtual time.
# The memory guard (every walk): Edge runs with its JavaScript heap capped (--js-flags=--max-old-space-size=2048); every 10 s the runner
# samples the walk's own Edge processes (its profile's) and the PC's free memory. A process past $procMaxMB, or free memory under
# $freeMinMB, stops that Edge tree at once: "MEMORY: <tabs> stopped at N MB after M min", exit 1; the PC never freezes. -minutes (20 by
# default) stops a walk that runs longer: "TIMEOUT", exit 1. Every walk prints "PEAK: <tabs> N MB (one renderer), M min" and is held to
# its budget ($budgetMB, the largest single Edge process): over it, "OVER BUDGET", exit 2, so a leak shows on the next run.
param([string]$hash = "selftest", [int]$minutes = 20, [string]$tabs = "", [switch]$single)
$procMaxMB = 3000; $freeMinMB = 2000; $budgetMB = 1500
$d = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
if (-not $tabs -and -not $single -and $hash -eq "selftest") {
  & python "$d\tools\serve.py" --ensure | Out-Null
  $me = $MyInvocation.MyCommand.Path; $t0 = Get-Date; $lines = @(); $worst = 0
  foreach ($t in @("card", "guide", "places,global,app,library,exp", "words")) {
    $lines += & powershell -ExecutionPolicy Bypass -File $me -tabs $t -minutes $minutes
    if ($LASTEXITCODE -gt $worst) { $worst = $LASTEXITCODE }
    if ($lines -match '^MEMORY:') { break }
  }
  $sum = $lines | Where-Object { $_ -match '^ok=(\d+) behaviour=(\d+) bad=(\d+)' } | ForEach-Object { , [int[]]@($Matches[1], $Matches[2], $Matches[3]) }
  if (@($sum).Count -ne 4 -or ($lines -match '^TIMEOUT|^no json|^MEMORY:')) { $lines; "INCOMPLETE: a walk did not finish"; exit 1 }
  $lines | Where-Object { $_ -notmatch 'ProtocolLaunch' }
  "ok={0} behaviour={1} bad={2} (four walks, one after another, {3:N1} min)" -f ($sum | ForEach-Object { $_[0] } | Measure-Object -Sum).Sum, ($sum | ForEach-Object { $_[1] } | Measure-Object -Sum).Sum, ($sum | ForEach-Object { $_[2] } | Measure-Object -Sum).Sum, ((Get-Date) - $t0).TotalMinutes
  exit $worst
}
$sfx = ""
if ($tabs -and $hash -eq "selftest") { $hash = "selftest=$tabs"; $sfx = "_" + ($tabs -replace "[^a-z]", "") }
$prof = "edgeprof11$sfx"; $dom = "$d\dom$sfx.txt"; $err = "$d\err$sfx.txt"
& python "$d\tools\serve.py" --ensure | Out-Null
if ($LASTEXITCODE) { "The Lab server did not start: python tools/serve.py"; exit 1 }
Remove-Item $dom, $err -ErrorAction SilentlyContinue
# the page is driven by tests/selftest_walk.js (Playwright, the installed Edge, this walk's own profile): the walk runs in slices, so the
# driver waits for its JSON instead of dumping the page after a fixed time; LAB_PORT is passed on through the environment
$p = Start-Process -FilePath "node" -ArgumentList @("`"$d\tests\selftest_walk.js`"", $hash, "`"$d\$prof`"", $minutes) -PassThru -WindowStyle Hidden -RedirectStandardOutput $dom -RedirectStandardError $err
# this walk's Edge processes: its profile's, every one (the browser, its renderers, its GPU and utility processes)
function Get-WalkEdge { Get-CimInstance Win32_Process -Filter "Name='msedge.exe'" | Where-Object { $_.CommandLine -like "*$prof[ `"]*" } }
function Stop-WalkEdge { Stop-Process -Id $p.Id -Force -ErrorAction SilentlyContinue; Get-WalkEdge | ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue } }
$t0 = Get-Date; $peak = 0; $name = if ($tabs) { $tabs } else { $hash }
$log = "$d\mem$sfx.log"; "time_s,max_process_mb,free_mb" | Set-Content $log
while (-not $p.WaitForExit(10000)) {
  $mins = ((Get-Date) - $t0).TotalMinutes
  $mb = (Get-WalkEdge | ForEach-Object { [int]((Get-Process -Id $_.ProcessId -ErrorAction SilentlyContinue).WorkingSet64 / 1MB) } | Measure-Object -Maximum).Maximum
  $free = [int]((Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory / 1KB)
  if ($mb -gt $peak) { $peak = $mb }
  "{0},{1},{2}" -f [int]((Get-Date) - $t0).TotalSeconds, $mb, $free | Add-Content $log
  if ($mb -gt $procMaxMB -or $free -lt $freeMinMB) { Stop-WalkEdge; "MEMORY: $name stopped at $mb MB after {0:N1} min (free {1} MB)" -f $mins, $free; exit 1 }
  if ($mins -gt $minutes) { Stop-WalkEdge; "TIMEOUT: $name after $minutes min (peak $peak MB)"; exit 1 }
}
$took = ((Get-Date) - $t0).TotalMinutes
$out = @(Get-Content $dom) + @(Get-Content $err)
$out | Where-Object { $_ -match '^CONSOLE|Uncaught|^FAIL' } | Select-Object -First 15
$m = $out | Where-Object { $_ -like 'JSON *' } | Select-Object -First 1
if ($m) {
  $j = $m.Substring(5); $j | Set-Content "$d\selftest$sfx.json" -Encoding utf8
  $o = $j | ConvertFrom-Json; if ($o.pending) { "INCOMPLETE: $($o.pending) had not finished" }
  "ok={0} behaviour={1} bad={2}{3}" -f $o.ok, $o.behaviour, $o.bad.Count, $(if ($tabs) { " (tabs: $tabs)" } else { "" })
  $o.bad | ForEach-Object { "{0} | {1} | {2} = {3} | {4}" -f $_.tab, $_.label, $_.key, $_.v, $_.result } | Select-Object -First 80
  # what each tab cost (editor/selftest.js stTabStat, selftest-texts.js stwStat): the controls' walk per tab, the texts' per tab and language
  if ($o.tabs) { $o.tabs.PSObject.Properties | ForEach-Object { "TAB: {0}, {1} controls, {2} elements, {3} s, heap {4} MB" -f $_.Name, $_.Value.controls, $_.Value.dom, $_.Value.s, $_.Value.heapMB } }
  if ($o.textsBy) { $o.textsBy.PSObject.Properties | ForEach-Object { "TEXTS: {0}, {1} fields, {2} s, heap {3} MB" -f $_.Name, $_.Value.fields, $_.Value.s, $_.Value.heapMB } }
} elseif ($hash -like "selftest*") { if ($out -match '^TIMEOUT') { "TIMEOUT: $name, the walk still pending after $minutes min" } else { "no json" }; exit 1 }
"PEAK: $name $peak MB (one renderer), {0:N1} min" -f $took
if ($peak -gt $budgetMB) { "OVER BUDGET: $name peaked at $peak MB, over the $budgetMB MB budget (a leak?)"; exit 2 }
