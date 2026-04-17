using System;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasAgriculturalFarmResponsibleCollecting_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasAgriculturalFarmResponsibleCollecting_P(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
        public TasAgriculturalFarmResponsibleCollecting TasAgriculturalFarmResponsibleCollecting_Save(TasAgriculturalFarmResponsibleCollecting obj)
        {
            TasAgriculturalFarmResponsibleCollecting agf = new TasAgriculturalFarmResponsibleCollecting();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.FrcID != 0)
                        uow.TechnicalAssistanceRepository.Attach(obj);
                    else uow.TechnicalAssistanceRepository.Add(obj);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
                return agf;
            }

        }
    }
}
