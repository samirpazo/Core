using SunExpert.Sale.Domain.Customize;
using SunExpert.Sale.Domain.Entity;
using SunExpert.Sale.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Sale.ServiceInterface
{
    //internal interface ISleCampaignSalesOrderService
    public partial interface ISaleService
    {
        SleCampaignSalesOrder SleCampaignSalesOrder_S(SleCampaignSalesOrder obj);
        List<SleCampaignSalesOrderCE> SleCampaignSalesOrder_L(SleCampaignSalesOrderFilter obj);
    }
}
