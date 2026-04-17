using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Domain
{
    public class FrzPackingWorkStationRolesCE
    {
        public int? WsrID { get; set; }
        public string WsrDescription { get; set; }
        public byte? WsrState { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public virtual List<FrzPackingWorkStationRoles> FrzPackingWorkStationRolesDetail { get; set; }
        public int? NumberRol { get; set; }
    }
}
