using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnDangerSSTCE
    {
        public int DgsID { get; set; }
        public int AreID { get; set; }
        public int PstID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string AreName { get; set; }
        public string PstName { get; set; }

    }
}
