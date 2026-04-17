using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.SupplyChain.Domain.Filter
{
    public class SpcTrafficViolationFilter
    {
        public string Search { get; set; }
        public int? VehID { get; set; }
        public int? SpcID { get; set; }
        public int? ViolationLevel { get; set; }
        public int? State { get; set; }
        public int? ViolationType { get; set; }
        public DateTime? ViolationDate { get; set; }
        public DateTime? ViolationHasta { get; set; }
        
    }
}
