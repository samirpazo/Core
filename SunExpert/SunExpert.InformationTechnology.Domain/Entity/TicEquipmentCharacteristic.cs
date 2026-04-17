using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicEquipmentCharacteristic
    {
        public int EctID { get; set; }
        public int CgeID { get; set; }
        public int EctCharacteristics { get; set; }
        public string EctValueCharacteristics { get; set; }
        public DateTime? EctDate { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
