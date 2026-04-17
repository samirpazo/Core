using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzSelectionGreenCE
    {
        public int FsgID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public byte? SecStatus { get; set; }
        public byte? FsgStatus { get; set; }
        public int? TrnID { get; set; }
        public int? TypeCultive { get; set; }
        public int? TypeSelectionFrozen { get; set; }
        public int? TypeFrozenCategory { get; set; }
        public int? RcfID { get; set; }
        public int? ClpID { get; set; }
        public decimal? WeightJaba { get; set; }
        public int? FsgTypeDiscart { get; set; }
        public int? QuantityJaba { get; set; }
        public string TypeSelectionFrozenName { get; set; }
        public string TypeFrozenCategoryName { get; set; }
        public string FsgTypeDiscartName { get; set; }
        public string TypeCultiveName { get; set; }
        public string VrtDescription { get; set; }
        public int? VrtID { get; set; }
        public int? TypeCrop { get; set; }
        public int? QuantityJabaOld { get; set; }
        public decimal? WeightJabaOld { get; set; }
    }
}
