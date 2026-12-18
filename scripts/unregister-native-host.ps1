param([ValidateSet('Chrome','Edge','Chromium')][string]$Browser = 'Chrome')

$regSubKey = switch ($Browser) {
    'Chrome'   { 'Software\Google\Chrome\NativeMessagingHosts\com.chipher.autofill' }
    'Edge'     { 'Software\Microsoft\Edge\NativeMessagingHosts\com.chipher.autofill' }
    'Chromium' { 'Software\Chromium\NativeMessagingHosts\com.chipher.autofill' }
}
Remove-Item -Path "HKCU:\$regSubKey" -ErrorAction SilentlyContinue
Remove-Item (Join-Path $env:LOCALAPPDATA "Chipher\com.chipher.autofill.json") -ErrorAction SilentlyContinue
Write-Host "✔ Unregistered."