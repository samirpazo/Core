namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzTunnelMadurationCE
    {
        public int FtmID { get; set; }
        public string FtmDescription { get; set; }
        //public int PalletInside { get; set; }
        public double? FtmCapacity { get; set; }
        //public byte? FtmStatus { get; set; }

        public int? MtsID { get; set; }
        public string MtsDescription { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public decimal? MtpTemperatureBegin { get; set; }
        public decimal? MtpTemperatureEnd { get; set; }
        public decimal? MtpEthyleneHour { get; set; }
        public int? inParihuelaUsage { get; set; }
        public int? inTunnelState { get; set; }
        public string inTunnelStateName { get; set; }
        public string inTunnelStateColor { get; set; }

        public int? MtpDay { get; set; }
        public decimal? FtmCapacityTon { get; set; }
        public decimal? FtmWeigthNet { get; set; }
        public string MtpWeekBatch { get; set; }
    }
}
