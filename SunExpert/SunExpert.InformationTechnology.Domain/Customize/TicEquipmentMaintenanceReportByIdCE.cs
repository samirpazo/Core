using System;
using System.Collections.Generic;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicEquipmentMaintenanceReportByIdCE
    {
        public int RptID { get; set; }
        public int EmdID { get; set; }

        public string Management { get; set; }
        public string AreaName { get; set; }
        public string UserName { get; set; }
        public string JobTitle { get; set; }

        public DateTime? ServiceDate { get; set; }
        public string EquipmentClass { get; set; }
        public string Modality { get; set; }
        public string Brand { get; set; }
        public string ModelEquipment { get; set; }
        public string SerialNumber { get; set; }
        public DateTime? AcquisitionDate { get; set; }
        public string ProcessorManufacturer { get; set; }
        public string ProcessorType { get; set; }
        public string ProcessorGeneration { get; set; }
        public string ProcessorSpeed { get; set; }
        public string ProcessorObservation { get; set; }
        public string RAMNote { get; set; }
        public string StorageNote { get; set; }
        public string Recommendations { get; set; }
        public string ReportedFailure { get; set; }
        public string FailureType { get; set; }
        public DateTime? ReportDate { get; set; }
        public TimeSpan? ReportTime { get; set; }
        public string ReportedBy { get; set; }

        public string InfrastructureAnalystName { get; set; } = string.Empty;
        public string ITCoordinatorName { get; set; } = string.Empty;

        public string ReportedBySignature { get; set; } = string.Empty;
        public string InfrastructureAnalystSignature { get; set; } = string.Empty;
        public string ITCoordinatorSignature { get; set; } = string.Empty;

        public string ProblemFound { get; set; }
        public string ProblemCategory { get; set; }
        public string ActionsTaken { get; set; }
        public string FinalObservations { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public DateTime? DateStart { get; set; }
        public DateTime? DateEnd { get; set; }

        public int? CgeID { get; set; }
        public int? AssignamentID { get; set; }
        public byte? AssignamentStatus { get; set; }
        public DateTime? AssignamentDateFrom { get; set; }
        public string AssignedUserName { get; set; }
        public string AssignedDNI { get; set; }
        public string AssignedArea { get; set; }
        public string AssignedJobTitle { get; set; }
        public string AssignedManagement { get; set; }

        public List<TicEquipmentMaintenanceReportRAMByIdCE> TicEquipmentMaintenanceReportRAMs { get; set; } = new List<TicEquipmentMaintenanceReportRAMByIdCE>();
        public List<TicEquipmentMaintenanceReportStorageByIdCE> TicEquipmentMaintenanceReportStorages { get; set; } = new List<TicEquipmentMaintenanceReportStorageByIdCE>();
    }

    public class TicEquipmentMaintenanceReportRAMByIdCE
    {
        public int RamID { get; set; }
        public int RptID { get; set; }
        public string SoftwareName { get; set; }
        public string MinimumRequirement { get; set; }
        public string RecommendedRequirement { get; set; }
        public string InstalledCapacity { get; set; }
        public string Gap { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }

    public class TicEquipmentMaintenanceReportStorageByIdCE
    {
        public int RstID { get; set; }
        public int RptID { get; set; }
        public string StorageType { get; set; }
        public string InstalledCapacity { get; set; }
        public string UsedCapacity { get; set; }
        public string UsagePercentage { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}