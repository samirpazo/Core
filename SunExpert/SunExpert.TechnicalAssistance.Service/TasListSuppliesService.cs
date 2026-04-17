using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasListSupplies_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasListSupplies_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public DataTableAdapter TasListSupplieDetail_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasListSupplieDetail_P(dt);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public void TasListSupplieDetail_Save(TasListSupplieDetail obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.DspID != 0)
                        uow.TechnicalAssistanceRepository.Attach<TasListSupplieDetail>(obj);
                    else uow.TechnicalAssistanceRepository.Add<TasListSupplieDetail>(obj);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        public TasListSupplies TasListSupplies_Save(TasListSupplies obj)
        {
            TasListSupplies agf = new TasListSupplies();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.LsID != 0)
                        uow.TechnicalAssistanceRepository.Attach<TasListSupplies>(obj);
                    else uow.TechnicalAssistanceRepository.Add<TasListSupplies>(obj);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return agf;
            }
        }

        public List<TasOriginSupplies> TasOriginSupplies_List(int DedId, string Search)
        {
            List<TasOriginSupplies> dta = new List<TasOriginSupplies>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                dta = ouw.TechnicalAssistanceRepository.TasOriginSupplies_List(DedId, Search);
            }
            return dta;
        }

        public List<TasListSuppliesCE> TasListSuplierSupervisor_search(int PlID, byte TypeCultive, string search)
        {
            List<TasListSuppliesCE> dta = new List<TasListSuppliesCE>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                try
                {
                    return ouw.TechnicalAssistanceRepository.TasListSuplierSupervisor_search(PlID, TypeCultive, search);
                }
                catch (Exception e)
                {
                    throw e;
                }
            }
        }
        public List<TasPlagueCultiveCE> TasPlagueCultive_List(int PlId, string Search)
        {
            List<TasPlagueCultiveCE> dta = new List<TasPlagueCultiveCE>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                dta = ouw.TechnicalAssistanceRepository.TasPlagueCultive_List(PlId, Search);
            }
            return dta;
        }
    }
}
