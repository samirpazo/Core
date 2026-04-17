using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasZonCE
    {
        public int ZonID { get; set; }
        public int ZonIDText { get; set; }
        public string ZonDescription { get; set; }
        public int ZonDistance { get; set; }
        public string DedDescription { get; set; }
        public byte? SecStatus { get; set; }
        public byte? ZonStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
