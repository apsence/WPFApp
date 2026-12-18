param(
    [Parameter(Mandatory=$true)][string]$ExtensionId,
    [ValidateSet('Debug','Release')][string]$Configuration = 'Debug',
    [ValidateSet('Chrome','Edge','Chromium')][string]$Browser = 'Chrome'
)

$root = Split-Path -Parent $PSScriptRoot
$tfm = 'net10.0'
$exe = Join-Path $root "Chipher.NativeHost\bin\$Configuration\$tfm\Chipher.NativeHost.exe"

if (-not (Test-Path $exe)) {
    Write-Error "Native host не найден: $exe. Сначала: dotnet build -c $Configuration"
    exit 1
}

$templatePath = Join-Path $root "native-host-manifest\com.chipher.autofill.json.template"
$template = Get-Content $templatePath -Raw

# Экранируем обратные слэши для JSON и подставляем плейсхолдеры
$exeJson = $exe -replace '\\', '\\'
$manifest = $template -replace '\$\{NATIVE_HOST_EXE\}', $exeJson `
                       -replace '\$\{EXTENSION_ID\}', $ExtensionId

# ВАЖНО: UTF-8 без BOM — иначе Chrome не распарсит
$outDir = Join-Path $env:LOCALAPPDATA "Chipher"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$outManifest = Join-Path $outDir "com.chipher.autofill.json"
[IO.File]::WriteAllText($outManifest, $manifest, [Text.UTF8Encoding]::new($false))

# Реестр — ключ зависит от браузера
$regSubKey = switch ($Browser) {
    'Chrome'   { 'Software\Google\Chrome\NativeMessagingHosts\com.chipher.autofill' }
    'Edge'     { 'Software\Microsoft\Edge\NativeMessagingHosts\com.chipher.autofill' }
    'Chromium' { 'Software\Chromium\NativeMessagingHosts\com.chipher.autofill' }
}

New-Item -Path "HKCU:\$regSubKey" -Force | Out-Null
Set-ItemProperty -Path "HKCU:\$regSubKey" -Name '(Default)' -Value $outManifest

Write-Host "✔ Manifest:  $outManifest"
Write-Host "✔ Exe:       $exe"
Write-Host "✔ Registry:  HKCU\$regSubKey"
Write-Host "→ Перезапусти $Browser (все окна) и проверь sendNativeMessage в DevTools."