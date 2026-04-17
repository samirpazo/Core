using System.Collections.Generic;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        HmnWeeklyProjection HmnWeeklyProjection_Save(HmnWeeklyProjection obj);
        DataTableAdapter HmnWeeklyProjection_P(DataTableRequest dt);
        List<HmnWeeklyProjectionCE> HmnWeeklyProjection_L();
    }
}