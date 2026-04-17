using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.ExternalTrade.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;

namespace SunExpert.ExternalTrade.Service
{
    public partial class ExternalTradeService
    {

        public DataTableAdapter ExtTypeTransportLine_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.ExternalTradeRepository.ExtTypeTransportLine_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }

            return list;
        }


        public ExtTypeTransportLine ExtTypeTransportLine_S(ExtTypeTransportLine obj)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TtlID != 0)
                    {
                        uow.ExternalTradeRepository.Attach<ExtTypeTransportLine>(obj);
                    }
                    else
                    {
                        uow.ExternalTradeRepository.Add<ExtTypeTransportLine>(obj);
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

    }
}
