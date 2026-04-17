using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnRemoteTasks
    {
        public int RtkID { get; set; }
        public int RtwID { get; set; }
        public string RtkName { get; set; }
        public byte RtkStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
