# Internet Connectivity Guide

## Current Limitations

The POC uses **direct WebSocket connections**, which works great on LAN but has challenges over internet:

| Challenge | Why It's a Problem |
|-----------|-------------------|
| Port Forwarding | Master must configure their router (complicated) |
| Public IP | Many ISPs use CGNAT (no direct connection possible) |
| Firewall | Both parties need to allow connections |
| Security | No encryption (data sent in plaintext) |
| NAT Traversal | Routers block incoming connections by default |

## Solutions for Internet Play

### ✅ Option 1: Cloud Relay Server (Recommended)

**How it works:**
```
Master → Cloud Server ← Slave
   ↑                      ↑
   Both connect OUT (no port forwarding needed!)
```

**Advantages:**
- ✅ No port forwarding required
- ✅ No public IP needed
- ✅ Works behind any firewall/NAT
- ✅ Can add encryption (WSS)
- ✅ Can support multiple sessions
- ✅ Easy to add authentication

**Disadvantages:**
- Requires hosting a server (small cost: ~$5/month)
- Slightly higher latency (+20-50ms)

**Implementation:** See below for relay server code

---

### ✅ Option 2: VPN Services (Easiest - No Code Changes!)

Use a **virtual LAN** service to make internet connections appear as LAN:

#### ZeroTier (Recommended)
**Free for personal use**

1. Both players install [ZeroTier](https://www.zerotier.com/)
2. Create a network (takes 30 seconds)
3. Both join the same network
4. You get virtual IP addresses (e.g., 10.147.x.x)
5. Use these IPs in the copilot app

**Advantages:**
- ✅ Free
- ✅ No code changes needed
- ✅ Encrypted automatically
- ✅ Low latency
- ✅ Works on LAN too

#### Tailscale
Similar to ZeroTier, also free for personal use.

#### Hamachi
Older solution but still works.

**Setup Time:** 5 minutes
**Cost:** Free
**This is the EASIEST solution!**

---

### Option 3: P2P with STUN/TURN (Most Complex)

**How it works:**
Uses WebRTC techniques to establish direct connections without port forwarding.

**Advantages:**
- ✅ No relay server needed (after initial connection)
- ✅ Direct connection = lowest latency

**Disadvantages:**
- Complex to implement
- May not work on all networks
- Requires STUN/TURN servers

---

### Option 4: Port Forwarding (Current Method)

**How it works:**
Master opens port 8080 on their router, slave connects to their public IP.

**Setup:**
1. Master: Log into router
2. Forward port 8080 → their PC's local IP
3. Find public IP: https://whatismyip.com
4. Share public IP with slave
5. Slave connects to: `<public-ip>:8080`

**Disadvantages:**
- ❌ Complicated for non-technical users
- ❌ Doesn't work with CGNAT ISPs
- ❌ Security risk (open port)
- ❌ Not user-friendly

---

## Recommended Solution: ZeroTier + Current App

**This requires ZERO code changes and works perfectly!**

### Setup Instructions

#### Master Setup:
```
1. Install ZeroTier: https://www.zerotier.com/download/
2. Create account (free)
3. Create a network
   - Go to: https://my.zerotier.com/
   - Click "Create A Network"
   - Note the Network ID (16 characters)
4. Join the network:
   - ZeroTier icon in system tray → Join Network
   - Enter Network ID
5. Find your ZeroTier IP:
   - Open ZeroTier → Show Networks
   - Note the "Managed IP" (e.g., 10.147.20.100)
6. Start MSFS and run: start-master.bat
7. Share your ZeroTier IP with the slave player
```

#### Slave Setup:
```
1. Install ZeroTier
2. Join the SAME network:
   - Ask master for Network ID
   - ZeroTier → Join Network → Enter ID
3. Start MSFS and run: start-slave.bat
4. Enter master's ZeroTier IP (e.g., 10.147.20.100)
```

**That's it!** No port forwarding, no firewall changes, works everywhere.

---

## Alternative: Cloud Relay Server Implementation

If you want a truly zero-setup experience for users, implement a relay server.

### Architecture

```
┌─────────┐                    ┌─────────────┐                    ┌─────────┐
│ Master  │───WebSocket OUT───→│ Cloud Relay │←───WebSocket OUT───│ Slave   │
│  MSFS   │                    │   Server    │                    │  MSFS   │
└─────────┘                    └─────────────┘                    └─────────┘
                                     ↓
                              Hosted on cloud
                              (AWS, Azure, etc.)
```

### Benefits
- Users just run the app - no network setup
- Server handles NAT traversal
- Can add features:
  - Session codes (like "Join session: ABC123")
  - User authentication
  - Multiple simultaneous sessions
  - Encryption
  - Matchmaking

### Implementation

See `src/RelayServer.cs` and `src/RelayClient.cs` (files to be created)

---

## Latency Comparison

| Connection Type | Expected Latency | User Friendliness |
|----------------|------------------|-------------------|
| Same PC (localhost) | <5ms | Testing only |
| LAN (direct) | 1-10ms | Perfect |
| ZeroTier/Tailscale | 20-50ms | Excellent |
| Relay Server | 30-80ms | Excellent |
| Port Forward | 20-50ms | Poor (setup) |
| Internet Direct | 20-100ms | Good if working |

**Target:** <100ms is perfectly playable for flight simulation

---

## Security Considerations

### Current Implementation (⚠️ Not Secure)
- Data sent in plaintext
- No authentication
- Anyone who knows your IP can connect

### For Internet Use, Add:

1. **WSS (WebSocket Secure)**
   ```csharp
   // Instead of ws://
   var server = new WebSocketServer("wss://...");
   ```

2. **Session Codes**
   ```
   Master generates: ABC123
   Slave enters: ABC123
   Only matching codes can connect
   ```

3. **Password Protection**
   ```
   Master sets password
   Slave must enter same password
   ```

4. **Encryption**
   - Encrypt JSON data before sending
   - Use AES or similar

---

## My Recommendation

**For your use case (two friends flying together):**

### Short Term: Use ZeroTier
1. Install ZeroTier (5 minutes)
2. Create network and share ID
3. Use existing app with ZeroTier IPs
4. ✅ Done! No code changes needed

### Long Term: Add Relay Server
1. Deploy simple relay server ($5/month hosting)
2. Update app to use `wss://your-relay-server.com`
3. Add session codes
4. Users just "Create Session" or "Join Session"

---

## Testing Over Internet

### Test with ZeroTier First:
```bash
# Both players install ZeroTier
# Join same network
# Use ZeroTier IPs instead of public IPs
# Everything else stays the same!
```

### Verify Connectivity:
```powershell
# From slave computer:
ping <master-zerotier-ip>

# Should get <50ms response
# If it works, the app will work too!
```

---

## Implementation Priority

1. **Use ZeroTier NOW** - Works with current code
2. **Add session codes** - Better UX (next update)
3. **Create relay server** - Best UX (future)
4. **Add encryption** - Security (production)

Would you like me to:
1. Create relay server code?
2. Add session code system to current app?
3. Create detailed ZeroTier setup guide?
