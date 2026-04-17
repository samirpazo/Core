using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLayetteFilter
    {
        public int LytID { get; set; }
        public int LlpID { get; set; }

        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
