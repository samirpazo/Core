using SunExpert.ExternalTrade.Domain.Customize;
using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.ExternalTrade.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.ExternalTrade.Service
{
    public partial class ExternalTradeService
    {
        public ExtCustomerContactEmail ExtCustomerContactEmail_S(ExtCustomerContactEmail obj)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CceID != 0)
                    {
                        uow.ExternalTradeRepository.Attach<ExtCustomerContactEmail>(obj);
                    }
                    else
                    {
                        uow.ExternalTradeRepository.Add<ExtCustomerContactEmail>(obj);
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

        public List<ExtCustomerContactEmailCE> ExtCustomerContactEmail_L(int CctID)
        {
            List<ExtCustomerContactEmailCE> list;

            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.ExternalTradeRepository.ExtCustomerContactEmail_L(CctID);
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
