using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain
{
    public class TicEquipmentMaintenanceGroupDetailCE
    {

        public int TemID { get; set; }
        public DateTime MaintenanceDate { get; set; }
        public byte? TypeMaintenance { get; set; }
        public int NtpID { get; set; }
        public string NamePerson { get; set; }
        public byte? TypeEquipmentMaintenance { get; set; }
        public byte? StatusMaintenanceGeneral { get; set; }
        public byte? SecStatus { get; set; }

        public List<DetalleMantenimiento> DetalleMantenimiento { get; set; } = new List<DetalleMantenimiento>();


    }



    public class DetalleMantenimiento
    {
        public int EmdID { get; set; }
        public int CgeID { get; set; }
        public string CgeSerie { get; set; }
        public byte? StatusMaintenance { get; set; }
        public Boolean? HasReportCreated { get; set; }
        public DateTime? DateStart { get; set; }
        public Boolean? ReleasedByManager { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public DateTime? DateEnd { get; set; }
        public byte? SecStatus { get; set; }
        public string StatusMaintenanceName { get; set; }
        

    }
}
