using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfTagBalerCE
    {
        public int TbrID { get; set; }
        public int PrsID { get; set; }
        public string NtpFullName { get; set; }
        public string Presentation { get; set; }
        public int TrpID { get; set; }
        public int? TbrNumberBegin { get; set; }
        public int? TbrNumberEnd { get; set; }
        public int? TbrQuantityPrint { get; set; }
        public byte? TbrStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
