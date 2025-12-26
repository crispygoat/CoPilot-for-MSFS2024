# Role Swap Mode - User Guide

## What is Role Swap Mode?

Role Swap allows **ONE person to fly at a time**, with clear roles and the ability to swap control with a single keypress.

```
Player 1: Pilot Flying (PF) ✈️  ──controls──> Aircraft
Player 2: Pilot Monitoring (PM) 👁️ ──watches──>

[Press F1 to swap]

Player 1: Pilot Monitoring (PM) 👁️ ──watches──>
Player 2: Pilot Flying (PF) ✈️  ──controls──> Aircraft
```

---

## Why Use Role Swap?

### ✅ Advantages

**No Conflicts**
- Only one person controls at a time
- No fighting for control
- Crystal clear who's flying

**Realistic Crew Operations**
- Mimics real airline operations
- Pilot Flying (PF) and Pilot Monitoring (PM) roles
- Professional communication

**Perfect for Long Flights**
- Take breaks without disconnecting
- Swap roles mid-flight
- Share the workload

**Easy to Coordinate**
- Simple F1 keypress
- Audio confirmation (beep)
- Visual status display

---

## How to Use

### Starting a Session

**Player 1:**
```
1. Start MSFS, load into aircraft
2. Run: start-master.bat
3. Select: Direct (1) or Relay (2)
4. Select: Role-Swap (3)
5. Select: Player 1 (1)
```

**Player 2:**
```
1. Start MSFS, same aircraft
2. Run: start-slave.bat
3. Select: Direct (1) or Relay (2)
4. Select: Role-Swap (3)
5. Select: Player 2 (2)
6. Enter Player 1's IP
```

### Initial Roles

By default:
- **Player 1** starts as **Pilot Flying (PF)**
- **Player 2** starts as **Pilot Monitoring (PM)**

---

## Swapping Roles

### Method: Request and Confirm

**Step 1: Current PF requests swap**
```
Player 1 (PF): Presses F1
System: "📞 Requesting role swap from Player 2..."
         "Waiting for confirmation..."
```

**Step 2: Current PM confirms**
```
Player 2 (PM): Sees "⚠️ Player 1 requested role swap!"
               Hears beep: 🔊 Beep!
               Presses F1 to confirm
```

**Step 3: Roles swap**
```
Both: Hear confirmation beeps: 🔊 Beep! Beep!
      See "✓ Role swap complete at HH:MM:SS"
      Screen refreshes with new roles
```

**Now:**
- Player 1 is PM (watches)
- Player 2 is PF (flies)

---

## User Interface

### When You're Pilot Flying

```
╔════════════════════════════════════════╗
║  YOU ARE: PILOT FLYING (PF) ✈️         ║
║  OTHER:   Pilot Monitoring (PM)       ║
║  YOU have control of the aircraft     ║
╚════════════════════════════════════════╝

Controls:
  F1  - Request role swap
  ESC - Exit
```

### When You're Pilot Monitoring

```
╔════════════════════════════════════════╗
║  YOU ARE: Pilot Monitoring (PM) 👁️      ║
║  OTHER:   PILOT FLYING (PF) ✈️         ║
║  OTHER has control of the aircraft    ║
╚════════════════════════════════════════╝

Controls:
  F1  - Request role swap
  ESC - Exit
```

---

## Communication Protocol

### Audio Cues

**Swap Request:**
- Single beep (800 Hz, 200ms)
- Indicates other player wants to swap

**Swap Confirmed:**
- Two beeps (1000 Hz, 1200 Hz, 100ms each)
- Indicates swap successful

**Visual Cues:**
- Screen clears and updates
- Shows your new role prominently
- Timestamp of swap

---

## Use Cases

### 1. Long Haul Flight

**Scenario:** Flying from New York to London (7 hours)

```
Hour 0-2: Player 1 is PF (takeoff, climb, cruise)
Hour 2:   Swap roles (Player 1 takes break)
Hour 2-4: Player 2 is PF (cruise)
Hour 4:   Swap roles (Player 2 takes break)
Hour 4-7: Player 1 is PF (descent, landing)
```

**Benefits:**
- Both stay fresh
- No disconnecting/reconnecting
- Seamless handoff

---

### 2. Training Scenario

**Scenario:** Experienced pilot teaching new pilot

```
Phase 1: Instructor is PF
         Student is PM (watches and learns)

Phase 2: Swap roles
         Student is PF (tries landing)
         Instructor is PM (ready to take over if needed)

Phase 3: If student struggles, instructor presses F1
         Student confirms
         Instructor takes back control
```

**Benefits:**
- Clear roles
- Easy to take over
- Student feels safe

---

### 3. Realistic Airline Operations

**Scenario:** Simulating real airline crew

```
Taxi:    Captain is PF
Takeoff: Captain is PF
Climb:   Swap to First Officer
Cruise:  First Officer is PF
Descent: Swap to Captain
Landing: Captain is PF
```

