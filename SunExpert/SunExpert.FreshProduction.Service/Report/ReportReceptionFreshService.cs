using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Data;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public DataTable PrfReport_EntryMaterial(PrfTurnCE obj)
        {
            try
            {
                using (IFreshProductionUoW uow = GetUoWInstance())
                {
                    return uow.FreshProductionRepository.PrfReport_EntryMaterial(obj);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
        public DataTable PrfReport_BRIX_R(PrfTurnCE obj)
        {
            try
            {
                using (IFreshProductionUoW uow = GetUoWInstance())
                {
                    return uow.FreshProductionRepository.PrfReport_BRIX_R(obj);
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }
        public DataTable PrfReportReceptionFresh_QualityMaterial_R(PrfTurnCE obj)
        {
            try
            {
                using (IFreshProductionUoW uow = GetUoWInstance())
                {
                    return uow.FreshProductionRepository.PrfReportReceptionFresh_QualityMaterial_R(obj);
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
