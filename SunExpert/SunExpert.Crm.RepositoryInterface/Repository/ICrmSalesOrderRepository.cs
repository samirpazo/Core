using SunExpert.Crm.Domain.Customize;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;

namespace SunExpert.Crm.RepositoryInterface.Repository
{
    public partial interface ICrmRepository
    {
        DataTableAdapter CrmSalesOrder_P(DataTableRequest obj);
        List<CrmSalesOrderCE> CrmSalesOrder_getTracking(CrmSalesOrderCE obj);
    }
}
