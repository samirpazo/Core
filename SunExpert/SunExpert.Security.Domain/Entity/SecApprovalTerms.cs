using System;

namespace SunExpert.Security.Domain
{
    public class SecApprovalTerms
    {
        public int AtmID { get; set; }
        public int AccID { get; set; }
        public byte TypeTerms { get; set; }
        public byte TypeOperator { get; set; }
        public string AtmCondition { get; set; }
        public string AtmValue { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
