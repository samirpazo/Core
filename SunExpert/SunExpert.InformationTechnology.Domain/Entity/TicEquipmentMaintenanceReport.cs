using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicEquipmentMaintenanceReport
    {
        [Key]
        public int? RptID { get; set; }
        public int EmdID { get; set; }
        public string ProcessorManufacturer { get; set; }
        public string ProcessorType { get; set; }
        public string ProcessorGeneration { get; set; }
        public string ProcessorSpeed { get; set; }
        public string ProcessorObservation { get; set; }

        public string RAMNote { get; set; }
        public string StorageNote { get; set; }

        public string Recommendations { get; set; }

        public string ReportedFailure { get; set; }
        public byte? FailureType { get; set; }
        public DateTime? ReportDate { get; set; }
        public TimeSpan? ReportTime { get; set; }
        public string ReportedBy { get; set; }

        public string ReportedBySignature { get; set; } = string.Empty;
        public string InfrastructureAnalystSignature { get; set; } = string.Empty;
        public string ITCoordinatorSignature { get; set; } = string.Empty;

        public string ProblemFound { get; set; }
        public byte? ProblemCategory { get; set; }
        public string ActionsTaken { get; set; }
        public string FinalObservations { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        public virtual List<TicEquipmentMaintenanceReportRAM> TicEquipmentMaintenanceReportRAMs { get; set; }
        public virtual List<TicEquipmentMaintenanceReportStorage> TicEquipmentMaintenanceReportStorages { get; set; }
    }
}
