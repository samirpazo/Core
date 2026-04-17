using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasWarehouseEntranceDetailCE
    {
        public int WedID { get; set; }
        public int WreID { get; set; }
        public string ArtID { get; set; }
        public int WedCount { get; set; }
        public string ArticleName { get; set; }
        public string WedObservation { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
