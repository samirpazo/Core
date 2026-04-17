using System.Collections.Generic;
using SunExpert.General.Domain.Entity;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        void saveFunction(List<GenPositionFunctionRecord> obj);
        void saveReport(List<GenPositionReportRecord> obj);
        void saveIndicator(List<GenPositionIndicatorRecord> obj);
        void saveProfile(List<GenPositionProfileRecord> obj);
    }
}
