using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace MSFSCopilot
{
    /// <summary>
    /// Expanded flight data that can hold any number of synchronized variables
    /// Uses dictionary for flexibility - no need to hardcode every field
    /// </summary>
    public class ExpandedFlightData
    {
        /// <summary>
        /// Dictionary of variable name -> value
        /// Supports any SimConnect variable dynamically
        /// </summary>
        [JsonProperty("vars")]
        public Dictionary<string, object> Variables { get; set; } = new();

        /// <summary>
        /// Aircraft configuration name (for validation)
        /// </summary>
        [JsonProperty("aircraft")]
        public string AircraftName { get; set; } = "";

        /// <summary>
        /// Support level of the sending aircraft
        /// </summary>
        [JsonProperty("support")]
        public string SupportLevel { get; set; } = "basic";

        /// <summary>
        /// Timestamp for synchronization
        /// </summary>
        [JsonProperty("timestamp")]
        public long Timestamp { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        /// <summary>
        /// Get a value safely with type conversion
        /// </summary>
        public T Get<T>(string key, T defaultValue = default!)
        {
            if (Variables.TryGetValue(key, out var value))
            {
                try
                {
                    return (T)Convert.ChangeType(value, typeof(T));
                }
                catch
                {
                    return defaultValue;
                }
            }
            return defaultValue;
        }

        /// <summary>
        /// Set a value
        /// </summary>
        public void Set(string key, object value)
        {
            Variables[key] = value;
        }

        /// <summary>
        /// Convert from legacy FlightControlData (backward compatibility)
        /// </summary>
        public static ExpandedFlightData FromLegacy(FlightControlData legacy)
        {
            var expanded = new ExpandedFlightData
            {
                AircraftName = "Unknown",
                SupportLevel = "basic"
            };

            expanded.Set("AILERON POSITION", legacy.Aileron);
            expanded.Set("ELEVATOR POSITION", legacy.Elevator);
            expanded.Set("RUDDER POSITION", legacy.Rudder);
            expanded.Set("GENERAL ENG THROTTLE LEVER POSITION:1", legacy.Throttle);
            expanded.Set("PLANE LATITUDE", legacy.Latitude);
            expanded.Set("PLANE LONGITUDE", legacy.Longitude);
            expanded.Set("PLANE ALTITUDE", legacy.Altitude);
            expanded.Set("PLANE HEADING DEGREES TRUE", legacy.Heading);
            expanded.Set("PLANE PITCH DEGREES", legacy.Pitch);
            expanded.Set("PLANE BANK DEGREES", legacy.Bank);

            return expanded;
        }

        /// <summary>
        /// Convert to legacy FlightControlData (backward compatibility)
        /// </summary>
        public FlightControlData ToLegacy()
        {
            return new FlightControlData
            {
                Aileron = Get<double>("AILERON POSITION"),
                Elevator = Get<double>("ELEVATOR POSITION"),
                Rudder = Get<double>("RUDDER POSITION"),
                Throttle = Get<double>("GENERAL ENG THROTTLE LEVER POSITION:1"),
                Latitude = Get<double>("PLANE LATITUDE"),
                Longitude = Get<double>("PLANE LONGITUDE"),
                Altitude = Get<double>("PLANE ALTITUDE"),
                Heading = Get<double>("PLANE HEADING DEGREES TRUE"),
                Pitch = Get<double>("PLANE PITCH DEGREES"),
                Bank = Get<double>("PLANE BANK DEGREES")
            };
        }

        /// <summary>
        /// Display a summary of the data for debugging
        /// </summary>
        public override string ToString()
        {
            return $"Aircraft: {AircraftName} | Support: {SupportLevel} | Variables: {Variables.Count}";
        }
    }
}
