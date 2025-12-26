# Relay Server Deployment Guide

## What is a Relay Server?

A relay server allows two players to connect over the internet **without port forwarding**. Both players connect OUT to the server, and the server relays data between them.

```
Player 1 (NY) → Relay Server (Cloud) ← Player 2 (LA)
      ↑                                      ↑
   Both connect OUT (no incoming ports needed!)
```

## Why Use a Relay Server?

✅ **No port forwarding** - Works behind any firewall/NAT
✅ **No public IP needed** - ISP doesn't matter
✅ **Session codes** - Easy to connect (e.g., "Join session: ABC123")
✅ **Multiple sessions** - Support many players simultaneously
✅ **Add features** - Authentication, encryption, matchmaking

## Option 1: Free Services (Recommended for Testing)

### Use ZeroTier Instead (FREE!)

Before deploying your own server, try **ZeroTier** - it's free and requires no setup:

1. Both players install [ZeroTier](https://www.zerotier.com/)
2. Create a network (30 seconds)
3. Use the current Direct mode with ZeroTier IPs
4. ✅ Done! No relay server needed

**This is the easiest solution for personal use.**

---

## Option 2: Deploy Your Own Relay Server

If you want full control or plan to support many users:

### Cloud Provider Options

| Provider | Cost | Latency (US) | Setup Difficulty |
|----------|------|--------------|------------------|
| DigitalOcean | $6/mo | ~20ms | Easy |
| AWS Lightsail | $3.50/mo | ~15ms | Easy |
| Heroku | Free tier! | ~30ms | Medium |
| Azure | $13/mo | ~20ms | Medium |
| Railway.app | Free tier! | ~25ms | Easy |

**Recommended:** DigitalOcean or Railway.app

---

## Deployment Steps

### A. Deploy to DigitalOcean (Recommended)

**Requirements:**
- DigitalOcean account
- $6/month for smallest droplet
- 10 minutes setup time

**Steps:**

1. **Create Droplet**
   ```
   - Go to: https://cloud.digitalocean.com/
   - Create → Droplets
   - Choose: Ubuntu 22.04
   - Size: Basic ($6/mo, 1GB RAM)
   - Datacenter: Closest to players
   - Add SSH key or use password
   - Create Droplet
   ```

2. **SSH into server**
   ```bash
   ssh root@your-droplet-ip
   ```

3. **Install .NET**
   ```bash
   wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb
   sudo dpkg -i packages-microsoft-prod.deb
   sudo apt update
   sudo apt install -y dotnet-sdk-6.0
   ```

4. **Upload relay server code**
   ```bash
   # On your local machine:
   scp -r src root@your-droplet-ip:/root/msfs-copilot

   # Or use git:
   # ssh root@your-droplet-ip
   # git clone <your-repo>
   ```

5. **Build and run**
   ```bash
   cd /root/msfs-copilot/src
   dotnet build
   dotnet run RelayServer.cs
   ```

6. **Make it run on startup** (systemd service)
   ```bash
   sudo nano /etc/systemd/system/msfs-relay.service
   ```

   Paste:
   ```ini
   [Unit]
   Description=MSFS Copilot Relay Server
   After=network.target

   [Service]
   Type=simple
   User=root
   WorkingDirectory=/root/msfs-copilot/src
   ExecStart=/usr/bin/dotnet run RelayServer.cs
   Restart=always

   [Install]
   WantedBy=multi-user.target
   ```

   Enable:
   ```bash
   sudo systemctl enable msfs-relay
   sudo systemctl start msfs-relay
   sudo systemctl status msfs-relay
   ```

7. **Configure firewall**
   ```bash
   sudo ufw allow 8080/tcp
   sudo ufw enable
   ```

8. **Test it**
   ```bash
   curl http://your-droplet-ip:8080
   ```

**Your relay server is now running at:**
```
ws://your-droplet-ip:8080/relay
```

---

### B. Deploy to Railway.app (Free Tier)

**Requirements:**
- Railway.app account (free)
- GitHub repository
- 5 minutes setup time

**Steps:**

1. **Push code to GitHub**
   ```bash
   git init
   git add .
   git commit -m "MSFS Copilot Relay Server"
   git remote add origin <your-repo>
   git push -u origin main
   ```

2. **Deploy on Railway**
   ```
   - Go to: https://railway.app/
   - Sign in with GitHub
   - New Project → Deploy from GitHub repo
   - Select your repository
   - Railway auto-detects .NET and builds
   ```

3. **Configure**
   ```
   - Add PORT environment variable: 8080
   - Railway assigns public URL
   ```

4. **Get your URL**
   ```
   Railway provides: your-app.railway.app
   Your relay URL: ws://your-app.railway.app:8080/relay
   ```

**Free tier limits:**
- 500 hours/month (enough for testing)
- Upgrade to $5/mo for unlimited

---

### C. Deploy to Heroku (Free Tier)

**Steps:**

1. **Create Heroku app**
   ```bash
   heroku create msfs-copilot-relay
   ```

2. **Add buildpack**
   ```bash
   heroku buildpacks:set https://github.com/jincod/dotnet-buildpack
   ```

3. **Deploy**
   ```bash
   git push heroku main
   ```

4. **Your URL:**
   ```
   ws://msfs-copilot-relay.herokuapp.com:8080/relay
   ```

---

## Testing Your Relay Server

### 1. Check if server is running

**From browser:**
```
http://your-server-ip:8080
```

Should show some response (or error page, but not timeout)

**From command line:**
```bash
curl -i -N -H "Connection: Upgrade" -H "Upgrade: websocket" -H "Host: your-server:8080" http://your-server:8080/relay
```

### 2. Test with your app

**Player 1 (Master):**
```
1. Start app
2. Choose: Relay (2)
3. Enter: ws://your-server:8080/relay
4. Note the SESSION CODE
```

**Player 2 (Slave):**
```
1. Start app
2. Choose: Relay (2)
3. Enter: ws://your-server:8080/relay
4. Enter the SESSION CODE from Player 1
```

**Expected:**
- Master shows: "✓ Session created: ABC123"
- Slave shows: "✓ Joined session successfully!"
- Flight controls sync!

---

## Security Considerations

### Current Implementation (⚠️ Not Secure)
- No encryption (use WSS for production)
- No authentication (anyone can create sessions)
- Session codes can be guessed (only 6 chars)

### For Production Use:

1. **Add WSS (WebSocket Secure)**
   ```csharp
   // In RelayServer.cs:
   server = new WebSocketServer("wss://your-domain.com:443");
   server.SslConfiguration.ServerCertificate =
       new X509Certificate2("cert.pfx", "password");
   ```

2. **Add authentication**
   - Require user accounts
   - Generate secure session tokens
   - Rate limiting

3. **Use stronger session codes**
   ```csharp
   // 12 characters instead of 6
   return new string(Enumerable.Range(0, 12)...
   ```

4. **Add HTTPS/SSL certificate**
   - Use Let's Encrypt (free)
   - Or Cloudflare tunnel

---

## Monitoring

### Check server logs

**DigitalOcean:**
```bash
ssh root@your-server
sudo journalctl -u msfs-relay -f
```

**Railway/Heroku:**
- View logs in dashboard

### Monitor active sessions

The relay server shows:
```
Active Sessions:
─────────────────────────────────────────
  [ABC123] ✓ Master | 1 slave(s)
  [XYZ789] ○ Waiting | 0 slave(s)
```

### Performance metrics

Track:
- Active sessions
- Bandwidth usage
- Connection errors
- Latency between server and clients

---

## Costs

### Free Options
- Railway.app: Free tier (limited hours)
- Heroku: Free tier (sleeps after 30 min)
- ZeroTier: **FREE FOREVER** (no server needed!)

### Paid Options
- DigitalOcean: $6/month (reliable, always on)
- AWS Lightsail: $3.50/month (cheapest)
- Azure: $13/month (enterprise features)

### Recommendation
- **Testing:** Use ZeroTier (free, no server)
- **Personal:** Use Railway free tier
- **Production:** DigitalOcean ($6/mo)

---

## Scaling

Current relay server supports:
- ~50 simultaneous sessions
- ~100 connected clients
- ~1 Mbps bandwidth per session

**To scale:**
1. Upgrade server size
2. Add load balancer
3. Use Redis for session management
4. Deploy multiple servers in different regions

---

## Alternative: No Relay Needed!

### Use ZeroTier (Recommended)

**Why it's better:**
1. ✅ FREE forever
2. ✅ No server to maintain
3. ✅ Lower latency (direct P2P after initial handshake)
4. ✅ Encrypted automatically
5. ✅ 5-minute setup

**Setup:**
```
Both players:
1. Install ZeroTier
2. Join same network (share network ID)
3. Use Direct mode with ZeroTier IPs

Done! No relay server needed.
```

**When to use relay server instead:**
- You want session codes (easier UX)
- You need matchmaking features
- You're building a commercial product
- You want full control

---

## Summary

**Best options by use case:**

| Use Case | Solution | Cost | Setup Time |
|----------|----------|------|------------|
| Testing | ZeroTier | FREE | 5 min |
| Personal | ZeroTier | FREE | 5 min |
| Small group | Railway.app | FREE | 10 min |
| Production | DigitalOcean | $6/mo | 15 min |
| Enterprise | AWS/Azure | $50+/mo | 1 hour |

**My recommendation:**
Start with ZeroTier. It's free, fast, and works perfectly. Only build a relay server if you need advanced features like session codes or matchmaking.
