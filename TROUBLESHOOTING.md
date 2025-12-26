# Troubleshooting Guide

## Common Issues and Solutions

### 1. Setup Issues

#### ❌ ".NET SDK not found"

**Problem:**
```
✗ .NET SDK not found!
Please download from: https://dotnet.microsoft.com/download
```

**Solution:**
1. Download .NET 6.0 SDK or later from https://dotnet.microsoft.com/download
2. Install it
3. Restart your computer
4. Run `SETUP.bat` again

**Verify installation:**
```powershell
dotnet --version
```
Should show version 6.0.0 or higher.

---

#### ⚠ "SimConnect not found automatically"

**Problem:**
```
⚠ SimConnect not found automatically

Manual setup required:
```

**Solution A: Let us find it for you**
SimConnect might be in a non-standard location. Try:
1. Search Windows for `Microsoft.FlightSimulator.SimConnect.dll`
2. Once found, copy both files from that directory to the `src` folder:
   - `Microsoft.FlightSimulator.SimConnect.dll`
   - `SimConnect.dll`
3. Run `SETUP.bat` again

**Solution B: Download MSFS SDK** (Recommended if no MSFS installed yet)
1. Visit: https://docs.flightsimulator.com/
2. Download "MSFS SDK"
3. Install it (free)
4. Run `SETUP.bat` again

**Solution C: Copy from MSFS installation**
If you have MSFS installed:

*Steam version:*
```
C:\Program Files (x86)\Steam\steamapps\common\MicrosoftFlightSimulator\
```

*Microsoft Store version:*
```
C:\Program Files\WindowsApps\Microsoft.FlightSimulator_*\
```
*Note: WindowsApps requires admin permissions. Right-click Explorer → Run as administrator*

*MSFS 2024:*
```
C:\Program Files\Microsoft Flight Simulator 2024\
```

---

#### ❌ "Build failed"

**Problem:**
```
✗ Build failed!
```

**Common causes:**

1. **Missing .NET SDK** - See solution above

2. **SimConnect DLL not found** - The build needs at least one SimConnect reference
   - Run `SETUP.bat` to auto-copy DLLs
   - Or manually copy to `src` folder

3. **NuGet packages failed to restore**
   ```powershell
   cd src
   dotnet clean
   dotnet restore --force
   dotnet build
   ```

4. **Permission issues**
   - Run `SETUP.bat` as Administrator
   - Right-click → "Run as administrator"

---

### 2. Runtime Issues

#### ❌ "Failed to connect to MSFS"

**Problem:**
```
✗ Failed to connect to MSFS: <error message>
```

**Solution checklist:**
- [ ] Is MSFS running?
- [ ] Are you loaded into an aircraft? (not main menu or world map)
- [ ] Wait ~10 seconds after loading into cockpit
- [ ] Try exiting and restarting the application
- [ ] Try restarting MSFS

**Advanced: Check SimConnect is enabled**
1. In MSFS, go to: Options → General → Developers
2. Enable "Developer Mode"
3. Restart MSFS
4. Try connecting again

---

#### ⚠ "Microsoft Flight Simulator is not running"

**Problem:**
```
⚠ Microsoft Flight Simulator is not running
  Please start MSFS and load into an aircraft before continuing.
```

**This is not an error!** Just guidance.

**Steps:**
1. Start Microsoft Flight Simulator
2. Select any aircraft
3. Load at any airport
4. **Wait until you're fully loaded in the cockpit**
5. Then run the copilot app

---

#### ❌ "Connection error" (Slave to Master)

**Problem:**
Slave can't connect to Master's WebSocket server

**Solution:**

**Check 1: Is Master running?**
- Master must be started first
- Look for: "✓ WebSocket server started on ws://localhost:8080/copilot"

**Check 2: Correct IP address?**
- On Master computer, run: `ipconfig`
- Note the IPv4 Address (e.g., 192.168.1.100)
- Slave must enter THIS exact IP

**Check 3: Firewall blocking port 8080?**

*Windows Firewall:*
1. Windows Security → Firewall & network protection
2. Allow an app through firewall
3. Add `SimConnectClient.exe`
4. Or temporarily disable firewall for testing

*Quick test:*
```powershell
# On Master computer:
netstat -an | findstr :8080

# Should show:
TCP    0.0.0.0:8080           0.0.0.0:0              LISTENING
```

**Check 4: Same network?**
- Both computers must be on same LAN/WiFi
- Check IP addresses are in same range (e.g., both 192.168.1.x)

**Check 5: Router settings**
- Some routers block device-to-device communication
- Check router settings for "AP Isolation" or "Client Isolation"
- Disable if enabled

---

#### 🐌 Laggy/Jittery Controls

**Problem:**
Controls are slow or jerky

**Solutions:**

**1. Network latency**
- Use wired LAN instead of WiFi
- Close other network applications (downloads, streaming)
- Check ping between computers:
  ```powershell
  ping <master-ip>
  ```
  Should be <10ms on good LAN

