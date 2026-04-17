using System;
using System.Collections.Generic;
using SunExpert.Logistics.Domain.Entity;

namespace SunExpert.Logistics.Domain.Customize
{
    public class LgsQuoteCE
    {
        public int? QuoID { get; set; }
        public int? GrqID { get; set; }
        public string QuoDocumentNumber { get; set; }
        public string QuoDate { get; set; }
        public string SupCode { get; set; }
        public string SupName { get; set; }
        public string QuoContactName { get; set; }
        public string QuoContactTelephone { get; set; }
        public string QuoContactEmail { get; set; }
        public byte? QuoStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        //FILTER
        public virtual List<LgsQuoteDetailCE> details { get; set; }
        public virtual LgsSupplier Supplier { get; set; }
        public virtual LgsQuoteGroup QuoteGroup { get; set; }
        public DateTime? QuoBeginDate { get; set; }
        public DateTime? QuoEndDate { get; set; }
    }
}
