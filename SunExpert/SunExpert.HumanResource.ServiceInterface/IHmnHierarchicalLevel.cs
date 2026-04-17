using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using System.Collections.Generic;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        HmnHierarchicalLevel HmnHierarchicalLevel_S(HmnHierarchicalLevel obj);
        DataTableAdapter HmnHierarchicalLevel_P(DataTableRequest dtr);
        List<HmnHierarchicalLevelCE> HmnHierarchicalLevel_L();
    }
}
