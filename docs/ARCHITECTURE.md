# Architecture Documentation

## Overview

This POC demonstrates a shared cockpit system for MSFS using SimConnect and WebSocket networking.

## System Design

```
┌─────────────────┐                    ┌─────────────────┐
│   MSFS (Master) │                    │   MSFS (Slave)  │
│                 │                    │                 │
│  ┌───────────┐  │                    │  ┌───────────┐  │
│  │ Aircraft  │  │                    │  │ Aircraft  │  │
│  │ Controls  │  │                    │  │ Controls  │  │
│  └─────┬─────┘  │                    │  └─────▲─────┘  │
│        │        │                    │        │        │
│        │        │                    │        │        │
└────────┼────────┘                    └────────┼────────┘
         │                                      │
         │ SimConnect                           │ SimConnect
         │ (Read)                               │ (Write)
         │                                      │
    ┌────▼────┐                            ┌────┴────┐
    │ Master  │         WebSocket          │  Slave  │
    │ Client  ├───────────────────────────►│ Client  │
    └─────────┘    (JSON over TCP)         └─────────┘
```

## Components

### 1. SimConnect Client (`SimConnectClient.cs`)

**Purpose:** Interface with MSFS to read and write flight control data

**Key Responsibilities:**
- Connect to running MSFS instance
- Register data definitions for controls and aircraft state
- Request data periodically from the sim
- Write control inputs back to the sim
- Handle SimConnect events and callbacks

**Data Points Tracked:**
- Aileron position (roll control)
- Elevator position (pitch control)
- Rudder position (yaw control)
- Throttle position
- Aircraft position (lat/lon/alt)
- Aircraft attitude (heading/pitch/bank)

**Update Rate:** ~20Hz (50ms intervals)

### 2. Master Client

**Purpose:** Read controls from pilot flying and broadcast to slaves

**Flow:**
1. Connect to local MSFS via SimConnect
2. Start WebSocket server on port 8080
3. Poll SimConnect for control data every 50ms
4. Serialize data to JSON
5. Broadcast to all connected slaves via WebSocket
6. Display status in console

**Network Protocol:** WebSocket Server
**Data Format:** JSON
**Port:** 8080 (TCP)

### 3. Slave Client

**Purpose:** Receive controls from master and apply to local MSFS

**Flow:**
1. Connect to local MSFS via SimConnect
2. Connect to master's WebSocket server
3. Receive JSON control data
4. Deserialize to `FlightControlData` object
5. Write controls to local MSFS via SimConnect
6. Display received values in console

**Network Protocol:** WebSocket Client
**Data Format:** JSON

### 4. Data Model (`FlightControlData`)

```csharp
public class FlightControlData
{
    public double Aileron { get; set; }      // -1.0 to 1.0
    public double Elevator { get; set; }     // -1.0 to 1.0
    public double Rudder { get; set; }       // -1.0 to 1.0
    public double Throttle { get; set; }     // 0.0 to 100.0
    public double Latitude { get; set; }     // Degrees
    public double Longitude { get; set; }    // Degrees
    public double Altitude { get; set; }     // Feet
    public double Heading { get; set; }      // Degrees (0-360)
    public double Pitch { get; set; }        // Degrees
    public double Bank { get; set; }         // Degrees
}
```

## Communication Protocol

### Message Format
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

### Network Flow
1. Master polls SimConnect (50ms interval)
2. Master receives `SIMCONNECT_RECV_SIMOBJECT_DATA_BYTYPE`
3. Master converts to `FlightControlData` object
4. Master serializes to JSON
5. Master broadcasts via WebSocket
6. Slave receives WebSocket message
7. Slave deserializes JSON to `FlightControlData`
8. Slave writes to SimConnect using `TransmitClientEvent`

## Limitations & Future Improvements

### Current Limitations
1. **One-way sync only** - Slave cannot control the aircraft
2. **Basic controls only** - No switches, radios, or complex systems
3. **No conflict resolution** - If both players try to fly
4. **No encryption** - Data sent in plaintext
5. **Single slave support** - Architecture supports multiple but needs testing

### Potential Improvements
1. **Bidirectional control** with role switching
2. **Aircraft-specific configs** (like YourControls)
3. **System synchronization** (radios, autopilot, switches)
4. **Position smoothing** to reduce jitter
5. **Compression** for reduced bandwidth
6. **TLS/SSL encryption** for security
7. **UDP option** for lower latency
8. **GUI** instead of console
9. **Auto-discovery** on LAN
10. **Voice integration** (Discord, TeamSpeak)

## Performance Considerations

### Bandwidth Usage
- **Per message:** ~200-300 bytes JSON
- **Frequency:** 20 messages/second
- **Total:** ~5-6 KB/s per connection
- **Overhead:** WebSocket framing adds ~10%

### Latency Budget
- SimConnect polling: 50ms
- Network latency: 10-100ms (LAN) or 50-200ms (Internet)
- SimConnect write: <10ms
- **Total:** 70-360ms delay

### CPU Usage
- SimConnect polling: Minimal (<1% CPU)
- JSON serialization: Minimal (<1% CPU)
- WebSocket: Minimal (<1% CPU)
- **Total:** <5% CPU per instance

## SimConnect Details

### Data Definitions
SimConnect uses a definition system where you register which variables you want to track:

```csharp
simConnect.AddToDataDefinition(
    DEFINITIONS.FlightControls,     // Definition ID
    "AILERON POSITION",              // SimVar name
    "Position",                      // Units
    SIMCONNECT_DATATYPE.FLOAT64,    // Data type
    0.0f,                           // Epsilon (sensitivity)
    SimConnect.SIMCONNECT_UNUSED    // Datum ID
);
```

### Request-Response Pattern
SimConnect uses an event-driven model:
1. Request data: `RequestDataOnSimObjectType()`
2. Process messages: `ReceiveMessage()`
3. Handle callback: `OnRecvSimobjectDataBytype` event

### Writing Data
Writing control inputs requires using event-based commands or direct variable writes. The POC uses `TransmitClientEvent()` but this may need refinement based on testing.

## Inspired By: YourControls

This POC is heavily inspired by [YourControls](https://github.com/Sequal32/yourcontrols):
- Similar architecture (SimConnect + networking)
- Master/slave pattern
- Aircraft-agnostic approach

**Key Differences:**
- YourControls uses Rust (more performant)
- YourControls has P2P networking (more complex but better)
- YourControls has extensive aircraft configs
- This POC is simpler for learning and customization
