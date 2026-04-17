using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public DataTableAdapter PrfSupplyingDetail_P(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfSupplyingDetail_P(dr);
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
        public List<PrfSupplyingDetailCE> PrfSupplyingDetail_S(int LlpID, byte TypeDestiny)
        {

            List<PrfSupplyingDetailCE> list = new List<PrfSupplyingDetailCE>();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfSupplyingDetail_S(LlpID, TypeDestiny);
                    return list;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
    }
}
