using System;
using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.ExternalTrade.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.ExternalTrade.Service
{
    public partial class ExternalTradeService
    {
        public DataTableAdapter ExtTransportLine_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.ExternalTradeRepository.ExtTransportLine_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw;
                }
            }

            return list;
        }


        public ExtTransportLine ExtTransportLine_S(ExtTransportLine obj)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TrlID != 0)
                    {
                        uow.ExternalTradeRepository.Attach<ExtTransportLine>(obj);
                    }
                    else
                    {
                        uow.ExternalTradeRepository.Add<ExtTransportLine>(obj);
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
