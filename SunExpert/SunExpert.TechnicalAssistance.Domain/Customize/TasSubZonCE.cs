using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasSubZonCE
    {
        public int SzoID { get; set; }
        public int ZonID { get; set; }
        // public int DedID { get; set; }
        public int SstrIDText { get; set; }
        public string SzoDescription { get; set; }
        public string DedDescription { get; set; }
        public string ZonDescription { get; set; }
        public string UbgDescription { get; set; }
        public int? UbgID { get; set; }
        public byte? SecStatus { get; set; }
        public byte? SzoStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
