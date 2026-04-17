using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzSelectionGreenPalletCE
    {
        public int FspID { get; set; }
        public byte? FspStatus { get; set; }
        public byte? FsgTypeDiscart { get; set; }
        public int? QuantitysJaba { get; set; }
        public int? TrnID { get; set; }
        public int? RcfID { get; set; }
        public int? TypeCultive { get; set; }
        public int? TypePallet { get; set; }
        public byte? TypeFrozenCategory { get; set; }
        public byte? TypeSelectionFrozen { get; set; }
        public decimal? WeightsJaba { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string FsgTypeDiscartName { get; set; }
        public string TypeSelectionFrozenName { get; set; }
        public string TypeFrozenCategoryName { get; set; }
        public string TypeCultiveName { get; set; }
        public string VrtDescription { get; set; }
        public decimal? WeightPalletGross { get; set; }
        public int? VrtID { get; set; }
        public string FspLocation { get; set; }
        public int? LlpID { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public byte? TypeCrop { get; set; }
        public int? QuantityJabaOld { get; set; }
    }
}
