param([int]$Seconds = 900, [string]$Out)
Add-Type @"
using System; using System.Runtime.InteropServices; using System.Text;
public static class Fg {
  [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")] public static extern int GetWindowThreadProcessId(IntPtr h, out int pid);
  [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
}
"@
$log = Join-Path $env:LOCALAPPDATA "Unity\Editor\Editor.log"
$last = ""
$end = (Get-Date).AddSeconds($Seconds)
while ((Get-Date) -lt $end) {
  $h = [Fg]::GetForegroundWindow(); $procId = 0; [void][Fg]::GetWindowThreadProcessId($h, [ref]$procId)
  $sb = New-Object System.Text.StringBuilder 256; [void][Fg]::GetWindowText($h, $sb, 256)
  $name = try { (Get-Process -Id $procId -ErrorAction Stop).ProcessName } catch { "?" }
  $key = "$name|$($sb.ToString())"
  if ($key -ne $last) {
    $size = (Get-Item $log).Length
    "{0:HH:mm:ss.fff}`t{1}`t{2}`tlog@{3}" -f (Get-Date), $name, $sb.ToString(), $size | Add-Content -Encoding utf8 $Out
    $last = $key
  }
  Start-Sleep -Milliseconds 400
}
