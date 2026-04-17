using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicEquipmentMaintenanceChangeStatus
    {
        public int EmdID { get; set; }
        public byte NewStatus { get; set; }
        public int UsrID { get; set; }
        
    }
}
