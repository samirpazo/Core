using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        #region - reporte de produccion de linea de empaque
        public List<PrfShippingProductionReportCE> PrfShippingLineProductionReport_L(PrfShippingProductionReportCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfShippingLineProductionReport_L(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion
    }
}
