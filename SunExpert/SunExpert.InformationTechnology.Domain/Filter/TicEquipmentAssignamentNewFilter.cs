using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Filter
{
    public class TicEquipmentAssignamentNewFilter
    {
        public DateTime? EanDateFrom { get; set; }
        public DateTime? EanDateUntil { get; set; }
        public int? AreID { get; set; }
        public int? CgeTypeAssigns { get; set; }
        public int? EanZone { get; set; }
        public int? EanStatus { get; set; }
        public string Search { get; set; }
    }
}