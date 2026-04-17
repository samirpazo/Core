using System;
using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzChamberCustomerBrandCE
    {
        public int CcbID { get; set; }
        public int CumID { get; set; }
        public string CumNombre { get; set; }
        public byte CcbState { get; set; }

        public int NumberBrans { get; set; }


        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }

        public virtual List<FrzChamberCustomerBrand> FrzChamberCustomerBrandDetail { get; set; }
        public string CbdBrans { get; set; }
        public int CbdID { get; set; }
    }
}
