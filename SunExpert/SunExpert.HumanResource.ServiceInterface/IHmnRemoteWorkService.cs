using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnRemoteWork_P(DataTableRequest dtr);
        HmnRemoteWork HmnRemoteWork_S(HmnRemoteWork obj);
        List<HmnRemoteWork> HmnRemoteWork_L();
    }
}
