using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Domain.Entity
{
    public class TltCheckListDetail
    {
        public int CldID { get; set; }
        public int CktID { get; set; }
        public string CldName { get; set; }
        public byte CldLevel { get; set; }
        public byte CldStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
