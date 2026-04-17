using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.ExternalTrade.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;

namespace SunExpert.ExternalTrade.Service
{
    public partial class ExternalTradeService
    {
        public ExtCustomerContact ExtCustomerContact_S(ExtCustomerContact obj)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CctID != 0)
                    {
                        uow.ExternalTradeRepository.Attach<ExtCustomerContact>(obj);
                    }
                    else
                    {
                        uow.ExternalTradeRepository.Add<ExtCustomerContact>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

            return obj;
        }


        public DataTableAdapter ExtCustomerContact_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.ExternalTradeRepository.ExtCustomerContact_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return list;
        }


    }
}
