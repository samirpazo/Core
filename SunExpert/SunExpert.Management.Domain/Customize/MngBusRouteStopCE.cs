using System;

namespace SunExpert.Management.Domain
{
    public class MngBusRouteStopCE
    {
        public int BrsID { get; set; }
        public int RotID { get; set; }
        public int StpID { get; set; }
        public int BrsStopOrder { get; set; }
        public decimal? StpLatitude { get; set; }
        public decimal? StpLongitude { get; set; }
        public TimeSpan? BrsEstimatedTime { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string StpName { get; set; }

    }
}
