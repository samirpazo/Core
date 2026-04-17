using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingWorkStationCE
    {
        public int PwsID { get; set; }
        public string PwsDescription { get; set; }
        public int? SecStatus { get; set; }
        public int? PwsStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrCreate { get; set; }
        public int? UsrUpdate { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
