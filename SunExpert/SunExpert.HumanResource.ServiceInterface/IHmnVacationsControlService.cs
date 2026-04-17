using System.Collections.Generic;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        List<HmnVacationsControlCE> HmnVacationsControl_P(HmnVacationsControlFilter dtr);
        HmnVacationsControl HmnVacationsControl_S(HmnVacationsControl obj);
    }
}
