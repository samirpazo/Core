using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        List<PrfMachineCalibrationReportCE> PrfMachineCalibrateReport_List(PrfMachineCalibrationReportCE obj);
    }
}
