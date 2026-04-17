using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Filter;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasFarmLotPlants_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasFarmLotPlants_P(dr);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
            return list;
        }


        public TasFarmLotPlants TasFarmLotPlants_Save(TasFarmLotPlants obj)
        {
            TasFarmLotPlants flt = new TasFarmLotPlants();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.FlpID != 0)
                        uow.TechnicalAssistanceRepository.Attach<TasFarmLotPlants>(obj);
                    else
                        uow.TechnicalAssistanceRepository.Add<TasFarmLotPlants>(obj);
                    uow.SaveChangesTransaction();

                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return flt;
            }
        }
    }
}
