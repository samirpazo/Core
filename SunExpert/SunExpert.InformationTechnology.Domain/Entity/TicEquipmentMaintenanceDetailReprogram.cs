using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicEquipmentMaintenanceDetailReprogram
    {
        [Key]
        public int MdrID { get; set; }
        public int EmdID { get; set; }
        public byte StatusReprogram { get; set; }
        public DateTime? SolicitedDate { get; set; }
        public int? SolicitedByUserID { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public int? ApprovedByUserID { get; set; }
        public byte? ReasonReprogramType { get; set; }
        public string ReasonReprogramDetail { get; set; }
        public DateTime? PreviousScheduledDate { get; set; }
        public DateTime? ReprogrammedDate { get; set; }
        public bool? IsCurrent { get; set; }
        public string ReasonRejection { get; set; } = string.Empty;
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string Operation {  get; set; }
    }
}
