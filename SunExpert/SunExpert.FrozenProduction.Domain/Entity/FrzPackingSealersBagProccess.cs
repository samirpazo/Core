using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingSealersBagProccess
    {
        public int PbpID { get; set; }
        public int PlpId { get; set; }
        public int PsbID { get; set; }
        public DateTime SecCreate { get; set; }
        public int SecStatus { get; set; }
        public int? returnbags { get; set; }
        public int? TypePacking { get; set; }
        public string TraceabilityID { get; set; }

    }
}
