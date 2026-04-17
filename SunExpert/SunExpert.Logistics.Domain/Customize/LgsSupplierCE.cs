using System;

namespace SunExpert.Logistics.Domain.Customize
{
    public class LgsSupplierCE
    {
        public int SupID { get; set; }
        public string SupCardName { get; set; }
        public string SupCode { get; set; }
        public string SupContactTelephone { get; set; }
        public string SupContactDocumentNumber { get; set; }
        public string SupContactName { get; set; }
        public string SupDocumentNumber { get; set; }
        public byte? SupStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
    }
}
