using System;

namespace SunExpert.Logistics.Domain.Entity
{
    public class LgsItemsGroupArticle
    {
        public int IgaID { get; set; }
        public int? NtpID { get; set; }
        public int? GpArt { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
