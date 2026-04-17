using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public List<PrfMachineCalibrationReportCE> PrfMachineCalibrateReport_List(PrfMachineCalibrationReportCE obj)
        {
            return _DbContext.PrfMachineCalibrateReport_List(obj);
        }
    }
}
