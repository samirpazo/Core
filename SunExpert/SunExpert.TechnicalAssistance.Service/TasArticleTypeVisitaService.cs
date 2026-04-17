using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasArticleTypeVisita_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasArticleTypeVisita_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public TasArticleTypeVisita TasArticleTypeVisita_Save(TasArticleTypeVisita obj)
        {
            TasArticleTypeVisita agf = new TasArticleTypeVisita();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.AtvID != 0)
                        uow.TechnicalAssistanceRepository.Attach<TasArticleTypeVisita>(obj);
                    else uow.TechnicalAssistanceRepository.Add<TasArticleTypeVisita>(obj);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return agf;
            }
        }
        public List<TasArticleTypeVisitaCE> TasArticleTypeVisita_List(string Search)
        {
            List<TasArticleTypeVisitaCE> dta = new List<TasArticleTypeVisitaCE>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                dta = ouw.TechnicalAssistanceRepository.TasArticleTypeVisita_List(Search);
            }
            return dta;
        }
        public List<TasArticleTypeVisitaCE> TasArticleTypeVisitavt_List(int DedID, string Search)
        {
            List<TasArticleTypeVisitaCE> dta = new List<TasArticleTypeVisitaCE>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                dta = ouw.TechnicalAssistanceRepository.TasArticleTypeVisitavt_List(DedID, Search);
            }
            return dta;
        }
    }
}

