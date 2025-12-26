@echo off
echo ╔════════════════════════════════════════╗
echo ║  SimConnect Bridge - Manual Test      ║
echo ╚════════════════════════════════════════╝
echo.
echo Make sure MSFS is running!
echo.
echo Starting bridge process...
echo.

cd bridge\bin\Release\net6.0
SimConnectBridge.exe

pause
