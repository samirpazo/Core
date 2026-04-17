using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.ExternalTrade.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;

namespace SunExpert.ExternalTrade.Service
{
    public partial class ExternalTradeService
    {

        public DataTableAdapter ExtTransport_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.ExternalTradeRepository.ExtTransport_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return list;
        }


        public ExtTransport ExtTransport_S(ExtTransport obj)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TrpID != 0)
                    {
                        uow.ExternalTradeRepository.Attach<ExtTransport>(obj);
                    }
                    else
                    {
                        uow.ExternalTradeRepository.Add<ExtTransport>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return obj;
        }

    }
}
