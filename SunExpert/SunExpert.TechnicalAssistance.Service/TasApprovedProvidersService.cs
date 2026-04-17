using System;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasApprovedProviders_P(DataTableRequest dt)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasApprovedProviders_P(dt);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
            return list;
        }

        public DataTable TasApprovedProviders_Report(TasApprovedProvidersCE obj)
        {
            try
            {
                using (ITechnicalAssistanceUoW uow = GetUoWInstance())
                {
                    return uow.TechnicalAssistanceRepository.TasApprovedProviders_Report(obj);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }

    }
}
