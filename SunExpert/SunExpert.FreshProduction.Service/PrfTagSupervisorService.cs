using System;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        public PrfTagSupervisorCE PrfTagSupervisorCE_Supervisor()
        {
            PrfTagSupervisorCE tas = new PrfTagSupervisorCE();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    tas = uow.FreshProductionRepository.PrfTagSupervisorCE_Supervisor();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }

            return tas;
        }

    }
}
