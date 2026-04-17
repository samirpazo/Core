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
    //internal class SleSalesOrdersContext
    public partial class SaleContext
    {
        public List<SleSalesOrdersCE> SleSalesOrders_L(SleSalesOrdersFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "SleSalesOrders_L"
                    , SqlHelper.SqlParameter("CsoID", obj.CsoID)
                );

            List<SleSalesOrdersCE> list = ObjContext.Translate<SleSalesOrdersCE>(reader).ToList();

            return list;
        }
    }
}
