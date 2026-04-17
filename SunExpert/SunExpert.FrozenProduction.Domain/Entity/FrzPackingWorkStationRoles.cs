using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingWorkStationRoles
    {
        public int WsrID { get; set; }
        public string WsrDescription { get; set; }
        public byte WsrState { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public virtual List<FrzPackingWorkStationRolesDetail> FrzPackingWorkStationRolesDetail { get; set; }
    }
}
