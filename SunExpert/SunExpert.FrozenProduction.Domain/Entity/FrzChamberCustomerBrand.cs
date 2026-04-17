using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzChamberCustomerBrand
    {
        public int CcbID { get; set; }
        public string CumID { get; set; }
        public byte CcbState { get; set; }


        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public virtual List<FrzChamberCustomerBrandDetail> FrzChamberCustomerBrandDetail { get; set; }
    }
}
