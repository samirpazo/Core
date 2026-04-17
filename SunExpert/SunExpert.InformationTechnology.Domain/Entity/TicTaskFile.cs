using System;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicTaskFile
    {
        public int TtfID { get; set; }
        public int TskID { get; set; }
        public string TtfFileName { get; set; }
        public string TtfFilePath { get; set; }
        public string TtfFileType { get; set; }
        public long? TtfFileSize { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
