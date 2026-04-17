using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingWorkStationProcess
    {
        public int PwpID { get; set; }
        public int PwsID { get; set; }
        public int PggID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrCreate { get; set; }
        public int SecStatus { get; set; }
        public int TrnID { get; set; }
        public int PwpStatus { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrUpdate { get; set; }

    }
}
