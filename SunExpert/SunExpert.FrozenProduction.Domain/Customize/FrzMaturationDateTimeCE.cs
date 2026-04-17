using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzMaturationDateTimeCE
    {
        public int FdtID { get; set; }
        public int MtsID { get; set; }
        public int FtmID { get; set; }
        public DateTime MtpDate { get; set; }
        public DateTime PprHour { get; set; }
        public Byte FdtStatus { get; set; }
        public Byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
