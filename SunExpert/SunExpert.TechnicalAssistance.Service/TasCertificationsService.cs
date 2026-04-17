using System;
using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasCertifications_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasCertifications_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        // inicia codigo edgar
        public DataTableAdapter TasCertifications_l(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasCertifications_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        // fin codigo edgar
        public TasCertifications TasCertifications_Save(TasCertifications obj)
        {
            TasCertifications agf = new TasCertifications();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.CrtID != 0)
                        uow.TechnicalAssistanceRepository.Attach<TasCertifications>(obj);
                    else uow.TechnicalAssistanceRepository.Add<TasCertifications>(obj);
                    uow.SaveChangesTransaction();

                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return agf;
            }
        }

        public List<TasTypeCertification> TasTypeCertification_List(string Search)
        {
            List<TasTypeCertification> list = new List<TasTypeCertification>();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                list = uow.TechnicalAssistanceRepository.TasTypeCertification_List(Search);
            }

            return list;
        }


        public List<TasTypeCertificationDetail> TasTypeCertificationDetail_List(int TcID, string Search)
        {
            List<TasTypeCertificationDetail> list = new List<TasTypeCertificationDetail>();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                list = uow.TechnicalAssistanceRepository.TasTypeCertificationDetail_List(TcID, Search);
            }

            return list;
        }
    }
}
