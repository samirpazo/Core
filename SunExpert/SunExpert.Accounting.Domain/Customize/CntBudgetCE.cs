using System;

namespace SunExpert.Accounting.Domain.Customize
{
    public class CntBudgetCE
    {
        public int? BgtID { get; set; }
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
        public string AreName { get; set; }
    }
}
