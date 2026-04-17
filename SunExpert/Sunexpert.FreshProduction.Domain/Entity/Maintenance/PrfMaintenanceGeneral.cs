using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfMaintenanceGeneral
    {
        public int PrmID { get; set; }
        public byte TypeDestiny { get; set; }
        public DateTime PrmDate { get; set; }
        public byte TypeMaintenance { get; set; }
        public byte TypeCrop { get; set; }
        public byte TypeCultive { get; set; }
        public int? VrtID { get; set; }
        public string PrmDescription { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
    }
}
