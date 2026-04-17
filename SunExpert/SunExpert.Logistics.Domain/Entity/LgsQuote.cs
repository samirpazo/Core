using System;
using System.Collections.Generic;

namespace SunExpert.Logistics.Domain.Entity
{
    public class LgsQuote
    {
        public int QuoID { get; set; }
        public string QuoDocumentNumber { get; set; }
        public int GrqID { get; set; }
        public string QuoContactEmail { get; set; }
        public string QuoContactTelephone { get; set; }
        public string QuoContactName { get; set; }
        public string SupCode { get; set; }

        public byte? QuoStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public virtual List<LgsQuoteDetail> details { get; set; }
        // public virtual LgsSupplier Supplier { get; set; }
        public virtual LgsQuoteGroup QuoteGroup { get; set; }
    }
}
