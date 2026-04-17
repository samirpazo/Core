using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzProductionCategoryCE
    {
        public int PdcID { get; set; }
        public string PdcDescription { get; set; }
        public string typeCultiveN { get; set; }
        public byte? typeCultive { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int TypeFreezing { get; set; }
        public string TypeFreezingName { get; set; }
        public byte? PdcState { get; set; }
    }
}
