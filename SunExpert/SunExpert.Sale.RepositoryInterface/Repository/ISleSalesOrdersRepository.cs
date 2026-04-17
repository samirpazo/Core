using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Customize;
using SunExpert.Sale.Domain.Entity;
using SunExpert.Sale.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Sale.RepositoryInterface.Repository
{
    //internal interface ISleSalesOrdersRepository
    public partial interface ISaleRepository
    {
        List<SleSalesOrdersCE> SleSalesOrders_L(SleSalesOrdersFilter obj);
    }
}
