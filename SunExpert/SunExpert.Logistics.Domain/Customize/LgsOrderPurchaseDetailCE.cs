using System;

namespace SunExpert.Logistics.Domain
{
    public class LgsOrderPurchaseDetailCE
    {
        public int? OddID { get; set; }
        public int? ReqID { get; set; }
        public int? OrdID { get; set; }
        public int? BslID { get; set; }
        public int? CceID { get; set; }
        public string DiscPrcnt { get; set; }
        public string ArtCode { get; set; }
        public string AcoName { get; set; }

        public decimal? DerQuantity { get; set; }
        public decimal? OddQuantity { get; set; }
        public decimal? OddUnitPrice { get; set; }
        public decimal? OddTaxAmount { get; set; }
        public decimal? OddTaxPercentage { get; set; }
        public decimal? OddAmount { get; set; }
        public decimal? OddDiscountPercentage { get; set; }
        public string UnitMeasurement { get; set; }
        public string OddMeasureUnit { get; set; }

        public decimal? OddDiscount { get; set; }
        public byte? TypeTax { get; set; }
        public byte? DerNumLine { get; set; }
        public string OddDescription { get; set; }
        public decimal? OddExchangeRateCurrency { get; set; }
        public byte? TypeCost { get; set; }

        public DateTime? OddDate { get; set; }
        public string SitCode { get; set; }
        public byte? TypeCurrency { get; set; }
        public string TypeCurrencyName { get; set; }
        public string TypeCostName { get; set; }
        public string WhsCode { get; set; }
        public string ComID { get; set; }
        public string SisCode { get; set; }
        public string PrjCode { get; set; }
        public string OddObservation { get; set; }
        public string OddAccount { get; set; }
        public byte? OddStatus { get; set; }
        public int? Line { get; set; }
        public int? OddDaysDelivery { get; set; }
        public decimal? OddRate { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string TaxCode { get; set; }
        public string CceName { get; set; }
        public string BslName { get; set; }
        public string PrjName { get; set; }
        public string Draft { get; set; }
        public string CardName { get; set; }
        public DateTime? SecCreateReq { get; set; }
        public string AreNameReq { get; set; }
        public string ItemGroupName { get; set; }
        public int? DerID { get; set; }
        public string AcoDescription { get; set; }
    }
}
