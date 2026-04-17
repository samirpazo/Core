using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzMaturationTunnelPalletReEntryCE
    {
        public int? MprID { get; set; }
        public int? MtpID { get; set; }
        public int? MptQuantityJaba { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public decimal? MptWeight { get; set; }
        public decimal? MptWeightOld { get; set; }
        public int? FtsID { get; set; }
        public string FtsName { get; set; }
        public int? LlpID { get; set; }

        public byte? TypeSelectionFrozen { get; set; }
        public string TypeSelectionFrozenName { get; set; }
        public byte? TypeFrozenCategory { get; set; }
        public string TypeFrozenCategoryName { get; set; }
        public byte? TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public int? VrtID { get; set; }
        public string VrtName { get; set; }


    }
}
