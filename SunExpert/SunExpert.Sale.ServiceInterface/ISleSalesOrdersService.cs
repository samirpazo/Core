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
    //internal interface ISleSalesOrdersService
    public partial interface ISaleService
    {
        SleSalesOrders SleSalesOrders_S(SleSalesOrders obj);
        List<SleSalesOrdersCE> SleSalesOrders_L(SleSalesOrdersFilter obj);
    }
}
