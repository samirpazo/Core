using System;
using System.Collections.Generic;

namespace SunExpert.Logistics.Domain.Entity
{
    public class LgsQuoteGroup
    {
        public int GrqID { get; set; }
        public string GrqObservation { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public virtual List<LgsQuote> Quotes { get; set; }
    }
}
