using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Logistics.Domain.Filter
{
    public class LgsQuotationFilter
    {
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? AreID { get; set; }
        public byte? QttStatus { get; set; }
        public string SupCode { get; set; }
        public int? UsrID { get; set; }
    }
}
