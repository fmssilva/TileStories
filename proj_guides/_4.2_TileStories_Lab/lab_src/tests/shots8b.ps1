$d = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$edge = "C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"
& python "$d\tools\serve.py" --ensure | Out-Null
$labPort = if ($env:LAB_PORT) { $env:LAB_PORT } else { "8642" }
$base = "http://localhost:$labPort/lab_src/tilestories-lab.html#dcshot="
$kinds = @("quick_facts", "status", "actions", "timeline", "compare_points", "dialogue", "hotspot_image", "video", "knowledge_check", "poll", "collect", "feedback", "place_in_ar", "wall_locator", "today_map", "related", "sources", "nav_contents")
New-Item -ItemType Directory -Force "$d\caps8b" | Out-Null
$i = 0
foreach ($k in $kinds) {
  $i++
  $url = $base + [uri]::EscapeDataString($k)
  $p = Start-Process -FilePath $edge -ArgumentList @('--headless=new', '--disable-gpu', '--window-size=1400,1250', '--virtual-time-budget=3000', "--user-data-dir=$d\edgeprof13", "--screenshot=$d\caps8b\k$i.png", $url) -PassThru -WindowStyle Hidden
  $p.WaitForExit(90000) | Out-Null
}
Get-ChildItem "$d\caps8b\*.png" | Measure-Object | Select-Object Count
