@echo off
echo ╔════════════════════════════════════════╗
echo ║  SimConnect Bridge - Client Test      ║
echo ╚════════════════════════════════════════╝
echo.
echo Prerequisites:
echo   [1] MSFS is running and loaded into aircraft
echo   [2] run-bridge.bat is running in ANOTHER window
echo.
echo Make sure you see "Waiting for main app connection..." in the bridge window!
echo.
pause
echo.
echo Starting test client...
echo.
cd src\bin\Release\net6.0
SimConnectClient.exe --bridge-test
pause
