using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain
{
    public class TicEquipmentMaintenanceDetailReprograListCE
    {
        public int MdrID { get; set; }
        public int EmdID { get; set; }
        public byte? StatusReprogram { get; set; }
        public byte? ReasonReprogramType { get; set; }
        public string ReasonReprogramTypeName { get; set; }
        public string ReasonReprogramDetail { get; set; }
        public DateTime? PreviousScheduledDate { get; set; }
        public DateTime? ReprogrammedDate { get; set; }
        public byte? SecStatus { get; set; }
        public int? CgeID { get; set; }
        public string CgeSerie { get; set; }
        public string CgeModelName { get; set; }
        public string CgeBrandName { get; set; }
        public string CgeTypeTenureName { get; set; }


    }
}
