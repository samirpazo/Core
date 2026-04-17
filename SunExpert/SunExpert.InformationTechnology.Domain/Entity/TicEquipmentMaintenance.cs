using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicEquipmentMaintenance
    {
        [Key]
        public int TemID { get; set; }
        public byte TypeMaintenance { get; set; }
        public int NtpID { get; set; }
        public int EmgID { get; set; }
        public DateTime MaintenanceDate { get; set; }
        public string TypeEquipmentMaintenance { get; set; }
        public int StatusMaintenanceGeneral { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public virtual TicEquipmentMaintenanceGroup TicEquipmentMaintenanceGroup { get; set; }
        public virtual List<TicEquipmentMaintenanceDetail> TicEquipmentMaintenanceDetails { get; set; }

    }
}
