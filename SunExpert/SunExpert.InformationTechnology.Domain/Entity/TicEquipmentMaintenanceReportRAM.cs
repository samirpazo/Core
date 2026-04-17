using System;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicEquipmentMaintenanceReportRAM
    {
        [Key]
        public int? RamID { get; set; }
        public int RptID { get; set; }
        public string SoftwareName { get; set; }
        public string MinimumRequirement { get; set; }
        public string RecommendedRequirement { get; set; }
        public string InstalledCapacity { get; set; }
        public string Gap { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        public virtual TicEquipmentMaintenanceReport TicEquipmentMaintenanceReport { get; set; }
    }
}
