using System;

namespace SunExpert.DinningHall.Domain.Entity
{
    public class Liquidation
    {

        public int? LqdID { get; set; }
        public int? DocEntrySAP { get; set; }
        public DateTime? LqdBeginDate { get; set; }
        public string LqdGlosa { get; set; }
        public DateTime? LqdEndDate { get; set; }
        public decimal? LqdDiscountWorker { get; set; }
        public decimal? LqdTotal { get; set; }
        public byte? TypeLiquidation { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? UsrCreateID { get; set; }

        public byte? LqdStatus { get; set; }
        public byte? SecStatus { get; set; }
    }
}
