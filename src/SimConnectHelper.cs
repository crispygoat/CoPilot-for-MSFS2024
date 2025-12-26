using System.Runtime.InteropServices;

namespace MSFSCopilot
{
    /// <summary>
    /// Helper class to automatically detect and load SimConnect DLL
    /// </summary>
    public static class SimConnectHelper
    {
        private static readonly string[] CommonPaths = new[]
        {
            // Current directory (bundled with app)
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SimConnect.dll"),

            // MSFS 2020 - Microsoft Store
            @"C:\Program Files\WindowsApps\Microsoft.FlightSimulator_*\SimConnect.dll",

            // MSFS 2020 - Steam
            @"C:\Program Files (x86)\Steam\steamapps\common\MicrosoftFlightSimulator\SimConnect.dll",

            // MSFS 2024 - Default install
            @"C:\Program Files\Microsoft Flight Simulator 2024\SimConnect.dll",

            // MSFS SDK
            @"C:\MSFS SDK\SimConnect SDK\lib\SimConnect.dll",

            // User's Windows directory (SimConnect is often installed here)
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32", "SimConnect.dll"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "SysWOW64", "SimConnect.dll"),
        };

        /// <summary>
        /// Attempts to find and load SimConnect.dll automatically
        /// </summary>
        public static (bool success, string path, string message) FindAndLoadSimConnect()
        {
            Console.WriteLine("Searching for SimConnect.dll...");

            // First check if it's already loaded (e.g., from project reference)
            try
            {
                // Try to use SimConnect - if the managed DLL is referenced, this will work
                var testType = typeof(Microsoft.FlightSimulator.SimConnect.SimConnect);
                if (testType != null)
                {
                    return (true, "Referenced in project", "✓ SimConnect found (project reference)");
                }
            }
            catch
            {
                // Not referenced, continue searching
            }

            // Check common installation paths
            foreach (var path in CommonPaths)
            {
                // Handle wildcards in path
                if (path.Contains("*"))
                {
                    var directory = Path.GetDirectoryName(path);
                    var fileName = Path.GetFileName(path);

                    if (directory != null)
                    {
                        try
                        {
                            var parentDir = Directory.GetParent(directory)?.FullName;
                            if (parentDir != null && Directory.Exists(parentDir))
                            {
                                var matchingDirs = Directory.GetDirectories(parentDir, Path.GetFileName(directory));
                                foreach (var dir in matchingDirs)
                                {
                                    var fullPath = Path.Combine(dir, fileName.Replace("*", ""));
                                    if (File.Exists(fullPath))
                                    {
                                        return (true, fullPath, $"✓ SimConnect found at: {fullPath}");
                                    }
                                }
                            }
                        }
                        catch
                        {
                            continue;
                        }
                    }
                }
                else if (File.Exists(path))
                {
                    return (true, path, $"✓ SimConnect found at: {path}");
                }
            }

            // Search in PATH environment variable
            var pathVar = Environment.GetEnvironmentVariable("PATH");
            if (pathVar != null)
            {
                foreach (var dir in pathVar.Split(Path.PathSeparator))
                {
                    try
                    {
                        var simConnectPath = Path.Combine(dir, "SimConnect.dll");
                        if (File.Exists(simConnectPath))
                        {
                            return (true, simConnectPath, $"✓ SimConnect found in PATH: {simConnectPath}");
                        }
                    }
                    catch
                    {
                        continue;
                    }
                }
            }

            // Not found
            return (false, "", GetSimConnectNotFoundMessage());
        }

        private static string GetSimConnectNotFoundMessage()
        {
            return @"
✗ SimConnect.dll not found!

To fix this, you have two options:

Option 1 (Recommended): Copy SimConnect.dll to this directory
--------------------------------------------------------------
1. Find SimConnect.dll in your MSFS installation:
   - MSFS 2020 (Steam): C:\Program Files (x86)\Steam\steamapps\common\MicrosoftFlightSimulator\
   - MSFS 2020 (Store): C:\Program Files\WindowsApps\Microsoft.FlightSimulator_*\
   - MSFS 2024: C:\Program Files\Microsoft Flight Simulator 2024\

2. Copy BOTH files to this app's folder:
   - SimConnect.dll
   - Microsoft.FlightSimulator.SimConnect.dll

Option 2: Install MSFS SDK (Free)
----------------------------------
Download from: https://docs.flightsimulator.com/
This installs SimConnect system-wide.

After fixing, restart this application.
";
        }

        /// <summary>
        /// Checks if MSFS is running
        /// </summary>
        public static bool IsMSFSRunning()
        {
            var processes = System.Diagnostics.Process.GetProcesses();
            return processes.Any(p =>
                p.ProcessName.Contains("FlightSimulator", StringComparison.OrdinalIgnoreCase) ||
                p.ProcessName.Contains("MSFS", StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Gets friendly status message about MSFS
        /// </summary>
        public static string GetMSFSStatus()
        {
            if (IsMSFSRunning())
            {
                return "✓ Microsoft Flight Simulator is running";
            }
            else
            {
                return "⚠ Microsoft Flight Simulator is not running\n  Please start MSFS and load into an aircraft before continuing.";
            }
        }

        /// <summary>
        /// Load SimConnect DLL manually at runtime
        /// </summary>
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr LoadLibrary(string dllToLoad);

        public static bool LoadSimConnectDll(string path)
        {
            try
            {
                var handle = LoadLibrary(path);
                return handle != IntPtr.Zero;
            }
            catch
            {
                return false;
            }
        }
    }
}
