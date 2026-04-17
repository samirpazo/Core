using System;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TypeCertificationDetail_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TypeCertificationDetail_P(dr);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return list;
        }
        public TasTypeCertificationDetail TypeCertificationDetail_Save(TasTypeCertificationDetail obj)
        {
            TasTypeCertificationDetail agf = new TasTypeCertificationDetail();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.TcID != 0)
                        uow.TechnicalAssistanceRepository.Attach<TasTypeCertificationDetail>(obj);
                    else uow.TechnicalAssistanceRepository.Add<TasTypeCertificationDetail>(obj);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return agf;
            }
        }


    }
}

