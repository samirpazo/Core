
using System.Collections.Generic;
using SunExpert.General.Domain;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        List<HmnOrganizationLevelCE> HmnOrganizationLevelList(HmnOrganizationLevelCE parent);
        DataTableAdapter HmnOrganizationNoLevel(DataTableRequest dtr);
        int HmnOrganizationLevelSave(HmnOrganizationLevel obj, int usr);
        HmnOrganizationLevelCE PositionsOrganizationGraphic(HmnOrganizationLevelCE obj);
    }

}
