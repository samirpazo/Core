using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLayetteFrozen
    {
        public int FrzID { get; set; }
        public string FrzNumberGuide { get; set; }
        public decimal FrzWeighedNet { get; set; }
        public decimal FrzWeighedGross { get; set; }
        public string FrzDescription { get; set; }
        public byte FrzCheckFrozen { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public virtual List<PrfLayetteFrozenDetail> itemsDetail { get; set; }
    }
}
