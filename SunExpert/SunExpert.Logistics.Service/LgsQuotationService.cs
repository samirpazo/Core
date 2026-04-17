using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Customize;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.RepositoryInterface.UoW;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Logistics.Service
{
    public partial class LogisticsService
    {
        public DataTableAdapter LgsQuotation_P(DataTableRequest dtr)
        {
            try
            {
                using (ILogisticsUoW uow = GetUoWInstance())
                {
                    var answer = uow.LogisticsRepository.LgsQuotation_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
        public LgsQuotation LgsQuotation_S(LgsQuotation obj)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.QttID != 0)
                    {
                        uow.LogisticsRepository.Attach<LgsQuotation>(obj);
                    }
                    else
                    {
                        uow.LogisticsRepository.Add<LgsQuotation>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }

                return obj;
            }
        }
        public LgsQuotationCE LgsQuotation_ByID(LgsQuotationCE dtr)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsQuotation_ByID(dtr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public string LgsQuotation_getEmailSupplier(string SupCode)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsQuotation_getEmailSupplier(SupCode);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public LgsUserSupplierCE LgsQuotation_getUser(string ruc)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsQuotation_getUser(ruc);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public LgsUserSupplierCE LgsQuotation_Invite(LgsUserSupplierCE usr)
        {
            using (ILogisticsUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.LogisticsRepository.LgsQuotation_Invite(usr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
