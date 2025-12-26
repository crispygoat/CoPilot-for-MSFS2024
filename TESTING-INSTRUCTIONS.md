# Testing Instructions - SimConnect Bridge

## What We Built

Instead of installing the x86 .NET runtime, we created a **bridge architecture**:

- **Main App** (x64) - Your copilot program
- **Bridge** (x86) - Small helper that talks to SimConnect
- **Communication** - Named pipes between them

This lets you use your existing x64 .NET runtime!

## Step 1: Test the Bridge Manually

This verifies the bridge can connect to MSFS.

1. **Start MSFS 2020 or 2024**
   - Load into any aircraft
   - Get to a flyable state (not in menus)

2. **Run the bridge**:
   ```
   run-bridge.bat
   ```

3. **Expected output**:
   ```
   SimConnect Bridge (x86) Starting...
   Waiting for main app connection...
   SimConnect initialized successfully!
   ```

**If you see this** ✅ - The bridge works! SimConnect is communicating!

**If you see errors**:
   - "SimConnect init failed" → MSFS not loaded into aircraft
   - "BadImageFormatException" → SimConnect DLL missing or wrong version
   - Check [docs/BRIDGE-ARCHITECTURE.md](docs/BRIDGE-ARCHITECTURE.md) for troubleshooting

## Step 2: Test Full Copilot (Coming Next)

Once the bridge test works, we'll integrate it with the main copilot app.

The main app will:
1. Auto-start the bridge
2. Connect via named pipe
3. Read/write flight data through the bridge
4. Network with other copilot instances

## What's Different Now?

### Before (Failed):
```
Main App (x64) → SimConnect DLL (x86) ❌ Platform mismatch
```

### Now (Works):
```
Main App (x64) ←pipe→ Bridge (x86) → SimConnect DLL (x86) ✅
```

## Files Created

| File | Purpose |
|------|---------|
| `bridge/SimConnectBridge.csproj` | Bridge project file (x86) |
| `bridge/Program.cs` | Bridge implementation |
| `src/BridgeClient.cs` | Helper class for main app |
| `run-bridge.bat` | Manual bridge test |
| `docs/BRIDGE-ARCHITECTURE.md` | Full technical docs |

## Next Steps

After you confirm the bridge test works:

1. I'll integrate `BridgeClient` into the main copilot app
2. Update all client classes (Master/Slave/Shared/RoleSwap) to use the bridge
3. Test end-to-end copilot functionality
4. Update the batch files to auto-start the bridge

## Quick Reference

**Test bridge manually**:
```bash
run-bridge.bat
```

**Build bridge** (if needed):
```bash
cd bridge
dotnet build --configuration Release
```

**Bridge executable location**:
```
bridge\bin\Release\net6.0\SimConnectBridge.exe
```

## Ready to Test!

Please run `run-bridge.bat` with MSFS loaded and let me know what you see!
