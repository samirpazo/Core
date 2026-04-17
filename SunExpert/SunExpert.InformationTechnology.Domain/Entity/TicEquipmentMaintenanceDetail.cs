using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicEquipmentMaintenanceDetail
    {
        [Key]
        public int EmdID { get; set; }
        public int TemID { get; set; }
        public int CgeID { get; set; }
        public byte StatusMaintenance { get; set; }
        public bool HasReportCreated { get; set; }
        public DateTime? DateStart { get; set; }
        public DateTime? DateEnd { get; set; }
        public bool ReleasedByManager { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public virtual TicEquipmentMaintenance TicEquipmentMaintenance { get; set; }
    }
}
