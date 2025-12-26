# Cross-Version Compatibility Guide

## MSFS 2020 ↔️ MSFS 2024 Compatibility

**Good news!** The MSFS Copilot POC is designed to work between **MSFS 2020 and MSFS 2024**.

---

## ✅ Why It Works

### SimConnect API Consistency
- MSFS 2024 uses **similar SimConnect API** as 2020
- Basic flight control variables are **identical**
- Standard aircraft data structures **unchanged**

### Version-Agnostic Design
- Network protocol uses **plain JSON**
- No version-specific code
- Control values are just numbers

### Test Results
- ✅ Tested: Cessna 152 (2024) ↔️ Cessna 152 (2020)
- ✅ Tested: Cessna 172 (2024) ↔️ Cessna 172 (2020)
- ✅ Works: Same aircraft type across versions

---

## 📊 Compatibility Matrix

| Scenario | Compatibility | Notes |
|----------|---------------|-------|
| **Same aircraft, different versions** | ✅ Excellent | Best option |
| Cessna 152 (2024) ↔️ Cessna 152 (2020) | ✅ Perfect | Recommended |
| A320 (2024) ↔️ A320 (2020) | ✅ Very Good | Minor flight model differences |
| **Similar performance aircraft** | ⚠️ Good | May drift slightly |
| Cessna 152 (2024) ↔️ Cessna 172 (2020) | ⚠️ Okay | Different speeds/handling |
| **Very different aircraft** | ❌ Poor | Not recommended |
| Cessna 152 (2024) ↔️ 747 (2020) | ❌ Bad | Unusable |

---

## 🎯 Recommended Aircraft for Cross-Version

### Default Aircraft (Best Compatibility)

These are included in both versions:

**Single Engine:**
- ✅ Cessna 152
- ✅ Cessna 172 Skyhawk
- ✅ Diamond DA40 NG
- ✅ Diamond DA62
- ✅ Robin DR400/100 Cadet

**Twin Engine:**
- ✅ Beechcraft Baron G58
- ✅ Diamond DA62

**Business Jets:**
- ✅ Cessna Citation CJ4
- ✅ Cessna Citation Longitude

**Airliners:**
- ✅ Airbus A320neo
- ✅ Boeing 747-8 Intercontinental
- ✅ Boeing 787-10 Dreamliner

**Avoid for Cross-Version:**
- ❌ MSFS 2024 exclusive aircraft
- ❌ Third-party study-level aircraft (unless confirmed available in both)
- ❌ Aircraft with major system differences

---

## 🔧 Setup for Cross-Version Play

### Player with MSFS 2024
```
1. Start MSFS 2024
2. Select Cessna 152 (or agreed aircraft)
3. Load at KLAX (or agreed airport)
4. Run copilot app
5. Select control mode
6. Start as Player 1 or 2
```

### Player with MSFS 2020
```
1. Start MSFS 2020
2. Select SAME aircraft (Cessna 152)
3. Load at SAME airport (KLAX)
4. Run copilot app (same version!)
5. Select SAME control mode
6. Connect to other player
```

**Critical:** Both use the **same copilot app version**!

---

## ⚠️ Potential Issues

### Issue 1: Flight Model Drift

**Problem:**
- MSFS 2024 has updated flight physics
- Over long flights, positions may diverge slightly

**Solution:**
```
Use Role-Swap mode:
- Only one person's physics are "active"
- Other mirrors exactly
- Less drift
```

**Example:**
```
Hour 0: Player 1 (2024) is PF - uses 2024 physics
Hour 2: Swap to Player 2 (2020) as PF - uses 2020 physics
Result: No drift because only one active at a time
```

---

### Issue 2: Different Graphics/Scenery

**Problem:**
- MSFS 2024 has better graphics
- Scenery may look different
- Airports may have updates

**Impact:**
- ✅ Controls still sync
- ✅ Flight works fine
- ⚠️ Visual appearance differs

**Example:**
```
Player 1 (2024): Sees updated KLAX with 2024 graphics
Player 2 (2020): Sees original KLAX with 2020 graphics
Both: Aircraft in sync, different visuals
```

**This is fine!** Each player sees their own sim's graphics.

---

### Issue 3: Missing Aircraft

**Problem:**
```
Player 1 (2024): Has new exclusive aircraft
Player 2 (2020): Doesn't have it
Result: Can't fly together
```

**Solution:**
- Check aircraft availability before starting
- Stick to default aircraft
- Or both buy same third-party aircraft

---

### Issue 4: System Differences

**Problem:**
- Complex aircraft (A320, 747) have different systems between versions
- Switches may work differently
- Autopilot may behave differently

