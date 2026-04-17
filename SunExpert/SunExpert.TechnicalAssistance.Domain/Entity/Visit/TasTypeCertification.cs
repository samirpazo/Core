using System;
using System.ComponentModel.DataAnnotations;


namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTypeCertification
    {
        [Key]
        public int? TcID { get; set; }
        public string TcDescription { get; set; }
        public byte? TcStatus { get; set; }
        public int? TcDuration { get; set; }
        public byte? TcPriority { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
