namespace RFID_MoudleReader.Models
{
    public class TagItem
    {
        public int Number { get; set; }
        public string PC { get; set; } = "";
        public string EPC { get; set; } = "";
        public string CRC { get; set; } = "";
        public string RSSI { get; set; } = "";
        public int Count { get; set; }
        public string ErrorRate { get; set; } = "0.000";
        public string Antenna { get; set; } = "";
    }
}

