using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain
{
    public class HmnHoursWorkedFilter
    {
        public DateTime InitDate { get; set; }
        public DateTime EndDate { get; set; }
        public int? WkrID { get; set; }
        public int? CmpID { get; set; }
        public byte? TypePayroll { get; set; }
        public int? AreID { get; set; }
        public byte? TypeTurn { get; set; }
        public byte? TypeReport { get; set; }
        public int? CrdID { get; set; }
        public string InitTime { get; set; }
        public string EndTime { get; set; }
        public string MrkIncidence { get; set; }
        public int? QtyHours { get; set; }
        public string AreIDs { get; set; }
        public string TypePayrolls { get; set; }
        public byte Compensation { get; set; }
        public byte Validate { get; set; }
        public bool SearchInconsistence { get; set; } = false;
    }
}
