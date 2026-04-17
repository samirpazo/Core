namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfAlbaranCaliberSapCE
    {
        public int? ClsID { get; set; } //Id Principal
        public int? AlsID { get; set; } //Id de Albaran - Cabecera - Fk
        public int? CtgID { get; set; }
        public int? RcfID { get; set; }
        public int? DctgID { get; set; } //Id Caliber
        public byte? TypeCaliber { get; set; }
        public decimal? ClsQuantityKg { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public virtual PrfAlbaranSapCE PrfAlbaransap { get; set; }
        public string TypeCaliberName { get; set; }
        public string TypeLineBusinessText { get; set; }
        public string CtgDescription { get; set; }

        public int? LppQuantityJaba { get; set; } //Cantiddad de jabas
    }
}
