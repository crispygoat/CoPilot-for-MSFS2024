// Simple test program for SimConnect Bridge
// Compile with: csc test-bridge-simple.cs /r:Newtonsoft.Json.dll /r:BridgeClient.cs
// Or just run: dotnet script test-bridge-simple.cs

using System;
using System.Threading.Tasks;

class TestBridge
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("╔════════════════════════════════════════╗");
        Console.WriteLine("║  SimConnect Bridge Test               ║");
        Console.WriteLine("╚════════════════════════════════════════╝");
        Console.WriteLine();
        Console.WriteLine("Make sure MSFS is running and loaded into an aircraft!");
        Console.WriteLine();

        // We'll test the bridge by running it manually first
        Console.WriteLine("Testing bridge architecture...");
        Console.WriteLine();
        Console.WriteLine("Step 1: Start the bridge process manually:");
        Console.WriteLine("  cd bridge\\bin\\Release\\net6.0");
        Console.WriteLine("  SimConnectBridge.exe");
        Console.WriteLine();
        Console.WriteLine("Step 2: In another terminal, test communication");
        Console.WriteLine();
        Console.WriteLine("If bridge starts without errors, the architecture works!");
    }
}
