using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasZon
    {
        public int ZonID { get; set; }
        public string ZonDescription { get; set; }
        public int ZonDistance { get; set; }
        public byte? SecStatus { get; set; }
        public byte? ZonStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}