**Benefits:**
- Realistic crew coordination
- Follows real SOP (Standard Operating Procedures)
- Professional experience

---

### 4. Emergency Situations

**Scenario:** PF needs help

```
Normal: Player 1 is PF (flying normally)

Emergency happens (engine failure, weather, etc.)

Player 1: "I need you to take over!"
Player 1: Presses F1
Player 2: Immediately presses F1 to confirm
Player 2: Now PF, handles emergency
```

**Benefits:**
- Quick handoff
- Fresh perspective
- Reduces workload

---

## Best Practices

### Before Swapping

1. **Stabilize the aircraft**
   - Level flight
   - Autopilot engaged (if available)
   - Trimmed properly

2. **Communicate verbally**
   - "I'm ready to hand off"
   - "You have control"
   - "I have control"

3. **Check conditions**
   - Not during critical phases (takeoff, landing)
   - Not in bad weather
   - Not in emergencies (unless intentional)

### During Swap

1. **PF requests**: Press F1
2. **PM confirms**: Press F1 quickly
3. **Both verify**: Check screen shows correct role
4. **Verbal confirmation**: "You have control"

### After Swap

1. **New PF**: Make small test input (move yoke slightly)
2. **New PM**: Verify aircraft responds
3. **Both**: Confirm on voice "Handoff complete"

---

## Troubleshooting

### Swap Not Working

**Problem:** Pressed F1 but nothing happens

**Solutions:**
- Wait 3 seconds between swap attempts (cooldown)
- Make sure other player also presses F1
- Check both are in Role-Swap mode (not One-Way or Shared)
- Verify connection is stable

---

### Accidental Swap

**Problem:** Swapped roles by mistake

**Solution:**
```
Just swap back immediately:
1. New PF presses F1
2. New PM presses F1
3. Back to original roles
```

---

### Confusion About Who's Flying

**Problem:** Not sure who has control

**Solution:**
- Look at the screen - shows YOUR role clearly
- PF sees: "YOU ARE: PILOT FLYING (PF) ✈️"
- PM sees: "YOU ARE: Pilot Monitoring (PM) 👁️"
- Try small yoke movement - if aircraft responds, you're PF

---

## Comparison to Other Modes

| Aspect | One-Way | Shared | Role-Swap |
|--------|---------|--------|-----------|
| Who flies? | Player 1 only | Both | One at a time |
| Can swap? | No | N/A | Yes (F1) |
| Conflicts? | No | Possible | No |
| Best for? | Training | Fun | Realism |
| Coordination? | None needed | Constant | Only when swapping |
| Long flights? | One person tired | Both tired | Take turns! |

---

## Advanced Tips

### Voice Communication

**Highly recommended:**
- Use Discord, TeamSpeak, or similar
- Makes coordination much easier
- Follows real aviation practices

**Standard phrases:**
```
"Ready to hand off?"
"You have control"
"I have control"
"Swapping now"
"Swap complete"
```

### Realistic SOP

Follow airline Standard Operating Procedures:

**Below 10,000 ft:**
- Captain is PF
- No role swaps

**Cruise (above 10,000 ft):**
- Can swap to First Officer
- Monitoring pilot manages radios

**Descent and Landing:**
- Swap back to Captain
- Most experienced pilot lands

---

## Keyboard Reference

```
╔═══════════════════════════════════════╗
║         Role Swap Controls            ║
╠═══════════════════════════════════════╣
║  F1  │ Request or confirm role swap  ║
║  ESC │ Exit application              ║
╚═══════════════════════════════════════╝
```

**Note:** F1 has dual function:
- If you're PF: Request to give control
- If you're PM: Confirm to take control

---

## Example Session

```
[00:00] Both players start
[00:00] Player 1: Pilot Flying (PF)
[00:00] Player 2: Pilot Monitoring (PM)

[00:15] Player 1 taxis to runway
[00:20] Player 1 takes off
[00:45] Player 1 climbs to cruise altitude

[01:00] Player 1: "Ready to swap?"
[01:00] Player 1: Presses F1
[01:01] Player 2: "Confirmed"
[01:01] Player 2: Presses F1
[01:01] 🔊 Beep! Beep!
[01:01] Roles swapped

[01:01] Player 2: Pilot Flying (PF)
[01:01] Player 1: Pilot Monitoring (PM)

[01:02] Player 2: Makes test input
[01:02] Player 1: "Confirmed, you have control"

[02:00] Continue flight...
```

---

## Summary

**Role Swap Mode = Best of Both Worlds**

✅ Only one flies (no conflicts)
✅ Can swap easily (F1 key)
✅ Realistic crew operations
✅ Perfect for long flights
✅ Clear visual feedback
✅ Audio confirmation

**Perfect for:**
- Long haul flights
- Realistic airline simulation
- Taking breaks mid-flight
- Training scenarios
- Emergency handoffs

**Try it!** Select "Role-Swap (3)" when starting the app.
