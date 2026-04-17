using Sunexpert.FreshProduction.Domain;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        List<PrfMachineCalibrationReportCE> PrfMachineCalibrateReport_List(PrfMachineCalibrationReportCE obj);
    }
}
