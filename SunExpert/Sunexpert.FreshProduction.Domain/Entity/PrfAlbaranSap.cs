using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfAlbaranSap
    {
        public int AlsID { get; set; } //Id Primario
        public int RcfID { get; set; } //Id Lote de Produccion
        public byte TypeCultive { get; set; } //Cultivo: Mango, Palto
        public byte TypeCrop { get; set; } //Tipo Cultivo: Organico, Convecional
        public float AlsQuantityKg { get; set; } //Cantidad Kg
        public int AlsQuantityFruit { get; set; } //Cantidad Fruta
        public decimal AlsAverageJaba { get; set; }
        public int VrtID { get; set; } //Id Variedad
        public bool ExcludeIgv { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public byte? SAP { get; set; }
        public byte enabledSAP { get; set; }
        public virtual List<PrfAlbaranCaliberSap> itemsCaliber { get; set; }

        public byte? TypeWeight { get; set; } // Tipo de Pago
    }
}
