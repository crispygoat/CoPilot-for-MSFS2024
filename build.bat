@echo off
echo ╔════════════════════════════════════════╗
echo ║  MSFS Copilot - Manual Build          ║
echo ╚════════════════════════════════════════╝
echo.

echo [1/3] Checking for .NET SDK...
dotnet --version >nul 2>&1
if %ERRORLEVEL% NEQ 0 (
    echo   ✗ .NET SDK not found!
    echo   Please download from: https://dotnet.microsoft.com/download
    pause
    exit /b 1
)
echo   ✓ .NET SDK found
echo.

echo [2/3] Restoring packages...
cd src
dotnet restore
if %ERRORLEVEL% NEQ 0 (
    echo   ✗ Restore failed!
    pause
    exit /b 1
)
echo   ✓ Restore complete
echo.

echo [3/3] Building project...
dotnet build --configuration Release
if %ERRORLEVEL% NEQ 0 (
    echo   ✗ Build failed!
    pause
    exit /b 1
)
echo   ✓ Build successful!
echo.

cd ..
echo ╔════════════════════════════════════════╗
echo ║       Build Complete!                  ║
echo ╚════════════════════════════════════════╝
echo.
echo Next steps:
echo   1. Start MSFS and load into an aircraft
echo   2. Run: start-master.bat
echo.
echo Note: If you get SimConnect errors, you'll need to:
echo   - Copy SimConnect DLLs to the src folder
echo   - See: simconnect-paths.txt for locations
echo.
pause
