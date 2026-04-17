using System;

namespace SunExpert.Logistics.Domain
{
    public class LgsArticleInputCE
    {
        public string ArtCode { get; set; }
        public int? InpDocNum { get; set; }
        public DateTime? InpDocDate { get; set; }
        public int? InpLineNum { get; set; }
        public string ItemCode { get; set; }
        public string InpDescription { get; set; }
        public decimal? InpQuantity { get; set; }
        public string InpCurrency { get; set; }
        public decimal? InpPrice { get; set; }
        public decimal? InpLineTotal { get; set; }
        public string InpTaxCode { get; set; }
        public decimal? InpTax { get; set; }
        public decimal? InpTotal { get; set; }
        public string TypeCost { get; set; }
        public string CceName { get; set; }
        public string BslName { get; set; }
        public string InpNumRequeriment { get; set; }
        public DateTime? InpDateRequeriment { get; set; }
        public byte? SecStatus { get; set; }
    }
}
