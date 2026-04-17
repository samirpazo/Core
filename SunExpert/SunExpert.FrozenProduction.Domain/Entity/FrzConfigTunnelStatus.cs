namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzConfigTunnelStatus
    {
        public int CtsID { get; set; }
        public int CtsEstatus { get; set; }
        public byte CtsGroup { get; set; }
        public byte CtsProjectedDate { get; set; }
        public byte CtsTemperature { get; set; }
        public byte CtsHoursEthylene { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        //public DateTime SecCreate { get; set; }
        //public DateTime SecUpdate { get; set; }
    }
}
