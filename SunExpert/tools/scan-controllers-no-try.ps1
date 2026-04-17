Param(
    [string]$Root = "D:\repos\SunExpert"
)

Write-Host "Escaneando controllers en: $Root"

Get-ChildItem -Path $Root -Recurse -Filter *Controller.cs -ErrorAction SilentlyContinue |
ForEach-Object {
    $file = $_.FullName
    $text = Get-Content $file -Raw
    # Buscar firmas de métodos públicos que devuelvan IHttpActionResult o IActionResult
    $methodPattern = '(public\s+(async\s+)?(virtual\s+)?\w+\s+(IHttpActionResult|IActionResult)\s+\w+\s*\([^\)]*\)\s*\{)'
    [regex]$rx = $methodPattern
    $matches = $rx.Matches($text)
    foreach ($m in $matches) {
        $start = $m.Index
        # intentar extraer el cuerpo completo del método contando llaves
        $slice = $text.Substring($start)
        $depth = 0
        $endIndex = -1
        for ($i = 0; $i -lt $slice.Length; $i++) {
            if ($slice[$i] -eq '{') { $depth++ }
            if ($slice[$i] -eq '}') { $depth-- }
            if ($depth -eq 0) { $endIndex = $i; break }
        }
        if ($endIndex -gt 0) {
            $methodBody = $slice.Substring(0, $endIndex + 1)
            if (-not ($methodBody -match '\btry\b')) {
                $sig = $m.Value -replace '\s+',' '
                [PSCustomObject]@{
                    File = $file
                    MethodSignature = $sig.Trim()
                }
            }
        }
    }
} | Sort-Object File, MethodSignature | Format-Table -AutoSize