using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using System.Collections.Generic;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        HmnOccupationalGroup HmnOccupationalGroup_S(HmnOccupationalGroup obj);
        DataTableAdapter HmnOccupationalGroup_P(DataTableRequest dtr);
        List<HmnOccupationalGroupCE> HmnOccupationalGroup_L();
    }
}
