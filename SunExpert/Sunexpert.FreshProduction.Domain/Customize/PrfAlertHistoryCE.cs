using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfAlertHistoryCE
    {
        public int AlhID { get; set; }
        public string AlhMessage { get; set; }
        public int FltID { get; set; }
        public int? SprID { get; set; }
        public DateTime? AlhDateCreate { get; set; }
        public byte? AlhStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
