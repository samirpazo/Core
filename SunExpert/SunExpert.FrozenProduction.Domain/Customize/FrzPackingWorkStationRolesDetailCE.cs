using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingWorkStationRolesDetailCE
    {
        public int? SrdID { get; set; }
        public int? WsrID { get; set; }
        public string SrdDescription { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
