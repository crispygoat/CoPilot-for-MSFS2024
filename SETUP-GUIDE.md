# Complete Setup Guide - MSFS Copilot

## Overview

This guide will walk you through setting up the MSFS Copilot app with a friend so you can fly together in the same aircraft!

## What You Need

**Both Players Need:**
- ✅ Microsoft Flight Simulator (MSFS 2020 or 2024)
- ✅ Windows PC capable of running MSFS
- ✅ The copilot app files (see "What to Send Your Friend" below)
- ✅ Internet connection (or local network)
- ✅ Each player on their own computer with their own MSFS instance

## Step-by-Step Setup

### Part 1: Get Your IP Address (Player 1 - Master)

**Option A: Simple Method**
1. Press `Windows + R`
2. Type `cmd` and press Enter
3. Type `ipconfig` and press Enter
4. Look for "IPv4 Address" - it will look like: `192.168.1.100`
5. Write this down - you'll need to give it to your friend

**Option B: Using the App**
The master app will show your IP address when it starts.

### Part 2: In-Game Setup (BOTH PLAYERS)

**CRITICAL: Both players must do this BEFORE starting the app!**

1. **Start MSFS** (2020 or 2024)

2. **Choose the SAME Aircraft:**
   - Example: Cessna 152
   - Both must use exact same aircraft model

3. **Choose the SAME Airport:**
   - Example: KSEA (Seattle-Tacoma International)
   - Recommendation: Use a large airport with clear parking spots

4. **Spawn at the SAME Location:**
   - Choose same parking spot or runway
   - Example: KSEA Gate 1, or Runway 16R

5. **Wait Until Fully Loaded:**
   - Don't start the copilot app until you're in the cockpit
   - Make sure you're not in any menus
   - You should be able to move the controls

6. **Recommended: Adjust MSFS Settings**
   ```
   MSFS Settings → General → Difficulty
   → Crash Damage: OFF

   MSFS Settings → General → Traffic
   → Show Multiplayer Traffic: OFF
   ```
   This prevents visual glitches from seeing two overlapping planes.

### Part 3: Starting the Copilot App

#### Player 1 (Master) - The Pilot:

1. **Make sure MSFS is running and you're in the cockpit**

2. **Run:** `start-master.bat`

3. **Answer the setup questions:**
   ```
   Choose connection mode:
   → Type: 1  (Direct connection)

   Choose sync mode:
   → Type: 1  (One-way - You control)

   Choose your role:
   → Type: 1  (Player 1 - Master)
   ```

4. **Note your IP address** displayed in the console

5. **Wait for connection message:**
   ```
   ✓ Connected to MSFS via SimConnect Bridge
   Broadcasting your controls...
   Waiting for Player 2 to connect...
   ```

6. **Give your IP address to Player 2** (your friend)

#### Player 2 (Slave) - The Observer:

1. **Make sure MSFS is running and you're in the cockpit**
   - SAME aircraft as Player 1
   - SAME airport as Player 1
   - SAME parking/runway as Player 1

2. **Run:** `start-slave.bat`

3. **Answer the setup questions:**
   ```
   Choose connection mode:
   → Type: 1  (Direct connection)

   Choose sync mode:
   → Type: 1  (One-way - They control)

   Choose your role:
   → Type: 2  (Player 2 - Slave)
   ```

4. **Enter Player 1's IP address:**
   ```
   Enter Player 1's IP address:
   → Type the IP Player 1 gave you (e.g., 192.168.1.100)
   ```

5. **Watch your aircraft teleport!**
   ```
   ✓ Connected to MSFS via SimConnect Bridge
   Receiving controls from master...
   Connected to Player 1!
   ```

### Part 4: Testing It Works

**Player 1 (Master):**
- Move your joystick/yoke left
- Move your throttle

**Player 2 (Slave) - What you should see:**
- ✅ Your aircraft instantly teleports to Player 1's exact position
- ✅ Your controls move by themselves as Player 1 moves theirs
- ✅ Your aircraft is "glued" to Player 1's position
- ✅ You see the exact same view as Player 1

**Both players should see:**
- Both aircraft in the exact same location
- Both aircraft moving together as one
- Same altitude, heading, position

🎉 **Success! You're now flying one plane together!**

## Common Issues and Solutions

