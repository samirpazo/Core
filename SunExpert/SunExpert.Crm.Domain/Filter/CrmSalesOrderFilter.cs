using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Crm.Domain.Filter
{
    public class CrmSalesOrderFilter
    {
        public string DocStatus { get; set; }
        public DateTime? DocDateBegin { get; set; }
        public DateTime? DocDateEnd { get; set; }
        public string CardCode { get; set; }
    }
}
