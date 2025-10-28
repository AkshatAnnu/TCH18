# ModuleReader - RFID Reader Demo Application

Cross-platform RFID reader application built with **Avalonia UI** for Windows, Mac, and Linux.

## 🖥️ Platform Support

- ✅ **Windows**: Fully supported (native)
- ✅ **Mac**: UI fully functional, RFID DLLs need Mac versions
- ✅ **Linux**: UI fully functional, RFID DLLs need Linux versions

## 🚀 Quick Start

### Windows
```bash
dotnet build
dotnet run
```

### Mac/Linux
```bash
# Install .NET 8 SDK
brew install dotnet@8  # Mac
# or
sudo apt install dotnet-sdk-8.0  # Linux

# Build and run
dotnet build
dotnet run
```

## 📋 Prerequisites

- .NET 8 SDK or Runtime
- RFID Reader hardware (optional for UI testing)

## ⚠️ Important Notes

### RFID DLL Compatibility
The RFID communication DLLs (`RFID_Reader_Cmds.dll`, `RFID_Reader_Com.dll`) are currently Windows-only.

**What works:**
- ✅ UI is fully cross-platform
- ✅ Serial port detection works on all platforms
- ✅ Application launches on Mac/Linux

**What needs Mac/Linux DLLs:**
- ⚠️ RFID communication (currently Windows-only)
- Contact the RFID reader vendor for Mac/Linux compatible DLLs

## 🎯 Features

- **Tag Inventory**: Scan and read RFID tags
- **Serial Port Communication**: Connect via COM/Serial ports
- **Modern UI**: Fluent design with Avalonia UI
- **Cross-platform**: Runs on Windows, Mac, and Linux
- **MVVM Architecture**: Clean, maintainable code

## 📁 Project Structure

```
ModuleReaderHC/
├── TestReaderLib/          # Main application
│   ├── Views/              # Avalonia UI views
│   ├── ViewModels/         # MVVM view models
│   ├── Models/             # Data models
│   └── Program.cs          # Entry point
├── BarChart/               # Chart library
└── README.md               # This file
```

## 🔧 Building

### Development Build
```bash
dotnet build
```

### Release Build
```bash
dotnet build -c Release
```

### Run Application
```bash
dotnet run --project TestReaderLib/ModuleReader.csproj
```

## 📚 Documentation

- `MAC_RUN_GUIDE.md` - Detailed Mac setup instructions
- `MAC_CONVERSION_SUMMARY.md` - Conversion details
- `MIGRATION_NOTES.md` - Migration from Windows Forms

## 🛠️ Technologies

- **.NET 8** - Cross-platform runtime
- **Avalonia UI** - Cross-platform UI framework
- **ReactiveUI** - MVVM and reactive programming
- **System.IO.Ports** - Serial port communication

## 📞 Support

For RFID reader hardware support, contact the device vendor.
For application issues, check the documentation files in this directory.

## 📄 License

See vendor documentation for licensing information.
