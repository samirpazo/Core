using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Crm.Domain.Customize
{
    public class CrmSalesOrderCE
    {
        public int DocEntry { get; set; }
        public int DocNum { get; set; }
        public string CardCode { get; set; }
        public string CardName { get; set; }
        public DateTime DocDate { get; set; }
        public decimal DocTotal { get; set; }
        public string DocStatus { get; set; }
        public string Comments { get; set; }
        public int SlpCode { get; set; }
    }
}
