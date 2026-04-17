using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using System.Collections.Generic;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        HmnAssignBusPerson HmnAssignBusPerson_Save(HmnAssignBusPerson entity);
        DataTableAdapter HmnAssignBusPerson_P(DataTableRequest dt);
        List<HmnAssignBusPersonCE> HmnAssignBusPerson_ExportToExcel(HmnAssignBusPerson dt);
    }
}
