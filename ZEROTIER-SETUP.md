# ZeroTier Setup - Internet Play in 5 Minutes (FREE!)

## What is ZeroTier?

ZeroTier creates a **virtual LAN** over the internet. You and your friend appear to be on the same network, even if you're in different countries!

✅ **FREE** forever for personal use
✅ **No port forwarding** required
✅ **No relay server** needed
✅ **Encrypted** automatically
✅ **Low latency** (similar to direct internet connection)
✅ **Works with current app** - no code changes!

## Quick Start Guide

### Player 1 (Creates Network)

#### 1. Install ZeroTier
- Download: https://www.zerotier.com/download/
- Install (takes 1 minute)
- ZeroTier icon appears in system tray

#### 2. Create Account & Network
- Go to: https://my.zerotier.com/
- Sign up (free account)
- Click **"Create A Network"**
- You'll see a Network ID like: `a1b2c3d4e5f6g7h8`

#### 3. Join Your Own Network
- Click ZeroTier icon in system tray
- **Join Network**
- Paste the Network ID
- Click **Join**

#### 4. Authorize Yourself
- Go back to https://my.zerotier.com/
- Click on your network
- You'll see your device listed
- Check the **Auth** checkbox ✓

#### 5. Find Your ZeroTier IP
- ZeroTier icon → **Show Networks**
- Note the **Managed IP** (e.g., `10.147.20.100`)
- This is your "virtual LAN" IP

#### 6. Start MSFS Copilot
```
1. Start MSFS, load into aircraft
2. Run: start-master.bat
3. Choose: Direct (1)  ← Use Direct mode!
4. Share two things with Player 2:
   - Network ID: a1b2c3d4e5f6g7h8
   - Your ZeroTier IP: 10.147.20.100
```

---

### Player 2 (Joins Network)

#### 1. Install ZeroTier
- Download: https://www.zerotier.com/download/
- Install (takes 1 minute)

#### 2. Join Network
- Get Network ID from Player 1
- ZeroTier icon → **Join Network**
- Paste Network ID
- Click **Join**

#### 3. Wait for Authorization
- Player 1 goes to https://my.zerotier.com/
- Clicks on their network
- Sees Player 2's device
- Checks the **Auth** checkbox ✓

#### 4. Verify Connection
```powershell
# Ping Player 1's ZeroTier IP
ping 10.147.20.100

# Should get responses!
```

#### 5. Start MSFS Copilot
```
1. Start MSFS, load SAME aircraft
2. Run: start-slave.bat
3. Choose: Direct (1)  ← Use Direct mode!
4. Enter Player 1's ZeroTier IP: 10.147.20.100
5. ✓ Connected!
```

---

## Detailed Steps with Screenshots

### Creating a Network

1. **Sign up at ZeroTier**
   ```
   https://my.zerotier.com/
   ```

2. **Click "Create A Network"**
   - A new network appears with random name
   - Note the 16-character Network ID

3. **Configure network (optional)**
   - Click on network name
   - Change name to "MSFS Copilot"
   - Access Control: **Private** (recommended)
   - IPv4 Auto-Assign: ✓ Enabled

### Joining a Network

1. **System Tray Icon**
   - Windows: Look near clock
   - Mac: Look in menu bar
   - Shows ZeroTier icon (purple circle)

2. **Right-click → Join Network**
   - Paste Network ID
   - Click Join
   - Wait for "Access Denied" message (normal!)

3. **Get Authorized**
   - Network owner goes to my.zerotier.com
   - Clicks on network
   - Sees your device under "Members"
   - Checks Auth checkbox
   - Your status changes to "OK"

### Finding Your IP

1. **System Tray → Show Networks**
   - Or: Right-click → Open Control Panel

2. **Look for "Managed IP"**
   - Usually starts with 10.x.x.x or 172.x.x.x
   - This is your virtual LAN IP
   - Use this instead of your real IP!

---

## Testing Connection

Before starting MSFS Copilot, verify ZeroTier works:

### From Player 2's Computer:
```powershell
# Ping Player 1
ping 10.147.20.100

# Expected output:
Reply from 10.147.20.100: bytes=32 time=25ms TTL=64
Reply from 10.147.20.100: bytes=32 time=26ms TTL=64

# Good latency: <50ms
# Acceptable: 50-100ms
# Too high: >100ms (but may still work)
```

### From Player 1's Computer:
```powershell
# Ping Player 2
ping 10.147.20.101

# Should also get replies
```

