# Testing Guide

## Pre-Test Checklist

- [ ] .NET 6.0+ installed
- [ ] MSFS 2020 or 2024 installed
- [ ] SimConnect DLL path configured in `.csproj`
- [ ] Project builds without errors (`dotnet build`)
- [ ] Firewall allows port 8080 (if testing across network)

## Test Plan

### Test 1: SimConnect Connection (Single Instance)

**Objective:** Verify SimConnect can read data from MSFS

**Steps:**
1. Start MSFS
2. Load into any aircraft (e.g., Cessna 152)
3. Load at any airport (e.g., KLAX)
4. Wait until fully loaded in cockpit
5. Run `dotnet run` and select mode 1 (Master)
6. Look for "✓ Connected to MSFS via SimConnect"

**Expected Result:**
- ✓ No errors
- ✓ "Connected to MSFS" message appears
- ✓ "Broadcasting your controls..." appears

**Troubleshooting:**
- If connection fails, check MSFS is running
- Verify you're in the cockpit (not main menu)
- Check SimConnect.dll path in project file

---

### Test 2: Control Reading

**Objective:** Verify controls are being read from MSFS

**Steps:**
1. Complete Test 1
2. Move the yoke left/right (aileron)
3. Move the yoke forward/backward (elevator)
4. Move rudder pedals
5. Adjust throttle

**Expected Result:**
- Console should show connection activity
- Master broadcasts data to any connected clients

**Note:** Without a slave connected, you won't see the values. This is normal.

---

### Test 3: Network Communication (Same Computer)

**Objective:** Test WebSocket communication between master and slave

**Steps:**

**Master Side:**
1. Start MSFS (first instance)
2. Load Cessna 152 at KLAX, runway 24L
3. Run `start-master.bat` or `dotnet run` → Select 1
4. Note the message "WebSocket server started on ws://localhost:8080/copilot"

**Slave Side (same computer):**
5. Start MSFS (second instance, windowed mode)
   - You may need to use Alt+Enter to window MSFS
   - Load the SAME aircraft (Cessna 152) at SAME airport (KLAX runway 24L)
6. Open a new terminal/command prompt
7. Run `start-slave.bat` or `dotnet run` → Select 2
8. Enter `localhost` when prompted for IP

**Expected Result:**
- Master shows: "✓ Slave connected: [ID]"
- Slave shows: "✓ Connected to master"
- Slave console displays control values updating

---

### Test 4: Control Synchronization

**Objective:** Verify slave aircraft mirrors master's controls

**Setup:**
- Both MSFS instances running
- Same aircraft, same airport, same runway
- Master and slave apps connected

**Test Cases:**

**4.1 Aileron Test**
1. Master: Move yoke left
2. Slave: Observe aircraft should roll left
3. Master: Move yoke right
4. Slave: Observe aircraft should roll right

**Expected:** Slave mirrors master's roll

**4.2 Elevator Test**
1. Master: Pull yoke back
2. Slave: Observe nose should pitch up
3. Master: Push yoke forward
4. Slave: Observe nose should pitch down

**Expected:** Slave mirrors master's pitch

**4.3 Throttle Test**
1. Master: Increase throttle to 50%
2. Slave: Observe throttle lever should move to 50%
3. Master: Increase to 100%
4. Slave: Observe throttle at 100%

**Expected:** Slave mirrors master's throttle

**4.4 Combined Flight Test**
1. Master: Perform takeoff
   - Full throttle
   - Rotate at 55 knots
   - Climb to 1000 feet
2. Slave: Watch aircraft mirror all movements

**Expected:** Both aircraft should fly in sync

---

### Test 5: Network Test (LAN)

**Objective:** Test across two different computers on same network

**Prerequisites:**
- Two computers on same network
- MSFS installed on both
- App built on both

**Steps:**

**Master Computer:**
1. Find IP address: Run `ipconfig` and note IPv4 address (e.g., 192.168.1.100)
2. Ensure firewall allows port 8080 inbound
3. Start MSFS, load aircraft
4. Run master mode
5. Share IP with slave player

**Slave Computer:**
6. Start MSFS, load SAME aircraft at SAME location
7. Run slave mode
8. Enter master's IP (e.g., 192.168.1.100)

**Expected Result:**
- Connection established
- Control sync works as in Test 4
- Latency should be <50ms on good LAN

---

### Test 6: Stress Test

**Objective:** Test stability over extended period

**Steps:**
1. Establish master-slave connection
2. Master performs 30-minute flight
3. Monitor for:
   - Memory leaks
   - Connection drops
   - Sync drift
   - CPU usage

**Expected Result:**
- No crashes
- Consistent performance
- Memory usage stable
- CPU usage <10%

---

### Test 7: Reconnection Test

**Objective:** Verify behavior when connection is lost

**Steps:**
1. Establish connection
2. Disconnect slave (close app or disconnect network)
3. Reconnect slave after 30 seconds

**Current Expected Result:**
- Manual reconnection required (restart slave app)

**Future Improvement:**
- Auto-reconnection logic

---

## Known Issues & Workarounds

### Issue: "Failed to connect to MSFS"
**Cause:** SimConnect not available
**Fix:**
- Ensure MSFS is running
- Load into cockpit (not main menu)
- Check SimConnect.dll path

### Issue: Slave can't connect to master
**Cause:** Network/firewall
**Fix:**
- Use `localhost` if same PC
- Check IP address is correct
- Allow port 8080 in firewall
- Try disabling firewall temporarily for testing

### Issue: Controls laggy or jittery
**Cause:** Network latency or update rate
**Fix:**
- Reduce network latency (use LAN not WiFi)
- Adjust update rate in code (change `Thread.Sleep(50)`)
- Try different aircraft (some have more responsive controls)

### Issue: Aircraft positions diverge
**Cause:** This POC doesn't sync position, only controls
**Workaround:**
- Both start at exact same location
- Physics differences may cause slight drift
- Consider this expected behavior for POC

### Issue: Can't run two MSFS instances on same PC
**Cause:** MSFS may not support multiple instances
**Workaround:**
- Test across two computers instead
- Or use VM for second instance (requires powerful PC)

---

## Performance Metrics to Track

During testing, monitor:

| Metric | Target | Measurement |
|--------|--------|-------------|
| Latency | <100ms | Time from master input to slave response |
| Bandwidth | <10 KB/s | Network usage per connection |
| CPU Usage | <10% | Task Manager / htop |
| Memory | Stable | Should not continuously increase |
| Update Rate | ~20 Hz | Messages per second |

---

## Success Criteria

The POC is successful if:

- ✓ Master can read controls from MSFS
- ✓ Slave can write controls to MSFS
- ✓ Network communication is stable
- ✓ Control movements are synchronized
- ✓ Latency is acceptable (<200ms)
- ✓ No crashes during 30-minute flight
- ✓ Works across two computers on LAN

---

## Next Steps After Testing

Once POC is validated:

1. **Expand control set:**
   - Flaps, landing gear, brakes
   - Avionics switches
   - Autopilot settings

2. **Improve synchronization:**
   - Position correction algorithm
   - Interpolation for smoother updates
   - Delta compression for bandwidth

3. **Add features:**
   - Role switching (swap who's flying)
   - Aircraft-specific configs
   - Save/load session state

4. **Build UI:**
   - GUI instead of console
   - Status indicators
   - Configuration panel

5. **Security:**
   - Add authentication
   - Encrypt WebSocket (WSS)
   - Rate limiting

6. **Production ready:**
   - Error handling
   - Logging system
   - Installer/packaging
   - Documentation
