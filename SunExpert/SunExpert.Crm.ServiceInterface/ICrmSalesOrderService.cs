using SunExpert.Crm.Domain.Customize;
using SunExpert.Crm.Domain.Filter;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Crm.ServiceInterface
{
    public partial interface ICrmService
    {
        DataTableAdapter CrmSalesOrder_P(DataTableRequest obj);
        List<CrmSalesOrderCE> CrmSalesOrder_getTracking(CrmSalesOrderCE obj);
    }
}
