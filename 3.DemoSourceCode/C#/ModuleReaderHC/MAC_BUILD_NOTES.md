# Mac Build Instructions

## ⚠️ Important: Windows Forms Limitation

**Windows Forms applications do NOT run natively on macOS** with .NET 8. This is a .NET limitation, not a project limitation.

## Options for Mac Users

### Option 1: Use Windows VM (Recommended)
The easiest way to run this application on Mac:

1. **Install Parallels Desktop** (paid, best performance)
   - https://www.parallels.com/products/desktop/

2. **Install VMware Fusion** (free for personal use)
   - https://www.vmware.com/products/fusion.html

3. **Install VirtualBox** (free, open source)
   - `brew install --cask virtualbox`

4. Then install Windows in the VM and run the application normally.

### Option 2: Build on Mac, Run on Windows
You can build the project on Mac, but must run on Windows:

```bash
# Build on Mac
cd "3.DemoSourceCode/C#/ModuleReaderHC"
export PATH="/opt/homebrew/opt/dotnet@8/bin:$PATH"
dotnet build -c Release

# Copy to Windows VM
# Run ModuleReader.exe in Windows VM
```

### Option 3: Request Cross-Platform Version
Contact the RFID reader vendor for:
- Mac-native SDK/DLLs
- Web-based version
- Command-line tools
- Source code for cross-platform compilation

## Why Windows Forms Doesn't Work on Mac

.NET 8 on Mac does NOT include Windows Forms support. Windows Forms is:
- Windows-only technology
- Requires Windows-specific APIs
- Not part of .NET Core/.NET 5+/8 on Mac

Even with Mono runtime installed, .NET 8 SDK doesn't support Windows Forms on Mac.

## Building for Windows (on Mac)

You can still build the Windows executable on Mac:

```bash
# Install .NET 8 SDK
brew install dotnet@8

# Add to PATH
export PATH="/opt/homebrew/opt/dotnet@8/bin:$PATH"

# Build for Windows (x86)
cd "3.DemoSourceCode/C#/ModuleReaderHC"
dotnet build -c Release -r win-x86

# The executable will be in:
# TestReaderLib/bin/Release/net8.0-windows/win-x86/ModuleReader.exe
```

Then copy the `.exe` file to a Windows machine/VM to run.

## Alternative: Console Version

If you need Mac-native support, you would need to:
1. Rewrite the UI layer to use cross-platform framework (Avalonia UI, MAUI, etc.)
2. Keep the RFID communication logic
3. This requires significant refactoring

## Summary

**For Mac users: Use Windows VM** - This is the standard approach for Windows-only applications.

The project is fully functional on Windows, but Mac requires Windows emulation for full functionality.

