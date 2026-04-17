using System;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.RepositoryInterface;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        #region GenPerson
        public DataTableAdapter TasDriverEngagement_P(DataTableRequest dt, int Parameter, int Status)
        {
            DataTableAdapter dta = new DataTableAdapter();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.TechnicalAssistanceRepository.TasDriverEngagement_P(dt, Parameter, Status);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return dta;
        }
        #endregion


    }
}
