param(
    [string]$ExePath = "$PSScriptRoot\publish\GitAccountChecker.exe"
)

$TaskName     = "GitAccountChecker_Startup"
$ShortcutDir  = "$env:APPDATA\Microsoft\Windows\Start Menu\Programs"
$ShortcutPath = "$ShortcutDir\GitAccountChecker.lnk"

Write-Host ""
Write-Host "==================================================" -ForegroundColor Cyan
Write-Host "  Git Account Checker - Installer"                  -ForegroundColor Cyan
Write-Host "==================================================" -ForegroundColor Cyan
Write-Host ""

# 1. Verify exe exists
if (-not (Test-Path $ExePath)) {
    Write-Host "ERROR: Executable not found at: $ExePath" -ForegroundColor Red
    exit 1
}
Write-Host "OK: Executable found at $ExePath" -ForegroundColor Green

# 2. Create Start Menu shortcut (required for Windows toast AppUserModelId)
Write-Host "Creating Start Menu shortcut..." -ForegroundColor Cyan
try {
    $shell    = New-Object -ComObject WScript.Shell
    $shortcut = $shell.CreateShortcut($ShortcutPath)
    $shortcut.TargetPath       = $ExePath
    $shortcut.WorkingDirectory = Split-Path $ExePath
    $shortcut.Description      = "Git Account Checker - monitor git identity"
    $shortcut.Save()
    Write-Host "OK: Shortcut created at $ShortcutPath" -ForegroundColor Green
} catch {
    Write-Host "WARNING: Could not create shortcut: $_" -ForegroundColor Yellow
}

# 3. Register Task Scheduler startup task
Write-Host "Registering startup task '$TaskName'..." -ForegroundColor Cyan
try {
    $existing = Get-ScheduledTask -TaskName $TaskName -ErrorAction SilentlyContinue
    if ($existing) {
        Unregister-ScheduledTask -TaskName $TaskName -Confirm:$false
        Write-Host "  (replaced existing task)" -ForegroundColor Gray
    }

    $action   = New-ScheduledTaskAction -Execute $ExePath -WorkingDirectory (Split-Path $ExePath)
    $trigger  = New-ScheduledTaskTrigger -AtLogOn -User "$env:USERDOMAIN\$env:USERNAME"
    $settings = New-ScheduledTaskSettingsSet `
        -ExecutionTimeLimit (New-TimeSpan -Hours 0) `
        -MultipleInstances IgnoreNew `
        -DisallowStartIfOnBatteries:$false `
        -StopIfGoingOnBatteries:$false

    Register-ScheduledTask `
        -TaskName $TaskName `
        -Action   $action `
        -Trigger  $trigger `
        -Settings $settings `
        -RunLevel Highest `
        -Force | Out-Null

    Write-Host "OK: Startup task registered." -ForegroundColor Green
} catch {
    Write-Host "ERROR: Failed to register task: $_" -ForegroundColor Red
}

# 4. Launch now
Write-Host ""
Write-Host "Launching Git Account Checker..." -ForegroundColor Cyan
Stop-Process -Name "GitAccountChecker" -Force -ErrorAction SilentlyContinue
Start-Sleep -Milliseconds 500
Start-Process -FilePath $ExePath
Start-Sleep -Seconds 3

$proc = Get-Process -Name "GitAccountChecker" -ErrorAction SilentlyContinue
if ($proc) {
    Write-Host "OK: Running! PID $($proc.Id) - check your system tray." -ForegroundColor Green
} else {
    Write-Host "ERROR: App did not stay running - check Event Viewer." -ForegroundColor Red
}

Write-Host ""
Write-Host "==================================================" -ForegroundColor Cyan
Write-Host "  Done! App will auto-start at next login."         -ForegroundColor Green
Write-Host "==================================================" -ForegroundColor Cyan
Write-Host ""
