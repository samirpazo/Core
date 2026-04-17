using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfAlbaranSAP
    {

        public string PrdCardName { get; set; }
        public string PrdCardCode { get; set; }
        public string PrdCardDocument { get; set; }
        public byte TypeCultive { get; set; }
        public string TypeCultiveName { get; set; } //Nombre Cultivo, Mango, Palto
        public byte TypeCrop { get; set; }
        public string TypeCropName { get; set; } // Tipo de Cultivo - Organico
        public int VrtID { get; set; }
        public string VrtName { get; set; } // Nombre de Variedad
        public string RcfNumberHarvestGuide { get; set; } //Nro. Guia de Cosecha
        public DateTime PrfDateReception { get; set; }
        public int RcfQuantityJabas { get; set; }
        public decimal WbbNetWight { get; set; }
        public decimal RcfQuantityKG { get; set; }
        public string FltCode { get; set; }
        public int RcfID { get; set; }
        public string ZonName { get; set; }

        public byte? TypeWeight { get; set; } // Tipo de Pago
    }
}
