# MSFS Copilot - Shared Cockpit for Microsoft Flight Simulator

A lightweight application that enables **true shared cockpit** functionality for Microsoft Flight Simulator 2020/2024. Fly the same aircraft together with a friend from different computers - both players occupy the exact same position in the simulator, creating the illusion of flying one plane together!

![Version](https://img.shields.io/badge/version-1.0.0-blue)
![.NET](https://img.shields.io/badge/.NET-6.0-purple)
![Platform](https://img.shields.io/badge/platform-Windows-lightgrey)
![License](https://img.shields.io/badge/license-MIT-green)

## Features

✈️ **True Shared Cockpit** - Both players occupy the same aircraft position in space
🎮 **Real-time Synchronization** - Controls and position synced at 20Hz (50ms updates)
🌐 **Flexible Networking** - Direct connection, relay server, or ZeroTier support
🔧 **Bridge Architecture** - Solves x86/x64 SimConnect compatibility issues
🛠️ **Easy Setup** - Simple batch file launchers for master and slave modes
📡 **Low Bandwidth** - Efficient binary protocol for minimal network usage

## What Gets Synchronized

### Flight Controls (4 variables)
- Aileron Position
- Elevator Position
- Rudder Position
- Throttle Position

### Aircraft Position (6 variables)
- Latitude
- Longitude
- Altitude
- Heading
- Pitch
- Bank

### Velocity (2 variables)
- Airspeed
- Vertical Speed

**Total: 12 variables synchronized in real-time**

## How It Works

```
┌─────────────────┐                    ┌─────────────────┐
│  Player 1 (You) │                    │ Player 2 (Friend)│
│                 │                    │                 │
│  MSFS Instance  │                    │  MSFS Instance  │
│  Cessna 152     │                    │  Cessna 152     │
│  @ KSEA         │                    │  @ KSEA         │
└────────┬────────┘                    └────────┬────────┘
         │                                      │
         │ SimConnect                           │ SimConnect
         ↓                                      ↓
┌─────────────────┐                    ┌─────────────────┐
│ Bridge (x86)    │                    │ Bridge (x86)    │
│ SimConnect DLL  │                    │ SimConnect DLL  │
└────────┬────────┘                    └────────┬────────┘
         │ Named Pipe                           │ Named Pipe
         ↓                                      ↓
┌─────────────────┐    WebSocket/UDP   ┌─────────────────┐
│ Master App      ├───────────────────→│ Slave App       │
│ Broadcasts Data │                    │ Receives & Applies│
└─────────────────┘                    └─────────────────┘

Result: Slave aircraft teleports to Master's exact position!
```

## Quick Start

### Requirements

- **Microsoft Flight Simulator** (2020 or 2024)
- **Windows** 10/11
- **.NET 6.0 Runtime** - [Download here](https://dotnet.microsoft.com/download/dotnet/6.0)
- **Same aircraft** on both computers
- **Same airport** on both computers

### Installation

**Option 1: Download Pre-built Package (Easiest)**

1. Download the latest release from [Releases](https://github.com/crispygoat/CoPilot-for-MSFS2024/releases)
2. Extract the ZIP file
3. Install .NET 6.0 Runtime if you don't have it
4. Skip to "Running the App" below

**Option 2: Build from Source**

```bash
# Clone the repository
git clone https://github.com/crispygoat/CoPilot-for-MSFS2024.git
cd CoPilot-for-MSFS2024

# Build the bridge (x86)
cd bridge
dotnet build --configuration Release
cd ..

# Build the main app (x64)
dotnet build --configuration Release
```

### Running the App

#### Player 1 (Master - The Pilot):

1. **Load MSFS** - Choose any aircraft (e.g., Cessna 152) at any airport (e.g., KSEA)
2. **Wait until fully loaded** in the cockpit
3. **Run:** `start-master.bat`
4. **Answer the prompts:**
   - Connection mode: `1` (Direct)
   - Sync mode: `1` (One-way)
   - Role: `1` (Player 1 - Master)
5. **Share your IP address** with Player 2

#### Player 2 (Slave - The Observer):

1. **Load MSFS** - Same aircraft, same airport, same parking spot as Player 1
2. **Wait until fully loaded** in the cockpit
3. **Run:** `start-slave.bat`
4. **Answer the prompts:**
   - Connection mode: `1` (Direct)
   - Sync mode: `1` (One-way)
   - Role: `2` (Player 2 - Slave)
5. **Enter Player 1's IP address**
6. **Watch your aircraft teleport!**

## Network Setup

### Same Local Network (LAN)

Use your local IP from `ipconfig`:
- Open Command Prompt
- Type `ipconfig`
- Look for "IPv4 Address" (e.g., `192.168.1.100`)
- Player 2 enters this IP

### Over Internet - ZeroTier (Recommended)

[ZeroTier](https://www.zerotier.com/) creates a virtual LAN over the internet:

1. Both players install [ZeroTier](https://www.zerotier.com/download/)
2. Player 1 creates a network at [my.zerotier.com](https://my.zerotier.com/)
3. Both players join the network (right-click ZeroTier icon → Join Network)
4. Player 1 authorizes Player 2 on the website
5. Use ZeroTier Managed IPs instead of regular IPs

**Why ZeroTier?**
- No port forwarding needed
- No firewall issues
- Secure encrypted connection
- Works anywhere in the world

### Over Internet - Port Forwarding (Advanced)

If not using ZeroTier:
1. Player 1 forwards port `8080` (TCP) on their router
2. Player 1 finds their public IP at [whatismyipaddress.com](https://whatismyipaddress.com/)
3. Player 2 uses this public IP

## Architecture

### Why the Bridge?

Microsoft Flight Simulator's SimConnect SDK only provides **x86 (32-bit) DLLs**. Modern .NET applications typically run as **x64 (64-bit)** processes. This creates a compatibility issue.

**Our Solution:**
- **Bridge Process** (x86) - Handles SimConnect communication
- **Main App** (x64) - Handles networking and user interface
- **Communication** - Named pipes (IPC) between bridge and main app

This architecture allows modern x64 code while maintaining SimConnect compatibility.

### Project Structure

```
CoPilot-for-MSFS2024/
├── src/                          # Main application (x64)
│   ├── Program.cs                # Entry point and UI
│   ├── BridgeClient.cs           # Named pipe client
│   ├── BridgeSimConnectClient.cs # Bridge wrapper
│   ├── BridgeMasterClient.cs     # Master mode logic
│   ├── BridgeSlaveClient.cs      # Slave mode logic
│   ├── FlightControlData.cs      # Data structures
│   └── SimConnectClient.csproj   # Project file
│
├── bridge/                       # SimConnect bridge (x86)
│   ├── Program.cs                # Bridge server
│   └── SimConnectBridge.csproj   # Project file (x86)
│
├── docs/                         # Documentation
│   ├── ARCHITECTURE.md           # Technical details
│   └── AIRCRAFT-CONFIGURATION.md # Future: Per-aircraft configs
│
├── start-master.bat              # Master launcher
├── start-slave.bat               # Slave launcher
└── README.md                     # This file
```

## Configuration

### MSFS Settings (Recommended)

To prevent visual glitches from overlapping aircraft:

**Option 1: Disable Crash Damage**
```
MSFS Settings → General → Difficulty
→ Crash Damage: OFF
```

**Option 2: Hide Multiplayer Traffic**
```
MSFS Settings → General → Traffic
→ Show Multiplayer Traffic: OFF
```

## Troubleshooting

### "Bridge executable not found"

**Solution:** Build the bridge first:
```bash
cd bridge
dotnet build --configuration Release
```

### "Failed to connect to SimConnect Bridge"

**Causes:**
- MSFS not running
- Not loaded into cockpit (still in menus)
- SimConnect not available

**Solution:**
- Make sure MSFS is fully loaded
- Verify you're in the cockpit, not menus
- Restart the copilot app

### "Player 2 can't connect"

**Causes:**
- Firewall blocking connection
- Wrong IP address
- Not on same network (if using LAN)

**Solutions:**
- Allow `SimConnectClient.exe` through Windows Firewall
- Double-check IP address (use `ipconfig` or ZeroTier IP)
- Use ZeroTier for internet connections

### "Position doesn't sync, only controls work"

**Solution:** Make sure you're using the latest build:
```bash
cd bridge
dotnet clean
dotnet build --configuration Release
cd ..
dotnet clean
dotnet build --configuration Release
```

### "Jerky movement / disconnections"

**Causes:**
- Network latency
- WiFi interference
- Packet loss

**Solutions:**
- Use wired ethernet instead of WiFi
- Reduce background network usage
- If using ZeroTier, check both players have good connection

## Use Cases

### 🎓 Flight Training
- Instructor (Master) demonstrates maneuvers
- Student (Slave) observes from same cockpit
- Can swap roles to let student practice

### 🌍 Long-Haul Flights
- Share the workload on long flights
- One person flies, other navigates
- Take turns as pilot and co-pilot

### 🎮 Shared Experience
- Fly together even when apart
- Experience flights together in real-time
- Perfect for friends/family in different locations

## Roadmap

### Planned Features

- [ ] **Two-way control** - Both players can control aircraft
- [ ] **Role swapping** - Easy switch between master/slave during flight
- [ ] **Per-aircraft configurations** - Full system sync for specific aircraft
- [ ] **Autopilot synchronization** - Share autopilot modes and settings
- [ ] **System synchronization** - Lights, radios, fuel, electrical systems
- [ ] **Multiple aircraft support** - Formation flying with position offsets
- [ ] **Voice integration** - Built-in voice chat
- [ ] **Web-based relay server** - Public relay for easy connections

### Advanced Features (Future)

- [ ] Aircraft-specific configurations (Cessna 172, etc.)
- [ ] Automatic crash detection disable
- [ ] Slew mode for smoother teleporting
- [ ] Aircraft invisibility toggle
- [ ] Spectator mode
- [ ] Recording and playback

## Contributing

Contributions are welcome! Please feel free to submit pull requests or open issues for bugs and feature requests.

### Areas Where Help is Needed

- Testing with different aircraft
- Creating aircraft configuration files
- Network optimization
- Documentation improvements
- UI/UX enhancements

## Known Limitations

- Only works with Microsoft Flight Simulator 2020/2024
- Requires both players to own the same aircraft
- One-way control only (slave cannot control aircraft yet)
- Basic flight controls only (no systems sync yet)
- Windows only (SimConnect limitation)

## Credits

Built with:
- [.NET 6.0](https://dotnet.microsoft.com/)
- [SimConnect SDK](https://docs.flightsimulator.com/html/Programming_Tools/SimConnect/SimConnect_SDK.htm)
- [WebSocketSharp](https://github.com/sta/websocket-sharp)
- [Newtonsoft.Json](https://www.newtonsoft.com/json)

Inspired by [YourControls](https://github.com/Sequal32/yourcontrols) - the original shared cockpit solution for MSFS.

## License

MIT License - See [LICENSE](LICENSE) file for details

## Support

- **Issues:** [GitHub Issues](https://github.com/crispygoat/CoPilot-for-MSFS2024/issues)
- **Documentation:** [Wiki](https://github.com/crispygoat/CoPilot-for-MSFS2024/wiki)

## Disclaimer

This is a third-party tool and is not affiliated with, endorsed by, or supported by Microsoft or Asobo Studio. Use at your own risk.

---

**Ready to fly together? Download the latest release and take to the skies!** ✈️
