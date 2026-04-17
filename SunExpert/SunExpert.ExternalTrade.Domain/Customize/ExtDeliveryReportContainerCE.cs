using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.ExternalTrade.Domain.Customize
{
    public class ExtDeliveryReportContainerCE
    {
        public List<ExtContainerHeaderCE> Containers { get; set; }
        public List<ExtContainerDetailCE> Detail { get; set; }
        public List<ExtContainerTotalCE> TotalByContainer { get; set; }
        public int GrandTotal { get; set; }
    }
}
