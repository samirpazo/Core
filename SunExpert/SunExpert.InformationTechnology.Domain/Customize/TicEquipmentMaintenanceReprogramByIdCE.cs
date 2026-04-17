using System;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicEquipmentMaintenanceReprogramByIdCE
    {
        public int MdrID { get; set; }
        public int EmdID { get; set; }
        public byte StatusReprogram { get; set; }
        public string NameStatusReprogram { get; set; }

        public DateTime SolicitedDate { get; set; }
        public int SolicitedByUserID { get; set; }
        public string SolicitedByUserName { get; set; }

        public DateTime? ApprovedDate { get; set; }
        public int? ApprovedByUserID { get; set; }
        public string ApprovedByUserName { get; set; }

        public byte ReasonReprogramType { get; set; }
        public string NameReasonReprogramType { get; set; }
        public string ReasonReprogramDetail { get; set; }
        public DateTime? PreviousScheduledDate { get; set; }
        public DateTime? ReprogrammedDate { get; set; }

        public bool IsCurrent { get; set; }
        public string ReasonRejection { get; set; } = string.Empty;
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        public int TemID { get; set; }
        public int CgeID { get; set; }
        public byte StatusMaintenance { get; set; }
        public string NameStatusMaintenance { get; set; }
        public bool? HasReportCreated { get; set; }
        public DateTime? DateStart { get; set; }
        public DateTime? DateEnd { get; set; }
        public bool ReleasedByManager { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public DateTime? MaintenanceDate { get; set; }
        public byte? TypeMaintenance { get; set; }
        public byte? TypeEquipmentMaintenance { get; set; }
        public byte? StatusMaintenanceGeneral { get; set; }

        public byte? CgeTypeEquipment { get; set; }
        public byte? CgeTypeAssigns { get; set; }
        public int CgeBrand { get; set; }
        public int CgeModel { get; set; }
        public string CgeSerie { get; set; }
        public byte CgeAssigns { get; set; }
        public DateTime? CgeDate { get; set; }
        public byte? CgeStatus { get; set; }
        public int? CgeIDAnt { get; set; }
        public int? CgeTypeTenure { get; set; }
        public string CgeHostname { get; set; }
        public string CgeAnydesk { get; set; }
    }
}