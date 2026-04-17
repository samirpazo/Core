using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzExportPalletAvailableKGCE
    {
        public int? RcfID { get; set; }
        public string PrfYuliano { get; set; }
        public decimal? LppWeightAverageLot { get; set; }
        public int? LppCountParihuela { get; set; }
        public byte? TypeDestiny { get; set; }
        public string TypeDestinyName { get; set; }
        public string TypeCaliberName { get; set; }
        public DateTime? TnrDateBegin { get; set; }

        public string TypeCropName { get; set; }
        public string TypeCultiveName { get; set; }
        public string VrtName { get; set; }

    }
}
