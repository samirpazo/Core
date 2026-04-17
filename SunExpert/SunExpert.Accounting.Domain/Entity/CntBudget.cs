using System;
using System.Collections.Generic;

namespace SunExpert.Accounting.Domain.Entity
{
    public class CntBudget
    {
        public int BgtID { get; set; }
        public int? AreID { get; set; }
        public decimal? BgtAmount { get; set; }
        public int? BgtAccount { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public byte? SecStatus { get; set; }
        public virtual List<CntbudgetDetail> BudgetDetail { get; set; }
    }
}
