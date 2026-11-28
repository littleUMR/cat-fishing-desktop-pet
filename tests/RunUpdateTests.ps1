$ErrorActionPreference='Stop'
$source=Split-Path $PSScriptRoot -Parent
$root=Join-Path (Split-Path $source -Parent) ('验证\update-'+[Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $root | Out-Null
$csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$testExe=Join-Path $root 'PackageUpdateTest.exe'
& $csc /nologo /out:$testExe /reference:System.IO.Compression.dll /reference:System.IO.Compression.FileSystem.dll (Join-Path $source 'PackageUpdate.cs') (Join-Path $PSScriptRoot 'PackageUpdateTest.cs')
if($LASTEXITCODE){throw 'Test build failed'}
& $testExe $root (Join-Path $source 'CatFishing.exe')
if($LASTEXITCODE){throw 'Package tests failed'}
function Assert($condition,$message){if(!$condition){throw $message}}
$stub=Join-Path $root 'stub.cs'
@'
using System;using System.IO;class Stub{static void Main(){File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"restarted.txt"),"started");}}
'@ | Set-Content -LiteralPath $stub -Encoding UTF8
foreach($mode in @('success','locked','backup-failure')){
 $install=Join-Path $root $mode
 $job=Join-Path $install '.updates\job'
 $stage=Join-Path $job 'package'
 New-Item -ItemType Directory -Path $stage | Out-Null
 $exe=Join-Path $install 'CatFishing.exe'
 & $csc /nologo /target:winexe /out:$exe $stub
 if($LASTEXITCODE){throw 'Stub build failed'}
 $oldExe=(Get-FileHash -LiteralPath $exe).Hash
 $newStub=Join-Path $root 'new-stub.cs'
 [IO.File]::WriteAllText($newStub,[IO.File]::ReadAllText($stub).Replace('"started"','"new version"'))
 $newExe=Join-Path $stage 'CatFishing.exe'
 & $csc /nologo /target:winexe /out:$newExe $newStub
 if($LASTEXITCODE){throw 'New stub build failed'}
 $art=Join-Path $install 'cat.png'
 [IO.File]::WriteAllText($art,'old art')
 [IO.File]::WriteAllText((Join-Path $stage 'cat.png'),'new art')
 [IO.File]::WriteAllText((Join-Path $install 'save.json'),'{"Coins":1234,"Nickname":"测试小猫"}')
 [IO.File]::WriteAllText((Join-Path $install 'save.json.bak'),'previous save')
 $before=(Get-FileHash -LiteralPath (Join-Path $install 'save.json')).Hash
 Copy-Item -LiteralPath (Join-Path $source 'ApplyUpdate.ps1') -Destination (Join-Path $job 'ApplyUpdate.ps1')
 if($mode -eq 'backup-failure'){[IO.File]::WriteAllText((Join-Path $job 'backup'),'blocked')}
 $held=$null
 if($mode -eq 'locked'){
  # Permit backup reads, reject writes, and force failure after the EXE has been replaced.
  $held=[IO.File]::Open($art,[IO.FileMode]::Open,[IO.FileAccess]::Read,[IO.FileShare]::Read)
 }
 try{
  $arguments='-NoProfile -ExecutionPolicy Bypass -File "'+(Join-Path $job 'ApplyUpdate.ps1')+'" -ParentId 2147483647 -InstallDirectory "'+$install+'"'
  $worker=Start-Process powershell.exe -ArgumentList $arguments -WindowStyle Hidden -PassThru -Wait -RedirectStandardError (Join-Path $install 'stderr.txt')
 }finally{if($held){$held.Dispose()}}
 Assert ((Get-FileHash -LiteralPath (Join-Path $install 'save.json')).Hash -eq $before) 'Save changed'
 Assert ([IO.File]::ReadAllText((Join-Path $install 'save.json.bak')) -eq 'previous save') 'Save backup changed'
 if($mode -eq 'success'){
  Assert ($worker.ExitCode -eq 0) 'Update failed'
  Assert ([IO.File]::ReadAllText($art) -eq 'new art') 'Art not replaced'
  Assert ((Get-FileHash -LiteralPath (Join-Path $job 'backup\save.json')).Hash -eq $before) 'No save snapshot'
 }else{
  Assert ($worker.ExitCode -eq 1) 'Failure not reported'
  Assert ([IO.File]::ReadAllText($art) -eq 'old art') 'Old art not preserved'
  Assert ((Get-FileHash -LiteralPath $exe).Hash -eq $oldExe) 'Old EXE not restored'
 }
 $deadline=[DateTime]::UtcNow.AddSeconds(5)
 while(!(Test-Path -LiteralPath (Join-Path $install 'restarted.txt')) -and [DateTime]::UtcNow -lt $deadline){Start-Sleep -Milliseconds 100}
 $status=[IO.File]::ReadAllText((Join-Path $install '.updates\result.txt'))
 Assert (Test-Path -LiteralPath (Join-Path $install 'restarted.txt')) 'Restart failed'
 if($mode -ne 'success'){Assert ($status -match '旧版本已保留') 'Missing rollback diagnostic'}
 Write-Output ('PASS worker '+$mode+' / save hash '+$before)
}
Write-Output ('Evidence: '+$root)
