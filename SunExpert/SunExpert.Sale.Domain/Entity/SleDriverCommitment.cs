using System;

namespace SunExpert.Sale.Domain.Entity
{
    public class SleDriverCommitment
    {
        public int DcmID { get; set; }
        public int DrvID { get; set; }
        public string DcmLetter { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
