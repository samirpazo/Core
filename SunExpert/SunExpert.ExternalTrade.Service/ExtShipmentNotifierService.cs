using SunExpert.ExternalTrade.Domain.Entity;
using SunExpert.ExternalTrade.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;

namespace SunExpert.ExternalTrade.Service
{
    public partial class ExternalTradeService
    {
        public ExtShipmentNotifier ExtShipmentNotifier_Save(ExtShipmentNotifier obj)
        {
            using (IExternalTradeUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.EspID != 0)
                    {
                        uow.ExternalTradeRepository.Attach<ExtShipmentNotifier>(obj);
                    }
                    else
                    {
                        uow.ExternalTradeRepository.Add<ExtShipmentNotifier>(obj);
                    }

                    uow.SaveChangesTransaction();

                    return obj;

                }
                catch (Exception ex)
                {
                    LogHelper.Log(Logger.LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