**2. Reduce update rate** (makes it smoother but less responsive)
Edit `src/Program.cs`, find:
```csharp
Thread.Sleep(50); // ~20Hz
```
Change to:
```csharp
Thread.Sleep(100); // ~10Hz (less frequent, less bandwidth)
```

**3. Computer performance**
- Close other applications
- MSFS is CPU intensive
- Check CPU usage in Task Manager

---

#### 🛫 Aircraft positions diverge over time

**Problem:**
Both aircraft start together but slowly drift apart

**Explanation:**
This POC syncs **controls** not **position**. Small physics differences cause drift.

**Workarounds:**
1. Accept minor drift (this is expected for a POC)
2. Both players restart at same position every few minutes
3. Use identical graphics settings (physics can vary slightly)

**Future improvement:**
Sync position data periodically to correct drift.

---

### 3. Testing on Same Computer

#### ❌ "Can't run two MSFS instances"

**Problem:**
MSFS prevents multiple instances on same computer

**Solutions:**

**Option 1: Use VM** (requires powerful PC)
- Run second MSFS in virtual machine
- Requires ~32GB RAM, strong GPU
- VMware or Parallels with GPU passthrough

**Option 2: Test across two computers** (recommended)
- Borrow a friend's computer
- Or use second computer you own
- Easiest and most realistic testing

**Option 3: Mock testing**
- Modify code to simulate second instance
- Not covered in this POC but possible for development

---

### 4. Advanced Issues

#### ❌ "DllNotFoundException: SimConnect.dll"

**Problem:**
Native SimConnect.dll not found at runtime

**Solution:**
Copy `SimConnect.dll` (native, not managed) to:
1. The `src` folder
2. Or `src/bin/Release/net6.0/`
3. Or add MSFS installation folder to PATH

**Verify:**
```powershell
# Should exist:
dir src\SimConnect.dll
dir src\Microsoft.FlightSimulator.SimConnect.dll
```

---

#### ❌ "TypeLoadException" or "Method not found"

**Problem:**
SimConnect version mismatch

**Solution:**
1. Delete all SimConnect DLLs from project
2. Find the LATEST version in your MSFS installation
3. Copy fresh copies to `src` folder
4. Run `dotnet clean` then `dotnet build`

**MSFS 2020 vs 2024:**
- Both use compatible SimConnect APIs
- But DLL versions may differ slightly
- Always use DLLs from the MSFS version you're running

---

#### 🔒 "Access denied" when copying from WindowsApps

**Problem:**
Can't access `C:\Program Files\WindowsApps\` folder

**Solution:**

**Option 1: Run as Admin**
1. Close Explorer
2. Right-click Explorer icon → "Run as administrator"
3. Navigate to WindowsApps folder
4. Copy SimConnect files

**Option 2: Use PowerShell as Admin**
```powershell
# Run PowerShell as Administrator
Copy-Item "C:\Program Files\WindowsApps\Microsoft.FlightSimulator_*\SimConnect.dll" -Destination ".\src\"
```

**Option 3: Use MSFS SDK instead**
Easier than fighting WindowsApps permissions!

---

### 5. Network Testing

#### Test local connection first

```powershell
# Start Master, then test from same computer:
start-slave.bat
# Enter: localhost

# If this works, network is OK
# If this fails, SimConnect or app issue
```

#### Test LAN connection

```powershell
# On Master computer:
ipconfig
# Note IPv4: 192.168.1.100

# From Slave computer:
ping 192.168.1.100
# Should respond with <10ms

# Then:
start-slave.bat
# Enter: 192.168.1.100
```

#### Test firewall

```powershell
# Temporarily disable Windows Firewall
# If it works → firewall is the issue
# Re-enable and add exception for port 8080
```

---

## Getting Help

If none of these solutions work:

1. **Check logs:**
   - Look for error messages in console
   - Screenshot the full error
   - Note exact steps that cause the issue

2. **System info:**
   - Windows version
   - MSFS version (2020 or 2024, Steam or Store)
   - .NET SDK version (`dotnet --version`)

3. **Provide details:**
   - What were you doing?
   - What did you expect?
   - What actually happened?
   - Any error messages?

4. **Community:**
   - Check [ARCHITECTURE.md](docs/ARCHITECTURE.md) for technical details
   - Check [TESTING.md](docs/TESTING.md) for test procedures

---

## Quick Reference

**Reset everything:**
```powershell
cd src
dotnet clean
del *.dll
cd ..
SETUP.bat
```

**Check .NET:**
```powershell
dotnet --version
```

**Check MSFS running:**
```powershell
tasklist | findstr FlightSimulator
```

**Check port 8080:**
```powershell
netstat -an | findstr :8080
```

**Find your IP:**
```powershell
ipconfig
```

**Test connection:**
```powershell
ping <master-ip>
telnet <master-ip> 8080
```
