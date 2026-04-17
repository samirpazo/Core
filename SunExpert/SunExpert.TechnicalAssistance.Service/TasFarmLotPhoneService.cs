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
        public DataTableAdapter TasFarmLotPhone_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasFarmLotPhone_P(dr);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
            return list;
        }


        public TasFarmLotPhone TasFarmLotPhone_Save(TasFarmLotPhone obj)
        {
            TasFarmLotPhone flt = new TasFarmLotPhone();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.FlpID != 0)
                        uow.TechnicalAssistanceRepository.Attach<TasFarmLotPhone>(obj);
                    else
                        uow.TechnicalAssistanceRepository.Add<TasFarmLotPhone>(obj);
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
