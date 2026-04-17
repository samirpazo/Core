using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfAlbaran
    {
        public int AlbID { get; set; } //Id Primario
        public int RcfID { get; set; } //Id Lote de Produccion
        public byte TypeCultive { get; set; } //Cultivo: Mango, Palto
        public byte TypeCrop { get; set; } //Tipo Cultivo: Organico, Convecional
        public float AlbQuantityKg { get; set; } //Cantidad Kg
        public int AlbQuantityFruit { get; set; } //Cantidad Fruta
        public decimal AlbAverageJaba { get; set; }
        public int VrtID { get; set; } //Id Variedad
        public bool ExcludeIgv { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public byte? SAP { get; set; }
        public byte enabledSAP { get; set; }
        public virtual List<PrfAlbaranCaliber> itemsCaliber { get; set; }
        //public virtual List<PrfAlbaranQuality> itemsQuality { get; set; }

        //public byte AlbStatusSap { get; set; }
        //public float AlbTotalWeight { get; set; } //Total Peso
        // public float AlbAvergaeWeightJaba { get; set; } //Promedio Jabas
        // public float AlbAvergaeWeightJabaReceived { get; set; }

    }
}
