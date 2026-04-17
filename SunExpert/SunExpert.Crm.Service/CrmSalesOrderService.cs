using SunExpert.Crm.Domain.Customize;
using SunExpert.Crm.Domain.Filter;
using SunExpert.Crm.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Crm.Service
{
    public partial class CrmService
    {
        public DataTableAdapter CrmSalesOrder_P(DataTableRequest obj)
        {
            using (ICrmUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.CrmRepository.CrmSalesOrder_P(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public List<CrmSalesOrderCE> CrmSalesOrder_getTracking(CrmSalesOrderCE obj)
        {
            using (ICrmUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.CrmRepository.CrmSalesOrder_getTracking(obj);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}
