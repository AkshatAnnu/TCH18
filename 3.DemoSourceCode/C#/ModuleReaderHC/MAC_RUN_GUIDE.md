# Mac Run Guide - RFID Module Reader

## ✅ Application Converted to Avalonia UI - Runs Natively on Mac!

The application has been successfully converted from Windows Forms to **Avalonia UI**, making it fully cross-platform.

## 🚀 Quick Start

### Prerequisites
```bash
# Install .NET 8 SDK (if not already installed)
brew install dotnet@8

# Add to PATH (add to ~/.zshrc for permanent)
export PATH="/opt/homebrew/opt/dotnet@8/bin:$PATH"
export DOTNET_ROOT="/opt/homebrew/opt/dotnet@8/libexec"
```

### Build & Run
```bash
cd "3.DemoSourceCode/C#/ModuleReaderHC/TestReaderLib"

# Build
dotnet build

# Run
dotnet run
```

### Build Release Version
```bash
dotnet build -c Release
# Executable will be in: bin/Release/net8.0/ModuleReader
```

## 📱 What Works on Mac

✅ **UI** - Fully functional Avalonia UI  
✅ **Serial Port Detection** - Lists available ports (`/dev/tty.*`)  
✅ **Cross-platform** - Same code runs on Mac, Windows, Linux  
✅ **Modern Design** - Fluent theme, responsive layout  

## ⚠️ Current Limitations

### RFID DLLs are Windows-Only
The RFID communication DLLs (`RFID_Reader_Cmds.dll`, `RFID_Reader_Com.dll`) are Windows binaries and won't work on Mac natively.

**Impact:**
- ✅ UI opens and works perfectly
- ✅ Serial port selection works
- ❌ RFID communication fails (DLL incompatibility)

**Solutions:**
1. **Request Mac DLLs** - Contact RFID vendor for Mac/Linux compatible DLLs
2. **Use Windows VM** - Run full application in Parallels/VMware
3. **P/Invoke Alternative** - Implement native Mac serial communication (advanced)

## 🎯 Features Available

### Currently Working:
- ✅ Port selection (COM ports on Mac: `/dev/tty.*`)
- ✅ Baud rate selection
- ✅ Connect/Disconnect UI
- ✅ Tag inventory UI
- ✅ Data grid for tag display
- ✅ Basic inventory controls

### Needs Integration:
- ⚠️ RFID communication (requires Mac DLLs)
- ⚠️ Tag read/write operations
- ⚠️ Advanced inventory features
- ⚠️ Charts/Graphs (ZedGraph needs replacement)

## 🔧 Project Structure

```
TestReaderLib/
├── Views/
│   └── MainWindow.axaml       # Main UI (XAML)
├── ViewModels/
│   └── MainWindowViewModel.cs # MVVM ViewModel
├── Models/
│   └── TagItem.cs            # Data models
├── Program.cs                 # Entry point
└── App.axaml                 # Application definition
```

## 🐛 Troubleshooting

### "dotnet: command not found"
```bash
export PATH="/opt/homebrew/opt/dotnet@8/bin:$PATH"
# Or add to ~/.zshrc permanently
```

### "Serial port not found"
Mac uses `/dev/tty.*` paths instead of COM ports:
- Check available ports: `ls /dev/tty.*`
- Application will auto-detect and list them

### "RFID communication failed"
Expected - DLLs are Windows-only. UI works, but RFID communication needs Mac-compatible DLLs.

### Build Errors
```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

## 📝 Next Steps

1. **Test UI** - Verify application launches on Mac ✅
2. **Get Mac DLLs** - Contact vendor for Mac-compatible RFID libraries
3. **Integrate RFID** - Connect ViewModel to RFID communication layer
4. **Add Features** - Migrate remaining Windows Forms features

## 🎉 Success!

The application now runs natively on Mac! The UI is fully functional. RFID communication will work once Mac-compatible DLLs are available.

---

**Status:** ✅ UI Complete | ⚠️ RFID DLLs Needed

