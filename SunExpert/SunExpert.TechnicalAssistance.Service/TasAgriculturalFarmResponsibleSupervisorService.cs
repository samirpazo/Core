using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.RepositoryInterface;
using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasAgriculturalFarmResponsibleSupervisor_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasAgriculturalFarmResponsibleSupervisor_P(dr);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
        public TasAgriculturalFarmResponsibleSupervisor TasAgriculturalFarmResponsibleSupervisor_Save(TasAgriculturalFarmResponsibleSupervisor obj)
        {
            TasAgriculturalFarmResponsibleSupervisor agf = new TasAgriculturalFarmResponsibleSupervisor();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.FrsID != 0)
                        uow.TechnicalAssistanceRepository.Attach<TasAgriculturalFarmResponsibleSupervisor>(obj);
                    else uow.TechnicalAssistanceRepository.Add<TasAgriculturalFarmResponsibleSupervisor>(obj);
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

        public List<TasAgriculturalFarmCE> TasSupervisor_ListWithFarms(int? zonId = null, byte? sizeType = null, byte? typePartner = null)
        {
            List<TasAgriculturalFarmCE> list = new List<TasAgriculturalFarmCE>();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasSupervisor_ListWithFarms(zonId, sizeType, typePartner);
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
