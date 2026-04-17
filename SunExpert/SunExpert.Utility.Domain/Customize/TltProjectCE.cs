using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Domain.Customize
{
    public class TltProjectCE
    {
        public int PrjID { get; set; }
        public string PrjName { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte IsAdmin { get; set; }
        public int UsrID { get; set; }
    }
}
