using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzProcessRegistrationDetail
    {
        public int? FpdID { get; set; }
        public int FprID { get; set; }
        public int PprID { get; set; }
        public DateTime? FpdDate { get; set; }
        public decimal? FpdWeightPallet { get; set; }
        public int? FpdAmountJabas { get; set; }
        public byte TypeSelectionFrozen { get; set; }
        public byte TypeFrozenCategory { get; set; }
        public byte TypeCrop { get; set; }
        public byte TypeCultive { get; set; }
        public int? VrtID { get; set; }
        public byte FpdStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? UsrCreateID { get; set; }

        public virtual FrzProcessRegistration DataProcessRegistration { get; set; }

    }
}
