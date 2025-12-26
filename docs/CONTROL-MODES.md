# Control Modes Explained

## Current Behavior

**One-Way Control (Master → Slave)**
- Master can control the aircraft ✅
- Slave receives controls but cannot override ❌
- Slave's aircraft mirrors Master's movements

This is the **default mode** in the POC.

---

## Why One-Way by Default?

### Prevents Control Conflicts
```
Bad scenario without control mode:
- Master: Pulls yoke up
- Slave: Pushes yoke down
- Result: Aircraft jerks violently!
```

### Simple to Implement
- Clear roles: one flies, one watches
- No conflict resolution needed
- Easy to understand

### Common Use Cases
1. **Training**: Instructor (Master) flies, Student (Slave) watches
2. **Demonstration**: Show someone how to fly
3. **Backup Pilot**: One person flies while other rests
4. **Recording**: Slave records video while Master flies

---

## Bidirectional Control Options

### Mode 1: One-Way (Current - Default)
```
Master ──control──> Slave
       <──nothing──
```

**Pros:**
- ✅ No conflicts
- ✅ Simple and stable
- ✅ Clear roles

**Cons:**
- ❌ Slave cannot help fly
- ❌ Not truly "shared" cockpit

**Use when:**
- Training scenarios
- One person wants to rest
- Demonstrating techniques

---

### Mode 2: Shared Control (Bidirectional)
```
Master <──controls──> Slave
       ──controls──>
```

**How it works:**
- Both read their own controls
- Both send controls to each other
- Whoever moves last "wins"
- Like two people holding same yoke

**Pros:**
- ✅ Both can fly
- ✅ True shared cockpit
- ✅ Can help in emergencies

**Cons:**
- ⚠️ Can fight for control
- ⚠️ Requires coordination
- ⚠️ More network traffic

**Use when:**
- Both pilots want to fly
- Taking turns
- Emergency situations (one pilot helps)

**Implementation:**
```csharp
// Both Master and Slave:
1. Read own controls from SimConnect
2. Send to other player
3. Receive from other player
4. Write to SimConnect (last update wins)
```

---

### Mode 3: Role-Based (Pilot Flying / Pilot Monitoring)
```
Current PF ──controls──> Current PM
           <──nothing──

[Press F1 to swap roles]

Current PM ──controls──> Current PF
           <──nothing──
```

**How it works:**
- One person is "Pilot Flying" (PF)
- Other is "Pilot Monitoring" (PM)
- Press a key to swap roles
- Only PF's controls are transmitted

**Pros:**
- ✅ Both can fly (but not simultaneously)
- ✅ No conflicts
- ✅ Realistic crew operations
- ✅ Clear who's in control

**Cons:**
- ⚠️ Must coordinate role swaps
- ⚠️ Need audio communication

**Use when:**
- Realistic airline operations
- Taking breaks (swap PF/PM)
- Learning to coordinate as crew

**Implementation:**
```csharp
bool isPilotFlying = true; // Master starts as PF

if (KeyPressed(F1))
{
    isPilotFlying = !isPilotFlying;
    SendRoleSwapMessage();
}

if (isPilotFlying)
{
    // Send controls
}
else
{
    // Receive controls only
}
```

---

### Mode 4: Split Control (Advanced)
```
Master: Flight controls (yoke, throttle)
Slave:  Systems (radios, autopilot, switches)
```

**How it works:**
- Master controls flight surfaces
- Slave controls avionics and systems
- Each person syncs different data

**Pros:**
- ✅ Most realistic
- ✅ No conflicts (different controls)
- ✅ True crew coordination

**Cons:**
- ⚠️ Complex to implement
- ⚠️ Aircraft-specific
- ⚠️ Requires extensive testing

**Use when:**
- Want realistic crew operations
- Complex aircraft (A320, 737)
- Each person has clear responsibilities

---

## Conflict Resolution Strategies

### Strategy 1: Last Write Wins (Simplest)
```
Master: Sets aileron to -0.5
Slave:  Sets aileron to +0.3 (50ms later)
Result: Aileron at +0.3
```

**Implementation:** Already works this way!

---

### Strategy 2: Weighted Average
```
Master: Sets aileron to -0.5
Slave:  Sets aileron to +0.3
Result: Aileron at (-0.5 + 0.3) / 2 = -0.1
```

**Smoother but less responsive**

---

### Strategy 3: Priority System
```
Master: Priority 1 (higher)
Slave:  Priority 2 (lower)
Result: Master's input always wins
```

**Like current one-way mode**

---

### Strategy 4: Threshold-Based
```
If difference < 5%: Use average
If difference > 5%: Last input wins
```

**Prevents small conflicts, allows overrides**

---

## Recommended Modes by Scenario

