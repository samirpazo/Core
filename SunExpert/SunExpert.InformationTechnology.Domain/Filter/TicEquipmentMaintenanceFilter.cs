using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Filter
{
    public class TicEquipmentMaintenanceFilter
    {
        public DateTime? DateStart { get; set; }
        public DateTime? DateEnd { get; set; }
        public byte? StatusMaintenanceGeneral { get; set; }
    }
}
