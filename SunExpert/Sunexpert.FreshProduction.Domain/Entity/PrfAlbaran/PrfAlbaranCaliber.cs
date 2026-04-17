namespace Sunexpert.FreshProduction.Domain
{
    public class PrfAlbaranCaliber
    {
        //public int ClbID { get; set; } //Id Principal
        //public int QltID { get; set; } //Id de Calidad - FK
        //public int DctgID { get; set; } //Id de Calibre - Cal 4, Cal 5
        //public string DctgDescription { get; set; }
        //public float ClbQuantityKg { get; set; } //Cantidad Kg por Calibre
        //public byte SecStatus { get; set; }
        //public int UsrCreateID { get; set; }
        //public virtual PrfAlbaranQuality PrfAlbaranQuality { get; set; }

        public int ClbID { get; set; } //Id Principal
        public int AlbID { get; set; } //Id de Albaran - Cabecera - Fk
        public int CtgID { get; set; }
        public int RcfID { get; set; }
        public int DctgID { get; set; } //Id Caliber
        public byte TypeCaliber { get; set; }
        public decimal ClbQuantityKg { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public virtual PrfAlbaran PrfAlbaran { get; set; }

    }
}
