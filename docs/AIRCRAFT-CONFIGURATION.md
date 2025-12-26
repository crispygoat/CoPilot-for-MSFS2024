# Aircraft Configuration System

## Overview

The copilot app uses a **tiered configuration system** to support different levels of synchronization based on aircraft complexity.

## Support Levels

### Full Support
- **All systems synchronized**
- Both pilots can operate ANY switch, knob, or control
- True shared cockpit experience
- Examples: Cessna 172, Piper PA-28

### Basic Support (Fallback)
- **Flight controls only**
- Aileron, elevator, rudder, throttle
- Used for complex or unknown aircraft
- Manual coordination required for systems

## How It Works

### 1. Aircraft Detection

On startup, the app reads the aircraft title from SimConnect:
```
Aircraft: Cessna 172 Skyhawk (asobo)
```

### 2. Configuration Loading

Searches for matching config file:
```
configs/aircraft/cessna172.yaml  ✓ Found!
```

Or falls back to default:
```
configs/aircraft/default.yaml    (basic controls only)
```

### 3. Variable Synchronization

Loads all variables defined in the config and synchronizes them between players.

## Configuration File Format

YAML format with variable categories:

```yaml
name: "Aircraft Name"
support_level: "full"  # or "basic"
description: "Description of what's synchronized"

# Categories
flight_controls:
  - name: "Aileron Position"
    simvar: "AILERON POSITION"
    unit: "Position"
    type: "FLOAT64"

engine_controls:
  - name: "Throttle"
    simvar: "GENERAL ENG THROTTLE LEVER POSITION:1"
    unit: "Percent"
    type: "FLOAT64"

autopilot:
  - name: "AP Master"
    simvar: "AUTOPILOT MASTER"
    unit: "Bool"
    type: "INT32"

# ... etc
```

## Categories

| Category | Description | Examples |
|----------|-------------|----------|
| `flight_controls` | Primary flight controls | Aileron, Elevator, Rudder, Trim |
| `engine_controls` | Engine management | Throttle, Mixture, Propeller, Carb Heat |
| `flight_systems` | Flight systems | Flaps, Gear, Parking Brake |
| `electrical` | Electrical systems | Battery, Alternator, Avionics |
| `lights` | Lighting | Beacon, Nav, Strobe, Landing, Taxi |
| `autopilot` | Autopilot modes | Master, Heading, Altitude |
| `radios` | Communication/Nav | COM/NAV frequencies |
| `fuel` | Fuel system | Selector, Pump |
| `other` | Miscellaneous | Pitot Heat, etc |

## SimConnect Variable Types

### FLOAT64
Floating point values (most common):
- Positions (-1.0 to 1.0)
- Percentages (0.0 to 100.0)
- Angles in degrees
- Frequencies in MHz

### INT32
Integer values:
- Boolean switches (0 or 1)
- Enum values (gear positions, fuel selectors)
- Counts

## Creating a New Aircraft Configuration

### Step 1: Find SimConnect Variables

Use MSFS SDK documentation or tools like:
- [SimConnect Variables List](https://docs.flightsimulator.com/html/Programming_Tools/SimVars/Simulation_Variables.htm)
- FSUIPC
- SimVarWatcher

### Step 2: Create YAML File

Create `configs/aircraft/youraircraft.yaml`:

```yaml
name: "Your Aircraft Name"
support_level: "full"
description: "Complete synchronization"

flight_controls:
  - name: "Aileron"
    simvar: "AILERON POSITION"
    unit: "Position"
    type: "FLOAT64"
  # ... add all variables you want to sync
```

### Step 3: Test

1. Load the aircraft in MSFS
2. Start the copilot app
3. Check console output:
   ```
   ✓ Loaded configuration: cessna172.yaml
   Aircraft: Cessna 172 Skyhawk | Support: full | Variables: 35
   ```

### Step 4: Verify Synchronization

Test each system to ensure it syncs properly between instances.

## Example: Cessna 172

See [`configs/aircraft/cessna172.yaml`](../configs/aircraft/cessna172.yaml) for a complete example.

**Variables synchronized:**
- ✅ All flight controls (aileron, elevator, rudder, trim)
- ✅ All engine controls (throttle, mixture, prop, carb heat)
- ✅ Flaps and parking brake
- ✅ All electrical (battery, alternator, avionics)
- ✅ All lights (beacon, nav, strobe, landing, taxi)
- ✅ Full autopilot (heading, altitude)
- ✅ Radios (COM/NAV frequencies)
- ✅ Fuel system (selector, pump)
- ✅ Pitot heat

**Result:** Complete shared cockpit - both pilots can operate everything!

## Example: Default (Fallback)

See [`configs/aircraft/default.yaml`](../configs/aircraft/default.yaml)

**Variables synchronized:**
- ✅ Aileron, Elevator, Rudder
- ✅ Throttle

**Result:** Basic flying only - manual coordination for everything else.

## Handling Unsupported Systems

### Player Warning

When aircraft has limited support:
```
╔════════════════════════════════════════╗
║  Aircraft: PMDG 737-800                ║
╚════════════════════════════════════════╝

⚠ BASIC SUPPORT ONLY
  - Flight controls synchronized
  - All other systems require manual coordination

Recommendation:
  • Fly manually only, or
  • Coordinate via voice for system operations
```

### During Flight

If a player operates an unsynchronized system:
- Only affects their sim
- Other player's sim doesn't change
- Can cause desynchronization

**Solution:** Coordinate via voice chat or both operate the system manually.

## Advanced: Custom Variables (LVARs)

For complex study-level aircraft:

```yaml
# PMDG 737 example (hypothetical)
other:
  - name: "FMC Page"
    simvar: "L:PMDG_FMC_PAGE"  # Local variable
    unit: "Number"
    type: "INT32"
```

Requires additional SimConnect configuration for LVAR access.

## Contributing Aircraft Configs

To add support for a new aircraft:

1. Create config file in `configs/aircraft/`
2. Test thoroughly
3. Document any special requirements
4. Submit as contribution

Popular aircraft to add:
- [ ] Diamond DA40
- [ ] Beechcraft Bonanza
- [ ] Cirrus SR22
- [ ] TBM 930
- [ ] King Air 350

## Troubleshooting

### "Using default configuration"
- Config file not found or filename doesn't match
- Check filename matches aircraft title (simplified)
- Example: "Cessna 172" → `cessna172.yaml`

### Variables not synchronizing
- Check SimConnect variable name is correct
- Verify unit matches SimConnect documentation
- Check data type (FLOAT64 vs INT32)

### Performance issues
- Too many variables being synchronized
- Reduce update rate or remove non-essential variables
- Consider syncing only on change, not continuously

## Best Practices

1. **Start with essentials** - Add flight controls first, then systems
2. **Test incrementally** - Add variables gradually, test each addition
3. **Document special cases** - Note any quirks or requirements
4. **Use consistent naming** - Follow SimConnect variable naming conventions
5. **Group logically** - Use categories to organize variables

## Future Enhancements

- [ ] Auto-generate configs from aircraft analysis
- [ ] Community config repository
- [ ] Config editor GUI
- [ ] Per-aircraft update rates
- [ ] Conditional synchronization (only sync when changed)
- [ ] Priority levels (critical vs nice-to-have variables)
