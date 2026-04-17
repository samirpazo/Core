using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnChangeShiftMass_P(DataTableRequest dt);
        HmnChangeShiftMassCE HmnChangeShiftMass_S(HmnChangeShiftMassCE obj);
    }
}