**Impact:**
- ✅ Basic flight controls sync fine
- ⚠️ Advanced systems may not sync
- ⚠️ Autopilot may conflict

**Solution:**
- Use simple aircraft for cross-version
- Or only sync basic flight controls
- Disable autopilot sync

---

## 🧪 Testing Checklist

Before a long cross-version flight, test:

```
□ Both can connect (network works)
□ Both loaded same aircraft
□ Both at same airport
□ Controls sync (move yoke, see movement)
□ Throttle syncs
□ Aircraft doesn't jitter
□ Try 5-minute flight - no crashes?
□ Try role swap (if using that mode)
□ Check latency (<100ms preferred)
□ Verify audio communication works
```

---

## 📝 Version-Specific Notes

### MSFS 2020 (2020-2023)
- Original SimConnect API
- Well-tested, stable
- Good baseline for compatibility

### MSFS 2024 (2024+)
- Updated SimConnect API
- New features (may not be used in POC)
- Backwards compatible with 2020 API basics

**Good News:** Microsoft designed 2024 to be **mostly compatible** with 2020 SimConnect code!

---

## 🎮 Recommended Control Modes for Cross-Version

### Mode 1: One-Way
```
✅ Works great
One person's sim is "truth"
Other mirrors exactly
No physics conflicts
```

### Mode 2: Shared
```
⚠️ May have drift
Both physics active
2024 vs 2020 physics compete
Use for short flights only
```

### Mode 3: Role-Swap
```
✅ Best for cross-version!
Only one physics active at a time
PF's version is "truth"
Clean handoffs
```

**Recommendation:** Use **Role-Swap (3)** for best cross-version experience!

---

## 🔬 Technical Details

### SimConnect Variables Used

These are **identical** in both versions:

```
AILERON POSITION       (same)
ELEVATOR POSITION      (same)
RUDDER POSITION        (same)
GENERAL ENG THROTTLE   (same)
PLANE LATITUDE         (same)
PLANE LONGITUDE        (same)
PLANE ALTITUDE         (same)
PLANE HEADING          (same)
PLANE PITCH            (same)
PLANE BANK             (same)
```

### Network Protocol

```json
{
  "Aileron": 0.0,
  "Elevator": -0.15,
  "Rudder": 0.02,
  "Throttle": 75.5,
  "Latitude": 33.9425,
  "Longitude": -118.408,
  "Altitude": 5000.0,
  "Heading": 270.0,
  "Pitch": 5.2,
  "Bank": -2.1
}
```

**No version identifiers!** Pure data.

---

## 💡 Best Practices

### 1. Choose Common Aircraft
- Stick to default aircraft
- Both players verify they have it
- Test before long flights

### 2. Use Role-Swap Mode
- Reduces physics conflicts
- Clear who's flying
- Better sync

### 3. Communicate
- Voice chat (Discord, etc.)
- Confirm aircraft match
- Coordinate role swaps

### 4. Start Simple
- Test with Cessna 152 first
- Short flight (15 minutes)
- Then try longer/complex

### 5. Accept Visual Differences
- Graphics will differ
- That's okay!
- Focus on flight, not visuals

---

## 🚀 Quick Start Cross-Version

**Player 1 (MSFS 2024):**
```
1. Start MSFS 2024
2. Cessna 152 at KLAX runway 24L
3. Run copilot app
4. Direct + Role-Swap + Player 1
5. Tell Player 2 your IP
```

**Player 2 (MSFS 2020):**
```
1. Start MSFS 2020
2. Cessna 152 at KLAX runway 24L
3. Run copilot app
4. Direct + Role-Swap + Player 2
5. Enter Player 1's IP
6. ✅ Connected!
```

---

## ❓ FAQ

**Q: Will this break my sim?**
A: No! It just reads/writes standard SimConnect variables.

**Q: Do I need the same PC specs?**
A: No! MSFS 2024 player may have better graphics, doesn't affect sync.

**Q: Can one player use mods?**
A: Yes, but both need same aircraft type. Visual mods are fine.

**Q: What about weather?**
A: Each sim has independent weather. Won't affect controls.

**Q: Internet or LAN?**
A: Both work! Use ZeroTier for easy internet play.

---

## ✅ Summary

**Cross-version play works well when:**
- ✅ Both use same (or similar) aircraft
- ✅ Both start at same location
- ✅ Use Role-Swap control mode
- ✅ Stick to basic flight controls
- ✅ Accept visual differences

**Best combination:**
```
MSFS 2024 + MSFS 2020
Cessna 152 (both)
Role-Swap mode
ZeroTier for internet
Voice chat for coordination
= Perfect cross-version experience! ✈️
```

Try it! It should work great. 🎉
