using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicEquipmentMaintenanceByIdCE
    {
        public int TemID { get; set; }
		public byte TypeMaintenance { get; set; }
		public string NameTypeMaintenance { get; set; }
		public int NtpID { get; set; }
		public string NameSupportNtpID { get; set; }
        public DateTime MaintenanceDate { get; set; }
		public int EmgID { get; set; }
		public DateTime MaintenanceDateStart { get; set; }
		public DateTime MaintenanceDateEnd { get; set; }
		public byte TypeEquipmentMaintenance { get; set; }
		public string NameTypeEquipmentMaintenance { get; set; }
		public byte StatusMaintenanceGeneral { get; set; }
		public string NameStatusMaintenanceGeneral { get; set; }
		public byte SecStatus { get; set; }
		public int UsrCreateID { get; set; }
		public DateTime SecCreate { get; set; }
		public int? UsrUpdateID { get; set; }
		public DateTime? SecUpdate { get; set; }
		public int EmdID { get; set; }
		public int CgeID { get; set; }
		public byte? CgeTypeEquipment { get; set; }
		public byte? CgeTypeAssigns { get; set; }
		public int? CgeBrand { get; set; }
		public int? CgeModel { get; set; }
		public string CgeSerie { get; set; } = String.Empty;
		public byte? CgeAssigns { get; set; }
		public DateTime? CgeDate { get; set; }
		public byte? CgeStatus { get; set; }
		public string NameCgeStatus { get; set; } = String.Empty;
        public int? CgeIDAnt { get; set; }
		public int? CgeTypeTenure { get; set; }
		public string CgeHostname { get; set; } = String.Empty;
        public string CgeAnydesk { get; set; } = String.Empty;
        public byte StatusMaintenanceByEquipment { get; set; }
		public string NameStatusMaintenanceByEquipment { get; set; }
        public bool HasReportCreated { get; set; }
		public bool ReleasedByManager { get; set; }
		public DateTime? ReleaseDate { get; set; }
    }
}
