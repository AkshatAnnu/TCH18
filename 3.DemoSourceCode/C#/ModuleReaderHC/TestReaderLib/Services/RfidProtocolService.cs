using System;
using System.Text;

namespace RFID_MoudleReader.Services
{
    /// <summary>
    /// Basic RFID protocol implementation for Mac compatibility
    /// This implements basic commands without Windows DLL dependencies
    /// </summary>
    public class RfidProtocolService
    {
        private const byte BROADCAST_ADDRESS = 0xFF;
        private byte _deviceAddress = BROADCAST_ADDRESS;

        public byte DeviceAddress
        {
            get => _deviceAddress;
            set => _deviceAddress = value;
        }

        /// <summary>
        /// Builds RFID Read Single command
        /// Format: Start Byte + Address + Command + CRC
        /// </summary>
        public string BuildReadSingleCommand(byte deviceAddress)
        {
            // Basic RFID Q protocol - Read Single
            // Command ID: 0x01 (example, adjust based on actual protocol)
            byte commandId = 0x01;
            return BuildCommand(deviceAddress, commandId, new byte[0]);
        }

        /// <summary>
        /// Builds Set Query command with Q value
        /// </summary>
        public string BuildSetQueryCommand(byte deviceAddress, int qValue)
        {
            // Command ID: 0x02 (example)
            byte commandId = 0x02;
            byte[] data = { (byte)qValue };
            return BuildCommand(deviceAddress, commandId, data);
        }

        /// <summary>
        /// Builds Get Reader Version command
        /// </summary>
        public string BuildGetVersionCommand(byte deviceAddress)
        {
            // Command ID: 0x03 (example)
            byte commandId = 0x03;
            return BuildCommand(deviceAddress, commandId, new byte[0]);
        }

        /// <summary>
        /// Builds Reset Reader command
        /// </summary>
        public string BuildResetCommand(byte deviceAddress)
        {
            // Command ID: 0x04 (example)
            byte commandId = 0x04;
            return BuildCommand(deviceAddress, commandId, new byte[0]);
        }

        /// <summary>
        /// Builds a generic RFID command
        /// </summary>
        private string BuildCommand(byte deviceAddress, byte commandId, byte[] data)
        {
            // Basic protocol structure:
            // [0xFF] [Address] [Command] [Data...] [CRC1] [CRC2]
            
            var buffer = new System.Collections.Generic.List<byte>();
            
            // Start byte
            buffer.Add(0xFF);
            
            // Device address
            buffer.Add(deviceAddress);
            
            // Command ID
            buffer.Add(commandId);
            
            // Data length
            buffer.Add((byte)data.Length);
            
            // Data
            buffer.AddRange(data);
            
            // Calculate CRC (simplified - adjust based on actual protocol)
            ushort crc = CalculateCRC(buffer.ToArray());
            buffer.Add((byte)(crc & 0xFF));
            buffer.Add((byte)((crc >> 8) & 0xFF));
            
            // Convert to hex string
            return BytesToHexString(buffer.ToArray());
        }

        /// <summary>
        /// Simple CRC calculation (adjust based on actual protocol requirements)
        /// </summary>
        private ushort CalculateCRC(byte[] data)
        {
            ushort crc = 0xFFFF;
            foreach (byte b in data)
            {
                crc ^= b;
                for (int i = 0; i < 8; i++)
                {
                    if ((crc & 0x0001) != 0)
                    {
                        crc >>= 1;
                        crc ^= 0x8408;
                    }
                    else
                    {
                        crc >>= 1;
                    }
                }
            }
            return (ushort)~crc;
        }

        /// <summary>
        /// Parses RFID response (basic implementation)
        /// </summary>
        public RfidResponse ParseResponse(string hexResponse)
        {
            byte[] bytes = HexStringToBytes(hexResponse);
            
            if (bytes.Length < 4)
            {
                return new RfidResponse { Success = false, Error = "Response too short" };
            }

            // Basic parsing (adjust based on actual protocol)
            return new RfidResponse
            {
                Success = bytes[2] == 0x00, // Status byte
                Address = bytes[1],
                Command = bytes[2],
                Data = bytes.Length > 4 ? bytes[3..^2] : new byte[0]
            };
        }

        private byte[] HexStringToBytes(string hex)
        {
            hex = hex.Replace(" ", "").Replace("-", "");
            int length = hex.Length;
            byte[] bytes = new byte[length / 2];
            for (int i = 0; i < length; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            }
            return bytes;
        }

        private string BytesToHexString(byte[] bytes)
        {
            StringBuilder hex = new StringBuilder(bytes.Length * 2);
            foreach (byte b in bytes)
            {
                hex.AppendFormat("{0:X2}", b);
            }
            return hex.ToString();
        }
    }

    public class RfidResponse
    {
        public bool Success { get; set; }
        public byte Address { get; set; }
        public byte Command { get; set; }
        public byte[] Data { get; set; } = Array.Empty<byte>();
        public string Error { get; set; } = "";
    }
}

