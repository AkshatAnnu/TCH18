using System;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace RFID_MoudleReader.Services
{
    public class SerialPortService : IDisposable
    {
        private SerialPort? _serialPort;
        private bool _isDisposed = false;

        public bool IsOpen => _serialPort?.IsOpen ?? false;
        public string? PortName => _serialPort?.PortName;

        public event EventHandler<string>? DataReceived;

        public bool Open(string portName, int baudRate)
        {
            try
            {
                if (_serialPort?.IsOpen == true)
                {
                    Close();
                }

                _serialPort = new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One)
                {
                    ReadTimeout = 3000,
                    WriteTimeout = 3000,
                    Handshake = Handshake.None
                };

                _serialPort.DataReceived += SerialPort_DataReceived;
                _serialPort.Open();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to open serial port: {ex.Message}", ex);
            }
        }

        public void Close()
        {
            try
            {
                if (_serialPort?.IsOpen == true)
                {
                    _serialPort.DataReceived -= SerialPort_DataReceived;
                    _serialPort.Close();
                }
            }
            catch
            {
                // Ignore errors during close
            }
        }

        public int Send(string hexCommand)
        {
            if (_serialPort == null || !_serialPort.IsOpen)
            {
                throw new InvalidOperationException("Serial port is not open");
            }

            try
            {
                // Convert hex string to bytes
                byte[] bytes = HexStringToBytes(hexCommand);
                _serialPort.Write(bytes, 0, bytes.Length);
                return bytes.Length;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to send command: {ex.Message}", ex);
            }
        }

        public async Task<byte[]> ReadResponseAsync(int timeoutMs = 3000)
        {
            if (_serialPort == null || !_serialPort.IsOpen)
            {
                throw new InvalidOperationException("Serial port is not open");
            }

            var buffer = new System.Collections.Generic.List<byte>();
            var startTime = DateTime.Now;

            while ((DateTime.Now - startTime).TotalMilliseconds < timeoutMs)
            {
                if (_serialPort.BytesToRead > 0)
                {
                    byte[] tempBuffer = new byte[_serialPort.BytesToRead];
                    int bytesRead = _serialPort.Read(tempBuffer, 0, tempBuffer.Length);
                    buffer.AddRange(tempBuffer);
                    
                    // Check if we have a complete response (adjust based on protocol)
                    if (buffer.Count >= 4) // Minimum response size
                    {
                        return buffer.ToArray();
                    }
                }
                await Task.Delay(10);
            }

            return buffer.ToArray();
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                if (_serialPort?.IsOpen == true && _serialPort.BytesToRead > 0)
                {
                    byte[] buffer = new byte[_serialPort.BytesToRead];
                    int bytesRead = _serialPort.Read(buffer, 0, buffer.Length);
                    string hexString = BytesToHexString(buffer);
                    DataReceived?.Invoke(this, hexString);
                }
            }
            catch
            {
                // Ignore read errors
            }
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

        public void Dispose()
        {
            if (!_isDisposed)
            {
                Close();
                _serialPort?.Dispose();
                _isDisposed = true;
            }
        }
    }
}

