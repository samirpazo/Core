using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicEquipmentMaintenanceGroup
    {
        [Key]
        public int EmgID { get; set; }
        public DateTime MaintenanceDateStart { get; set; }
        public DateTime MaintenanceDateEnd { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string Description { get; set; }
        public virtual List<TicEquipmentMaintenance> TicEquipmentMaintenances { get; set; }
    }
}
