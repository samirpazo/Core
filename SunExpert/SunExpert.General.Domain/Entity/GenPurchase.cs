using System;

namespace SunExpert.General.Domain
{
    public class GenPurchase
    {
        public int PcsID { get; set; }
        public byte? TypePurchase { get; set; }
        public string PcsCardCode { get; set; }
        public int DocEntry { get; set; }
        public string PcsInvoice { get; set; }
        public string PcsReferralGuide { get; set; }
        public decimal PcsPryce { get; set; }
        public byte? TypeCurrency { get; set; }
        public DateTime? PcsDateBegin { get; set; }
        public DateTime? PcsDateEnd { get; set; }
        public byte PcsObservation { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }

    }
}
