using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfTurnPackingEurHeaderCE
    {

        public DateTime? TrnDate { get; set; }
        public string TypeTurnName { get; set; }
        public DateTime? TrnDateBegin { get; set; }
        public DateTime? TrnDateEnd { get; set; }
        public TimeSpan? TrnHoursWorkedAll { get; set; }
        public TimeSpan? TrnHoursWorkedDead { get; set; }
        public TimeSpan? TrnHoursWorkedReal { get; set; }
    }
}
