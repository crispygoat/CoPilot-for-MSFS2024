# SimConnect Bridge Architecture

## Problem

SimConnect DLL only exists in **32-bit (x86)** version, but modern .NET applications typically run as 64-bit on x64 systems. This creates a platform mismatch:

```
❌ x64 App → x86 SimConnect DLL = BadImageFormatException
```

## Solution

We use a **Bridge Process** architecture:

```
✅ x64 Main App ←→ Named Pipes ←→ x86 Bridge Process → SimConnect DLL → MSFS
```

### Components

1. **Main App (AnyCPU/x64)** - `src/SimConnectClient.exe`
   - Runs as 64-bit on x64 systems
   - Uses your existing x64 .NET runtime
   - Handles UI, networking, and copilot logic
   - Communicates with bridge via named pipes

2. **SimConnect Bridge (x86)** - `bridge/SimConnectBridge.exe`
   - Small 32-bit process
   - Only job: talk to SimConnect
   - Accepts commands via named pipe:
     - `read` - Read flight data
     - `write` - Write control inputs
   - Returns JSON responses

3. **BridgeClient** - `src/BridgeClient.cs`
   - Helper class in main app
   - Manages bridge process lifecycle
   - Provides async API for SimConnect operations

### Communication Protocol

**Named Pipe**: `\\.\pipe\MSFSCopilotBridge`

**Request Format** (JSON):
```json
{
  "action": "read"
}
```

```json
{
  "action": "write",
  "data": {
    "aileronPosition": 0.5,
    "elevatorPosition": -0.2,
    "rudderPosition": 0.0,
    "throttlePosition": 75.0
  }
}
```

**Response Format** (JSON):
```json
{
  "status": "ok",
  "message": "pong"
}
```

```json
{
  "status": "data",
  "data": {
    "aileronPosition": 0.5,
    "elevatorPosition": -0.2,
    "rudderPosition": 0.0,
    "throttlePosition": 75.0
  }
}
```

## Benefits

✅ **No x86 runtime required** - Uses your existing x64 .NET
✅ **Clean separation** - SimConnect complexity isolated in bridge
✅ **Easy debugging** - Can test bridge independently
✅ **Future-proof** - If Microsoft releases x64 SimConnect, just remove bridge

## Testing the Bridge

### Manual Test

1. **Start MSFS** and load into an aircraft

2. **Run the bridge**:
   ```bash
   run-bridge.bat
   ```

3. **Expected output**:
   ```
   SimConnect Bridge (x86) Starting...
   Waiting for main app connection...
   ```

If you see this without errors, the bridge can talk to SimConnect! ✅

### Automated Test

Run the full copilot app - it will automatically start the bridge:
```bash
start-master.bat
```

## Troubleshooting

### "SimConnect init failed"
- MSFS is not running
- MSFS is not loaded into aircraft (still in menu)

### "Bridge executable not found"
- Run: `cd bridge && dotnet build --configuration Release`

### "Microsoft.FlightSimulator.SimConnect.dll not found"
- Copy from `src\` to `bridge\bin\Release\net6.0\`
- Or run: `setup.ps1` to auto-copy

### Bridge process crashes immediately
- Check if SimConnect DLL is in bridge output folder
- Verify it's the 32-bit version (from GAC_32, not GAC_64)

## Architecture Diagram

```
┌─────────────────────────────────────────┐
│  MSFS 2020/2024                         │
│  (Flight Simulator Process)             │
└──────────────┬──────────────────────────┘
               │ SimConnect Protocol
               ▼
┌─────────────────────────────────────────┐
│  SimConnect DLL (x86 only)              │
│  Microsoft.FlightSimulator.SimConnect   │
└──────────────┬──────────────────────────┘
               │ P/Invoke
               ▼
┌─────────────────────────────────────────┐
│  SimConnect Bridge (x86 Process)        │
│  - Reads flight data                    │
│  - Writes control inputs                │
│  - Handles SimConnect lifecycle         │
└──────────────┬──────────────────────────┘
               │ Named Pipe (IPC)
               ▼
┌─────────────────────────────────────────┐
│  BridgeClient (x64 Main App)            │
│  - Spawns bridge process                │
│  - Async command/response API           │
└──────────────┬──────────────────────────┘
               │
               ▼
┌─────────────────────────────────────────┐
│  Main Copilot Logic (x64)               │
│  - UI and menus                         │
│  - WebSocket networking                 │
│  - Master/Slave/Shared/RoleSwap modes   │
└─────────────────────────────────────────┘
```

## Performance

- **Latency overhead**: ~1-2ms (negligible)
- **Named pipes** are very fast on Windows
- Bridge adds almost zero performance impact
- Still achieves 20Hz+ update rate easily

## Future Improvements

- [ ] Add health check/reconnection logic
- [ ] Support multiple simultaneous connections
- [ ] Batch read/write operations
- [ ] Add telemetry and logging
- [ ] Create installer that bundles both executables
