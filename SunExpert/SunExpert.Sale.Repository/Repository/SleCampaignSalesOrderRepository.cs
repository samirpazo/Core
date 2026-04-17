using SunExpert.Sale.Domain.Customize;
using SunExpert.Sale.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Sale.Repository
{
    //internal class SleCampaignSalesOrderRepository
    public partial class SaleRepository
    {
        public List<SleCampaignSalesOrderCE> SleCampaignSalesOrder_L(SleCampaignSalesOrderFilter obj)
        {
            return _DbContext.SleCampaignSalesOrder_L(obj);
        }
    }
}
