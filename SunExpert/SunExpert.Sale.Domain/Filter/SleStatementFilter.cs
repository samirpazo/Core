using System;

namespace SunExpert.Sale.Domain.Filter
{
    public class SleStatementFilter
    {
        public int? Exist { get; set; }
        public int? ExistC { get; set; }
        public int? Send { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
    }
}
