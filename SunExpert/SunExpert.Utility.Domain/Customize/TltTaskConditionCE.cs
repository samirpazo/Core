using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Domain.Customize
{
    public class TltTaskConditionCE
    {
        public int? TkcID { get; set; }
        public int? TskID { get; set; }
        public string TkcName { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? TkcStatus { get; set; }
        public string TkcIDT { get; set; }
        public string TkcIDF { get; set; }
    }
}
