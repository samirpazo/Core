using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        List<HmnEducationalLevel> HmnEducationalLevel_L();
        DataTableAdapter HmnEducationalLevel_P(DataTableRequest dtr);
        HmnEducationalLevel HmnEducationalLevel_S(HmnEducationalLevel obj);
    }
}
