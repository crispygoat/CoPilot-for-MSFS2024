# Phase 2: Full Cessna 172 Implementation Plan

## Current Status

✅ **Phase 1 Complete:**
- Aircraft configuration system created
- Cessna 172 config with 35+ variables
- Expanded data structures
- Documentation complete

⏸️ **Phase 2 Pending:**
- Bridge needs to support Cessna 172 variables
- Clients need to use expanded data
- Testing required

## What Needs to Be Done

### Task 1: Update Bridge for Cessna 172

**File:** `bridge/Program.cs`

**Changes needed:**
1. Add Cessna172Data struct (already created in Cessna172Bridge.cs)
2. Add mode detection (--cessna172 flag)
3. Register all 35 variables on Init
4. Return Cessna172Data instead of FlightData
5. Write all 35 variables on write command

**Estimated effort:** 2-3 hours
**Complexity:** Medium

### Task 2: Update BridgeClient Protocol

**File:** `src/BridgeClient.cs`

**Changes needed:**
1. Add aircraft mode parameter
2. Send aircraft type to bridge on connect
3. Handle expanded response data
4. Convert to ExpandedFlightData format

**Estimated effort:** 1 hour
**Complexity:** Low

### Task 3: Update Master/Slave Clients

**Files:** `src/BridgeMasterClient.cs`, `src/BridgeSlaveClient.cs`

**Changes needed:**
1. Detect aircraft on startup
2. Load appropriate config
3. Use ExpandedFlightData instead of FlightControlData
4. Show support level warning to users

**Estimated effort:** 2 hours
**Complexity:** Medium

### Task 4: Testing

**Requirements:**
- Two MSFS instances (or two computers)
- Both running Cessna 172
- Both loaded at same airport

**Test cases:**
1. Basic flight controls sync
2. Engine controls (mixture, prop, carb heat)
3. Electrical systems (battery, alternator)
4. Lights (all 5 types)
5. Autopilot (heading, altitude)
6. Radios (frequency changes)
7. Systems (flaps, parking brake)

**Estimated effort:** 2-3 hours
**Complexity:** Low (if everything works!), High (if debugging needed)

## Total Effort Estimate

**Optimistic:** 6-8 hours
**Realistic:** 10-12 hours
**Pessimistic:** 15-20 hours (with debugging)

## Alternative: Incremental Approach

Instead of implementing all 35 variables at once, we could do this incrementally:

### Phase 2A: Add Essential Systems (2-3 hours)
- Flaps
- Trim
- Parking Brake
- Mixture

**Benefit:** Quick win, immediate value

### Phase 2B: Add Autopilot (2-3 hours)
- AP Master
- Heading Hold
- Altitude Hold

**Benefit:** Major feature, highly requested

### Phase 2C: Add Everything Else (4-6 hours)
- Lights
- Electrical
- Radios
- Fuel

**Benefit:** Complete Cessna 172 support

## Recommendation

Given the complexity and time investment, I recommend:

**Option 1: Complete Now (if you have time)**
- Full implementation in one session
- Get complete Cessna 172 support working
- Can test immediately if you have two instances

**Option 2: Incremental (spread over multiple sessions)**
- Phase 2A now (essential systems)
- Phase 2B next session (autopilot)
- Phase 2C later (everything else)

**Option 3: Pause Here (current recommendation)**
- What we've built so far is solid foundation
- Basic copilot (4 controls) is working with bridge
- Cessna 172 config is ready when needed
- Can resume Phase 2 anytime

## What Works Right Now

✅ **Master/Slave with basic controls**
- Aileron, elevator, rudder, throttle
- Bridge architecture working
- Can fly together with basic controls

✅ **Infrastructure for expansion**
- Config system ready
- Data structures ready
- Documentation complete

## Decision Point

**Do you want to:**

A) **Continue now** - Implement full Cessna 172 (6-12 hours estimated)
B) **Do incremental** - Add just flaps/trim/mixture first (2-3 hours)
C) **Pause here** - Current basic version works, expand later

Let me know your preference and I'll proceed accordingly!

## Quick Start (if continuing)

If you choose to continue, here's the order:

1. I'll update bridge/Program.cs with Cessna172Data support
2. I'll update BridgeClient to detect aircraft and use correct mode
3. I'll update Master/Slave to use ExpandedFlightData
4. We'll build and test with one MSFS instance first
5. You'll test with two instances when available

Ready to proceed with any option you choose!
