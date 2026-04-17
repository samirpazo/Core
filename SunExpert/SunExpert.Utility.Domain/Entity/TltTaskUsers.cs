using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Domain.Entity
{
    public class TltTaskUsers
    {
        public int TtuID { get; set; }
        public int TskID { get; set; }
        public int? PrsID { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
