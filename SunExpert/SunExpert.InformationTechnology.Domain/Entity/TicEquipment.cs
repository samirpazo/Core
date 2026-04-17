using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicEquipment
    {
        public int CgeID { get; set; }
        public byte? CgeTypeEquipment { get; set; }
        public byte? CgeTypeAssigns { get; set; }
        public int CgeBrand { get; set; }
        public int CgeModel { get; set; }
        public int? CgeTypeTenure { get; set; }
        public string CgeSerie { get; set; }
        public byte CgeAssigns { get; set; }
        public byte? CgeStatus { get; set; }
        public int? TdtID { get; set; }
        public int? CgeIDAnt { get; set; }
        public string CgeHostname { get; set; }
        public string CgeAnydesk { get; set; }
        public DateTime? CgeDate { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        //public TicEquipmentRental EquipmentRental { get; set; }
    }
}
