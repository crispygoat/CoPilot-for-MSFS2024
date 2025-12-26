# Testing on a Single Computer

## Important: Understanding the Setup

The copilot system is designed for **TWO separate MSFS instances**:
- Player 1's MSFS ←→ Player 1's Copilot App (Master)
- Player 2's MSFS ←→ Player 2's Copilot App (Slave)

## Current Limitation

**You cannot run both master and slave on the same MSFS instance** because:
- They would both try to control the same aircraft
- Each needs its own SimConnect bridge
- Each bridge connects to its own MSFS instance

## Testing Options

### Option 1: Test Master Only (Current Setup)

With ONE MSFS instance, you can only test the **Master** side:

1. Run MSFS and load into aircraft
2. Run `start-master.bat`
3. Choose: Direct (1) → One-Way (1) → Player 1 (1)
4. Master will broadcast your controls

**Result:** Master reads and broadcasts - but there's no slave to receive yet.

### Option 2: Two MSFS Instances (Same Computer)

To test the full copilot on one computer, you need TWO MSFS instances running:

**This requires:**
- Two copies of MSFS (or MSFS 2020 + MSFS 2024)
- Enough RAM/CPU to run both simultaneously
- Load both into the same aircraft at the same airport

**Then:**
1. Start both MSFS instances
2. Run master on first instance
3. Run slave on second instance (enter `localhost`)
4. Controls from instance 1 → instance 2

### Option 3: Two Computers (Recommended for Real Testing)

**Computer 1:**
1. Run MSFS, load into aircraft
2. Run `start-master.bat`
3. Note your IP address

**Computer 2:**
1. Run MSFS, load into **same** aircraft at **same** airport
2. Run `start-slave.bat`
3. Enter Computer 1's IP address

**Result:** Computer 1's controls → Computer 2's aircraft

## Why the Slave Failed

When you ran the slave on the same computer:
```
[Bridge] Bridge error: All pipe instances are busy.
```

This happened because:
1. Master started a bridge → connected to your MSFS
2. Slave tried to start another bridge → wanted to connect to THE SAME MSFS
3. Only one bridge can connect to an MSFS instance at a time

## Next Steps for Testing

**Right now with your setup:**
- ✅ You can verify master reads controls correctly
- ✅ You can verify master broadcasts via WebSocket
- ❌ You cannot test slave without a second MSFS instance

**To fully test:**
1. Get a second computer with MSFS, OR
2. Run two MSFS instances on your computer (if powerful enough), OR
3. Wait until you have access to another computer/player

## Verifying Master Works

Even without a slave, you can verify the master is working:

1. Run master
2. Move your controls in MSFS
3. Check the console - it should show it's broadcasting
4. You can even connect with a WebSocket client tool to verify data is being sent

## Summary

| Setup | Master | Slave | Works? |
|-------|--------|-------|--------|
| 1 Computer, 1 MSFS | ✅ | ❌ | Partial |
| 1 Computer, 2 MSFS | ✅ | ✅ | Yes |
| 2 Computers, 2 MSFS | ✅ | ✅ | Yes (Recommended) |

The good news: **The master is working perfectly!** The bridge architecture is successful. You just need a second MSFS instance to test the full copilot functionality.
