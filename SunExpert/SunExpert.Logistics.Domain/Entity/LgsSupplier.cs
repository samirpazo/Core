using System;

namespace SunExpert.Logistics.Domain.Entity
{
    public class LgsSupplier
    {
        public int SupID { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string SupName { get; set; }
        public string SupCode { get; set; }



        public byte? SupStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        //     public virtual List<LgsQuote> Quotes { get; set; }
    }
}
