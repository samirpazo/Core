using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain
{
    public class TicEquipmentMaintenanceDetailReportCE
    {
        public int RptID { get; set; }
        public int EmdID { get; set; }
        public string ProcessorManufacturer { get; set; }
        public string ProcessorType { get; set; }
        public string ProcessorGeneration { get; set; }
        public string ProcessorSpeed { get; set; }
        public string ProcessorObservation { get; set; }
        public string RAMNote   { get; set; }
        public string StorageNote { get; set; }
        public string Recommendations { get; set; }
        public string ReportedFailure { get; set; }
        public byte? FailureType { get; set; }
        public DateTime? ReportDate { get; set; }
        public TimeSpan? ReportTime { get; set; }
        public string ReportedBy { get; set; }
        public string ReportedBySignature { get; set; }
        public string InfrastructureAnalystSignature { get; set; }
        public string ITCoordinatorSignature { get; set; }
        public string ProblemFound { get; set; }
        public byte? ProblemCategory { get; set; }
        public string ActionsTaken { get; set; }
        public string FinalObservations { get; set; }
        public string CgeID { get; set; }
        public string NtpFullName { get; set; }
        public string AreName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string CgeTypeEquipmentName { get; set; }
        public string CgeModelName { get; set; }
        public string CgeBrandName { get; set; }
        public string CgeSerie { get; set; }
        public DateTime? EanDateFrom { get; set; }
        public byte? SecStatus { get; set; }

        public List<ReporteRAM> ReporteRAM { get; set; } = new List<ReporteRAM>();
        public List<ReporteStorage> ReporteStorage { get; set; } = new List<ReporteStorage>();


    }
    public class ReporteRAM
    {
        public int RamID { get; set; }
        public int RptID { get; set; }
        public string SoftwareName { get; set; }
        public string MinimumRequirement { get; set; }
        public string RecommendedRequirement { get; set; }
        public string InstalledCapacity { get; set; }
        public string Gap { get; set; }
        public byte? SecStatus { get; set; }


    }

    public class ReporteStorage
    {
        public int RstID { get; set; }
        public int RptID { get; set; }
        public string StorageType { get; set; }
        public string InstalledCapacity { get; set; }
        public string UsedCapacity { get; set; }
        public string UsagePercentage { get; set; }
        public byte? SecStatus { get; set; }


    }



}
