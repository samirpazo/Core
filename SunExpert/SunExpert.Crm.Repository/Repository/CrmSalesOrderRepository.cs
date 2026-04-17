using SunExpert.Crm.Domain.Customize;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;

namespace SunExpert.Crm.Repository
{
    public partial class CrmRepository
    {
        public DataTableAdapter CrmSalesOrder_P(DataTableRequest obj)
        {
            return _DbContext.CrmSalesOrder_P(obj);
        }

        public List<CrmSalesOrderCE> CrmSalesOrder_getTracking(CrmSalesOrderCE obj)
        {
            return _DbContext.CrmSalesOrder_getTracking(obj);
        }
    }
}
