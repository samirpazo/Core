using System;

namespace SunExpert.Logistics.Domain.Entity
{
    public class LgsQuoteDetail
    {
        public int QudID { get; set; }
        public int QuoID { get; set; }
        public byte QudStatus { get; set; }
        public int DerID { get; set; }
        public byte SecStatus { get; set; }
        public string DerDescription { get; set; }
        public decimal DerQuantity { get; set; }
        public string UnitMeasurement { get; set; }
        public string ArtCode { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public virtual LgsQuote Quote { get; set; }
    }
}
