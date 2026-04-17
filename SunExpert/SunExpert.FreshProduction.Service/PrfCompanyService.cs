using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        public PrfCompanyCE PrfCompany_GetCompany()
        {
            PrfCompanyCE company = new PrfCompanyCE();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    company = uow.FreshProductionRepository.PrfCompany_GetCompany();
                }
                catch (Exception ex)
                {
                    LogHelper.Equals(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
                return company;
            }
        }


    }
}
