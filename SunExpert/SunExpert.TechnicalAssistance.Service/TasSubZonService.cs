using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasSubZon_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasSubZon_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public TasSubZon TasSubZon_Save(TasSubZon obj)
        {
            TasSubZon agf = new TasSubZon();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.SzoID != 0)
                        uow.TechnicalAssistanceRepository.Attach<TasSubZon>(obj);
                    else uow.TechnicalAssistanceRepository.Add<TasSubZon>(obj);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return agf;
            }
        }
        public List<TasSubZon> SubZon_List(int ZonID, string Search)
        {
            List<TasSubZon> dta = new List<TasSubZon>();
            using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
            {
                dta = ouw.TechnicalAssistanceRepository.SubZon_List(ZonID, Search);
            }
            return dta;
        }

    }
}
