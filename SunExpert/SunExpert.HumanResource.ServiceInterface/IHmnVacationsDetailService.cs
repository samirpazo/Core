using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnVacationsDetail_P(DataTableRequest dtr);
        HmnVacationsDetail HmnVacationsDetail_S(HmnVacationsDetail obj);
    }
}
