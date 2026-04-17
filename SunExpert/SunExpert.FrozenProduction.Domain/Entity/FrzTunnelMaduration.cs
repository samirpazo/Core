namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzTunnelMaduration
    {
        public int FtmID { get; set; }
        public string FtmDescription { get; set; }
        public double? FtmCapacity { get; set; }
        public int MtsID { get; set; }


        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public byte? ChangeState { get; set; }
        public decimal FtmCapacityTon { get; set; }

    }
}
