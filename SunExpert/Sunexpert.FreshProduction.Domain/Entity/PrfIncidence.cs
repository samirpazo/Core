using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfIncidence
    {
        public int LinID { get; set; }
        public int LytID { get; set; }
        public string LinReason { get; set; }
        public string LinDescription { get; set; }
        public DateTime LinStarTime { get; set; }
        public DateTime? LinEndTime { get; set; }
        public int? TypeIncidence { get; set; }
        public int SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte? TypeTurn { get; set; }

    }
}
