using SunExpert.Framework.Sql;
using SunExpert.Sale.Domain.Customize;
using SunExpert.Sale.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Sale.Repository
{
    //internal class SleCampaignSalesOrderContext
    public partial class SaleContext
    {
        public List<SleCampaignSalesOrderCE> SleCampaignSalesOrder_L(SleCampaignSalesOrderFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "SleCampaignSalesOrder_L"
                    , SqlHelper.SqlParameter("CmaID", obj.CmaID)
                    , SqlHelper.SqlParameter("CsoContinent", obj.CsoContinent)
                );

            List<SleCampaignSalesOrderCE> list = ObjContext.Translate<SleCampaignSalesOrderCE>(reader).ToList();

            return list;
        }
    }
}
