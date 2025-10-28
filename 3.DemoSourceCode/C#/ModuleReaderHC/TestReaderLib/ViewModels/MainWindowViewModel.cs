using System;
using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Linq;
using System.Reactive;
using ReactiveUI;
using RFID_MoudleReader.Models;
using RFID_MoudleReader.Services;
using Avalonia.Media;

namespace RFID_MoudleReader.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private string _statusMessage = "Ready";
        private IBrush _statusColor = Brushes.Black;
        private bool _isConnected = false;
        private bool _isInventoryRunning = false;
        private string _selectedPort = "";
        private int _selectedBaudRate = 115200;
        private int _selectedQValue = 4;
        
        private SerialPortService? _serialPortService;
        private RfidProtocolService _rfidProtocol = new RfidProtocolService();

        public MainWindowViewModel()
        {
            // Initialize commands
            ConnectCommand = ReactiveCommand.Create(OnConnect);
            ReadSingleCommand = ReactiveCommand.Create(OnReadSingle);
            StartInventoryCommand = ReactiveCommand.Create(OnStartInventory);
            StopInventoryCommand = ReactiveCommand.Create(OnStopInventory);
            ClearTableCommand = ReactiveCommand.Create(OnClearTable);
            ExitCommand = ReactiveCommand.Create(() => Environment.Exit(0));

            // Initialize collections
            AvailablePorts = new ObservableCollection<string>(SerialPort.GetPortNames());
            BaudRates = new ObservableCollection<int> { 9600, 19200, 38400, 57600, 115200, 230400, 460800, 921600 };
            QValues = new ObservableCollection<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            TagData = new ObservableCollection<TagItem>();

            // Set defaults
            SelectedPort = AvailablePorts.FirstOrDefault() ?? "";
            SelectedBaudRate = 115200;
            SelectedQValue = 4;
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => this.RaiseAndSetIfChanged(ref _statusMessage, value);
        }

        public IBrush StatusColor
        {
            get => _statusColor;
            set => this.RaiseAndSetIfChanged(ref _statusColor, value);
        }

        public bool IsConnected
        {
            get => _isConnected;
            set
            {
                this.RaiseAndSetIfChanged(ref _isConnected, value);
                ConnectButtonText = value ? "Disconnect" : "Connect";
            }
        }

        public bool IsInventoryRunning
        {
            get => _isInventoryRunning;
            set
            {
                this.RaiseAndSetIfChanged(ref _isInventoryRunning, value);
                InventoryButtonText = value ? "Running..." : "Start Continuous";
            }
        }

        public string ConnectButtonText { get; private set; } = "Connect";
        public string InventoryButtonText { get; private set; } = "Start Continuous";

        public string SelectedPort
        {
            get => _selectedPort;
            set => this.RaiseAndSetIfChanged(ref _selectedPort, value);
        }

        public int SelectedBaudRate
        {
            get => _selectedBaudRate;
            set => this.RaiseAndSetIfChanged(ref _selectedBaudRate, value);
        }

        public int SelectedQValue
        {
            get => _selectedQValue;
            set => this.RaiseAndSetIfChanged(ref _selectedQValue, value);
        }

        public ObservableCollection<string> AvailablePorts { get; }
        public ObservableCollection<int> BaudRates { get; }
        public ObservableCollection<int> QValues { get; }
        public ObservableCollection<TagItem> TagData { get; }

        public ReactiveCommand<Unit, Unit> ConnectCommand { get; }
        public ReactiveCommand<Unit, Unit> ReadSingleCommand { get; }
        public ReactiveCommand<Unit, Unit> StartInventoryCommand { get; }
        public ReactiveCommand<Unit, Unit> StopInventoryCommand { get; }
        public ReactiveCommand<Unit, Unit> ClearTableCommand { get; }
        public ReactiveCommand<Unit, Unit> ExitCommand { get; }

        private void OnConnect()
        {
            if (IsConnected)
            {
                // Disconnect logic
                _serialPortService?.Close();
                _serialPortService?.Dispose();
                _serialPortService = null;
                IsConnected = false;
                StatusMessage = "Disconnected";
                StatusColor = Brushes.Black;
            }
            else
            {
                // Connect logic
                if (string.IsNullOrEmpty(SelectedPort))
                {
                    StatusMessage = "Please select a port";
                    StatusColor = Brushes.Red;
                    return;
                }

                try
                {
                    // Create and open serial port connection
                    _serialPortService = new SerialPortService();
                    _serialPortService.DataReceived += OnDataReceived;
                    
                    if (_serialPortService.Open(SelectedPort, SelectedBaudRate))
                    {
                        IsConnected = true;
                        StatusMessage = $"Connected to {SelectedPort} @ {SelectedBaudRate}";
                        StatusColor = Brushes.Green;
                        
                        // Try to get reader version to verify connection
                        TryGetReaderVersion();
                    }
                }
                catch (Exception ex)
                {
                    StatusMessage = $"Connection failed: {ex.Message}";
                    StatusColor = Brushes.Red;
                    _serialPortService?.Dispose();
                    _serialPortService = null;
                }
            }
        }

        private void OnReadSingle()
        {
            if (!IsConnected)
            {
                StatusMessage = "Please connect first";
                StatusColor = Brushes.Red;
                return;
            }

            try
            {
                string command = _rfidProtocol.BuildReadSingleCommand(0xFF); // Broadcast address
                _serialPortService?.Send(command);
                StatusMessage = "Reading tag...";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Read failed: {ex.Message}";
                StatusColor = Brushes.Red;
            }
        }

        private void OnStartInventory()
        {
            if (!IsConnected)
            {
                StatusMessage = "Please connect first";
                StatusColor = Brushes.Red;
                return;
            }

            try
            {
                IsInventoryRunning = true;
                StatusMessage = "Inventory started";
                StatusColor = Brushes.Blue;
                
                // Set Q value and start continuous inventory
                string setQueryCmd = _rfidProtocol.BuildSetQueryCommand(0xFF, SelectedQValue);
                _serialPortService?.Send(setQueryCmd);
            }
            catch (Exception ex)
            {
                StatusMessage = $"Inventory failed: {ex.Message}";
                StatusColor = Brushes.Red;
                IsInventoryRunning = false;
            }
        }

        private void OnStopInventory()
        {
            IsInventoryRunning = false;
            StatusMessage = "Inventory stopped";
            StatusColor = Brushes.Black;
        }

        private void OnClearTable()
        {
            TagData.Clear();
            StatusMessage = "Table cleared";
        }

        private void OnDataReceived(object? sender, string hexData)
        {
            try
            {
                // Parse RFID response
                var response = _rfidProtocol.ParseResponse(hexData);
                
                if (response.Success)
                {
                    // Process tag data
                    ProcessTagResponse(response);
                }
                else
                {
                    StatusMessage = $"Error: {response.Error}";
                    StatusColor = Brushes.Orange;
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Parse error: {ex.Message}";
                StatusColor = Brushes.Red;
            }
        }

        private void ProcessTagResponse(RfidResponse response)
        {
            // Basic tag processing - parse EPC data from response
            if (response.Data.Length > 0)
            {
                var tagItem = new TagItem
                {
                    Number = TagData.Count + 1,
                    EPC = BitConverter.ToString(response.Data).Replace("-", " "),
                    PC = "0000", // Protocol Control
                    CRC = "0000",
                    RSSI = "0",
                    Count = 1,
                    ErrorRate = "0.000",
                    Antenna = "1"
                };
                
                TagData.Add(tagItem);
                StatusMessage = $"Tag read: {tagItem.EPC}";
                StatusColor = Brushes.Green;
            }
        }

        private void TryGetReaderVersion()
        {
            try
            {
                string command = _rfidProtocol.BuildGetVersionCommand(0xFF);
                _serialPortService?.Send(command);
            }
            catch
            {
                // Ignore version check errors
            }
        }
    }
}

