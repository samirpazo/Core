using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnDangerSSTDetailCE
    {
        public int DsdID { get; set; }
        public int DgsID { get; set; }
        public byte DsdDanger { get; set; }
        public string DsdDescription { get; set; }
        public string DsdDamage { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string DsdDangerName { get; set; }
    }
}
