using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Data;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        public DataTable PrfHydrothermalReport_List(HydrothermalReportCE obj)
        {

            try
            {
                using (IFreshProductionUoW uow = GetUoWInstance())
                {
                    return uow.FreshProductionRepository.PrfHydrothermalReport_List(obj);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex.GetBaseException();
            }

        }
    }
}
