using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzCtnAddDefectsProcess
    {
        public int AdpID { get; set; }
        public int ClpID { get; set; }
        public int CttID { get; set; }
        public int TypeCultive { get; set; }
        public int PchID { get; set; }
        public int SecStatus { get; set; }
        public int UsrCreate { get; set; }
        public int UsrUpdate { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }

    }
}
