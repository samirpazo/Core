using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzChamberCustomerBrandDetailCE
    {
        public int CbdID { get; set; }
        public int CcbID { get; set; }
        public int CumID { get; set; }
        public string CbdBrans { get; set; }

        public int NumberBrans { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
