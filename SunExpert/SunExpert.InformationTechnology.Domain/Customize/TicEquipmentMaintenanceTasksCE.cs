using System;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicEquipmentMaintenanceTasksCE
    {
        public int EmdID { get; set; }
        public int CgeID { get; set; }
        public DateTime MaintenanceDate { get; set; }
        public byte StatusMaintenance { get; set; }
        public string StatusMaintenanceName { get; set; }
        public string CgeTypeEquipmentName { get; set; }
        public string CgeSerie { get; set; }
        public Boolean? HasReportCreated { get; set; }
        public DateTime? DateStart { get; set; }
        public Boolean? ReleasedByManager { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public DateTime? DateEnd { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? MaintenanceDateStart { get; set; }
        public DateTime? MaintenanceDateEnd { get; set; }

    }
}