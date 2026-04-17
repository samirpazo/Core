using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasSector_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasSector_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }

        public TasSector TasSector_Save(TasSector obj)
        {
            TasSector agf = new TasSector();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.StrID != 0)
                        uow.TechnicalAssistanceRepository.Attach<TasSector>(obj);
                    else uow.TechnicalAssistanceRepository.Add<TasSector>(obj);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return agf;
            }

        }
        public List<TasSector> Sector_List(string Search)
        {
            List<TasSector> dta = new List<TasSector>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                dta = ouw.TechnicalAssistanceRepository.Sector_List(Search);
            }
            return dta;
        }

    }
}

