using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfAlbaranQuality
    {
        public int QltID { get; set; } //ID De Quality
        public int AlbID { get; set; } //Id de Albaran - Cabecera - Fk
        public int CtgID { get; set; } //Calidad ID
        public string CtgDescription { get; set; } //Nombre Calidad
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        public virtual List<PrfAlbaranCaliber> itemsCaliber { get; set; }
        public virtual PrfAlbaran PrfAlbaran { get; set; }
    }
}
