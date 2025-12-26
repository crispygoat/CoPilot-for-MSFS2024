@echo off
echo Building and testing SimConnect Bridge...
echo.

cd bridge
echo Building bridge project...
dotnet build --configuration Release
if errorlevel 1 (
    echo Bridge build failed!
    pause
    exit /b 1
)

echo.
echo Bridge built successfully!
echo.
echo Starting test...
echo.

cd ..
dotnet run --project src --configuration Release -- --test-bridge

pause
