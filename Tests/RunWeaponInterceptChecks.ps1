# Unity editörünü başlatmaz; kurulum içindeki derleyici ve .NET çalıştırıcısını kullanır.
# Farklı Unity kurulumu için -UnityData parametresiyle Editor/Data klasörü verilebilir.
param(
    [string]$UnityData = 'C:\Program Files\Unity\Hub\Editor\6000.3.10f1\Editor\Data'
)
# PowerShell hatasında devam edip yanlış bir başarı sonucu üretme.
$ErrorActionPreference = 'Stop'
# Betiğin konumundan proje kökünü bul; derleme çıktılarını Assets dışında Temp'e yaz.
$project = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$output = Join-Path $project 'Temp/WeaponLeadValidation'
New-Item -ItemType Directory -Force -Path $output | Out-Null
# dotnet programı csc.dll derleyicisini çalıştırır; UnityEngine dosyaları tür referanslarını sağlar.
$dotnet = Join-Path $UnityData 'NetCoreRuntime/dotnet.exe'
$compiler = Join-Path $UnityData 'DotNetSdkRoslyn/csc.dll'
# Varsayılan sistem referansları yerine Unity'nin netstandard/UnityEngine referanslarını açıkça ver.
$refs = @('-nologo', '-langversion:9.0', '-nostdlib+')
$refs += Get-ChildItem (Join-Path $UnityData 'NetStandard/ref/2.1.0') -Filter *.dll |
    ForEach-Object { '-r:"' + $_.FullName + '"' }
$refs += Get-ChildItem (Join-Path $UnityData 'Managed/UnityEngine') -Filter *.dll |
    ForEach-Object { '-r:"' + $_.FullName + '"' }

# Önce bütün oyun scriptlerini kütüphane olarak derle; bu adım kodu oyun olarak çalıştırmaz.
$gameArgs = $refs + @('-target:library', ('-out:"' + (Join-Path $output 'GameScripts.dll') + '"'))
$gameArgs += Get-ChildItem (Join-Path $project 'Assets/Scripts') -Recurse -Filter *.cs |
    ForEach-Object { '"' + $_.FullName + '"' }
# .rsp dosyası uzun argüman listesini saklar; @dosya sözdizimiyle derleyiciye aktarılır.
$gameRsp = Join-Path $output 'game-compile.rsp'
Set-Content -LiteralPath $gameRsp -Value $gameArgs
& $dotnet $compiler "@$gameRsp"
if ($LASTEXITCODE -ne 0) { throw 'Game script compilation failed.' }

# Test programını gerçek ProjectileIntercept.cs ile derle; hesabın test için yazılmış kopyası yoktur.
$testArgs = $refs + @('-target:exe', ('-out:"' + (Join-Path $output 'WeaponInterceptChecks.dll') + '"'),
    ('"' + (Join-Path $project 'Assets/Scripts/Weapons/ProjectileIntercept.cs') + '"'),
    ('"' + (Join-Path $PSScriptRoot 'WeaponInterceptChecks.cs') + '"'))
$testRsp = Join-Path $output 'test-compile.rsp'
Set-Content -LiteralPath $testRsp -Value $testArgs
& $dotnet $compiler "@$testRsp"
if ($LASTEXITCODE -ne 0) { throw 'Intercept check compilation failed.' }

# Vector3 türünü çalıştırmak için gereken Unity kütüphanelerini test çıktısının yanına kopyala.
foreach ($dll in @('UnityEngine.CoreModule.dll', 'UnityEngine.SharedInternalsModule.dll')) {
    Copy-Item -LiteralPath (Join-Path $UnityData "Managed/UnityEngine/$dll") -Destination $output -Force
}
# .NET'e hangi çalışma sürümünü kullanacağını bildir; ardından testteki Main metodunu çalıştır.
Set-Content -LiteralPath (Join-Path $output 'WeaponInterceptChecks.runtimeconfig.json') -Value '{"runtimeOptions":{"tfm":"net6.0","framework":{"name":"Microsoft.NETCore.App","version":"6.0.21"}}}'
& $dotnet (Join-Path $output 'WeaponInterceptChecks.dll')
# Test programı hata koduyla bittiyse bu betik de başarısız sayılır.
if ($LASTEXITCODE -ne 0) { throw 'Intercept checks failed.' }
