$ErrorActionPreference = 'Stop'
Push-Location -LiteralPath $PSScriptRoot
try {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    [void](New-Item -ItemType Directory -Path dist -Force)
    & $compiler /nologo /warnaserror /platform:x64 /target:exe /optimize+ /debug- /resource:LICENSE,LICENSE /out:dist\TarkovImeGuard.exe TarkovImeGuard.cs
    if ($LASTEXITCODE -ne 0) { throw 'Compilation failed' }
    & .\dist\TarkovImeGuard.exe --self-test
    if ($LASTEXITCODE -ne 0) { throw 'Self-test failed' }
    $hash = (Get-FileHash -Algorithm SHA256 -LiteralPath dist\TarkovImeGuard.exe).Hash.ToLowerInvariant()
    Set-Content -LiteralPath dist\SHA256SUMS.txt -Encoding ascii -Value "$hash  TarkovImeGuard.exe"
} finally {
    Pop-Location
}
