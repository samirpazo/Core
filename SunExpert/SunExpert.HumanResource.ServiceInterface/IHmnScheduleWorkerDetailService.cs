using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnScheduleWorkerDetail_P(DataTableRequest dtr);
        HmnScheduleWorkerDetail HmnScheduleWorkerDetail_S(HmnScheduleWorkerDetail obj);
        List<HmnScheduleWorkerDetailCE> HmnScheduleWorkerDetail_L(int SdwID);
    }
}
