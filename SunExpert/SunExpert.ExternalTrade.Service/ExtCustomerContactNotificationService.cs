using System;
using System.Collections.Generic;
using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.ExternalTrade.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.ExternalTrade.Service
{
    public partial class ExternalTradeService
    {
        public ExtCustomerContactNotification ExtCustomerContactNotification_S(ExtCustomerContactNotification obj)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CcnID != 0)
                    {
                        uow.ExternalTradeRepository.Attach<ExtCustomerContactNotification>(obj);
                    }
                    else
                    {
                        uow.ExternalTradeRepository.Add<ExtCustomerContactNotification>(obj);
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

            return obj;
        }

        public List<ExtCustomerContactNotificationCE> ExtCustomerContactNotification_L(int CctID)
        {
            List<ExtCustomerContactNotificationCE> list;

            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.ExternalTradeRepository.ExtCustomerContactNotification_L(CctID);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

            return list;

        }

    }
}
