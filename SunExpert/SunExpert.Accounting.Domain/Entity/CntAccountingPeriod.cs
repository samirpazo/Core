using System;

namespace SunExpert.Accounting.Domain.Entity
{
    public class CntAccountingPeriod
    {
        public int CjnID { get; set; }
        public int CjnYear { get; set; }
        public int CjnMonth { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