### "Bridge executable not found"
**Fix:** You need to build the project first:
```bash
cd bridge
dotnet build --configuration Release
cd ..
dotnet build --configuration Release
```

### "Failed to connect to SimConnect Bridge"
**Fix:**
- Make sure MSFS is running and fully loaded
- Make sure you're in the cockpit (not in menus)
- Try closing and restarting the copilot app

### "Slave keeps disconnecting" or "Jerky movement"
**Fix:**
- Check your internet connection
- Use wired ethernet instead of WiFi if possible
- Make sure no firewalls are blocking the connection
- Try port forwarding (port 8080) if connecting over internet

### "I see two planes overlapping"
**This is normal!**
- Turn off Multiplayer Traffic in MSFS settings (see Part 2, step 6)
- Or just ignore it - it's only visual, doesn't affect flying

### "Position doesn't sync, only controls work"
**Fix:**
- Make sure you're using the latest build
- Rebuild both projects:
  ```bash
  cd bridge
  dotnet clean
  dotnet build --configuration Release
  cd ..
  dotnet clean
  dotnet build --configuration Release
  ```

### "Player 2 can't connect to Player 1"
**Possible causes:**

1. **Firewall blocking:**
   - Windows Firewall might be blocking the connection
   - Allow `SimConnectClient.exe` through Windows Firewall
   - Or temporarily disable firewall for testing

2. **Wrong IP address:**
   - Player 1: Run `ipconfig` in cmd and double-check IP
   - Player 2: Make sure you typed it correctly

3. **Different networks:**
   - If playing over internet (not same LAN), you may need port forwarding
   - See "Advanced: Playing Over Internet" below

## Advanced: Playing Over Internet (Not on Same Network)

If you and your friend are not on the same local network, you'll need to set up port forwarding:

**Player 1 (Master) needs to:**

1. **Find your router's admin page:**
   - Usually: `192.168.1.1` or `192.168.0.1`
   - Enter in web browser

2. **Set up port forwarding:**
   - Forward port `8080` (TCP) to your PC's local IP
   - Look for "Port Forwarding" or "Virtual Server" in router settings

3. **Find your public IP:**
   - Go to: https://whatismyipaddress.com/
   - Give this IP to Player 2 (not your local IP)

4. **Security note:**
   - Remember to close the port forward when done
   - Only share your IP with trusted friends

**Alternative: Use ZeroTier (Easier)**

Instead of port forwarding, you can use ZeroTier to create a virtual LAN:

1. Both players sign up at: https://www.zerotier.com/
2. Player 1 creates a network
3. Player 1 shares network ID with Player 2
4. Both join the same network
5. Use the ZeroTier IP addresses instead

This is much easier and more secure than port forwarding!

## What to Send Your Friend

See next section: "Files to Send Your Friend"

---

## Tips for Best Experience

1. **Voice chat recommended:**
   - Use Discord, TeamSpeak, or any voice app
   - Coordinate who's flying when
   - Makes the experience much better!

2. **Start on the ground:**
   - Don't try to connect mid-flight
   - Always start parked at an airport
   - Let connection establish before takeoff

3. **Master flies, Slave observes:**
   - Slave should not touch their controls
   - Their aircraft is being controlled remotely
   - They're just along for the ride!

4. **Take turns:**
   - Want to swap who's flying?
   - Close both apps
   - Restart with roles reversed (Player 1 becomes slave, Player 2 becomes master)

5. **Same weather:**
   - Use "Live Weather" or both set same preset
   - This ensures you both see the same conditions

## Troubleshooting Checklist

Before asking for help, verify:

- [ ] Both running MSFS and fully loaded into cockpit
- [ ] Both using the exact same aircraft model
- [ ] Both at the exact same airport
- [ ] Both spawned at same parking/runway spot
- [ ] Master started their app first
- [ ] Slave entered correct IP address
- [ ] Windows Firewall allows the connection
- [ ] Both rebuilt the project with latest code
- [ ] Console shows "Connected to MSFS via SimConnect Bridge"

## Next Steps

Once you've successfully tested:
- Try a short flight together
- Practice takeoffs and landings
- Explore different aircraft (must both use same one)
- Consider implementing additional features (autopilot sync, systems sync)

Enjoy flying together! ✈️
