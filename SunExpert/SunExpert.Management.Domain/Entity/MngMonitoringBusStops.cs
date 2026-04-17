namespace SunExpert.Management.Domain.Entity
{
    public class MngMonitoringBusStops
    {
        public int StpID { get; set; }
        public int BscID { get; set; }
        public string StpName { get; set; }
        public decimal StpLatitude { get; set; }
        public decimal StpLongitude { get; set; }
        public string StpObservation { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte SecStatus { get; set; }
    }
}
