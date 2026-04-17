using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingLines
    {
        public int PklID { get; set; }
        public string PklDescription { get; set; }
        public int PklStatus { get; set; }
        public int SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrID { get; set; }
        public int? UsrUpdate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int? CecID { get; set; }
        public byte PklByp { get; set; }
        public int? TypeCultive { get; set; }
    }
}
