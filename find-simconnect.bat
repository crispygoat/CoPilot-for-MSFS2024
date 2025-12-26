@echo off
echo Searching for SimConnect DLLs...
echo.

echo Checking common locations:
echo.

echo [1] Steam MSFS 2020:
if exist "C:\Program Files (x86)\Steam\steamapps\common\MicrosoftFlightSimulator\Microsoft.FlightSimulator.SimConnect.dll" (
    echo   FOUND: C:\Program Files (x86)\Steam\steamapps\common\MicrosoftFlightSimulator\
    set FOUND_PATH=C:\Program Files (x86)\Steam\steamapps\common\MicrosoftFlightSimulator
    goto :found
) else (
    echo   Not found
)
echo.

echo [2] MSFS 2024:
if exist "C:\Program Files\Microsoft Flight Simulator 2024\Microsoft.FlightSimulator.SimConnect.dll" (
    echo   FOUND: C:\Program Files\Microsoft Flight Simulator 2024\
    set FOUND_PATH=C:\Program Files\Microsoft Flight Simulator 2024
    goto :found
) else (
    echo   Not found
)
echo.

echo [3] MSFS SDK:
if exist "C:\MSFS SDK\SimConnect SDK\lib\managed\Microsoft.FlightSimulator.SimConnect.dll" (
    echo   FOUND: C:\MSFS SDK\SimConnect SDK\lib\managed\
    set FOUND_PATH=C:\MSFS SDK\SimConnect SDK\lib\managed
    goto :found
) else (
    echo   Not found
)
echo.

echo [4] System32:
if exist "C:\Windows\System32\Microsoft.FlightSimulator.SimConnect.dll" (
    echo   FOUND: C:\Windows\System32\
    set FOUND_PATH=C:\Windows\System32
    goto :found
) else (
    echo   Not found
)
echo.

echo SimConnect not found in common locations!
echo.
echo Please do one of the following:
echo   1. Install MSFS 2020 or 2024
echo   2. Download MSFS SDK (free): https://docs.flightsimulator.com/
echo   3. Manually find the DLL and copy to src folder
echo.
echo Looking for these files:
echo   - Microsoft.FlightSimulator.SimConnect.dll
echo   - SimConnect.dll
echo.
pause
exit /b 1

:found
echo.
echo ╔════════════════════════════════════════╗
echo ║   SimConnect Found!                    ║
echo ╚════════════════════════════════════════╝
echo.
echo Location: %FOUND_PATH%
echo.
echo Copying to project...
copy "%FOUND_PATH%\Microsoft.FlightSimulator.SimConnect.dll" "src\" >nul 2>&1
if %ERRORLEVEL% EQU 0 (
    echo   ✓ Copied Microsoft.FlightSimulator.SimConnect.dll
) else (
    echo   ✗ Failed to copy (try running as Administrator)
)

copy "%FOUND_PATH%\SimConnect.dll" "src\" >nul 2>&1
if %ERRORLEVEL% EQU 0 (
    echo   ✓ Copied SimConnect.dll
) else (
    echo   (SimConnect.dll not found at this location - may not be needed)
)

echo.
echo Done! Now run: build.bat
echo.
pause
