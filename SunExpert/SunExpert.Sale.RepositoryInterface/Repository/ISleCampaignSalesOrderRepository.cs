using SunExpert.Sale.Domain.Customize;
using SunExpert.Sale.Domain.Filter;
using System.Collections.Generic;

namespace SunExpert.Sale.RepositoryInterface.Repository
{
    //internal interface ISleCampaignSalesOrderRepository
    public partial interface ISaleRepository
    {
        List<SleCampaignSalesOrderCE> SleCampaignSalesOrder_L(SleCampaignSalesOrderFilter obj);
    }
}
