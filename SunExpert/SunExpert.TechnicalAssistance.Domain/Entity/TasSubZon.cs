using System;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasSubZon
    {
        [Key]
        public int SzoID { get; set; }
        public int ZonID { get; set; }
        public string SzoDescription { get; set; }
        public byte? SecStatus { get; set; }
        public byte? SzoStatus { get; set; }
        public int? UbgID { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
