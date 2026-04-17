using System;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasTruckTransportCost_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasTruckTransportCost_P(dt);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }



        public TasTruckTransportCost TasTruckTransportCost_Save(TasTruckTransportCost obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TtcID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasTruckTransportCost>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasTruckTransportCost>(obj);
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
    }
}
