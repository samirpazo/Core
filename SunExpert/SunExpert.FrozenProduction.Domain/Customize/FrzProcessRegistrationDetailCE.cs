using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzProcessRegistrationDetailCE
    {
        public int FpdID { get; set; }
        public int FprID { get; set; }
        public int PprID { get; set; }
        public DateTime? FpdDate { get; set; }
        public decimal? FpdWeightPallet { get; set; }
        public int? FpdAmountJabas { get; set; }
        public byte TypeSelectionFrozen { get; set; }
        public string TypeSelectionFrozenName { get; set; }
        public byte TypeFrozenCategory { get; set; }
        public string TypeFrozenCategoryName { get; set; }
        public byte? TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public int? VrtID { get; set; }
        public string VrtName { get; set; }
        public byte? FpdStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? UsrCreateID { get; set; }
        public virtual FrzProcessRegistrationCE DataProcessRegistration { get; set; }

    }
}
