using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Logger;
using System;
using System.Collections.Generic;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public List<PrfMachineCalibrationReportCE> PrfMachineCalibrateReport_List(PrfMachineCalibrationReportCE obj)
        {
            List<PrfMachineCalibrationReportCE> list = new List<PrfMachineCalibrationReportCE>();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfMachineCalibrateReport_List(obj);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }

            return list;
        }
    }
}
