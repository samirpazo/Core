using System;

namespace SunExpert.Logistics.Domain
{
    public class LgsOrderPurchaseDetail
    {
        public int OddID { get; set; }
        public int? DerID { get; set; }
        public int? ReqID { get; set; }
        public int? OrdID { get; set; }
        public int? BslID { get; set; }
        public int? CceID { get; set; }
        public string ArtCode { get; set; }
        public decimal? OddQuantity { get; set; }
        public decimal? OddUnitPrice { get; set; }
        public decimal? OddAmount { get; set; }
        public decimal? OddDiscountPercentage { get; set; }
        public string UnitMeasurement { get; set; }
        public decimal? OddDiscount { get; set; }
        public string TaxCode { get; set; }
        public byte DerNumLine { get; set; }
        public string OddDescription { get; set; }
        public decimal? OddTaxAmount { get; set; }
        public decimal? OddTaxPercentage { get; set; }
        public decimal? OrdExchangeRateCurrency { get; set; }
        public byte TypeCost { get; set; }
        public DateTime? OddDate { get; set; }
        public string SitCode { get; set; }
        public byte TypeCurrency { get; set; }
        public string WhsCode { get; set; }
        public string ComID { get; set; }
        public string SisCode { get; set; }
        public string SitName { get; set; }
        public string SisName { get; set; }
        public string ComName { get; set; }
        public string OddAccountName { get; set; }
        public string PrjCode { get; set; }
        public string OddObservation { get; set; }
        public string OddAccount { get; set; }
        public byte OddStatus { get; set; }
        public decimal? OddRate { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? OddDaysDelivery { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public decimal? DerQuantity { get; set; }
        public virtual LgsOrderPurchase Order { get; set; }
    }
}
