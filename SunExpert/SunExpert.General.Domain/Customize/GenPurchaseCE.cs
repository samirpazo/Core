using System;

namespace SunExpert.General.Domain.Customize
{
    public class GenPurchaseCE
    {
        public int PcsID { get; set; }
        public byte? TypePurchase { get; set; }
        public string PcsCardCode { get; set; }
        public string SupName
        {
            get { return ProviderName; }
        }
        public string SupID
        {
            get { return PcsCardCode; }
        }

        public int DocEntry { get; set; }
        public string PcsInvoice { get; set; }
        public string PcsReferralGuide { get; set; }
        public string OrdDocumentNumber { get; set; }
        public string ProviderName { get; set; }
        public decimal PcsPryce { get; set; }
        public byte? TypeCurrency { get; set; }
        public DateTime? PcsDateBegin { get; set; }
        public DateTime? PcsInvoiceDate { get; set; }
        public DateTime? PcsDateEnd { get; set; }
        public byte PcsObservation { get; set; }
        public byte SecStatus { get; set; }
    }
}
