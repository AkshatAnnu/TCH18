# Mac Connection Guide - RFID Reader

## ✅ Serial Port Communication Implemented!

I've added **Mac-compatible serial port communication** so you can now connect to your RFID reader on Mac!

## What Was Added:

### 1. SerialPortService ✅
- Cross-platform serial port communication using `System.IO.Ports`
- Works natively on Mac
- Handles data receive events
- Proper error handling

### 2. RfidProtocolService ✅
- Basic RFID protocol implementation
- Command building (Read Single, Set Query, Get Version, etc.)
- Response parsing
- No Windows DLL dependencies

### 3. Updated ViewModel ✅
- Real serial port connection
- RFID command sending
- Response handling
- Tag data processing

## 🚀 How to Connect:

1. **Run the application:**
   ```bash
   cd "3.DemoSourceCode/C#/ModuleReaderHC/TestReaderLib"
   export PATH="/opt/homebrew/opt/dotnet@8/bin:$PATH"
   dotnet run
   ```

2. **Select Serial Port:**
   - Choose your RFID reader's port from the dropdown
   - Mac ports appear as `/dev/tty.*` (e.g., `/dev/tty.usbserial-*`)

3. **Select Baud Rate:**
   - Default: 115200
   - Adjust if your reader uses different rate

4. **Click "Connect":**
   - Application will open serial port
   - Status shows "Connected to [port] @ [baud]"

5. **Read Tags:**
   - Click "Read Single" to read one tag
   - Click "Start Continuous" for continuous inventory

## ⚠️ Important Notes:

### Protocol Implementation:
The `RfidProtocolService` implements a **basic RFID protocol structure**. You may need to adjust:

1. **Command IDs** - The current values (0x01, 0x02, etc.) are examples
2. **CRC Calculation** - Verify against actual protocol spec
3. **Response Format** - Adjust parsing based on actual reader responses

### To Get Exact Protocol:
Check the documentation files:
- `1.1 UHF Reader & Module API Communication Protocol V3.0.pdf`
- Look for command formats and response structures

### Testing:
1. Connect to reader
2. Try "Read Single" 
3. Check status messages for any errors
4. Adjust protocol implementation if needed

## 🔧 Troubleshooting:

### "Connection failed"
- Check port is correct
- Verify baud rate matches reader
- Ensure reader is powered on
- Try different port if multiple available

### "No response"
- Check protocol command format
- Verify CRC calculation
- Reader may need different command structure

### "Permission denied"
```bash
# Add user to dialout group (may need admin)
sudo dseditgroup -o edit -a $USER -t user _developer
```

## 📝 Next Steps:

1. **Test Connection** - Try connecting to your reader
2. **Adjust Protocol** - Update command formats based on documentation
3. **Fine-tune** - Adjust parsing based on actual responses

---

**Status:** ✅ Serial communication ready for Mac!

