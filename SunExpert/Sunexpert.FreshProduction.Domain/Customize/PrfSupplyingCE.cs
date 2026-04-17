using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfSupplyingCE
    {
        public int? SppID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public byte TypeDestiny { get; set; }
        public byte SppState { get; set; } // campo que verifica si se ha guardado o no por lote

        public byte? LlpState { get; set; }

        public int LlpID { get; set; }
        public int SppQuantityJaba { get; set; }
        public string VrtDescription { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypeCropName { get; set; }
        public string TypeCaliberName { get; set; }
        public string TypePalletName { get; set; }

        //campos de filtrado 
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }

    }
}