**If pings work, MSFS Copilot will work!**

---

## Using with MSFS Copilot

### Master (Player 1):
```
╔════════════════════════════════════════╗
║  MSFS Copilot - Shared Cockpit POC    ║
╚════════════════════════════════════════╝

✓ SimConnect found
✓ Microsoft Flight Simulator is running

Select connection type:
  1. Direct (LAN only)
  2. Relay (Internet - requires relay server)
  3. Help me choose

Connection type (1, 2, or 3): 1  ← Choose Direct!

Select mode:
  1. Pilot Flying (Master)
  2. Pilot Monitoring (Slave)

Choice (1 or 2): 1

✓ WebSocket server started on ws://0.0.0.0:8080/copilot
📡 Broadcasting your controls...

Your ZeroTier IP: 10.147.20.100  ← Share this!
```

### Slave (Player 2):
```
Connection type: 1  ← Direct mode

Choice (1 or 2): 2

Enter master IP address: 10.147.20.100  ← Player 1's ZeroTier IP

✓ Connected to master
📡 Receiving controls from master...
```

---

## Troubleshooting

### "Access Denied" when joining network
- Normal! Just means you need authorization
- Network owner must check Auth checkbox at my.zerotier.com

### Can't ping ZeroTier IP
**Check 1: Both authorized?**
- Go to https://my.zerotier.com/
- Click network name
- Both devices show "Online" and "OK"

**Check 2: ZeroTier running?**
- Look for icon in system tray
- If not running, start ZeroTier One

**Check 3: Firewall blocking ZeroTier?**
- Windows: Allow ZeroTier in Windows Firewall
- Mac: System Preferences → Security → Allow ZeroTier

### High latency (>100ms)
- Normal for long distances (e.g., US to Europe)
- ZeroTier uses direct P2P when possible
- May route through ZeroTier's relay servers
- Usually <50ms within same country

### "Connection refused" in MSFS Copilot
- Master app not running yet
- Or: Wrong IP address (use ZeroTier IP, not real IP!)
- Verify with `ping` first

---

## Advanced: Multiple Players

ZeroTier supports **25 devices FREE**!

Want to fly with 3+ people?
1. All join same ZeroTier network
2. One person runs Master
3. Others run Slave and connect to Master's ZeroTier IP

---

## Comparison: ZeroTier vs Other Methods

| Method | Setup Time | Cost | Port Forward | Difficulty |
|--------|------------|------|--------------|------------|
| **ZeroTier** | 5 min | FREE | No | Easy ⭐ |
| Direct (same LAN) | 0 min | FREE | No | Easiest |
| Port Forward | 30 min | FREE | Yes | Hard |
| Relay Server | 1 hour | $5-6/mo | No | Medium |
| Tailscale | 5 min | FREE | No | Easy ⭐ |

**ZeroTier is the best option for internet play!**

---

## Security

✅ **Encrypted:** All traffic encrypted end-to-end
✅ **Private:** Only authorized devices can join
✅ **No ports exposed:** Your real IP hidden
✅ **Audited:** Open source, security audited

**Safe for personal use!**

---

## Alternatives to ZeroTier

### Tailscale
- Similar to ZeroTier
- Also free for personal use
- Slightly easier setup
- Uses WireGuard protocol
- https://tailscale.com/

### Hamachi
- Older solution
- LogMeIn account required
- Free tier limited to 5 devices
- https://www.vpn.net/

### Radmin VPN
- Free, no registration
- Simple setup
- Windows only
- https://www.radmin-vpn.com/

**I recommend ZeroTier or Tailscale.**

---

## Cost Breakdown

### Free Tier (Personal Use)
- Up to 25 devices
- Unlimited data transfer
- Unlimited networks
- **$0/month forever**

### Paid Plans (Commercial Use)
- $5/mo: 100 devices
- Custom: Enterprise features

**For flying with friends? FREE tier is perfect!**

---

## Summary

**To fly together over the internet:**

1. ✅ Install ZeroTier (both players)
2. ✅ Create network (Player 1)
3. ✅ Join network (Player 2)
4. ✅ Use Direct mode with ZeroTier IPs
5. ✅ Fly!

**Total time: 5 minutes**
**Total cost: $0**
**Difficulty: Very easy**

**This is the recommended solution for internet play!**

---

## Need Help?

- ZeroTier Docs: https://docs.zerotier.com/
- ZeroTier Community: https://discuss.zerotier.com/
- MSFS Copilot Issues: See TROUBLESHOOTING.md
