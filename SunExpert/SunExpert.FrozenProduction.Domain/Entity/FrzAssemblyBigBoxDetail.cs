using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzAssemblyBigBoxDetail
    {
        public int AbdID { get; set; }
        public int AbbID { get; set; }
        public decimal WeightBag { get; set; }
        public int SecStatus { get; set; }

        public DateTime? SecCreate { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string TraceabilityID { get; set; }
        public Decimal WeightNet { get; set; }

        private int? UsrUpdateID { get; set; }
        public virtual FrzAssemblyBigBox frzAssemblyBigBox { get; set; }
    }
}
