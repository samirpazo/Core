using SunExpert.Sale.Domain.Customize;
using SunExpert.Sale.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Sale.Repository
{
    //internal class SleSalesOrdersRepository
    public partial class SaleRepository
    {
        public List<SleSalesOrdersCE> SleSalesOrders_L(SleSalesOrdersFilter obj)
        {
            return _DbContext.SleSalesOrders_L(obj);
        }
    }
}
