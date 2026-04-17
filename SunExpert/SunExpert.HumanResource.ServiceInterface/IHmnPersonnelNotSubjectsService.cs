using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnPersonnelNotSubjects_P(DataTableRequest obj);
        HmnPersonnelNotSubjects HmnPersonnelNotSubjects_Save(HmnPersonnelNotSubjects obj);
        List<HmnPersonnelNotSubjects> HmnPersonnelNotSubjects_L();
    }
}