| Scenario | Recommended Mode | Why |
|----------|-----------------|-----|
| Learning to fly | One-Way | Instructor demonstrates |
| Taking turns | Role-Based | Clear who's flying |
| Emergency help | Shared Control | Both can assist |
| Airline operations | Split Control | Realistic crew duties |
| Casual flying | Shared Control | Both can participate |
| Long haul flight | Role-Based | Swap PF/PM to rest |

---

## Implementation Plan

### Phase 1: Add Shared Control (Bidirectional)
**Effort:** 1-2 hours
**Impact:** Both can fly

```csharp
// Change Master to also receive controls
masterClient.ReceiveControlsFromSlave();

// Change Slave to also send controls
slaveClient.SendControlsToMaster();
```

### Phase 2: Add Role Swap
**Effort:** 2-3 hours
**Impact:** Can swap who's flying

```csharp
// Add role state
enum Role { PilotFlying, PilotMonitoring }
Role currentRole;

// Add key handler
if (KeyPressed(F1))
    SwapRoles();
```

### Phase 3: Add Split Control
**Effort:** 5-10 hours
**Impact:** Most realistic

```csharp
// Define control sets
MasterControls: Aileron, Elevator, Rudder, Throttle
SlaveControls: Autopilot, Radios, Flaps, Gear
```

---

## Current Architecture Supports Bidirectional

Good news! The current WebSocket implementation **already supports** bidirectional communication:

```csharp
// Master WebSocket Server
ws.OnMessage += (sender, e) => {
    // Can receive messages from slaves!
}

// Slave WebSocket Client
ws.OnMessage += (sender, e) => {
    // Already receives from master
}
```

**To add bidirectional:**
1. Master subscribes to messages (already can)
2. Slave sends its controls (add this)
3. Both write received controls to SimConnect (already can)

**Changes needed:** ~50 lines of code!

---

## Quick Implementation: Shared Control Mode

Let me show you how easy it is to add:

### Master Changes:
```csharp
// Add: Listen for slave controls
ws.OnMessage += (sender, e) => {
    var slaveData = JsonConvert.DeserializeObject<FlightControlData>(e.Data);

    // Option 1: Always apply (shared control)
    simConnect.SetControlData(slaveData);

    // Option 2: Only if slave moved more recently
    if (slaveData.Timestamp > lastLocalUpdate)
        simConnect.SetControlData(slaveData);
};
```

### Slave Changes:
```csharp
// Add: Send own controls to master
simConnect.OnDataReceived += (sender, data) => {
    var json = JsonConvert.SerializeObject(data);
    ws.Send(json); // Send to master!
};
```

**That's it!** Now both can control.

---

## User Experience

### Current (One-Way):
```
╔════════════════════════════════════════╗
║  Master: You are Pilot Flying          ║
║  Broadcasting controls to slave...     ║
╚════════════════════════════════════════╝
```

### With Shared Control:
```
╔════════════════════════════════════════╗
║  Shared Control Mode                   ║
║  Both pilots can fly                   ║
║  Press F1 to lock controls (Master)    ║
╚════════════════════════════════════════╝
```

### With Role-Based:
```
╔════════════════════════════════════════╗
║  You are: Pilot Flying (PF)            ║
║  Other:   Pilot Monitoring (PM)        ║
║  Press F1 to swap roles                ║
╚════════════════════════════════════════╝
```

---

## Testing Considerations

### Test Shared Control:
1. Start both clients
2. Both move controls
3. Verify no violent jerking
4. Check latency doesn't cause oscillation
5. Test conflict scenarios

### Test Role Swap:
1. Start as Master (PF)
2. Press F1
3. Verify slave becomes PF
4. Verify controls swap
5. Verify UI updates

---

## Recommended Defaults

For most users:
- **Default:** One-Way (safest)
- **Advanced:** Shared Control (both can fly)
- **Pro:** Role-Based (realistic)

Add a menu option:
```
Select control mode:
  1. One-Way (Master flies only)
  2. Shared (Both can fly)
  3. Role-Based (Swap PF/PM)

Choice: 2
```

---

## Performance Impact

| Mode | Network Traffic | CPU Usage | Complexity |
|------|----------------|-----------|------------|
| One-Way | Low (one stream) | Low | Simple |
| Shared Control | Medium (two streams) | Medium | Simple |
| Role-Based | Low (one stream) | Low | Medium |
| Split Control | Medium | Medium | Complex |

**Shared Control Impact:**
- 2x network traffic (both send)
- Still very low: ~10-20 KB/s total
- No noticeable performance difference

---

## Summary

**Current:** Master controls, Slave watches (one-way)

**To add bidirectional:**
1. Slave also reads its own controls
2. Slave sends controls to Master
3. Master receives and applies them
4. Add conflict resolution (last-write-wins works!)

**Effort:** Small (~50 lines of code)
**Benefit:** True shared cockpit experience

Would you like me to implement shared control mode?
