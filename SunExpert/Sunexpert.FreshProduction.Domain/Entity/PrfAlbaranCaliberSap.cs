namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfAlbaranCaliberSap
    {
        public int ClsID { get; set; } //Id Principal
        public int AlsID { get; set; } //Id de Albaran - Cabecera - Fk
        public int CtgID { get; set; }
        public int RcfID { get; set; }
        public int DctgID { get; set; } //Id Caliber
        public byte TypeCaliber { get; set; }
        public decimal ClsQuantityKg { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public virtual PrfAlbaranSap PrfAlbaransap { get; set; }
    }
}
