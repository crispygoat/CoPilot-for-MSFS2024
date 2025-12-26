@echo off
echo ========================================
echo  MSFS Copilot - Package for Friend
echo ========================================
echo.

REM Check if builds exist
if not exist "bin\Release\net6.0\SimConnectClient.exe" (
    echo ERROR: Main app not built!
    echo Please run: dotnet build --configuration Release
    echo.
    pause
    exit /b 1
)

if not exist "bridge\bin\Release\net6.0\SimConnectBridge.exe" (
    echo ERROR: Bridge not built!
    echo Please build the bridge first:
    echo   cd bridge
    echo   dotnet build --configuration Release
    echo.
    pause
    exit /b 1
)

REM Create package directory
set PACKAGE_DIR=MSFSCopilot-Package
echo Creating package directory: %PACKAGE_DIR%
if exist "%PACKAGE_DIR%" rmdir /s /q "%PACKAGE_DIR%"
mkdir "%PACKAGE_DIR%"
mkdir "%PACKAGE_DIR%\bridge"

echo.
echo Copying files...

REM Copy main app
echo - Main application...
copy /Y "bin\Release\net6.0\SimConnectClient.exe" "%PACKAGE_DIR%\" >nul
copy /Y "bin\Release\net6.0\Newtonsoft.Json.dll" "%PACKAGE_DIR%\" >nul
copy /Y "bin\Release\net6.0\YamlDotNet.dll" "%PACKAGE_DIR%\" >nul

REM Copy bridge
echo - Bridge application...
copy /Y "bridge\bin\Release\net6.0\SimConnectBridge.exe" "%PACKAGE_DIR%\bridge\" >nul
copy /Y "bridge\bin\Release\net6.0\Newtonsoft.Json.dll" "%PACKAGE_DIR%\bridge\" >nul

REM Copy batch files
echo - Launcher scripts...
copy /Y "start-master.bat" "%PACKAGE_DIR%\" >nul
copy /Y "start-slave.bat" "%PACKAGE_DIR%\" >nul

REM Copy documentation
echo - Documentation...
copy /Y "SETUP-GUIDE.md" "%PACKAGE_DIR%\" >nul
copy /Y "SHARED-COCKPIT-READY.md" "%PACKAGE_DIR%\" >nul

REM Create a README for your friend
echo - Creating README...
(
echo # MSFS Copilot - Shared Cockpit App
echo.
echo ## Quick Start
echo.
echo 1. Install .NET 6.0 Runtime if you don't have it:
echo    https://dotnet.microsoft.com/download/dotnet/6.0
echo    ^(Download: ".NET Desktop Runtime 6.0" for Windows x64^)
echo.
echo 2. Read SETUP-GUIDE.md for complete instructions
echo.
echo 3. To fly as Player 2 ^(Slave^):
echo    - Run: start-slave.bat
echo    - Enter Player 1's IP address when prompted
echo.
echo ## Requirements
echo.
echo - Microsoft Flight Simulator ^(2020 or 2024^)
echo - .NET 6.0 Runtime
echo - Same aircraft as Player 1
echo - Same airport as Player 1
echo.
echo ## Support
echo.
echo Read SETUP-GUIDE.md for detailed setup and troubleshooting!
echo.
echo Happy flying! ✈️
) > "%PACKAGE_DIR%\README.txt"

echo.
echo ========================================
echo  Package created successfully!
echo ========================================
echo.
echo Location: %CD%\%PACKAGE_DIR%
echo.
echo Contents:
dir /B "%PACKAGE_DIR%"
echo.
echo Bridge folder contains:
dir /B "%PACKAGE_DIR%\bridge"
echo.
echo ========================================
echo  Next Steps:
echo ========================================
echo.
echo 1. Compress the folder "%PACKAGE_DIR%" to a ZIP file:
echo    Right-click folder ^> Send to ^> Compressed ^(zipped^) folder
echo.
echo 2. Send the ZIP file to your friend via:
echo    - Discord
echo    - Google Drive
echo    - Email
echo    - Any file sharing method
echo.
echo 3. Tell your friend to read README.txt and SETUP-GUIDE.md
echo.
pause
