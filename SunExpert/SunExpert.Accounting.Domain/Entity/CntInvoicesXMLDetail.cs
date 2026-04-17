namespace SunExpert.Accounting.Domain.Entity
{
    public class CntInvoicesXMLDetail
    {
        public int DxmID { get; set; }
        public int VxmID { get; set; }
        public decimal? DxmQuantity { get; set; }
        public string DxmDescription { get; set; }
        public decimal? DxmTax { get; set; }
        public string DxmIgvPercentage { get; set; }
        public string DxmTypeAffectation { get; set; }
        public decimal? DxmUnitPrice { get; set; }
        public decimal? DxmTotal { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        public virtual CntInvoicesXML Invoice { get; set; }
    }
}
