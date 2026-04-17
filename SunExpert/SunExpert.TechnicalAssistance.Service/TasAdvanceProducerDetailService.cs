using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.RepositoryInterface;
using System;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {

        public DataTableAdapter TasAdvanceProducerDetail_P(DataTableRequest dt, int AdpID)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasAdvanceProducerDetail_P(dt, AdpID);
                    return list;
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
        }

        public TasAdvanceProducerDetail TasAdvanceProducerDetail_Save(TasAdvanceProducerDetail obj)
        {
            try
            {
                using (ITechnicalAssistanceUoW ouw = GetUoWInstance())
                {
                    if (obj.AdpID != 0)
                    {
                        ouw.TechnicalAssistanceRepository.Attach<TasAdvanceProducerDetail>(obj);
                    }
                    else
                    {
                        ouw.TechnicalAssistanceRepository.Add<TasAdvanceProducerDetail>(obj);
                    }

                    ouw.SaveChangesTransaction();

                    return obj;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw new Exception(ex.Message);
            }
        }
    }
}
