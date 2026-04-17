using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Domain.Entity
{
    public class TltTaskProyectTarget
    {
        public int? TpoID { get; set; }
        public int? TkpID { get; set; }
        public string TargetName { get; set; }
        public string TargetCode { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
