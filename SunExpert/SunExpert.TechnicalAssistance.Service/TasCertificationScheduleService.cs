using System;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public TasCertificationSchedule TasCertificationSchedule_Save(TasCertificationSchedule obj)
        {
            TasCertificationSchedule tcs = new TasCertificationSchedule();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.CsID != 0)
                    {
                        uow.TechnicalAssistanceRepository.Attach<TasCertificationSchedule>(obj);
                    }
                    else
                    {
                        uow.TechnicalAssistanceRepository.Add<TasCertificationSchedule>(obj);
                    }
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {

                    throw ex.GetBaseException();
                }
                return tcs;
            }
        }

        public DataTableAdapter TasCertificationSchedule_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasCertificationSchedule_P(dt);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
            return list;
        }


        public void TasMassCertification(int CsID, int UsrCreateID)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.TechnicalAssistanceRepository.TasMassCertification(CsID, UsrCreateID);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
        }


    }
}
