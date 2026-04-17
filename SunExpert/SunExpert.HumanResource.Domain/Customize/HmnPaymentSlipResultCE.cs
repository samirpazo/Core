using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnPaymentSlipResultCE
    {
        public DataTableAdapter DataTable { get; set; }
        public HmnPaymentSlipStatisticsCE Statistics { get; set; }
        public List<HmnPaymentSlipListCE> Filters { get; set; }
        public List<HmnPaymentSlipConsolidated> Consolidated { get; set; }
    }
}
