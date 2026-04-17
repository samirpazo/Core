using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfOrdersProjectionFilter
    {
        public byte? StatusCertificate { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
