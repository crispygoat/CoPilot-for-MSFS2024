# Setup Guide - MSFS Copilot POC

## Prerequisites

### 1. Microsoft Flight Simulator 2020 or 2024
- Must be installed and running
- SimConnect must be enabled (it is by default)

### 2. .NET 6.0 SDK or higher
Download from: https://dotnet.microsoft.com/download

### 3. SimConnect SDK
The SimConnect SDK is included with MSFS. You'll need to locate the DLL:

**For MSFS 2020:**
```
C:\MSFS SDK\SimConnect SDK\lib\managed\Microsoft.FlightSimulator.SimConnect.dll
```

**For MSFS 2024:**
Check your MSFS installation folder or SDK download location.

**Alternative:** Look in your MSFS installation directory:
```
[MSFS Install]\FlightSimulator.exe (same folder)
```

## Installation Steps

### Step 1: Update Project File
Edit `src/SimConnectClient.csproj` and update the SimConnect DLL path:

```xml
<HintPath>C:\YOUR_PATH_HERE\Microsoft.FlightSimulator.SimConnect.dll</HintPath>
```

Or set an environment variable:
```powershell
$env:MSFSSDKPath = "C:\MSFS SDK"
```

### Step 2: Build the Project
```bash
cd src
dotnet restore
dotnet build
```

### Step 3: Test SimConnect Connection
1. Start MSFS
2. Load into any aircraft at any airport
3. Run the application:
```bash
dotnet run
```

If you see "✓ Connected to MSFS via SimConnect", you're ready!

## Two-Player Setup

### Network Configuration

**Option 1: Same Computer (for testing)**
- Both players run MSFS in windowed mode
- Master on port 8080, slave connects to `localhost`

**Option 2: LAN (recommended)**
- Both computers on same network
- Master runs server, note their IP address (e.g., 192.168.1.100)
- Slave connects to master's IP
- Ensure firewall allows port 8080

**Option 3: Internet (requires port forwarding)**
- Master port-forwards 8080 on their router
- Slave connects to master's public IP
- Use at your own risk (consider VPN for security)

## Testing Instructions

### Master (Pilot Flying)
1. Start MSFS
2. Load into aircraft at an airport (e.g., Cessna 152 at KLAX)
3. Run: `dotnet run`
4. Select `1` for Master mode
5. Wait for "Broadcasting your controls..." message
6. Share your IP address with the slave player

### Slave (Pilot Monitoring)
1. Start MSFS
2. Load **THE SAME** aircraft at **THE SAME** airport
3. Run: `dotnet run`
4. Select `2` for Slave mode
5. Enter master's IP address
6. Wait for "✓ Connected to master"

### Verification
- Master player should move controls (yoke, throttle)
- Slave should see console output showing control values
- Slave's aircraft should mirror the movements

## Troubleshooting

### "Failed to connect to MSFS"
- Ensure MSFS is running and you're loaded into an aircraft
- Check if SimConnect is enabled in MSFS settings
- Verify SimConnect.dll path in project file

### "Connection error" on slave
- Check if master is running
- Verify IP address is correct
- Check firewall settings (allow port 8080)
- Try using `localhost` if on same computer

### Controls not syncing
- Ensure both using same aircraft model
- Both should be at the same airport
- Check console for error messages
- Verify both players loaded into aircraft (not main menu)

### Lag/Latency
- Reduce update rate in code (increase `Thread.Sleep()` value)
- Use LAN instead of internet connection
- Close other network-heavy applications

## Performance Notes

- Update rate: ~20Hz (50ms interval)
- Bandwidth: ~5-10 KB/s per connection
- Latency: <50ms on LAN, varies on internet

## Next Steps

Once basic synchronization works:
1. Add more control surfaces (flaps, gear, brakes)
2. Synchronize switches and avionics
3. Add autopilot settings
4. Implement better error handling
5. Create GUI instead of console
