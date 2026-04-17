using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicEquipmentAssignamentNewDetail
    {
        public int EadID { get; set; }
        public int? EanID { get; set; }
        public int? CgeID { get; set; }
        public byte? EadStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public virtual TicEquipmentAssignamentNew TicEquipmentAssignamentNew { get; set; }
    }
}
