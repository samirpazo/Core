using System;

namespace Sunexpert.FreshProduction.Domain.Filter
{
    public class PrfCoolingChamberBatchFilter
    {
        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }
        public int ChaID { get; set; }
    }
}
