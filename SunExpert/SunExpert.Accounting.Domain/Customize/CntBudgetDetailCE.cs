using System;

namespace SunExpert.Accounting.Domain.Customize
{
    public class CntBudgetDetailCE
    {
        public int BgdID { get; set; }
        public int? BgtID { get; set; }
        public string Description { get; set; }
        public decimal? BgdAmount { get; set; }
        public int? BgdAccount { get; set; }
        public int? CceID { get; set; }
        public int? BslID { get; set; }
        public int? TypeCost { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public byte? SecStatus { get; set; }
        public string BslName { get; set; }
        public string BslsScireID { get; set; }
        public string CceName { get; set; }
        public string CceIDSCIRE { get; set; }
        public string TypeCostName { get; set; }

    }
}


