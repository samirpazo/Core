using System;

namespace SunExpert.Accounting.Domain.Entity
{
    public class CntbudgetDetail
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
        public virtual CntBudget CntBudget { get; set; }
    }
}
