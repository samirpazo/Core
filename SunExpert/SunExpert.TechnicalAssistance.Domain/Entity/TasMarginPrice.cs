using System;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasMarginPrice
    {
        [Key]
        public int MprID { get; set; }
        public decimal MprPoints { get; set; }
        public int CfpID { get; set; }
        public byte? SecStatus { get; set; }
        public byte? MprStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}