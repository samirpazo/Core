using System;

namespace SunExpert.DinningHall.Domain.Customize
{
    public class LiquidationCE
    {
        public string LqdGlosa { get; set; }
        public int? LqdID { get; set; }
        public int? DocEntrySAP { get; set; }
        public byte? TypeLiquidation { get; set; }
        public string TypeLiquidationText { get; set; }
        public int? NumDraft { get; set; }
        public int? NumOrder { get; set; }
        public decimal? LqdTotal { get; set; }
        public decimal? LqdDiscountWorker { get; set; }
        public DateTime? DateDraft { get; set; }
        public DateTime? DateOrder { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? LqdEndDate { get; set; }
        public DateTime? LqdBeginDate { get; set; }
        public byte? LqdStatus { get; set; }
        public byte? SecStatus { get; set; }
    }
}
