using System;

namespace SunExpert.ExternalTrade.Domain.Customize
{
    public class ExtLiquidationCE
    {
        public int ExlID { get; set; }
        public int ExlPackingWeek { get; set; }
        public DateTime? ExlPackingDate { get; set; }
        public string ExlClientName { get; set; }
        public string ExlPresentation { get; set; }
        public string ExlLiquidationNumber { get; set; }
        public DateTime? ExlLiquidationDate { get; set; }
        public string ExlVia { get; set; }
        public byte TypeCultive { get; set; }
        public string ExlContainer { get; set; }
        public int ExlTotalBoxes { get; set; }
        public decimal ExlTotalAmount { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
    }
}
