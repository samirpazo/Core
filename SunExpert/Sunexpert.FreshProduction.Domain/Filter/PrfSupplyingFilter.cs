using System;

namespace Sunexpert.FreshProduction.Domain.Filter
{
    public class PrfSupplyingFilter
    {
        public string Search { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public byte? TypeDestiny { get; set; }
    }
}
