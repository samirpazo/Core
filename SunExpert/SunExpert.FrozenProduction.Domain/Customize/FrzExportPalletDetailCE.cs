using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzExportPalletDetailCE
    {

        public int EpdID { get; set; }
        public int ExpID { get; set; }
        public int RcfID { get; set; }
        public int FagID { get; set; }
        public int EpdQuantityBoxes { get; set; }

        public decimal EpdQuantityTotalWeighBox { get; set; }
        public byte TypeSelectionFrozen { get; set; }
        public string TypeSelectionFrozenName { get; set; }
        public byte TypeFrozenCategory { get; set; }
        public string TypeFrozenCategoryName { get; set; }
        public byte TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public byte TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public byte TypePresentationBox { get; set; }
        public string TypePresentationBoxName { get; set; }
        public int VrtID { get; set; }
        public string VrtName { get; set; }
        public int LpsID { get; set; }
        public int LlpID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }




        public virtual FrzExportPalletCE FrzExportPallet { get; set; }

    }
}
