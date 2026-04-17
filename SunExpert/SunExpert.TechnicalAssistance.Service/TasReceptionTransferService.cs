using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;
using System;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasReceptionTransfer_P(DataTableRequest dtr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasReceptionTransfer_P(dtr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;
        }

        public TasReceptionTransfer TasReceptionTransfer_S(TasReceptionTransfer obj)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.TrtID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasReceptionTransfer>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasReceptionTransfer>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }

                return obj;
            }
        }
    }
}
