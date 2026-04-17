using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfDetailWeighedByBatch
    {
        public int DwbID { get; set; }
        public int WbbID { get; set; }
        public DateTime? DwbDateHour { get; set; }
        public int DwbPalletNumber { get; set; }
        public int DwbAmountJabasWeigh { get; set; }
        public float DwbJabaWeight { get; set; }
        public float DwbstretcherWeight { get; set; }
        public float DwbGrossWeight { get; set; }

        public float DwbNetWeight { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public byte SecStatus { get; set; }
        public byte DwbStatus { get; set; }
        public int DwbDoorNumber { get; set; }


        public virtual PrfWeighedByBatch PrfWeighedByBatch { get; set; }
    }
}
