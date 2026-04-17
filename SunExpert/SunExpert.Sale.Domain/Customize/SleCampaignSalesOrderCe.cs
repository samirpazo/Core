using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Sale.Domain.Customize
{
    public class SleCampaignSalesOrderCE
    {
        public int CsoID { get; set; }
        public int CmaID { get; set; }
        public string CardCode { get; set; }
        public int CsoContinent { get; set; }
        public int CsoPriority { get; set; }
        public string CsoPriorityName { get; set; }
        public string CsoContinentName { get; set; }
        public int CsoOrder { get; set; }
        public string CsoColor { get; set; }
        public string CmaName { get; set; }
        public string CardName { get; set; }
        public int CountPending { get; set; }
        public int CountCompleted { get; set; }

        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
