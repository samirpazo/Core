using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasMarginPriceCE
    {
        public int MprID { get; set; }
        public decimal CfpAmount { get; set; }
        public decimal MprPoints { get; set; }
        public int CfpID { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public byte? SecStatus { get; set; }
        public byte? MprStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}