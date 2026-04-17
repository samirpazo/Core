using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzFruitStateCE
    {
        public int FtsID { get; set; }
        public byte TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public string FtsName { get; set; }
        public byte FtsStatus { get; set; }
        public string FtsStatusName { get; set; }
        public string FtsStatusColor { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
