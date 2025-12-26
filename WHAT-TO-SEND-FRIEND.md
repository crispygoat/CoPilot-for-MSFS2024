# What to Send Your Friend

## Quick Answer

Your friend needs the **compiled executable files**, NOT the source code.

## Option 1: Send Just the Executables (Recommended)

**Create a folder to send** containing these files:

```
MSFSCopilot/
├── SimConnectClient.exe          (main app)
├── start-master.bat               (easy launcher for master)
├── start-slave.bat                (easy launcher for slave)
├── bridge/
│   └── SimConnectBridge.exe       (bridge to MSFS)
└── SETUP-GUIDE.md                 (instructions)
```

### How to Create the Package:

1. **Create a new folder** (e.g., on your Desktop):
   ```
   Right-click Desktop → New → Folder → Name it "MSFSCopilot"
   ```

2. **Copy the main app:**
   ```
   From: e:\1-Coding\CoPilot-Flightsim\bin\Release\net6.0\
   Copy: SimConnectClient.exe
   To: Your new MSFSCopilot folder
   ```

3. **Copy the batch files:**
   ```
   From: e:\1-Coding\CoPilot-Flightsim\
   Copy: start-master.bat
   Copy: start-slave.bat
   To: Your new MSFSCopilot folder
   ```

4. **Create a bridge subfolder and copy bridge:**
   ```
   In your MSFSCopilot folder → Create folder named "bridge"

   From: e:\1-Coding\CoPilot-Flightsim\bridge\bin\Release\net6.0\
   Copy: SimConnectBridge.exe
   To: MSFSCopilot\bridge\
   ```

5. **Copy the setup guide:**
   ```
   From: e:\1-Coding\CoPilot-Flightsim\
   Copy: SETUP-GUIDE.md
   To: Your new MSFSCopilot folder
   ```

6. **Zip it up:**
   ```
   Right-click the MSFSCopilot folder
   → Send to → Compressed (zipped) folder
   → Name it: MSFSCopilot.zip
   ```

7. **Send to your friend via:**
   - Discord
   - Google Drive
   - Dropbox
   - Email (if under 25MB)
   - Any file sharing method

## What Your Friend Needs to Do:

1. **Download and extract** the MSFSCopilot.zip you sent

2. **Install .NET 6.0 Runtime** (if they don't have it):
   - Download from: https://dotnet.microsoft.com/download/dotnet/6.0
   - Choose: ".NET Desktop Runtime 6.0.x" (Windows x64)
   - Install it

3. **Read SETUP-GUIDE.md** and follow the instructions

4. **They will be Player 2 (Slave)**, so they should:
   - Run `start-slave.bat`
   - Enter your IP address when prompted
   - Follow the guide

## Option 2: Send the Whole Project (Alternative)

If your friend is technical and has development tools:

**Send them the entire project folder:**
```
Zip up: e:\1-Coding\CoPilot-Flightsim\
Send: The entire zip
```

**They'll need to build it:**
```bash
cd CoPilot-Flightsim
cd bridge
dotnet build --configuration Release
cd ..
dotnet build --configuration Release
```

This is only needed if:
- They want to modify the code
- They want to build from source
- You're collaborating on development

## Recommended: Option 1 (Just Executables)

For testing with a friend, **Option 1 is much easier**. They just:
1. Extract the zip
2. Install .NET 6.0 Runtime
3. Run start-slave.bat
4. Follow the guide

No building, no development tools needed!

## File Size Expectations

The zip file should be very small:
- SimConnectClient.exe: ~200 KB
- SimConnectBridge.exe: ~100 KB
- Batch files: < 1 KB each
- **Total:** Less than 1 MB

If it's much larger, you may have accidentally included unnecessary files.

## Checklist Before Sending

- [ ] Tested the executables work on YOUR computer
- [ ] Both start-master.bat and start-slave.bat are included
- [ ] Bridge executable is in the bridge/ subfolder
- [ ] SETUP-GUIDE.md is included
- [ ] Zip file is under 1-2 MB
- [ ] You've tested connecting to yourself (if possible)

## What Your Friend Does NOT Need

❌ Visual Studio or any development tools
❌ The source code (.cs files)
❌ The .csproj project files
❌ Git or version control
❌ NuGet packages (they're built into the executable)

✅ They ONLY need:
- .NET 6.0 Runtime (free from Microsoft)
- The executables you send
- MSFS (which they already have)
- Your IP address (you'll tell them when ready to fly)

## Quick Start Message to Send Your Friend

Here's a ready-made message you can copy/paste:

---

**Hey! Ready to fly together in MSFS?**

I've set up a copilot app so we can fly the same plane together from our own computers!

**What you need to do:**

1. **Download this zip file** I'm sending you: [MSFSCopilot.zip]

2. **Extract it** to your Desktop (or anywhere)

3. **Install .NET 6.0 Runtime** if you don't have it:
   https://dotnet.microsoft.com/download/dotnet/6.0
   (Download the ".NET Desktop Runtime 6.0" for Windows x64)

4. **Open SETUP-GUIDE.md** inside the folder and follow the instructions

**When we're ready to fly:**

1. We'll both load MSFS
2. We'll both pick the SAME plane (like Cessna 152)
3. We'll both spawn at the SAME airport (like KSEA)
4. I'll run `start-master.bat` and give you my IP address
5. You'll run `start-slave.bat` and enter my IP
6. Your plane will teleport to mine and we'll fly together!

**Let me know when you're ready!** ✈️

---

Copy/paste that message and send along with the zip file!
