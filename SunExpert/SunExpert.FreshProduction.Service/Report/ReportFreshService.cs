using Sunexpert.FreshProduction.Domain.Filter;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Data;

namespace SunExpert.FreshProduction.Service
{
    //class ReportFreshService
    public partial class FreshProductionService
    {
        public DataTable PRFMassBalance_Report(ReportFreshFilter obj)
        {
            try
            {
                using (IFreshProductionUoW uow = GetUoWInstance())
                {
                    return uow.FreshProductionRepository.PRFMassBalance_Report(obj);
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
