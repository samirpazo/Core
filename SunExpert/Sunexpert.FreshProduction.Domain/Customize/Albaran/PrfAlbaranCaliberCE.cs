namespace Sunexpert.FreshProduction.Domain
{
    public class PrfAlbaranCaliberCE
    {
        //public int ClbID { get; set; } //Id Principal
        //public int QltID { get; set; } //Id de Calidad - FK
        //public int DctgID { get; set; } //Id Caliber
        //public int CtgID { get; set; } //Id Calidad
        //public double ClbQuantityKg { get; set; }
        //public string DctgDescription { get; set; }
        //public string CtgDescription { get; set; }




        public int? ClbID { get; set; } //Id Principal
        public int? CtgID { get; set; }
        public int? DctgID { get; set; } //Id Caliber
        public string CtgDescription { get; set; }
        public byte? TypeCaliber { get; set; }
        public string TypeCaliberName { get; set; }
        public decimal? ClbQuantityKg { get; set; }
        public int? AlbID { get; set; } //Id de Albaran - Cabecera - Fk
        public int? RcfID { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public string TypeLineBusinessText { get; set; }

        public int? LppQuantityJaba { get; set; }
    }
}
