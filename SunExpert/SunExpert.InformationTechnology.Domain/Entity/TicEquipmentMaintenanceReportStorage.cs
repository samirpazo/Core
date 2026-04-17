using System;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicEquipmentMaintenanceReportStorage
    {
        [Key]
        public int? RstID { get; set; }
        public int RptID { get; set; }

        public string StorageType { get; set; }
        public string InstalledCapacity { get; set; }
        public string UsedCapacity { get; set; }
        public string UsagePercentage { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        public virtual TicEquipmentMaintenanceReport TicEquipmentMaintenanceReport { get; set; }
    }
}
