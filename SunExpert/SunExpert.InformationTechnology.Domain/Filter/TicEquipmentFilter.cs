using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Filter
{
    public class TicEquipmentFilter
    {
        public DateTime? CgeDateFrom { get; set; }
        public DateTime? CgeDateUntil { get; set; }
        public int? CgeTypeAssigns { get; set; }
        public int? AreID { get; set; }
        public int? EanZone { get; set; }
        public int? CgeStatus { get; set; }
        public int? CgeTypeTenure { get; set; }
        public int? CgeTypeEquipment { get; set; }
        public int? CgeID { get; set; }
    }
}