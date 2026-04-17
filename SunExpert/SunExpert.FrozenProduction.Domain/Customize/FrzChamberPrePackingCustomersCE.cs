using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzChamberPrePackingCustomersCE
    {
        public int PpcID { get; set; }
        public int? CppID { get; set; }
        public int? CumID { get; set; }
        public byte? PpcStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public virtual FrzChamberPrePackingCE PrePacking { get; set; }
    }
}
