using System;

namespace SunExpert.Sale.Domain.Customize
{
    public class SleBillingCE
    {
        public int BilID { get; set; }
        public string BilOv { get; set; }
        public DateTime? BilBillingDate { get; set; }
        public decimal BilTotal { get; set; }
        public DateTime? BilProjectedAdvanceDate { get; set; }
        public DateTime? BilRealAdvanceDate { get; set; }
        public decimal? BilProjectedAdvanceAmount { get; set; }
        public decimal? BilRealAdvanceAmount { get; set; }
        public DateTime? BilProjectedResidueDate { get; set; }
        public DateTime? BilRealResidueDate { get; set; }
        public decimal? BilProjectedResidueAmount { get; set; }
        public decimal? BilRealResidueAmount { get; set; }
        public byte? BilStatusAdvance { get; set; }
        public string BilStatusAdvanceName { get; set; }
        public string BilStatusAdvanceColor { get; set; }
        public byte? BilStatusResidue { get; set; }
        public string BilStatusResidueName { get; set; }
        public string BilStatusResidueColor { get; set; }
        public byte? TypeBoarding { get; set; }
        public byte? BilStatus { get; set; }
        public string BilStatusName { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string BilCustomer { get; set; }
        public string BilContainer { get; set; }
        public byte? TypeTransportLine { get; set; }
        public byte? BilShip { get; set; }
        public DateTime? BillProjectedSettlementDate { get; set; }
        public DateTime? BilSettlementDate { get; set; }
        public decimal? BilSettlementAmount { get; set; }
        public DateTime? BilProjectedPreCampaignDate { get; set; }
        public DateTime? BilPreCampaignDate { get; set; }
        public decimal? BilPreCampaignAmount { get; set; }
        public DateTime? BilProjectedOtherIncomeDate { get; set; }
        public DateTime? BilOtherIncomeDate { get; set; }
        public decimal? BilOtherIncomeAmount { get; set; }


    }
}
