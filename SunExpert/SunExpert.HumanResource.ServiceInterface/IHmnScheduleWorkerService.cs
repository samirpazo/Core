using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnScheduleWorker_P(DataTableRequest dtr);
        HmnScheduleWorker HmnScheduleWorker_S(HmnScheduleWorker obj);
        List<HmnScheduleWorker> HmnScheduleWorker_L();
    }
}
