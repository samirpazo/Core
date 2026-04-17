using System;

namespace SunExpert.Sale.Domain
{
    public class SleProjectionWeekDetailCE
    {
        public int SdpID { get; set; }
        public int? SpwID { get; set; }
        public decimal? SdpMonday { get; set; }
        public decimal? SdpTuesday { get; set; }
        public decimal? SdpWednesday { get; set; }
        public decimal? SdpThursday { get; set; }
        public decimal? SdpFriday { get; set; }
        public decimal? SdpSaturday { get; set; }
        public decimal? SdpSunday { get; set; }
        public int? SdpDays { get; set; }
        //public Decimal? SpwdQuantity { get; set; }
        public byte? SdpStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

    }
}
