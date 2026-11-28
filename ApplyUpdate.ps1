param([int]$ParentId, [Parameter(Mandatory=$true)][string]$InstallDirectory)
$ErrorActionPreference = 'Stop'
$job = $PSScriptRoot
$stage = Join-Path $job 'package'
$backup = Join-Path $job 'backup'
$result = Join-Path $InstallDirectory '.updates\result.txt'
$changed = @()
$started = $false
function FileHash([string]$path) {
    $stream = [IO.File]::OpenRead($path)
    $sha = [Security.Cryptography.SHA256]::Create()
    try { return [BitConverter]::ToString($sha.ComputeHash($stream)) }
    finally { $sha.Dispose(); $stream.Dispose() }
}
try {
    $parent = Get-Process -Id $ParentId -ErrorAction SilentlyContinue
    if ($parent -and !$parent.WaitForExit(120000)) { throw '桌宠未退出，未替换任何文件。' }
    # All destinations are direct children. Do not remove the game directory or user data.
    $files = @(Get-ChildItem -LiteralPath $stage -File | Where-Object { $_.Name -eq 'CatFishing.exe' -or $_.Extension -eq '.png' })
    if (!($files | Where-Object Name -eq 'CatFishing.exe')) { throw '缺少更新程序。' }
    New-Item -ItemType Directory -Path $backup | Out-Null
    foreach ($file in $files) {
        $destination = Join-Path $InstallDirectory $file.Name
        if (Test-Path -LiteralPath $destination) { Copy-Item -LiteralPath $destination -Destination (Join-Path $backup $file.Name) }
    }
    foreach ($name in @('save.json','save.json.bak')) {
        $save = Join-Path $InstallDirectory $name
        if (Test-Path -LiteralPath $save) { Copy-Item -LiteralPath $save -Destination (Join-Path $backup $name) }
    }
    foreach ($file in $files) {
        $destination = Join-Path $InstallDirectory $file.Name
        $incoming = Join-Path $job 'incoming.tmp'
        Copy-Item -LiteralPath $file.FullName -Destination $incoming -Force
        if (Test-Path -LiteralPath $destination) { [IO.File]::Replace($incoming,$destination,(Join-Path $backup $file.Name)) }
        else { [IO.File]::Move($incoming,$destination) }
        $changed += $file.Name
        if ((FileHash $file.FullName) -ne (FileHash (Join-Path $InstallDirectory $file.Name))) { throw ('文件校验失败：' + $file.Name) }
    }
    Set-Content -LiteralPath $result -Value '更新完成，存档已保留。旧版本和存档备份位于 .updates。' -Encoding UTF8
    $started = $true
    Start-Process -FilePath (Join-Path $InstallDirectory 'CatFishing.exe') -WorkingDirectory $InstallDirectory
} catch {
    $failure = $_.Exception.Message
    $restoreErrors = @()
    foreach ($name in $changed) {
        try {
            $old = Join-Path $backup $name
            $destination = Join-Path $InstallDirectory $name
            if (Test-Path -LiteralPath $old) { Copy-Item -LiteralPath $old -Destination $destination -Force }
            elseif (Test-Path -LiteralPath $destination) { Remove-Item -LiteralPath $destination }
        } catch { $restoreErrors += $_.Exception.Message }
    }
    $message = '更新失败：' + $failure
    if ($restoreErrors.Count) { $message += '；部分文件未能恢复，请从备份目录手动恢复：' + $backup }
    else { $message += '；旧版本已保留，存档未替换。' }
    Set-Content -LiteralPath $result -Value $message -Encoding UTF8
    if (!$parent -or $parent.HasExited) {
        if (!$restoreErrors.Count -and !$started) { Start-Process -FilePath (Join-Path $InstallDirectory 'CatFishing.exe') -WorkingDirectory $InstallDirectory }
    }
    exit 1
}
