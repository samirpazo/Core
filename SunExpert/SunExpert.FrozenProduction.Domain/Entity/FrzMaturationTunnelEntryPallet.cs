namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzMaturationTunnelEntryPallet
    {
        public int MtpID { get; set; }
        public int LlpID { get; set; }
        public int FtmID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public int? TypeStateMp { get; set; } //samir


        //public decimal? MtpWeight { get; set; }
        //public byte TypeMaturation { get; set; }
        //public byte? TypeSampling { get; set; }
        //public decimal MtpTemperatureBegin { get; set; }
        //public decimal MtpTemperatureEnd { get; set; }
        //public decimal MtpEthyleneHour { get; set; }
        //public DateTime MtpDateBegin { get; set; }
        //public DateTime MtpDateEnd { get; set; }
        //public byte MtpStatus { get; set; }
        //public byte SecStatus { get; set; }
        //public int UsrCreateID { get; set; }
        //public DateTime SecCreate { get; set; }
        //public int UsrUpdateID { get; set; }
        //public DateTime SecUpdate { get; set; }
    }
}
