# MSFS Copilot Setup Script
# This script helps you set up SimConnect automatically

Write-Host "╔════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║  MSFS Copilot - Setup Script          ║" -ForegroundColor Cyan
Write-Host "╚════════════════════════════════════════╝" -ForegroundColor Cyan
Write-Host ""

# Function to find SimConnect
function Find-SimConnect {
    $searchPaths = @(
        # MSFS 2020 - Steam
        "C:\Program Files (x86)\Steam\steamapps\common\MicrosoftFlightSimulator",

        # MSFS 2024
        "C:\Program Files\Microsoft Flight Simulator 2024",

        # MSFS SDK
        "C:\MSFS SDK\SimConnect SDK\lib\managed",

        # System directories
        "$env:SystemRoot\System32",
        "$env:SystemRoot\SysWOW64"
    )

    # Search Microsoft Store installations
    $storeApps = "C:\Program Files\WindowsApps"
    if (Test-Path $storeApps) {
        $msfsStoreInstalls = Get-ChildItem $storeApps -Filter "Microsoft.FlightSimulator*" -Directory -ErrorAction SilentlyContinue
        foreach ($install in $msfsStoreInstalls) {
            $searchPaths += $install.FullName
        }
    }

    foreach ($path in $searchPaths) {
        if (Test-Path $path) {
            # Look for the managed DLL
            $managedDll = Get-ChildItem -Path $path -Filter "Microsoft.FlightSimulator.SimConnect.dll" -Recurse -ErrorAction SilentlyContinue | Select-Object -First 1
            $nativeDll = Get-ChildItem -Path $path -Filter "SimConnect.dll" -Recurse -ErrorAction SilentlyContinue | Select-Object -First 1

            if ($managedDll) {
                return @{
                    Found = $true
                    ManagedPath = $managedDll.FullName
                    NativePath = if ($nativeDll) { $nativeDll.FullName } else { $null }
                    Location = $path
                }
            }
        }
    }

    return @{ Found = $false }
}

# Check for .NET SDK
Write-Host "[1/4] Checking for .NET SDK..." -ForegroundColor Yellow
$dotnetVersion = & dotnet --version 2>$null
if ($LASTEXITCODE -eq 0) {
    Write-Host "  ✓ .NET SDK found: $dotnetVersion" -ForegroundColor Green
} else {
    Write-Host "  ✗ .NET SDK not found!" -ForegroundColor Red
    Write-Host "  Please download from: https://dotnet.microsoft.com/download" -ForegroundColor Red
    Write-Host ""
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host ""

# Search for SimConnect
Write-Host "[2/4] Searching for SimConnect..." -ForegroundColor Yellow
$simConnect = Find-SimConnect

if ($simConnect.Found) {
    Write-Host "  ✓ SimConnect found!" -ForegroundColor Green
    Write-Host "    Location: $($simConnect.Location)" -ForegroundColor Gray
    Write-Host ""

    # Ask if user wants to copy to project
    Write-Host "Would you like to copy SimConnect DLLs to the project folder?" -ForegroundColor Yellow
    Write-Host "This makes the app portable and easier to distribute." -ForegroundColor Gray
    $response = Read-Host "(Y/N)"

    if ($response -eq "Y" -or $response -eq "y") {
        $srcDir = Join-Path $PSScriptRoot "src"

        try {
            Copy-Item $simConnect.ManagedPath -Destination $srcDir -Force
            Write-Host "  ✓ Copied Microsoft.FlightSimulator.SimConnect.dll" -ForegroundColor Green

            if ($simConnect.NativePath) {
                Copy-Item $simConnect.NativePath -Destination $srcDir -Force
                Write-Host "  ✓ Copied SimConnect.dll" -ForegroundColor Green
            }

            Write-Host ""
        } catch {
            Write-Host "  ✗ Failed to copy files: $_" -ForegroundColor Red
            Write-Host "  You may need to run this script as Administrator" -ForegroundColor Yellow
            Write-Host ""
        }
    }
} else {
    Write-Host "  ⚠ SimConnect not found automatically" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Manual setup required:" -ForegroundColor Yellow
    Write-Host "1. Find SimConnect DLLs in your MSFS installation" -ForegroundColor Gray
    Write-Host "2. Copy these files to the 'src' folder:" -ForegroundColor Gray
    Write-Host "   - Microsoft.FlightSimulator.SimConnect.dll" -ForegroundColor Gray
    Write-Host "   - SimConnect.dll" -ForegroundColor Gray
    Write-Host ""
    Write-Host "Or download MSFS SDK (free): https://docs.flightsimulator.com/" -ForegroundColor Gray
    Write-Host ""
}

# Build the project
Write-Host "[3/4] Building the project..." -ForegroundColor Yellow
$srcDir = Join-Path $PSScriptRoot "src"
Push-Location $srcDir

Write-Host "  Running: dotnet restore..." -ForegroundColor Gray
& dotnet restore 2>&1 | Out-Null

Write-Host "  Running: dotnet build..." -ForegroundColor Gray
$buildOutput = & dotnet build --configuration Release 2>&1
$buildSuccess = $LASTEXITCODE -eq 0

Pop-Location

if ($buildSuccess) {
    Write-Host "  ✓ Build successful!" -ForegroundColor Green
} else {
    Write-Host "  ✗ Build failed!" -ForegroundColor Red
    Write-Host ""
    Write-Host "Build output:" -ForegroundColor Gray
    Write-Host $buildOutput -ForegroundColor Gray
    Write-Host ""
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host ""

# Final instructions
Write-Host "[4/4] Setup complete!" -ForegroundColor Green
Write-Host ""
Write-Host "╔════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║           How to Use                   ║" -ForegroundColor Cyan
Write-Host "╚════════════════════════════════════════╝" -ForegroundColor Cyan
Write-Host ""
Write-Host "Master (Pilot Flying):" -ForegroundColor Yellow
Write-Host "  1. Start MSFS and load into an aircraft" -ForegroundColor Gray
Write-Host "  2. Run: .\start-master.bat" -ForegroundColor Gray
Write-Host "  3. Share your IP address with the other player" -ForegroundColor Gray
Write-Host ""
Write-Host "Slave (Pilot Monitoring):" -ForegroundColor Yellow
Write-Host "  1. Start MSFS and load the SAME aircraft" -ForegroundColor Gray
Write-Host "  2. Run: .\start-slave.bat" -ForegroundColor Gray
Write-Host "  3. Enter the master's IP address" -ForegroundColor Gray
Write-Host ""
Write-Host "To find your IP address, run: ipconfig" -ForegroundColor Gray
Write-Host ""
Read-Host "Press Enter to exit"
