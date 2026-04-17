using System;

namespace SunExpert.Logistics.Domain
{
    public class LgsArticleOutputCE
    {
        public string ArtCode { get; set; }
        public int? OutDocNum { get; set; }
        public DateTime? OutDocDate { get; set; }
        public int? OutLineNum { get; set; }
        public string ItemCode { get; set; }
        public string OutDescription { get; set; }
        public decimal? OutQuantity { get; set; }
        public string OutCurrency { get; set; }
        public decimal? OutPrice { get; set; }
        public decimal? OutLineTotal { get; set; }
        public string OutTaxCode { get; set; }
        public decimal? OutTax { get; set; }
        public decimal? OutTotal { get; set; }
        public string TypeCost { get; set; }
        public string CceName { get; set; }
        public string BslName { get; set; }
        public string OutNumRequeriment { get; set; }
        public string OutDateRequeriment { get; set; }


        public string PickedUpBy { get; set; }
        public string DispatchedBy { get; set; }
        public string CommentLine { get; set; }
        public string CommentSAP { get; set; }
        public string DailyEntry { get; set; }

        public byte? SecStatus { get; set; }
    }
}
