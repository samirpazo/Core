using System;

namespace SunExpert.Sale.Domain.Customize
{
    public class SleDriverCommitmentCE
    {
        public int DcmID { get; set; }
        public int DrvID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string DrvName { get; set; }
        public string DcmLetter { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
